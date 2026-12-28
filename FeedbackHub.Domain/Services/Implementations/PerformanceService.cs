using FeedbackHub.Domain.Dto.Feedback;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class PerformanceService : IPerformanceService
    {
        private const int LatestRatingsShown = 10;

        private readonly IBaseRepository<Feedback> _feedbackRepo;
        private readonly IBaseRepository<Client> _clientRepo;
        private readonly IBaseRepository<Application> _applicationRepo;
        private readonly ITicketAccessService _ticketAccessService;

        public PerformanceService(IBaseRepository<Feedback> feedbackRepo, IBaseRepository<Client> clientRepo, IBaseRepository<Application> applicationRepo, ITicketAccessService ticketAccessService)
        {
            _feedbackRepo = feedbackRepo;
            _clientRepo = clientRepo;
            _applicationRepo = applicationRepo;
            _ticketAccessService = ticketAccessService;
        }

        public async Task<PerformanceReportDto> GetAsync(int userId, PerformanceFilterDto filter)
        {
            if (filter.FromDate > filter.ToDate) throw new InvalidValueException("The first day of the period is after the last one.");

            var viewer = await _ticketAccessService.GetViewerAsync(userId);
            if (!viewer.IsAdmin) throw new UnauthorisedException();

            var byApplication = filter.ClientId != null;
            var tickets = _feedbackRepo.GetQueryableWithNoTracking().Where(viewer.CanView()).Where(a => a.User.RegistrationRequest != null);
            if (byApplication) tickets = tickets.Where(a => a.User.RegistrationRequest.ClientId == filter.ClientId);

            var raised = await GetRaisedAsync(tickets, filter, byApplication);
            var finished = await GetFinishedAsync(tickets, filter, byApplication);
            var stillLate = await GetStillLateAsync(tickets, filter, byApplication);

            var (from, until) = PeriodInUtc(filter);
            var rated = tickets.Where(a => a.SatisfactionScore != null && a.RatedAt >= from && a.RatedAt < until);
            var ratings = (await rated.Select(a => new { OwnerId = byApplication ? a.ApplicationId : a.User.RegistrationRequest.ClientId!.Value, Score = a.SatisfactionScore!.Value }).ToListAsync())
                .ToLookup(a => a.OwnerId, a => a.Score);

            var ids = raised.Select(a => a.OwnerId).Union(finished.Select(a => a.OwnerId)).Union(stillLate).Union(ratings.Select(a => a.Key)).ToList();
            var rows = byApplication
                ? await _applicationRepo.GetQueryableWithNoTracking().Where(a => ids.Contains(a.Id)).Select(a => new PerformanceDto { Id = a.Id, Name = a.Name, Code = a.ShortName }).ToListAsync()
                : await _clientRepo.GetQueryableWithNoTracking().Where(a => ids.Contains(a.Id)).Select(a => new PerformanceDto { Id = a.Id, Name = a.Name, Code = a.Code }).ToListAsync();
            foreach (var row in rows)
                Fill(row, raised.Where(a => a.OwnerId == row.Id).ToList(), finished.Where(a => a.OwnerId == row.Id).ToList(), stillLate.Count(a => a == row.Id), ratings[row.Id].ToList());

            // Worked out from the tickets, because medians of rows cannot be combined.
            var total = new PerformanceDto();
            Fill(total, raised, finished, stillLate.Count, ratings.SelectMany(a => a).ToList());
            return new PerformanceReportDto
            {
                FromDate = filter.FromDate,
                ToDate = filter.ToDate,
                Total = total,
                Rows = rows.OrderBy(a => a.Name).ToList(),
                LatestRatings = await GetLatestRatingsAsync(rated)
            };
        }

        /// <summary>From the start of the first day until the end of the last one, as days on the server.</summary>
        private static (DateTime From, DateTime Until) PeriodInUtc(PerformanceFilterDto filter) =>
            (filter.FromDate.ToDateTime(TimeOnly.MinValue).ToUniversalTime(), filter.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue).ToUniversalTime());

        private static async Task<List<RatedTicketDto>> GetLatestRatingsAsync(IQueryable<Feedback> rated)
        {
            var ratings = await rated.OrderByDescending(a => a.RatedAt).Take(LatestRatingsShown).Select(a => new RatedTicketDto
            {
                Id = a.Id,
                TicketId = a.TicketId,
                Title = a.Title,
                Client = a.User.RegistrationRequest.Client.Name,
                Application = a.Application.Name,
                Score = a.SatisfactionScore!.Value,
                Comment = a.SatisfactionComment,
                RatedAt = a.RatedAt!.Value
            }).ToListAsync();
            // Marked as UTC so browsers show it in local time.
            ratings.ForEach(a => a.RatedAt = DateTime.SpecifyKind(a.RatedAt, DateTimeKind.Utc));
            return ratings;
        }

        private static async Task<List<RaisedTicket>> GetRaisedAsync(IQueryable<Feedback> tickets, PerformanceFilterDto filter, bool byApplication)
        {
            var from = filter.FromDate.ToDateTime(TimeOnly.MinValue);
            var until = filter.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
            var rows = await tickets.Where(a => a.CreatedDate >= from && a.CreatedDate < until).Select(a => new
            {
                OwnerId = byApplication ? a.ApplicationId : a.User.RegistrationRequest.ClientId!.Value,
                a.CreatedDate,
                a.Status,
                IsEnteredByTeam = a.EnteredById != null,
                // What the team writes to the client: a comment, or a question or reason that comes with a change of status.
                FirstComment = a.Histories.Where(b => !b.IsInternal && b.User.RegistrationRequestId == null).Min(b => (DateTime?)b.CreatedDate),
                FirstReason = a.Revisions.Where(b => b.Reason != null && b.User.RegistrationRequestId == null).Min(b => (DateTime?)b.ChangedAt)
            }).ToListAsync();

            return rows.Select(a =>
            {
                // Tickets and comments are stored in server time, revisions in UTC.
                var comment = a.FirstComment?.ToUniversalTime();
                var reply = comment == null || a.FirstReason < comment ? a.FirstReason : comment;
                // The team already spoke with the client about a ticket it entered for them.
                double? hours = a.IsEnteredByTeam || reply == null ? null : Math.Max(0, (reply.Value - a.CreatedDate.ToUniversalTime()).TotalHours);
                return new RaisedTicket(a.OwnerId, hours, !a.IsEnteredByTeam && reply == null && TicketRules.IsActive(a.Status));
            }).ToList();
        }

        private static async Task<List<FinishedTicket>> GetFinishedAsync(IQueryable<Feedback> tickets, PerformanceFilterDto filter, bool byApplication)
        {
            var (from, until) = PeriodInUtc(filter);
            var resolvesTicket = TicketRules.ResolvesTicket;
            var changesStatus = TicketRules.ChangesStatus;

            var rows = await tickets.Where(a => a.Status == TicketStatus.Resolved || a.Status == TicketStatus.Closed)
                .Where(a => a.Revisions.AsQueryable().Where(resolvesTicket).Any(b => b.ChangedAt >= from && b.ChangedAt < until))
                .Select(a => new
                {
                    OwnerId = byApplication ? a.ApplicationId : a.User.RegistrationRequest.ClientId!.Value,
                    a.CreatedDate,
                    a.DueDate,
                    Changes = a.Revisions.AsQueryable().Where(changesStatus).OrderBy(b => b.ChangedAt).ThenBy(b => b.Id).Select(b => new
                    {
                        b.ChangedAt,
                        Status = b.ChangedFields.Where(c => c.FieldName == nameof(TrackedField.Status)).Select(c => new { c.OldValue, c.NewValue }).First()
                    }).ToList()
                }).ToListAsync();

            var finished = new List<FinishedTicket>();
            foreach (var row in rows)
            {
                var changes = row.Changes.Select(a => (a.ChangedAt, a.Status.OldValue, a.Status.NewValue)).ToList();
                // A ticket that was reopened counts in the period in which it was finished for good.
                if (TicketTiming.FinishedAt(changes) is not DateTime finishedAt || finishedAt < from || finishedAt >= until) continue;

                var day = DateOnly.FromDateTime(DateTime.SpecifyKind(finishedAt, DateTimeKind.Utc).ToLocalTime());
                finished.Add(new FinishedTicket(row.OwnerId, TicketTiming.TimeToFinish(row.CreatedDate.ToUniversalTime(), finishedAt, changes).TotalHours,
                    row.DueDate == null ? null : day <= row.DueDate));
            }
            return finished;
        }

        /// <summary>The client or application of each ticket that became overdue in the period and still is.</summary>
        private static Task<List<int>> GetStillLateAsync(IQueryable<Feedback> tickets, PerformanceFilterDto filter, bool byApplication) =>
            tickets.Where(TicketRules.OverdueOn(DateOnly.FromDateTime(DateTime.Today))).Where(a => a.DueDate >= filter.FromDate && a.DueDate <= filter.ToDate)
                .Select(a => byApplication ? a.ApplicationId : a.User.RegistrationRequest.ClientId!.Value).ToListAsync();

        private static void Fill(PerformanceDto row, List<RaisedTicket> raised, List<FinishedTicket> finished, int stillLateCount, List<int> scores)
        {
            row.RaisedCount = raised.Count;
            row.FirstReplyHours = TicketTiming.Median(raised.Where(a => a.ReplyHours != null).Select(a => a.ReplyHours!.Value));
            row.UnansweredCount = raised.Count(a => a.IsUnanswered);
            row.FinishedCount = finished.Count;
            row.ResolveHours = TicketTiming.Median(finished.Select(a => a.Hours));
            // Without the tickets that are still late, never finishing them would look good.
            row.WithDueDateCount = finished.Count(a => a.IsOnTime != null) + stillLateCount;
            row.OnTimeCount = finished.Count(a => a.IsOnTime == true);
            row.RatedCount = scores.Count;
            row.SatisfactionScore = scores.Count == 0 ? null : scores.Average();
        }

        private sealed record RaisedTicket(int OwnerId, double? ReplyHours, bool IsUnanswered);
        private sealed record FinishedTicket(int OwnerId, double Hours, bool? IsOnTime);
    }
}
