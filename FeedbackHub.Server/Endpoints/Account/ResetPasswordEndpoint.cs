using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Account
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class ResetPasswordEndpoint : EndpointBaseAsync.WithRequest<int>.WithResult<IActionResult>
    {
        private readonly IPasswordResetService _passwordResetService;
        public ResetPasswordEndpoint(IPasswordResetService passwordResetService)
        {
            _passwordResetService = passwordResetService;
        }

        [HttpPatch("/users/{userId}/reset-password")]
        public override Task<IActionResult> HandleAsync(int userId, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () =>
            {
                await _passwordResetService.SendLinkAsync(userId);
                return "Password reset link sent";
            }, "Failed to send the password reset link. Please check the email configuration.");
        }

    }
}
