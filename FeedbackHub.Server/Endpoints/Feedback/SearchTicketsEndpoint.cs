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
    public class SearchTicketsEndpoint : EndpointBaseAsync.WithRequest<TicketSearchDto>.WithResult<IActionResult>
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserContext _userContext;

        public SearchTicketsEndpoint(IFeedbackService feedbackService, IUserContext userContext)
        {
            _feedbackService = feedbackService;
            _userContext = userContext;
        }

        [HttpPost("/feedbacks/search")]
        public override Task<IActionResult> HandleAsync([FromBody] TicketSearchDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () => await _feedbackService.SearchAsync(request.ToGenericDto(_userContext)),
                "Failed to search tickets");
        }
    }
}
