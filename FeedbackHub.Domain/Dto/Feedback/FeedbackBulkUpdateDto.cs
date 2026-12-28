using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Dto.Feedback
{
    /// <summary>The same changes for several tickets. Whatever is not asked for stays as it is on each ticket.</summary>
    public class FeedbackBulkUpdateDto
    {
        public const int MaxTickets = 200;

        public List<int> Ids { get; set; } = new();
        public TicketStatus? Status { get; set; }
        /// <summary>Why the status changes. Shown to the clients.</summary>
        public string? StatusReason { get; set; }

        public bool ChangeAssignee { get; set; }
        /// <summary>Unassigns the tickets when empty.</summary>
        public int? AssignedToId { get; set; }

        public bool ChangeDueDate { get; set; }
        /// <summary>Removes the due date when empty.</summary>
        public DateOnly? DueDate { get; set; }
    }

    public class FeedbackBulkUpdateResultDto
    {
        /// <summary>Tickets that now are as asked, including those that already were.</summary>
        public int UpdatedCount { get; set; }
        public List<FeedbackBulkUpdateFailureDto> Failures { get; set; } = new();
    }

    public class FeedbackBulkUpdateFailureDto
    {
        public int FeedbackId { get; set; }
        /// <summary>Empty when the user cannot see the ticket.</summary>
        public int? TicketId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
