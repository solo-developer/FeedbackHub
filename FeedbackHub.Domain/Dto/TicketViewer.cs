using System.Linq.Expressions;

namespace FeedbackHub.Domain.Dto
{
    /// <summary>Who is looking at tickets, and which ones they may see.</summary>
    public class TicketViewer
    {
        public int UserId { get; init; }
        public bool IsAdmin { get; init; }
        public int? ClientId { get; init; }
        public List<int> ApplicationIds { get; init; } = new();

        public Expression<Func<Entities.Feedback, bool>> CanView()
        {
            if (IsAdmin) return a => true;

            var clientId = ClientId;
            var applicationIds = ApplicationIds;
            return a => clientId != null
                && a.User.RegistrationRequest != null
                && a.User.RegistrationRequest.ClientId == clientId
                && applicationIds.Contains(a.ApplicationId);
        }

        public bool CanRaiseFor(int applicationId) => !IsAdmin && ApplicationIds.Contains(applicationId);
    }
}
