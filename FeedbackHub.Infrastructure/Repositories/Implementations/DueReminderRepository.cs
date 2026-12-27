using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Helpers;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FeedbackHub.Infrastructure.Repositories.Implementations
{
    public class DueReminderRepository : IDueReminderRepository
    {
        private readonly AppDbContext _context;

        public DueReminderRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<int>> GetTicketsToRemindOfAsync(DateOnly today, CancellationToken cancellationToken) =>
            ToRemindOf(today).Select(a => a.Id).ToListAsync(cancellationToken);

        public async Task<bool> ClaimAsync(int feedbackId, DateOnly today, CancellationToken cancellationToken) =>
            await ToRemindOf(today).Where(a => a.Id == feedbackId)
                .ExecuteUpdateAsync(a => a.SetProperty(b => b.DueReminderFor, b => b.DueDate), cancellationToken) == 1;

        private IQueryable<Feedback> ToRemindOf(DateOnly today)
        {
            // People were just told about tickets raised today.
            var startOfToday = today.ToDateTime(TimeOnly.MinValue);
            return _context.Feedbacks.Where(TicketRules.DueSoonOn(today))
                .Where(a => a.CreatedDate < startOfToday && (a.DueReminderFor == null || a.DueReminderFor != a.DueDate));
        }
    }
}
