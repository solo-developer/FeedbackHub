using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Logging;
using FeedbackHub.Server.Helpers;
using FeedbackHub.Server.Services;
using FeedbackHub.Server.ViewModels.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using Swashbuckle.AspNetCore.Annotations;

namespace FeedbackHub.Server.Endpoints.Account
{
    [EnableRateLimiting(Program.SignInRateLimit)]
    public class LoginEndpoint : EndpointBaseAsync.WithRequest<LoginRequestViewModel>.WithResult<IActionResult>
    {
        // The same for an unknown email, a wrong password and a paused account.
        private static readonly string LoginFailed = $"The email or password is incorrect. After {Constants.MAX_FAILED_LOGINS} failed attempts, logging in is paused for {Constants.LOGIN_PAUSE_MINUTES} minutes.";

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserService _userService;
        private readonly IAuthTokenService _authTokenService;

        public LoginEndpoint(UserManager<ApplicationUser> userManager, IUserService userService, IAuthTokenService authTokenService)
        {
            _userManager = userManager;
            _userService = userService;
            _authTokenService = authTokenService;
        }

        [HttpPost("/account/login")]
        [SwaggerOperation(
        Summary = "Sign in",
        Description = "Sign in ",
        OperationId = "Account_Login",
        Tags = new[] { "LoginEndpoint" })
        ]

        public override async Task<IActionResult> HandleAsync(LoginRequestViewModel request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = await _userManager.FindByEmailAsync(request.Username ?? string.Empty);
                    if (!await IsPasswordCorrectAsync(user, request.Password ?? string.Empty))
                    {
                        return ApiResponse.Error(LoginFailed);
                    }

                    // Only said once the password is right, so it does not tell others who has an account.
                    var userDetail = await _userService.GetUserDetailByAspUserIdAsync(user!.Id);
                    if (!userDetail.CanSignIn)
                    {
                        return ApiResponse.Error("Your account is disabled. Please contact your administrator.");
                    }

                    return ApiResponse.Success(await _authTokenService.IssueAsync(user));
                }
            }
            catch (CustomException ex)
            {
                return ApiResponse.Info(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to login");
            }
            return ApiResponse.Error("Failed to Login");
        }

        private async Task<bool> IsPasswordCorrectAsync(ApplicationUser? user, string password)
        {
            if (user is null)
            {
                // Takes as long as checking a real password, so the time does not tell either.
                _userManager.PasswordHasher.HashPassword(new ApplicationUser(), password);
                return false;
            }
            if (await _userManager.IsLockedOutAsync(user)) return false;
            if (!await _userManager.CheckPasswordAsync(user, password))
            {
                await _userManager.AccessFailedAsync(user);
                return false;
            }
            await _userManager.ResetAccessFailedCountAsync(user);
            return true;
        }
    }
}
