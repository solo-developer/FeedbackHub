namespace FeedbackHub.Domain.Dto
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public int FeedbackId { get; set; }
        public int TicketId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }

    public class NotificationListDto
    {
        public int UnreadCount { get; set; }
        /// <summary>The latest ones, read or not.</summary>
        public List<NotificationDto> Items { get; set; } = new();
    }

    public class MarkNotificationsReadDto
    {
        /// <summary>Limits it to one ticket. All of the user's notifications when empty.</summary>
        public int? FeedbackId { get; set; }
    }
}
