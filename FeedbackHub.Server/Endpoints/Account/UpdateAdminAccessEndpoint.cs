using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Dto.User;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Extensions;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Account
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class UpdateAdminAccessEndpoint : EndpointBaseAsync.WithRequest<UpdateAdminAccessDto>.WithResult<IActionResult>
    {
        private readonly IUserService _userService;
        private readonly IUserContext _userContext;

        public UpdateAdminAccessEndpoint(IUserService userService, IUserContext userContext)
        {
            _userService = userService;
            _userContext = userContext;
        }

        [HttpPost("/admin/user/access")]
        public override Task<IActionResult> HandleAsync([FromBody] UpdateAdminAccessDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () =>
            {
                await _userService.UpdateAdminAccessAsync(request.ToGenericDto(_userContext));
                return "Access updated successfully";
            }, "Failed to update access");
        }
    }
}
