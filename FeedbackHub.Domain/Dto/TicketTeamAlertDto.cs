namespace FeedbackHub.Domain.Dto
{
    /// <summary>An email to someone on the support team about a ticket.</summary>
    public class TicketTeamAlertDto
    {
        public string RecipientName { get; set; } = string.Empty;
        public string Headline { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int FeedbackId { get; set; }
        public int TicketId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Application { get; set; } = string.Empty;
    }
}
