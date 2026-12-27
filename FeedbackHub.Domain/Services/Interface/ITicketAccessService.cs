using FeedbackHub.Domain.Dto;

namespace FeedbackHub.Domain.Services.Interface
{
    public interface ITicketAccessService
    {
        /// <summary>Loads what the user is allowed to see. Throws when the user is missing or deleted.</summary>
        Task<TicketViewer> GetViewerAsync(int userId);

        Task<List<TicketViewer>> GetActiveAdminsAsync();

        /// <summary>
        /// Throws when the ticket does not exist or the user may not see it. Both cases give the same message,
        /// so a caller cannot use it to find out which tickets exist.
        /// </summary>
        Task<TicketViewer> EnsureCanAccessAsync(int userId, int feedbackId);
    }
}
