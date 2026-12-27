namespace FeedbackHub.Domain.Entities
{
    /// <summary>News about a ticket, shown to one user inside the application.</summary>
    public class Notification : BaseEntity
    {
        protected Notification() { }

        public Notification(int userId, int feedbackId, string message)
        {
            this.UserId = userId;
            this.FeedbackId = feedbackId;
            this.Message = message;
        }

        public int UserId { get; private set; }
        public int FeedbackId { get; private set; }
        public string Message { get; private set; }
        /// <summary>In UTC.</summary>
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? ReadAt { get; private set; }

        public virtual UserDetail User { get; private set; }
        public virtual Feedback Feedback { get; private set; }
    }
}
