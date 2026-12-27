namespace FeedbackHub.Domain.Repositories.Interface
{
    public interface IDueReminderRepository
    {
        /// <summary>Tickets that are due today or tomorrow and of which people were not reminded yet.</summary>
        Task<List<int>> GetTicketsToRemindOfAsync(DateOnly today, CancellationToken cancellationToken);

        /// <summary>Notes that people are reminded of the ticket. False when that is no longer needed.</summary>
        Task<bool> ClaimAsync(int feedbackId, DateOnly today, CancellationToken cancellationToken);
    }
}
