using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Dto.Feedback
{
    /// <summary>A ticket that cannot go on until the client replies or confirms.</summary>
    public class TicketToAnswerDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Application { get; set; } = string.Empty;
        public TicketStatus Status { get; set; }
        public DateTime? Since { get; set; }
        /// <summary>What the team asks.</summary>
        public string? Reason { get; set; }
    }
}
