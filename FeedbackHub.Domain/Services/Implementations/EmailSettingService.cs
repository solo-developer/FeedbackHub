using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Helpers;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class EmailSettingService : IEmailSettingService
    {
        private readonly IBaseRepository<Setting> _settingRepo;
        private readonly AESEncryptionHelper _aESEncryptionHelper;
        public EmailSettingService(IBaseRepository<Setting> settingRepo, AESEncryptionHelper aESEncryptionHelper)
        {
            _settingRepo = settingRepo;
            _aESEncryptionHelper = aESEncryptionHelper;
        }

        public async Task<EmailSettingDto> GetEmailSettingAsync()
        {
            var emailSettings = await _settingRepo.GetQueryableWithNoTracking().Where(a => a.Group.Equals(Constants.EMAIL_SETTING_GROUP)).ToListAsync();

            var emailHost = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_HOST_SETTINGS_KEY))?.Value;
            var emailPort = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_PORT_SETTINGS_KEY))?.Value;
            var emailEncryptionMethod = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_ENCRYPTION_METHOD_SETTINGS_KEY))?.Value;
            var username = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_USERNAME_SETTINGS_KEY))?.Value;
            var password = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_PASSWORD_SETTINGS_KEY))?.Value;
            var senderEmail = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_SENDER_SETTINGS_KEY))?.Value;

            return new EmailSettingDto(emailHost, emailPort == default ? 0 : int.Parse(emailPort), string.IsNullOrEmpty(emailEncryptionMethod) ? EmailEncryptionMethod.None.ToString() : emailEncryptionMethod, username, string.IsNullOrEmpty(password) ? string.Empty : _aESEncryptionHelper.Decrypt(password), senderEmail);
        }

        public async Task<SavedEmailSettingDto> GetSavedAsync()
        {
            var setting = await GetEmailSettingAsync();
            return new SavedEmailSettingDto
            {
                Host = setting.Host,
                Port = setting.Port,
                EncryptionMethod = setting.EncryptionMethod,
                SenderEmail = setting.SenderEmail,
                Username = setting.Username,
                HasPassword = !string.IsNullOrEmpty(setting.Password)
            };
        }

        public async Task SaveAsync(EmailSettingDto emailSettingDto)
        {
            var password = EmailPasswordRules.PasswordToSave(emailSettingDto, await GetEmailSettingAsync());

            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var emailSettings = await _settingRepo.GetQueryable().Where(a => a.Group.Equals(Constants.EMAIL_SETTING_GROUP)).ToListAsync();

                var emailHostSetting = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_HOST_SETTINGS_KEY)) ?? new Setting(Constants.EMAIL_HOST_SETTINGS_KEY,string.Empty,Constants.EMAIL_SETTING_GROUP);

                CopyValues(ref emailHostSetting, Constants.EMAIL_HOST_SETTINGS_KEY, emailSettingDto.Host, Constants.EMAIL_SETTING_GROUP);
                await _settingRepo.AddOrUpdateAsync(emailHostSetting, emailHostSetting.Id);


                var emailPortSetting = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_PORT_SETTINGS_KEY)) ?? new Setting(Constants.EMAIL_PORT_SETTINGS_KEY, string.Empty, Constants.EMAIL_SETTING_GROUP);

                CopyValues(ref emailPortSetting, Constants.EMAIL_PORT_SETTINGS_KEY, emailSettingDto.Port.ToString(), Constants.EMAIL_SETTING_GROUP);
                await _settingRepo.AddOrUpdateAsync(emailPortSetting, emailPortSetting.Id);

                var emailEncryptionMethodSetting = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_ENCRYPTION_METHOD_SETTINGS_KEY)) ?? new Setting(Constants.EMAIL_ENCRYPTION_METHOD_SETTINGS_KEY, string.Empty, Constants.EMAIL_SETTING_GROUP);


                CopyValues(ref emailEncryptionMethodSetting, Constants.EMAIL_ENCRYPTION_METHOD_SETTINGS_KEY, emailSettingDto.EncryptionMethod.ToString(), Constants.EMAIL_SETTING_GROUP);
                await _settingRepo.AddOrUpdateAsync(emailEncryptionMethodSetting, emailEncryptionMethodSetting.Id);

                var usernameSetting = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_USERNAME_SETTINGS_KEY)) ?? new Setting(Constants.EMAIL_USERNAME_SETTINGS_KEY, string.Empty, Constants.EMAIL_SETTING_GROUP); ;

                CopyValues(ref usernameSetting, Constants.EMAIL_USERNAME_SETTINGS_KEY, emailSettingDto.Username, Constants.EMAIL_SETTING_GROUP);
                await _settingRepo.AddOrUpdateAsync(usernameSetting, usernameSetting.Id);

                var passwordSetting = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_PASSWORD_SETTINGS_KEY)) ?? new Setting(Constants.EMAIL_PASSWORD_SETTINGS_KEY, string.Empty, Constants.EMAIL_SETTING_GROUP); ;


                CopyValues(ref passwordSetting, Constants.EMAIL_PASSWORD_SETTINGS_KEY, _aESEncryptionHelper.Encrypt(password), Constants.EMAIL_SETTING_GROUP);
                await _settingRepo.AddOrUpdateAsync(passwordSetting, passwordSetting.Id);

                var senderEmailSetting = emailSettings.FirstOrDefault(a => a.Key.Equals(Constants.EMAIL_SENDER_SETTINGS_KEY)) ?? new Setting(Constants.EMAIL_SENDER_SETTINGS_KEY, string.Empty, Constants.EMAIL_SETTING_GROUP);


                CopyValues(ref senderEmailSetting, Constants.EMAIL_SENDER_SETTINGS_KEY, emailSettingDto.SenderEmail, Constants.EMAIL_SETTING_GROUP);
                await _settingRepo.AddOrUpdateAsync(senderEmailSetting, senderEmailSetting.Id);

                tx.Complete();
            }
        }

        private void CopyValues(ref Setting setting, string key, string value, string group)
        {
            setting.Key = key;
            setting.Value = value;
            setting.Group = group;
        }
    }
}
