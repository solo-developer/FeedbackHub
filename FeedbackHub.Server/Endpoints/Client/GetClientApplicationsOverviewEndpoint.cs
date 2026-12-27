using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Client
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class GetClientApplicationsOverviewEndpoint : EndpointBaseAsync.WithRequest<int>.WithResult<IActionResult>
    {
        private readonly IClientOverviewService _clientOverviewService;
        private readonly IUserContext _userContext;

        public GetClientApplicationsOverviewEndpoint(IClientOverviewService clientOverviewService, IUserContext userContext)
        {
            _clientOverviewService = clientOverviewService;
            _userContext = userContext;
        }

        [HttpGet("/clients/{clientId}/overview")]
        public override Task<IActionResult> HandleAsync([FromRoute] int clientId, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () => await _clientOverviewService.GetApplicationsAsync(_userContext.UserId.GetValueOrDefault(), clientId),
                "Failed to get the client overview");
        }
    }
}
