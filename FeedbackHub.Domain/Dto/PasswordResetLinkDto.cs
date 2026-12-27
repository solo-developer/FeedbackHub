namespace FeedbackHub.Domain.Dto
{
    public class PasswordResetLinkDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}
