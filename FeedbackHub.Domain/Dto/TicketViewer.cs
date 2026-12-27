using FeedbackHub.Domain.Helpers;
using System.Linq.Expressions;

namespace FeedbackHub.Domain.Dto
{
    // A struct because every public class in this project is registered for dependency injection at startup.
    public readonly record struct ClientApplication(int ClientId, int ApplicationId);

    /// <summary>Who is looking at tickets, and which ones they may see.</summary>
    public class TicketViewer
    {
        public int UserId { get; init; }
        public bool IsAdmin { get; init; }
        /// <summary>Admins only. When false, the admin sees just the clients and applications in <see cref="Accesses"/>.</summary>
        public bool CanViewAllTickets { get; init; }
        /// <summary>The user's own organization. Null for admins.</summary>
        public int? ClientId { get; init; }
        public List<ClientApplication> Accesses { get; init; } = new();

        public bool SeesEverything => IsAdmin && CanViewAllTickets;

        public bool CanSee(int clientId, int applicationId) =>
            SeesEverything || (IsAdmin || clientId == ClientId) && HasAccessTo(clientId, applicationId);

        public bool HasAccessTo(int clientId, int applicationId) =>
            Accesses.Any(a => a.ClientId == clientId && a.ApplicationId == applicationId);

        public bool CanRaiseFor(int applicationId) =>
            !IsAdmin && ClientId.HasValue && HasAccessTo(ClientId.Value, applicationId);

        /// <summary>Same rule as <see cref="CanSee"/>, in a form the database can run.</summary>
        public Expression<Func<Entities.Feedback, bool>> CanView()
        {
            if (SeesEverything) return a => true;

            Expression<Func<Entities.Feedback, bool>> canView = a => false;
            foreach (var group in Accesses.Where(a => IsAdmin || a.ClientId == ClientId).GroupBy(a => a.ClientId))
            {
                var clientId = group.Key;
                var applicationIds = group.Select(a => a.ApplicationId).Distinct().ToList();
                Expression<Func<Entities.Feedback, bool>> ofClient = a =>
                    a.User.RegistrationRequest != null
                    && a.User.RegistrationRequest.ClientId == clientId
                    && applicationIds.Contains(a.ApplicationId);
                canView = canView.Or(ofClient);
            }
            return canView;
        }
    }
}
