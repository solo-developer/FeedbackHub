namespace FeedbackHub.Domain.Dto.Feedback
{
    public class FeedbackSummaryDto
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }

        /// <summary>All tickets by their current status, whenever they were raised.</summary>
        public List<FeedbackCountResponseDto> Statuses { get; set; } = new();

        /// <summary>Tickets raised in the period.</summary>
        public List<FeedbackTypeCountDto> Types { get; set; } = new();
        public List<FeedbackTrendDto> Trend { get; set; } = new();

        /// <summary>Open tickets with no assignee, whenever they were raised. Null for clients.</summary>
        public int? UnassignedCount { get; set; }
        /// <summary>Tickets overdue today, whenever they were raised. Null for clients.</summary>
        public int? OverdueCount { get; set; }
        /// <summary>Tickets due today or tomorrow. Null for clients.</summary>
        public int? DueSoonCount { get; set; }
    }

    public class FeedbackTypeCountDto
    {
        public int FeedbackTypeId { get; set; }
        public string Type { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class FeedbackTrendDto
    {
        public DateOnly Date { get; set; }
        public int Raised { get; set; }
        public int Resolved { get; set; }
    }
}
