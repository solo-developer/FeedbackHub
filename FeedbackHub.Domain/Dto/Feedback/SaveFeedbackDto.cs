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

    public class FeedbackUpdateDto
    {
        public int Id { get; set; }
        public int FeedbackTypeId { get; set; }
        public string Title { get; set; }
        public TicketStatus Status { get; set; }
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
