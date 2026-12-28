using Ardalis.ApiEndpoints;
using FeedbackHub.Server.Services;
using FeedbackHub.Server.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Account
{
    // Anonymous on purpose: the access token may have expired, and holding the refresh token is enough.
    [AllowAnonymous]
    public class LogoutEndpoint : EndpointBaseAsync.WithRequest<LogoutRequestViewModel>.WithResult<IActionResult>
    {
        private readonly IAuthTokenService _authTokenService;

        public LogoutEndpoint(IAuthTokenService authTokenService)
        {
            _authTokenService = authTokenService;
        }

        [HttpPost("/account/logout")]
        public override Task<IActionResult> HandleAsync([FromBody] LogoutRequestViewModel request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () =>
            {
                await _authTokenService.EndAsync(request.RefreshToken);
                return "Logged out";
            }, "Failed to log out");
        }
    }
}
