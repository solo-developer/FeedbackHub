using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FeedbackHub.Infrastructure.Repositories.Implementations
{
    public class UserSessionRepository : IUserSessionRepository
    {
        private readonly AppDbContext _context;

        public UserSessionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UserSession session)
        {
            var now = DateTime.UtcNow;
            await _context.UserSessions.Where(a => a.AppUserId == session.AppUserId && a.ExpiresAt <= now).ExecuteDeleteAsync();
            _context.UserSessions.Add(session);
            await _context.SaveChangesAsync();
        }

        // Done in one statement, so that a token cannot be used twice at the same time.
        public async Task<bool> RenewAsync(int appUserId, string tokenHash, string newTokenHash, DateTime expiresAt)
        {
            var now = DateTime.UtcNow;
            return await _context.UserSessions.Where(a => a.AppUserId == appUserId && a.TokenHash == tokenHash && a.ExpiresAt > now)
                .ExecuteUpdateAsync(a => a.SetProperty(b => b.TokenHash, newTokenHash).SetProperty(b => b.ExpiresAt, expiresAt)) == 1;
        }

        public Task EndAsync(string tokenHash) =>
            _context.UserSessions.Where(a => a.TokenHash == tokenHash).ExecuteDeleteAsync();

        public Task EndAllAsync(int appUserId) =>
            _context.UserSessions.Where(a => a.AppUserId == appUserId).ExecuteDeleteAsync();
    }
}
