namespace FeedbackHub.Server.ViewModels.Account
{
    public class RefreshTokenRequestViewModel
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
