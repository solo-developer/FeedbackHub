using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Client
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class GetClientOverviewEndpoint : EndpointBaseAsync.WithoutRequest.WithResult<IActionResult>
    {
        private readonly IClientOverviewService _clientOverviewService;
        private readonly IUserContext _userContext;

        public GetClientOverviewEndpoint(IClientOverviewService clientOverviewService, IUserContext userContext)
        {
            _clientOverviewService = clientOverviewService;
            _userContext = userContext;
        }

        [HttpGet("/clients/overview")]
        public override Task<IActionResult> HandleAsync(CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () => await _clientOverviewService.GetClientsAsync(_userContext.UserId.GetValueOrDefault()),
                "Failed to get the client overview");
        }
    }
}
