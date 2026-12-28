using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Domain.Dto.Feedback
{
    public class FeedbackBasicDetailDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public required string Title { get; set; }
        public required string CreatedBy { get; set; }
        public required DateTime CreatedDate { get; set; }
        public required string FeedbackType { get; set; }
        public required string Client { get; set; }
        public required string Application { get; set; }
        public TicketPriority Priority { get; set; }
        public TicketStatus Status { get; set; }
        /// <summary>The last activity the viewer can see. In UTC.</summary>
        public DateTime LastUpdated { get; set; }
        /// <summary>The viewer has an unread notification about this ticket.</summary>
        public bool HasNews { get; set; }

        // Left empty, and so out of the response, when the viewer is a client.
        public int? AssignedToId { get; set; }
        public string? AssignedTo { get; set; }

        /// <summary>Clients see it as the target date.</summary>
        public DateOnly? DueDate { get; set; }
        public bool? IsOverdue => DueDate == null ? null : TicketRules.IsOverdue(Status, DueDate, DateOnly.FromDateTime(DateTime.Today));
        public bool? IsDueSoon => DueDate == null ? null : TicketRules.IsDueSoon(Status, DueDate, DateOnly.FromDateTime(DateTime.Today));

    }

    public class FeedbackDetailDto : FeedbackBasicDetailDto
    {
        public required int FeedbackTypeId { get; set; }

        public required string Description { get; set; }
        public int Version { get; set; }
        /// <summary>The admin who entered the ticket for the client user, if any.</summary>
        public string? EnteredBy { get; set; }
        /// <summary>The due date follows from the priority. Left empty for clients.</summary>
        public bool? HasAutomaticDueDate { get; set; }
        /// <summary>Why the ticket has its current status, or what the client is asked, if anything was written.</summary>
        public string? StatusReason { get; set; }
        /// <summary>What the client thought of it, if they said so when they confirmed the ticket.</summary>
        public SatisfactionDto? Satisfaction { get; set; }
        public List<TicketStepDto> Progress { get; set; } = new();
    }

    public class BoardFeedbackDetailDto
    {
        public required int Id { get; set; }
        public required int TicketId { get; set; }
        public required string Title { get; set; }
        public required string RaisedBy { get; set; }
        public required TicketStatus Status { get; set; }
        public required DateTime RaisedDate { get; set; }
        public TicketPriority Priority { get; set; }
        public string? AssignedTo { get; set; }
        public DateOnly? DueDate { get; set; }
        public bool? IsOverdue => DueDate == null ? null : TicketRules.IsOverdue(Status, DueDate, DateOnly.FromDateTime(DateTime.Today));
        public bool? IsDueSoon => DueDate == null ? null : TicketRules.IsDueSoon(Status, DueDate, DateOnly.FromDateTime(DateTime.Today));
        public required FeedbackTypeDto FeedbackType { get; set; }
    }

    public class BoardFeedbackDto
    {
        public required string Client { get; set; }
        public required string Application { get; set; }

        public IEnumerable<BoardFeedbackDetailDto> Feedbacks { get; set; } = new List<BoardFeedbackDetailDto>();
    }
}
