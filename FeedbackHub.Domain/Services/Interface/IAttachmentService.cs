using Microsoft.AspNetCore.Http;

namespace FeedbackHub.Domain.Services.Interface
{
    public interface IAttachmentService
    {
        Task SaveAsync(int feedbackId, int createdBy, List<IFormFile> files);

        Task RemoveAsync(string identifier, int userId);

        /// <summary>Full path of the stored file, once the user is confirmed to have access to its ticket.</summary>
        Task<string> GetFilePathAsync(string identifier, int userId);
    }
}
