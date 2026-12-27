using Ardalis.ApiEndpoints;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Services;
using FeedbackHub.Server.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace FeedbackHub.Server.Endpoints.Attachment
{
    [Authorize]
    public class DownloadAttachmentEndpoint : EndpointBaseAsync.WithRequest<string>.WithResult<IActionResult>
    {
        private readonly IAttachmentService _attachmentService;
        private readonly IUserContext _userContext;
        public DownloadAttachmentEndpoint(IAttachmentService attachmentService, IUserContext userContext)
        {
            _attachmentService = attachmentService;
            _userContext = userContext;
        }

        [HttpGet("/attachments/{identifier}/download")]
        public override async Task<IActionResult> HandleAsync(string identifier, CancellationToken cancellationToken = default)
        {
            try
            {
                var file = await _attachmentService.GetFilePathAsync(identifier, _userContext.UserId.GetValueOrDefault());

                if (!System.IO.File.Exists(file))
                    return NotFound();

                var contentType = GetContentType(file); // or use a fixed one like "application/octet-stream"
                var fileBytes = await System.IO.File.ReadAllBytesAsync(file, cancellationToken);
                return File(fileBytes, contentType, Path.GetFileName(file));


            }
            catch (CustomException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to download attachment");
            }
            return BadRequest();
        }
        private string GetContentType(string path)
        {
            var types = new Dictionary<string, string>
    {
        { ".txt", "text/plain" },
        { ".pdf", "application/pdf" },
        { ".doc", "application/msword" },
        { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
        { ".xls", "application/vnd.ms-excel" },
        { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
        { ".png", "image/png" },
        { ".jpg", "image/jpeg" },
        { ".jpeg", "image/jpeg" },
        { ".jfif", "image/jpeg" },
        { ".gif", "image/gif" },
        { ".webp", "image/webp" },
        { ".bmp", "image/bmp" }
        // Add more as needed
    };

            var ext = Path.GetExtension(path).ToLowerInvariant();
            return types.TryGetValue(ext, out var type) ? type : "application/octet-stream";
        }

    }
}
