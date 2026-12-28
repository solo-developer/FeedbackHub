using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Feedback
{
    [Authorize(Roles = Constants.CLIENT_ROLE)]
    public class GetSimilarTicketsEndpoint : EndpointBaseAsync.WithRequest<string?>.WithResult<IActionResult>
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserContext _userContext;

        public GetSimilarTicketsEndpoint(IFeedbackService feedbackService, IUserContext userContext)
        {
            _feedbackService = feedbackService;
            _userContext = userContext;
        }

        [HttpGet("/feedbacks/similar")]
        public override Task<IActionResult> HandleAsync([FromQuery] string? title, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () => await _feedbackService.GetSimilarAsync(title, _userContext.ApplicationId, _userContext.UserId.GetValueOrDefault()),
                "Failed to look for similar tickets");
        }
    }
}
