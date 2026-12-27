using FeedbackHub.Server.Services;
using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Services.Implementations;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Extensions;
using FeedbackHub.Server.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace FeedbackHub.Server.Endpoints.Attachment
{
    [Authorize]
    public class RemoveAttachmentEndpoint : EndpointBaseAsync.WithRequest<string>.WithResult<IActionResult>
    {
        private readonly IAttachmentService _attachmentService;
        private readonly IUserContext _userContext;
        public RemoveAttachmentEndpoint(IAttachmentService attachmentService, IUserContext userContext)
        {
            _attachmentService = attachmentService;
            _userContext = userContext;
        }

        [HttpDelete("/attachments/{identifier}/remove")]
        public override Task<IActionResult> HandleAsync(string identifier, CancellationToken cancellationToken = default)
        {
            return ApiHandler.HandleAsync(async () =>
            {
                await _attachmentService.RemoveAsync(identifier, _userContext.UserId.GetValueOrDefault());
                return "Attachment removed successfully";
            }, "Failed to remove attachment");
        }

    }
}
