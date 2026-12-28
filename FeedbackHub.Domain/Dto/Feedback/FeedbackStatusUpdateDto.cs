using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Dto.Feedback
{
    public class FeedbackStatusUpdateDto
    {
        public int FeedbackId { get; set; }
        public TicketStatus NewStatus { get; set; }

        /// <summary>The status the user was looking at. The change is refused if it is no longer the current one.</summary>
        public TicketStatus? OldStatus { get; set; }

        /// <summary>Shown to the client. See TicketRules.NeedsReason for when it is required.</summary>
        public string? StatusReason { get; set; }

        /// <summary>A client may give it when confirming that a resolved ticket is done.</summary>
        public SatisfactionDto? Satisfaction { get; set; }
    }
}
