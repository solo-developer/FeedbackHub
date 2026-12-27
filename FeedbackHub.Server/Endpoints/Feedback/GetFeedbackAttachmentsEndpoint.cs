using FeedbackHub.Server.Services;
using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Feedback
{
    [Authorize]
    public class GetFeedbackAttachmentsEndpoint : EndpointBaseAsync.WithRequest<int>.WithResult<IActionResult>
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserContext _userContext;
        public GetFeedbackAttachmentsEndpoint(IFeedbackService feedbackService, IUserContext userContext)
        {
            _feedbackService = feedbackService;
            _userContext = userContext;
        }

        [HttpGet("/feedbacks/{feedbackId}/attachments")]
        public override Task<IActionResult> HandleAsync(int feedbackId, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () =>await _feedbackService.GetAttachmentsAsync(feedbackId, _userContext.UserId.GetValueOrDefault()),
                "Failed to get attachments"
            );
        }

    }
}
