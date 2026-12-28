namespace FeedbackHub.Domain.Entities
{
    public class FeedbackRevision :BaseEntity
    {
        protected FeedbackRevision() { }

        public const int MaxReasonLength = 2000;

        public FeedbackRevision(int feedbackId, int userId)
        {
            FeedbackId = feedbackId;
            ChangedBy = userId;
            ChangedAt = DateTime.UtcNow;
            ChangedFields = new List<FeedbackChangedField>();
        }
        public int FeedbackId { get;private set; }
        public int ChangedBy { get;private set; }
        public DateTime ChangedAt { get;private set; } = DateTime.Now;
        /// <summary>Why the status was changed, or what the client is asked. Shown to clients.</summary>
        public string? Reason { get; private set; }
        public virtual Feedback Feedback { get; set; }
        public virtual UserDetail User { get; set; }
        public virtual List<FeedbackChangedField> ChangedFields { get; set; } = new();

        public void Explain(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason)) return;
            this.Reason = reason.Trim();
        }
    }

}
