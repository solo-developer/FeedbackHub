using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;
using FeedbackHub.Domain.Services.Interface;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.DependencyInjection;
using MimeKit;
using MimeKit.Text;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class EmailSenderService : IEmailSenderService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public EmailSenderService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task SendEmailAsync(EmailMessageDto message)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var settingService = scope.ServiceProvider.GetRequiredService<IEmailSettingService>();
                var mailSetting = await settingService.GetEmailSettingAsync();

                var senderEmail = mailSetting.SenderEmail;
                if (string.IsNullOrEmpty(senderEmail))
                    throw new ItemNotFoundException("Email setting is not saved.");

                using var mailMessage = new MimeMessage
                {
                    Subject = message.Subject,
                    Body = new TextPart(message.IsHtml ? TextFormat.Html : TextFormat.Plain) { Text = message.Body }
                };
                mailMessage.From.Add(MailboxAddress.Parse(senderEmail));

                foreach (var recipient in message.To)
                {
                    mailMessage.To.Add(MailboxAddress.Parse(recipient));
                }

                // Certificates are checked, but not whether they were revoked: many mail servers cannot be asked.
                using var smtpClient = new SmtpClient { CheckCertificateRevocation = false };
                await smtpClient.ConnectAsync(mailSetting.Host, mailSetting.Port, EmailSecurity.For(mailSetting.EncryptionMethod));
                // Some servers inside a company accept email without logging in.
                if (smtpClient.Capabilities.Contains(SmtpCapability.Authentication))
                    await smtpClient.AuthenticateAsync(mailSetting.Username, mailSetting.Password);
                await smtpClient.SendAsync(mailMessage);
                await smtpClient.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Log or handle the error appropriately
                throw;
            }
        }
    }

}
