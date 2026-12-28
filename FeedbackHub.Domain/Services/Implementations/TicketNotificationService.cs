using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Dto.Feedback;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Extensions;
using FeedbackHub.Domain.Helpers;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Domain.Templating;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class TicketNotificationService : ITicketNotificationService
    {
        // Changing many tickets at once should not open as many connections to the mail server.
        private static readonly SemaphoreSlim Deliveries = new(4);

        private readonly IBaseRepository<Feedback> _feedbackRepo;
        private readonly IBaseRepository<UserDetail> _userRepo;
        private readonly ITicketAccessService _ticketAccessService;
        private readonly IUserNotificationService _userNotificationService;
        private readonly INotificationService _notificationService;
        private readonly IApplicationInfoProvider _applicationInfoProvider;
        private readonly IEmailContentComposer _emailContentComposer;
        private readonly IEmailSenderService _emailSenderService;
        private readonly ILogger<TicketNotificationService> _logger;

        public TicketNotificationService(IBaseRepository<Feedback> feedbackRepo, IBaseRepository<UserDetail> userRepo, ITicketAccessService ticketAccessService, IUserNotificationService userNotificationService, INotificationService notificationService, IApplicationInfoProvider applicationInfoProvider, IEmailContentComposer emailContentComposer, IEmailSenderService emailSenderService, ILogger<TicketNotificationService> logger)
        {
            _feedbackRepo = feedbackRepo;
            _userRepo = userRepo;
            _ticketAccessService = ticketAccessService;
            _userNotificationService = userNotificationService;
            _notificationService = notificationService;
            _applicationInfoProvider = applicationInfoProvider;
            _emailContentComposer = emailContentComposer;
            _emailSenderService = emailSenderService;
            _logger = logger;
        }

        public Task TicketRaisedAsync(int feedbackId) => RunAsync(feedbackId, async ticket =>
        {
            if (ticket.EnteredById == null)
            {
                await AlertClientActivityAsync(ticket, $"{ticket.RaisedBy} raised a new ticket", "New ticket raised", $"{ticket.RaisedBy} raised a {ticket.Type} with {ticket.Priority} priority.");
                return;
            }

            await AlertClientActivityAsync(ticket, $"{ticket.EnteredBy} raised a new ticket for {ticket.RaisedBy}", "New ticket raised",
                $"{ticket.EnteredBy} raised a {ticket.Type} with {ticket.Priority} priority for {ticket.RaisedBy}.", exceptUserId: ticket.EnteredById);

            await _notificationService.AddAsync(ticket.Id, new[] { ticket.RaisedById }, $"{ticket.EnteredBy} raised this ticket for you");
            var settings = await _userNotificationService.GetSetting(ticket.RaisedById, ticket.ApplicationId);
            if (!settings.NotifyOnStatusChange || !settings.FeedbackTypeIds.Contains(ticket.TypeId)) return;
            await SendTicketAlertAsync(ticket, "Ticket raised for you", $"{ticket.EnteredBy} raised this ticket for you. You can follow it and add comments.", ticket.RaisedBy, ticket.RaisedByEmail);
        });

        public Task CommentAddedAsync(int feedbackId, int authorId, string comment, bool isInternal) => RunAsync(feedbackId, async ticket =>
        {
            var author = await _userRepo.GetByIdAsync(authorId);
            var content = $"{author.FullName}: {comment}";

            if (isInternal)
            {
                await AlertAssigneeAsync(ticket, authorId, $"{author.FullName} added an internal note", "Internal note added", content);
                return;
            }

            if (author.IsClientUser)
                await AlertClientActivityAsync(ticket, $"{author.FullName} commented", "New comment from the client", content);

            if (authorId == ticket.RaisedById) return;
            await _notificationService.AddAsync(ticket.Id, new[] { ticket.RaisedById }, $"{author.FullName} commented");
            var settings = await _userNotificationService.GetSetting(ticket.RaisedById, ticket.ApplicationId);
            if (!settings.NotifyOnCommentMade || !settings.FeedbackTypeIds.Contains(ticket.TypeId)) return;

            await SendAsync(TemplateType.FeedbackCommentAdded, new AddFeedbackCommentDto { FeedbackId = ticket.Id, Comment = comment }, ticket.RaisedByEmail);
        });

        public Task StatusChangedAsync(int feedbackId, int changedById, TicketStatus oldStatus, string? reason = null) => RunAsync(feedbackId, async ticket =>
        {
            if (ticket.Status == oldStatus) return;

            var changedBy = await _userRepo.GetByIdAsync(changedById);
            if (changedBy.IsClientUser && ticket.Status == TicketStatus.Open)
                await AlertClientActivityAsync(ticket, $"{changedBy.FullName} reopened this ticket", "Ticket reopened", $"{changedBy.FullName} reopened this ticket. It was {oldStatus.GetDisplayName()}." + (string.IsNullOrWhiteSpace(reason) ? "" : $" Reason: {reason}"));

            if (changedById == ticket.RaisedById) return;
            await _notificationService.AddAsync(ticket.Id, new[] { ticket.RaisedById }, ticket.Status == TicketStatus.WaitingForClient
                ? $"{changedBy.FullName} needs your reply"
                : $"{changedBy.FullName} changed the status from {oldStatus.GetDisplayName()} to {ticket.Status.GetDisplayName()}");
            var settings = await _userNotificationService.GetSetting(ticket.RaisedById, ticket.ApplicationId);
            if (!settings.NotifyOnStatusChange || !settings.FeedbackTypeIds.Contains(ticket.TypeId)) return;
            if (!settings.TriggerStates.Contains(NotificationTriggerStateLevel.AllChanges) && !settings.TriggerStates.Contains((NotificationTriggerStateLevel)(int)ticket.Status)) return;

            if (!string.IsNullOrWhiteSpace(reason))
            {
                // The status template has no place for a reason, and templates already in a database are not replaced.
                var headline = ticket.Status switch
                {
                    TicketStatus.WaitingForClient => "We need your reply",
                    TicketStatus.OnHold => "Ticket put on hold",
                    TicketStatus.Declined => "Ticket declined",
                    _ => $"Status changed to {ticket.Status.GetDisplayName()}"
                };
                await SendTicketAlertAsync(ticket, headline, $"{changedBy.FullName}: {reason}", ticket.RaisedBy, ticket.RaisedByEmail);
                return;
            }

            await SendAsync(TemplateType.FeedbackStatusChanged, new FeedbackStatusUpdatedEmailNotificationDto
            {
                OldStatus = oldStatus,
                UpdatedDetail = new FeedbackUpdateDto { Id = ticket.Id }
            }, ticket.RaisedByEmail);
        });

        public Task RatedAsync(int feedbackId, int ratedById, int score) => RunAsync(feedbackId, async ticket =>
        {
            var ratedBy = await _userRepo.GetByIdAsync(ratedById);
            var admins = await _ticketAccessService.GetActiveAdminsAsync();
            var userIds = TicketRecipients.ForClientActivity(ticket.ClientId, ticket.ApplicationId, ticket.AssignedToId, admins);
            await _notificationService.AddAsync(ticket.Id, userIds, $"{ratedBy.FullName} rated this ticket {score} of {SatisfactionDto.BestScore}");
        });

        public Task AssignedAsync(int feedbackId, int assignedById) => RunAsync(feedbackId, async ticket =>
        {
            var assignedBy = await _userRepo.GetByIdAsync(assignedById);
            await AlertAssigneeAsync(ticket, assignedById, $"{assignedBy.FullName} assigned this ticket to you", "Ticket assigned to you", $"{assignedBy.FullName} assigned this ticket to you.");
        });

        public Task DueSoonAsync(int feedbackId, DateOnly today) => RunAsync(feedbackId, async ticket =>
        {
            var message = ticket.DueDate == today ? "Due today" : "Due tomorrow";
            await AlertClientActivityAsync(ticket, message, message, $"This ticket is {message.ToLower()} and its status is still {ticket.Status.GetDisplayName()}.");
        });

        private async Task AlertClientActivityAsync(TicketInfo ticket, string message, string headline, string content, int? exceptUserId = null)
        {
            var admins = await _ticketAccessService.GetActiveAdminsAsync();
            var userIds = TicketRecipients.ForClientActivity(ticket.ClientId, ticket.ApplicationId, ticket.AssignedToId, admins);
            await AlertTeamAsync(ticket, message, headline, content, userIds.Where(a => a != exceptUserId).ToList());
        }

        private async Task AlertAssigneeAsync(TicketInfo ticket, int actingUserId, string message, string headline, string content)
        {
            var admins = await _ticketAccessService.GetActiveAdminsAsync();
            await AlertTeamAsync(ticket, message, headline, content, TicketRecipients.ForAssignee(ticket.ClientId, ticket.ApplicationId, ticket.AssignedToId, actingUserId, admins));
        }

        /// <param name="message">Shown in the application.</param>
        /// <param name="headline">With <paramref name="content"/>, what the email says.</param>
        private async Task AlertTeamAsync(TicketInfo ticket, string message, string headline, string content, List<int> userIds)
        {
            if (userIds.Count == 0) return;
            await _notificationService.AddAsync(ticket.Id, userIds, message);

            var recipients = await _userRepo.GetQueryableWithNoTracking().Where(a => userIds.Contains(a.Id))
                .Select(a => new { a.FullName, a.ApplicationUser.Email }).ToListAsync();

            // Reminders are not sent from a page, so without the configured address the email could not link to the ticket.
            if (await _applicationInfoProvider.GetSiteUrl() == string.Empty)
            {
                _logger.LogWarning("No email was sent for ticket #{TicketId}, because SiteUrl is not configured", ticket.TicketId);
                return;
            }

            // One email each, so recipients do not see each other's addresses.
            foreach (var recipient in recipients)
                await SendTicketAlertAsync(ticket, headline, content, recipient.FullName, recipient.Email);
        }

        private Task SendTicketAlertAsync(TicketInfo ticket, string headline, string content, string recipientName, string? email) =>
            SendAsync(TemplateType.TicketTeamAlert, new TicketTeamAlertDto
            {
                RecipientName = recipientName,
                Headline = headline,
                Content = content,
                FeedbackId = ticket.Id,
                TicketId = ticket.TicketId,
                Title = ticket.Title,
                Client = ticket.Client,
                Application = ticket.Application
            }, email);

        private async Task SendAsync(TemplateType template, object data, string? email)
        {
            if (string.IsNullOrEmpty(email)) return;
            var (subject, body) = await _emailContentComposer.ComposeAsync(template, data);

            // Not awaited: the user should not wait for the mail server.
            _ = DeliverAsync(new EmailMessageDto { Subject = subject, Body = body, IsHtml = true, To = new List<string> { email } });
        }

        private async Task DeliverAsync(EmailMessageDto message)
        {
            await Deliveries.WaitAsync();
            try
            {
                await _emailSenderService.SendEmailAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send ticket email '{Subject}'", message.Subject);
            }
            finally
            {
                Deliveries.Release();
            }
        }

        private async Task RunAsync(int feedbackId, Func<TicketInfo, Task> notify)
        {
            try
            {
                var ticket = await _feedbackRepo.GetQueryableWithNoTracking().Where(a => a.Id == feedbackId).Select(a => new TicketInfo
                {
                    Id = a.Id,
                    TicketId = a.TicketId,
                    Title = a.Title,
                    Status = a.Status,
                    Priority = a.Priority,
                    DueDate = a.DueDate,
                    TypeId = a.FeedbackTypeId,
                    Type = a.FeedbackType.Type,
                    ClientId = a.User.RegistrationRequest.ClientId!.Value,
                    Client = a.User.RegistrationRequest.Client.Name,
                    ApplicationId = a.ApplicationId,
                    Application = a.Application.Name,
                    AssignedToId = a.AssignedToId,
                    RaisedById = a.UserId,
                    RaisedBy = a.User.FullName,
                    RaisedByEmail = a.User.ApplicationUser.Email,
                    EnteredById = a.EnteredById,
                    EnteredBy = a.EnteredBy != null ? a.EnteredBy.FullName : null
                }).SingleAsync();

                await notify(ticket);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to notify people about feedback {FeedbackId}", feedbackId);
            }
        }

        private sealed class TicketInfo
        {
            public int Id { get; init; }
            public int TicketId { get; init; }
            public string Title { get; init; } = string.Empty;
            public TicketStatus Status { get; init; }
            public TicketPriority Priority { get; init; }
            public DateOnly? DueDate { get; init; }
            public int TypeId { get; init; }
            public string Type { get; init; } = string.Empty;
            public int ClientId { get; init; }
            public string Client { get; init; } = string.Empty;
            public int ApplicationId { get; init; }
            public string Application { get; init; } = string.Empty;
            public int? AssignedToId { get; init; }
            public int RaisedById { get; init; }
            public string RaisedBy { get; init; } = string.Empty;
            public string? RaisedByEmail { get; init; }
            public int? EnteredById { get; init; }
            public string? EnteredBy { get; init; }
        }
    }
}
