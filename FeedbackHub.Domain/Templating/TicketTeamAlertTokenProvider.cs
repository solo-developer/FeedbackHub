using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Services.Interface;

namespace FeedbackHub.Domain.Templating
{
    public class TicketTeamAlertTokenProvider : ITokenValueProvider
    {
        private readonly IApplicationInfoProvider _applicationInfoProvider;

        public TicketTeamAlertTokenProvider(IApplicationInfoProvider applicationInfoProvider)
        {
            _applicationInfoProvider = applicationInfoProvider;
        }

        public string? TypeCode => TemplateType.TicketTeamAlert.ToString();

        public async Task<Dictionary<string, string>> GetTokensAsync(object data)
        {
            if (data is not TicketTeamAlertDto alert)
                throw new InvalidValueException("Parameter mismatch");

            return new Dictionary<string, string>
            {
                ["UserName"] = alert.RecipientName,
                ["Headline"] = alert.Headline,
                ["Content"] = alert.Content,
                ["TicketId"] = alert.TicketId.ToString(),
                ["TicketTitle"] = alert.Title,
                ["Client"] = alert.Client,
                ["Application"] = alert.Application,
                ["TicketUrl"] = $"{await _applicationInfoProvider.GetSiteUrl()}/feedback/{alert.FeedbackId}",
            };
        }
    }
}
