using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Logging;
using FeedbackHub.Server.Helpers;
using FeedbackHub.Server.Services;
using FeedbackHub.Server.ViewModels.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Swashbuckle.AspNetCore.Annotations;

namespace FeedbackHub.Server.Endpoints.Account
{
    public class LoginEndpoint : EndpointBaseAsync.WithRequest<LoginRequestViewModel>.WithResult<IActionResult>
    {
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
                    ApplicationUser user = await _userManager.FindByEmailAsync(request.Username) ?? throw new ItemNotFoundException("Email is invalid.");
                    var userDetail =await _userService.GetUserDetailByAspUserIdAsync(user.Id);

                    if (userDetail.IsDeleted)
                    {
                        return ApiResponse.Error("User is disabled");
                    }

                    if (await _userManager.CheckPasswordAsync(user, request.Password) == false)
                    {
                        return ApiResponse.Error("Username/password is incorrect.");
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
                Log.Error("Failed to login", ex);
            }
            return ApiResponse.Error("Failed to Login");
        }
    }
}
