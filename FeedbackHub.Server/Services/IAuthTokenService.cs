using FeedbackHub.Domain.Entities;

namespace FeedbackHub.Server.Services
{
    public record AuthTokens(string Token, string RefreshToken);

    public interface IAuthTokenService
    {
        /// <summary>Logs in one more device: creates an access token and a refresh token. Other devices stay logged in.</summary>
        Task<AuthTokens> IssueAsync(ApplicationUser user);

        /// <summary>Exchanges an access token (expired or not) and its refresh token for a new pair. Null when refused.</summary>
        Task<AuthTokens?> RefreshAsync(string accessToken, string refreshToken);

        /// <summary>Logs out the device that holds the refresh token.</summary>
        Task EndAsync(string refreshToken);
    }
}
