using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Services.Interface
{
    /// <summary>
    /// Emails people about ticket events. Call after the change is saved: problems are logged and never thrown,
    /// so a mail failure cannot make a saved ticket look like it failed.
    /// </summary>
    public interface ITicketNotificationService
    {
        Task TicketRaisedAsync(int feedbackId);
        Task CommentAddedAsync(int feedbackId, int authorId, string comment, bool isInternal);
        Task StatusChangedAsync(int feedbackId, int changedById, TicketStatus oldStatus);
        Task AssignedAsync(int feedbackId, int assignedById);
    }
}
