using FeedbackHub.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace FeedbackHub.Domain.Dto
{
    public class SaveFeedbackDto
    {
        public int FeedbackTypeId { get; set; }
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // For file uploads via multipart/form-data
        public List<IFormFile> Attachments { get; set; } = new();
    }

    /// <summary>A ticket an admin enters for a client user, for instance after a phone call.</summary>
    public class SaveClientFeedbackDto : SaveFeedbackDto
    {
        public int UserId { get; set; }
        public int ApplicationId { get; set; }
    }

    /// <summary>A client user and an application they can raise tickets for.</summary>
    public class TicketRaiserDto
    {
        public int UserId { get; set; }
        public string User { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public string Client { get; set; } = string.Empty;
        public int ApplicationId { get; set; }
        public string Application { get; set; } = string.Empty;
    }

    public class FeedbackUpdateDto
    {
        public int Id { get; set; }
        public int FeedbackTypeId { get; set; }
        public string Title { get; set; }
        public TicketStatus Status { get; set; }
        /// <summary>Why the status changes, if it does. Shown to the client.</summary>
        public string? StatusReason { get; set; }
        public TicketPriority Priority { get; set; }
        public string Description { get; set; }

        /// <summary>The version the user was editing. Saving is refused if the ticket has changed since.</summary>
        public int Version { get; set; }

        // Used for admins only; ignored when a client saves.
        public int? AssignedToId { get; set; }
        public DateOnly? DueDate { get; set; }
    }

    public class FeedbackStatusUpdatedEmailNotificationDto
    {
        public TicketStatus OldStatus { get; set; }
        public FeedbackUpdateDto UpdatedDetail { get; set; }
    }

}
