using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.ResponseTarget
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class GetResponseTargetsEndpoint : EndpointBaseAsync.WithoutRequest.WithResult<IActionResult>
    {
        private readonly IResponseTargetService _responseTargetService;

        public GetResponseTargetsEndpoint(IResponseTargetService responseTargetService)
        {
            _responseTargetService = responseTargetService;
        }

        [HttpGet("/response-targets")]
        public override Task<IActionResult> HandleAsync(CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () => await _responseTargetService.GetAsync(), "Failed to get response targets");
        }
    }
}
