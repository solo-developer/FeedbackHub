using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Server.Helpers;
using FeedbackHub.Server.Services;
using FeedbackHub.Server.ViewModels.Account;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Account
{
    // Anonymous on purpose: the access token has normally expired by the time this is called.
    public class RefreshTokenEndpoint : EndpointBaseAsync.WithRequest<RefreshTokenRequestViewModel>.WithResult<IActionResult>
    {
        private readonly IAuthTokenService _authTokenService;

        public RefreshTokenEndpoint(IAuthTokenService authTokenService)
        {
            _authTokenService = authTokenService;
        }

        [HttpPost("/account/refresh-token")]
        public override async Task<IActionResult> HandleAsync([FromBody] RefreshTokenRequestViewModel request, CancellationToken cancellationToken = default)
        {
            try
            {
                var tokens = await _authTokenService.RefreshAsync(request.AccessToken, request.RefreshToken);
                return tokens is null ? Unauthorized() : ApiResponse.Success(tokens);
            }
            catch (CustomException)
            {
                return Unauthorized();
            }
        }
    }
}
