using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Extensions;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Feedback
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class NewClientFeedbackEndpoint : EndpointBaseAsync.WithRequest<SaveClientFeedbackDto>.WithResult<IActionResult>
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserContext _userContext;

        public NewClientFeedbackEndpoint(IFeedbackService feedbackService, IUserContext userContext)
        {
            _feedbackService = feedbackService;
            _userContext = userContext;
        }

        [HttpPost("/admin/feedback/new")]
        public override Task<IActionResult> HandleAsync([FromForm] SaveClientFeedbackDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () => await _feedbackService.SaveForClientAsync(request.ToGenericDto(_userContext)),
                "Failed to save the ticket");
        }
    }
}
