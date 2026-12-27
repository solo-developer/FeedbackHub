using FeedbackHub.Domain.Dto;

namespace FeedbackHub.Domain.Services.Interface
{
    /// <summary>The notifications inside the application. Emails are sent by <see cref="ITicketNotificationService"/>.</summary>
    public interface INotificationService
    {
        Task AddAsync(int feedbackId, IEnumerable<int> userIds, string message);
        Task<NotificationListDto> GetAsync(int userId);
        Task MarkReadAsync(int userId, int? feedbackId);
    }
}
