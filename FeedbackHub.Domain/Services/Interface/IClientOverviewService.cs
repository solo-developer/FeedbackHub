using FeedbackHub.Domain.Dto.Feedback;

namespace FeedbackHub.Domain.Services.Interface
{
    public interface IClientOverviewService
    {
        /// <summary>One row per client the admin may see, including clients without tickets.</summary>
        Task<List<TicketBreakdownDto>> GetClientsAsync(int userId);

        /// <summary>One row per application of the client that the admin may see.</summary>
        Task<List<TicketBreakdownDto>> GetApplicationsAsync(int userId, int clientId);
    }
}
