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
    public class ForgotPasswordEndpoint : EndpointBaseAsync.WithRequest<ForgotPasswordDto>.WithResult<IActionResult>
    {
        private readonly IPasswordResetService _passwordResetService;
        public ForgotPasswordEndpoint(IPasswordResetService passwordResetService)
        {
            _passwordResetService = passwordResetService;
        }

        [HttpPost("/account/forgot-password")]
        public override Task<IActionResult> HandleAsync([FromBody] ForgotPasswordDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () =>
            {
                await _passwordResetService.RequestLinkAsync(request.Email);
                return "If that email belongs to an account, a link to reset the password is on its way.";
            }, "Failed to request a password reset");
        }
    }
}
