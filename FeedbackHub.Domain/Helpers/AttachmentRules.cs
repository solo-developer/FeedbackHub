using FeedbackHub.Domain.Exceptions;
using Microsoft.AspNetCore.Http;

namespace FeedbackHub.Domain.Helpers
{
    /// <summary>What may be attached to a ticket. The client shows the same limits, from utils/attachmentRules.ts.</summary>
    public static class AttachmentRules
    {
        public const int MaxFileMegabytes = 10;
        // Kept under the 30 MB that the web server accepts in one request.
        public const int MaxUploadMegabytes = 25;
        private const int MaxNameLength = 255;

        // Web pages, scripts and programs are left out on purpose.
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".jfif", ".gif", ".webp", ".bmp",
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".odt", ".ods", ".rtf",
            ".txt", ".log", ".csv", ".json", ".xml", ".msg", ".eml",
            ".mp4", ".mov", ".webm", ".zip"
        };

        public static void EnsureAllowed(IReadOnlyCollection<IFormFile> files)
        {
            foreach (var file in files)
            {
                var name = Path.GetFileName(file.FileName);
                if (!AllowedExtensions.Contains(Path.GetExtension(name)))
                    throw new InvalidValueException($"\"{name}\" cannot be attached. Use an image, document, text file, video or zip.");
                if (name.Length > MaxNameLength) throw new InvalidValueException($"The name of a file is too long. Use at most {MaxNameLength} characters.");
                if (file.Length == 0) throw new InvalidValueException($"\"{name}\" is empty.");
                if (file.Length > MaxFileMegabytes * 1024L * 1024) throw new InvalidValueException($"\"{name}\" is larger than {MaxFileMegabytes} MB.");
            }
            if (files.Sum(a => a.Length) > MaxUploadMegabytes * 1024L * 1024)
                throw new InvalidValueException($"The files are larger than {MaxUploadMegabytes} MB together. Please attach them in smaller groups.");
        }

        /// <summary>People may remove what they attached themselves. Admins may remove any file.</summary>
        public static bool CanRemove(int uploadedById, int userId, bool isAdmin) => isAdmin || uploadedById == userId;
    }
}
