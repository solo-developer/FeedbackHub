using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class DueReminderService : IDueReminderService
    {
        private readonly IDueReminderRepository _dueReminderRepo;
        private readonly ITicketNotificationService _ticketNotificationService;

        public DueReminderService(IDueReminderRepository dueReminderRepo, ITicketNotificationService ticketNotificationService)
        {
            _dueReminderRepo = dueReminderRepo;
            _ticketNotificationService = ticketNotificationService;
        }

        public async Task SendAsync(DateOnly today, CancellationToken cancellationToken = default)
        {
            foreach (var id in await _dueReminderRepo.GetTicketsToRemindOfAsync(today, cancellationToken))
            {
                // Claimed first, so that two running copies of the application do not both send it.
                if (await _dueReminderRepo.ClaimAsync(id, today, cancellationToken))
                    await _ticketNotificationService.DueSoonAsync(id, today);
            }
        }
    }
}
