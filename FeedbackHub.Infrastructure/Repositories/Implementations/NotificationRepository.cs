using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Infrastructure.Context;
using FeedbackHub.Infrastructure.Repository.Implementations;
using Microsoft.EntityFrameworkCore;

namespace FeedbackHub.Infrastructure.Repositories.Implementations
{
    public class NotificationRepository : BaseRepository<Notification>, INotificationRepository
    {
        private readonly AppDbContext _context;
        public NotificationRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task MarkReadAsync(int userId, int? feedbackId)
        {
            await _context.Notifications
                .Where(a => a.UserId == userId && a.ReadAt == null && (feedbackId == null || a.FeedbackId == feedbackId))
                .ExecuteUpdateAsync(a => a.SetProperty(b => b.ReadAt, DateTime.UtcNow));
        }
    }
}
