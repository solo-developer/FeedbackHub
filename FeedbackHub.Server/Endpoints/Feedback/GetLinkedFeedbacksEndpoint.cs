using FeedbackHub.Server.Services;
using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Feedback
{
    [Authorize]
    public class GetLinkedFeedbacksEndpoint : EndpointBaseAsync.WithRequest<int>.WithResult<IActionResult>
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserContext _userContext;
        public GetLinkedFeedbacksEndpoint(IFeedbackService feedbackService, IUserContext userContext)
        {
            _feedbackService =  feedbackService;
            _userContext = userContext;
        }
        [HttpGet("/feedback/{feedbackId}/linked-feedbacks")]
        public override async Task<IActionResult> HandleAsync(int feedbackId, CancellationToken cancellationToken = default)
        {
            return await ApiHandler.HandleAsync(async () =>
            {
                var data = await _feedbackService.GetLinkedFeedbacks(feedbackId, _userContext.UserId.GetValueOrDefault());
                return data;
            }, "Failed to get linked feedbacks");
        }
    }
}
