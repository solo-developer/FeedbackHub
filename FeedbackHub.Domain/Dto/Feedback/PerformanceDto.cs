namespace FeedbackHub.Domain.Dto.Feedback
{
    public class PerformanceFilterDto
    {
        /// <summary>The last 90 days when not given.</summary>
        public DateOnly FromDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(-90));
        public DateOnly ToDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        /// <summary>With a client, their applications are compared. Without one, all clients are.</summary>
        public int? ClientId { get; set; }
    }

    public class PerformanceReportDto
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public PerformanceDto Total { get; set; } = new();
        /// <summary>One for each client, or for each application of the chosen client.</summary>
        public List<PerformanceDto> Rows { get; set; } = new();
        /// <summary>The newest ratings given in the period.</summary>
        public List<RatedTicketDto> LatestRatings { get; set; } = new();
    }

    public class RatedTicketDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Application { get; set; } = string.Empty;
        public int Score { get; set; }
        public string? Comment { get; set; }
        public DateTime RatedAt { get; set; }
    }

    /// <summary>How well tickets were handled in a period.</summary>
    public class PerformanceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        /// <summary>The client's code or the application's short name.</summary>
        public string Code { get; set; } = string.Empty;

        public int RaisedCount { get; set; }
        /// <summary>Median hours until the team first wrote to the client, for tickets raised in the period. Null when there was no reply yet.</summary>
        public double? FirstReplyHours { get; set; }
        /// <summary>Tickets raised in the period that are being worked on without a reply so far.</summary>
        public int UnansweredCount { get; set; }

        public int FinishedCount { get; set; }
        /// <summary>Median hours until a ticket was finished, for tickets finished in the period.</summary>
        public double? ResolveHours { get; set; }

        /// <summary>Tickets with a due date that were finished in the period, or became overdue in it and still are.</summary>
        public int WithDueDateCount { get; set; }
        public int OnTimeCount { get; set; }

        /// <summary>Tickets the client rated in the period.</summary>
        public int RatedCount { get; set; }
        /// <summary>The average, from 1 to 5. Null without ratings.</summary>
        public double? SatisfactionScore { get; set; }
    }
}
