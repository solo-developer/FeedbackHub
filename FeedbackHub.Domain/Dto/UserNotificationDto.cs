using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Dto
{
    public class UserNotificationDto
    {
        public bool NotifyOnCommentMade { get; set; }
        public bool NotifyOnStatusChange { get; set; }
        public List<NotificationTriggerStateLevel> TriggerStates { get; set; } = new();

        public List<int> FeedbackTypeIds { get; set; } = new();

        /// <summary>What applies until the user saves their own choice, so that nobody misses news about their tickets.</summary>
        public static UserNotificationDto EverythingOn(List<int> feedbackTypeIds) => new()
        {
            NotifyOnCommentMade = true,
            NotifyOnStatusChange = true,
            TriggerStates = Enum.GetValues<NotificationTriggerStateLevel>().ToList(),
            FeedbackTypeIds = feedbackTypeIds
        };
    }
}
