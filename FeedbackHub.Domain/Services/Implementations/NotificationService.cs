using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private const int LatestCount = 20;

        private readonly INotificationRepository _notificationRepo;
        private readonly IBaseRepository<Feedback> _feedbackRepo;
        private readonly ITicketAccessService _ticketAccessService;

        public NotificationService(INotificationRepository notificationRepo, IBaseRepository<Feedback> feedbackRepo, ITicketAccessService ticketAccessService)
        {
            _notificationRepo = notificationRepo;
            _feedbackRepo = feedbackRepo;
            _ticketAccessService = ticketAccessService;
        }

        public async Task AddAsync(int feedbackId, IEnumerable<int> userIds, string message)
        {
            foreach (var userId in userIds.Distinct())
                await _notificationRepo.InsertAsync(new Notification(userId, feedbackId, message));
        }

        public async Task<NotificationListDto> GetAsync(int userId)
        {
            // Leaves out tickets the user has since lost access to.
            var viewer = await _ticketAccessService.GetViewerAsync(userId);
            var visibleIds = _feedbackRepo.GetQueryableWithNoTracking().Where(viewer.CanView()).Select(a => a.Id);
            var notifications = _notificationRepo.GetQueryableWithNoTracking().Where(a => a.UserId == userId && visibleIds.Contains(a.FeedbackId));

            var items = await notifications.OrderByDescending(a => a.Id).Take(LatestCount).Select(a => new NotificationDto
            {
                Id = a.Id,
                FeedbackId = a.FeedbackId,
                TicketId = a.Feedback.TicketId,
                Title = a.Feedback.Title,
                Message = a.Message,
                CreatedAt = a.CreatedAt,
                IsRead = a.ReadAt != null
            }).ToListAsync();
            // Marked as UTC so browsers show it in local time.
            items.ForEach(a => a.CreatedAt = DateTime.SpecifyKind(a.CreatedAt, DateTimeKind.Utc));

            return new NotificationListDto { UnreadCount = await notifications.CountAsync(a => a.ReadAt == null), Items = items };
        }

        public Task MarkReadAsync(int userId, int? feedbackId) => _notificationRepo.MarkReadAsync(userId, feedbackId);
    }
}
