using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Notification
{
    [Authorize]
    public class GetNotificationsEndpoint : EndpointBaseAsync.WithoutRequest.WithResult<IActionResult>
    {
        private readonly INotificationService _notificationService;
        private readonly IUserContext _userContext;

        public GetNotificationsEndpoint(INotificationService notificationService, IUserContext userContext)
        {
            _notificationService = notificationService;
            _userContext = userContext;
        }

        [HttpGet("/notifications")]
        public override Task<IActionResult> HandleAsync(CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(
                async () => await _notificationService.GetAsync(_userContext.UserId.GetValueOrDefault()),
                "Failed to get notifications");
        }
    }
}
