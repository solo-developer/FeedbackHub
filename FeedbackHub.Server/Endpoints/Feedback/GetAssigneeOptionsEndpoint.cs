using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Feedback
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class GetAssigneeOptionsEndpoint : EndpointBaseAsync.WithRequest<int?>.WithResult<IActionResult>
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserContext _userContext;

        public GetAssigneeOptionsEndpoint(IFeedbackService feedbackService, IUserContext userContext)
        {
            _feedbackService = feedbackService;
            _userContext = userContext;
        }

        [HttpGet("/feedback/assignee-options")]
        public override Task<IActionResult> HandleAsync([FromQuery] int? feedbackId, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () => await _feedbackService.GetAssigneeOptionsAsync(feedbackId, _userContext.UserId.GetValueOrDefault()),
                "Failed to get assignees");
        }
    }
}
