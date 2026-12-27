using FeedbackHub.Server.Services;
using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Feedback
{
    [Authorize]
    public class GetFeedbackByIdEndpoint : EndpointBaseAsync.WithRequest<int>.WithResult<IActionResult>
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserContext _userContext;
        public GetFeedbackByIdEndpoint(IFeedbackService feedbackService, IUserContext userContext)
        {
            _feedbackService = feedbackService;
            _userContext = userContext;
        }

        [HttpGet("/feedback/{id}")]
        public override Task<IActionResult> HandleAsync(int id, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () =>await _feedbackService.GetByIdAsync(id, _userContext.UserId.GetValueOrDefault()),
                "Failed to get feedback detail"
            );
        }

    }
}
