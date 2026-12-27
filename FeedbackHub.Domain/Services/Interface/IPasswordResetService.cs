using FeedbackHub.Domain.Dto.User;

namespace FeedbackHub.Domain.Services.Interface
{
    public interface IPasswordResetService
    {
        /// <summary>For an admin: emails the user a link to choose a new password. The current one works until then.</summary>
        Task SendLinkAsync(int userId);

        /// <summary>For someone who is not signed in. Never tells whether the email belongs to a user.</summary>
        Task RequestLinkAsync(string email);

        Task CompleteAsync(CompletePasswordResetDto dto);
    }
}
