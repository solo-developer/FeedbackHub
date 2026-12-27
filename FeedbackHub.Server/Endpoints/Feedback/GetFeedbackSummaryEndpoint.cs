using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Dto.Feedback;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Extensions;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Feedback
{
    [Authorize]
    public class GetFeedbackSummaryEndpoint : EndpointBaseAsync.WithRequest<FeedbackCountFilterDto>.WithResult<IActionResult>
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserContext _userContext;

        public GetFeedbackSummaryEndpoint(IFeedbackService feedbackService, IUserContext userContext)
        {
            _feedbackService = feedbackService;
            _userContext = userContext;
        }

        [HttpGet("/feedbacks/summary")]
        public override Task<IActionResult> HandleAsync([FromQuery] FeedbackCountFilterDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () => await _feedbackService.GetSummaryAsync(request.ToGenericDto(_userContext)),
                "Failed to get the dashboard summary");
        }
    }
}
