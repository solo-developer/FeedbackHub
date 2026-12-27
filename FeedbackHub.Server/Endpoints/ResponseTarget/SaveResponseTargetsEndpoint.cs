using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.ResponseTarget
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class SaveResponseTargetsEndpoint : EndpointBaseAsync.WithRequest<ResponseTargetsDto>.WithResult<IActionResult>
    {
        private readonly IResponseTargetService _responseTargetService;

        public SaveResponseTargetsEndpoint(IResponseTargetService responseTargetService)
        {
            _responseTargetService = responseTargetService;
        }

        [HttpPost("/response-targets")]
        public override Task<IActionResult> HandleAsync([FromBody] ResponseTargetsDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () =>
            {
                await _responseTargetService.SaveAsync(request);
                return "Response targets saved successfully";
            }, "Failed to save response targets");
        }
    }
}
