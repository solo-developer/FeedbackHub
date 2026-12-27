using FeedbackHub.Domain.Entities;

namespace FeedbackHub.Server.Services
{
    public record AuthTokens(string Token, string RefreshToken);

    public interface IAuthTokenService
    {
        /// <summary>Creates an access token and a new refresh token, replacing the user's previous refresh token.</summary>
        Task<AuthTokens> IssueAsync(ApplicationUser user);

        /// <summary>Exchanges an access token (expired or not) and its refresh token for a new pair. Null when refused.</summary>
        Task<AuthTokens?> RefreshAsync(string accessToken, string refreshToken);
    }
}
