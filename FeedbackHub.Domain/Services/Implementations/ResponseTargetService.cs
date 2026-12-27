using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Transactions;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class ResponseTargetService : IResponseTargetService
    {
        private readonly IBaseRepository<Setting> _settingRepo;

        public ResponseTargetService(IBaseRepository<Setting> settingRepo)
        {
            _settingRepo = settingRepo;
        }

        public async Task<ResponseTargetsDto> GetAsync()
        {
            var settings = await _settingRepo.GetQueryableWithNoTracking().Where(a => a.Group == Constants.RESPONSE_TARGET_GROUP).ToListAsync();
            int? Days(TicketPriority priority) =>
                int.TryParse(settings.FirstOrDefault(a => a.Key == priority.ToString())?.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var days) ? days : null;

            return new ResponseTargetsDto
            {
                Low = Days(TicketPriority.Low),
                Medium = Days(TicketPriority.Medium),
                High = Days(TicketPriority.High),
                Critical = Days(TicketPriority.Critical)
            };
        }

        public async Task SaveAsync(ResponseTargetsDto targets)
        {
            var priorities = Enum.GetValues<TicketPriority>();
            if (priorities.Any(a => targets.DaysFor(a) is < 0 or > ResponseTargetsDto.MaxDays))
                throw new InvalidValueException($"Use a number of days from 0 to {ResponseTargetsDto.MaxDays}, or leave it empty for no target.");

            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var settings = await _settingRepo.GetQueryable().Where(a => a.Group == Constants.RESPONSE_TARGET_GROUP).ToListAsync();
                foreach (var setting in settings) await _settingRepo.DeleteAsync(setting);
                foreach (var priority in priorities)
                {
                    if (targets.DaysFor(priority) is int days)
                        await _settingRepo.InsertAsync(new Setting(priority.ToString(), days.ToString(CultureInfo.InvariantCulture), Constants.RESPONSE_TARGET_GROUP));
                }
                tx.Complete();
            }
        }
    }
}
