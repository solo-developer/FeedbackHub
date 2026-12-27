using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.Notification
{
    [Authorize]
    public class MarkNotificationsReadEndpoint : EndpointBaseAsync.WithRequest<MarkNotificationsReadDto>.WithResult<IActionResult>
    {
        private readonly INotificationService _notificationService;
        private readonly IUserContext _userContext;

        public MarkNotificationsReadEndpoint(INotificationService notificationService, IUserContext userContext)
        {
            _notificationService = notificationService;
            _userContext = userContext;
        }

        [HttpPost("/notifications/read")]
        public override Task<IActionResult> HandleAsync([FromBody] MarkNotificationsReadDto request, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () =>
            {
                await _notificationService.MarkReadAsync(_userContext.UserId.GetValueOrDefault(), request.FeedbackId);
                return "Notifications marked as read";
            }, "Failed to mark notifications as read");
        }
    }
}
