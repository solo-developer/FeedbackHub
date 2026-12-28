using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Dto.Feedback;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Helpers;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class ClientOverviewService : IClientOverviewService
    {
        private readonly IBaseRepository<Feedback> _feedbackRepo;
        private readonly IBaseRepository<Client> _clientRepo;
        private readonly IBaseRepository<Application> _applicationRepo;
        private readonly ITicketAccessService _ticketAccessService;

        public ClientOverviewService(IBaseRepository<Feedback> feedbackRepo, IBaseRepository<Client> clientRepo, IBaseRepository<Application> applicationRepo, ITicketAccessService ticketAccessService)
        {
            _feedbackRepo = feedbackRepo;
            _clientRepo = clientRepo;
            _applicationRepo = applicationRepo;
            _ticketAccessService = ticketAccessService;
        }

        public async Task<List<TicketBreakdownDto>> GetClientsAsync(int userId)
        {
            var viewer = await _ticketAccessService.GetViewerAsync(userId);
            var groups = await CountAsync(VisibleTickets(viewer)
                .Select(a => new TicketRow { OwnerId = a.User.RegistrationRequest.ClientId!.Value, Status = a.Status, AssignedToId = a.AssignedToId, DueDate = a.DueDate, CreatedDate = a.CreatedDate }));

            var withTickets = groups.Select(a => a.OwnerId).Distinct().ToList();
            var assigned = viewer.Accesses.Select(a => a.ClientId).Distinct().ToList();
            var seesEverything = viewer.SeesEverything;
            var clients = await _clientRepo.GetQueryableWithNoTracking()
                .Where(a => withTickets.Contains(a.Id) || a.IsEnabled && (seesEverything || assigned.Contains(a.Id)))
                .Select(a => new { a.Id, a.Name, a.Code }).ToListAsync();

            return clients.Select(a => ToBreakdown(a.Id, a.Name, a.Code, groups)).OrderBy(a => a.Name).ToList();
        }

        public async Task<List<TicketBreakdownDto>> GetApplicationsAsync(int userId, int clientId)
        {
            var viewer = await _ticketAccessService.GetViewerAsync(userId);
            var groups = await CountAsync(VisibleTickets(viewer)
                .Where(a => a.User.RegistrationRequest.ClientId == clientId)
                .Select(a => new TicketRow { OwnerId = a.ApplicationId, Status = a.Status, AssignedToId = a.AssignedToId, DueDate = a.DueDate, CreatedDate = a.CreatedDate }));

            var subscribed = await _clientRepo.GetQueryableWithNoTracking().Where(a => a.Id == clientId)
                .SelectMany(a => a.AppSubscriptions).Select(a => a.ApplicationId).ToListAsync();
            var applicationIds = groups.Select(a => a.OwnerId).Union(subscribed.Where(a => viewer.CanSee(clientId, a))).ToList();
            var applications = await _applicationRepo.GetQueryableWithNoTracking().Where(a => applicationIds.Contains(a.Id))
                .Select(a => new { a.Id, a.Name, a.ShortName }).ToListAsync();

            return applications.Select(a => ToBreakdown(a.Id, a.Name, a.ShortName, groups)).OrderBy(a => a.Name).ToList();
        }

        private IQueryable<Feedback> VisibleTickets(TicketViewer viewer) =>
            _feedbackRepo.GetQueryableWithNoTracking().Where(viewer.CanView()).Where(a => a.User.RegistrationRequest != null);

        private static Task<List<TicketGroup>> CountAsync(IQueryable<TicketRow> tickets)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            return tickets.GroupBy(a => new { a.OwnerId, a.Status }).Select(a => new TicketGroup
            {
                OwnerId = a.Key.OwnerId,
                Status = a.Key.Status,
                Count = a.Count(),
                Unassigned = a.Count(b => b.AssignedToId == null),
                PastDue = a.Count(b => b.DueDate != null && b.DueDate < today),
                Oldest = a.Min(b => b.CreatedDate)
            }).ToListAsync();
        }

        private static TicketBreakdownDto ToBreakdown(int id, string name, string code, List<TicketGroup> groups)
        {
            var own = groups.Where(a => a.OwnerId == id).ToList();
            var active = own.Where(a => TicketRules.IsActive(a.Status)).ToList();
            return new TicketBreakdownDto
            {
                Id = id,
                Name = name,
                Code = code,
                Statuses = own.Select(a => new FeedbackCountResponseDto { Status = a.Status, Count = a.Count }).ToList(),
                OverdueCount = active.Sum(a => a.PastDue),
                UnassignedCount = own.Where(a => a.Status == TicketStatus.Open).Sum(a => a.Unassigned),
                OldestActiveDate = active.Count == 0 ? null : active.Min(a => a.Oldest)
            };
        }

        private sealed class TicketRow
        {
            public int OwnerId { get; set; }
            public TicketStatus Status { get; set; }
            public int? AssignedToId { get; set; }
            public DateOnly? DueDate { get; set; }
            public DateTime CreatedDate { get; set; }
        }

        private sealed class TicketGroup
        {
            public int OwnerId { get; set; }
            public TicketStatus Status { get; set; }
            public int Count { get; set; }
            public int Unassigned { get; set; }
            public int PastDue { get; set; }
            public DateTime Oldest { get; set; }
        }
    }
}
