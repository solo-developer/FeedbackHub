using System.ComponentModel.DataAnnotations;

namespace FeedbackHub.Domain.Enums
{
    public enum TicketStatus
    {
        Open=1,
        Closed=2,
        Declined=3,
        Resolved=4,
        [Display(Name = "On Hold")]
        OnHold=5,
        [Display(Name = "In Progress")]
        InProgress=6,
        /// <summary>The team asked the client something and cannot go on without an answer.</summary>
        [Display(Name = "Waiting for Client")]
        WaitingForClient=7
    }
}
