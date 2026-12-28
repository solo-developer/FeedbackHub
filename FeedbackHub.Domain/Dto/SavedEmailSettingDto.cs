using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Domain.Dto
{
    /// <summary>The email settings as shown to admins. The password never leaves the server.</summary>
    public class SavedEmailSettingDto
    {
        public string? Host { get; set; }
        public int Port { get; set; }
        public EmailEncryptionMethod EncryptionMethod { get; set; }
        public string? SenderEmail { get; set; }
        public string? Username { get; set; }
        public bool HasPassword { get; set; }
    }
}
