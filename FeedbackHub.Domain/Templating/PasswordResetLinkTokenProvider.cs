using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;

namespace FeedbackHub.Domain.Templating
{
    public class PasswordResetLinkTokenProvider : ITokenValueProvider
    {
        public string? TypeCode => TemplateType.PasswordResetLink.ToString();

        public Task<Dictionary<string, string>> GetTokensAsync(object data)
        {
            if (data is not PasswordResetLinkDto link)
                throw new InvalidValueException("Parameter mismatch");

            return Task.FromResult(new Dictionary<string, string>
            {
                ["UserName"] = link.FullName,
                ["ResetUrl"] = link.Url,
                ["ValidFor"] = Constants.PASSWORD_RESET_LINK_HOURS == 1 ? "1 hour" : $"{Constants.PASSWORD_RESET_LINK_HOURS} hours",
            });
        }
    }
}
