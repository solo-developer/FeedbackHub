using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Dto.Feedback
{
    /// <summary>One step on a ticket's way from raised to closed.</summary>
    public class TicketStepDto
    {
        public TicketStatus Status { get; set; }
        /// <summary>In UTC. Empty when the step is still ahead, or when it is not known.</summary>
        public DateTime? ReachedAt { get; set; }
        /// <summary>The step the ticket is at. A ticket that is on hold or waits for the client is at the In Progress step.</summary>
        public bool IsCurrent { get; set; }
        public bool IsDone { get; set; }
    }
}
