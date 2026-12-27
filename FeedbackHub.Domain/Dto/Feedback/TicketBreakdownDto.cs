namespace FeedbackHub.Domain.Dto.Feedback
{
    /// <summary>How the tickets of one client, or of one application of a client, are doing.</summary>
    public class TicketBreakdownDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        /// <summary>The client's code or the application's short name.</summary>
        public string Code { get; set; } = string.Empty;
        public List<FeedbackCountResponseDto> Statuses { get; set; } = new();
        public int OverdueCount { get; set; }
        /// <summary>Open tickets with no assignee.</summary>
        public int UnassignedCount { get; set; }
        /// <summary>When the oldest ticket that is open or in progress was raised.</summary>
        public DateTime? OldestActiveDate { get; set; }
    }
}
