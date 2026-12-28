using FeedbackHub.Domain.Dto;

namespace FeedbackHub.Domain.Services.Interface
{
    public interface IEmailSettingService
    {
        /// <summary>For sending emails. Includes the password, so do not send it to the browser.</summary>
        Task<EmailSettingDto> GetEmailSettingAsync();

        /// <summary>For showing the settings to admins.</summary>
        Task<SavedEmailSettingDto> GetSavedAsync();

        /// <summary>Keeps the saved password when none is given.</summary>
        Task SaveAsync(EmailSettingDto emailSettingDto);
    }
}
