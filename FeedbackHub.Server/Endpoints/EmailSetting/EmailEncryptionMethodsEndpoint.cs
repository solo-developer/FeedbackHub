using Ardalis.ApiEndpoints;
using FeedbackHub.Domain;
using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Extensions;
using FeedbackHub.Server.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackHub.Server.Endpoints.EmailSetting
{
    [Authorize(Roles = Constants.ADMIN_ROLE)]
    public class EmailEncryptionMethodsEndpoint : EndpointBaseAsync.WithoutRequest.WithResult<IActionResult>
    {

        [HttpGet("email-encryption-methods")]
        public override async Task<IActionResult> HandleAsync(CancellationToken cancellationToken = default)
        {
            var options = Enum.GetValues<EmailEncryptionMethod>().Select(a => new EnumOptionDto { Label = a.GetDisplayName(), Value = (int)a }).ToList();
            return ApiResponse.Success(options);
        }
    }
}
