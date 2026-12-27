using FeedbackHub.Domain.Entities;

namespace FeedbackHub.Domain.Repositories.Interface
{
    public interface INotificationRepository : IBaseRepository<Notification>
    {
        Task MarkReadAsync(int userId, int? feedbackId);
    }
}
