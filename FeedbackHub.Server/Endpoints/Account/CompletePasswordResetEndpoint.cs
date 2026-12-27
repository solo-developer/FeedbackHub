using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Dto.User;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FeedbackHub.Server.Endpoints.Account
{
    [AllowAnonymous]
    [EnableRateLimiting(Program.SignInRateLimit)]
    public class CompletePasswordResetEndpoint : EndpointBaseAsync.WithRequest<CompletePasswordResetDto>.WithResult<IActionResult>
    {
        private readonly IPasswordResetService _passwordResetService;
        public CompletePasswordResetEndpoint(IPasswordResetService passwordResetService)
        {
            _passwordResetService = passwordResetService;
        }

        [HttpPost("/account/reset-password")]
        public override Task<IActionResult> HandleAsync([FromBody] CompletePasswordResetDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () =>
            {
                await _passwordResetService.CompleteAsync(request);
                return "Password changed successfully";
            }, "Failed to change password");
        }
    }
}
