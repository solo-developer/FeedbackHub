using FeedbackHub.Domain.Entities;

namespace FeedbackHub.Domain.Repositories.Interface
{
    public interface IUserSessionRepository
    {
        /// <summary>Also clears away the user's sessions that have expired.</summary>
        Task AddAsync(UserSession session);

        /// <summary>Replaces the token of a session. False when the user has no such session, or it has expired.</summary>
        Task<bool> RenewAsync(int appUserId, string tokenHash, string newTokenHash, DateTime expiresAt);

        /// <summary>Logs out one device.</summary>
        Task EndAsync(string tokenHash);

        /// <summary>Logs the user out everywhere.</summary>
        Task EndAllAsync(int appUserId);
    }
}
