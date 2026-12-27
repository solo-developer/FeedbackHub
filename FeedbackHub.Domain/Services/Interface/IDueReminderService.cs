namespace FeedbackHub.Domain.Services.Interface
{
    public interface IDueReminderService
    {
        /// <summary>Reminds people of tickets due today or tomorrow, once for each due date.</summary>
        Task SendAsync(DateOnly today, CancellationToken cancellationToken = default);
    }
}
