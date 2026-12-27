namespace FeedbackHub.Domain.Dto.Feedback
{
    public class TicketSearchDto
    {
        /// <summary>Such as "status:open priority:high,critical login". See <see cref="Helpers.TicketQuery"/>.</summary>
        public string? Query { get; set; }
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 20;
        public bool IsForExport { get; set; } = false;
    }
}
