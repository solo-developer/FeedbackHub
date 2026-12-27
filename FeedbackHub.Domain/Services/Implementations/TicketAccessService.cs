using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class TicketAccessService : ITicketAccessService
    {
        private readonly IBaseRepository<UserDetail> _userRepo;
        private readonly IBaseRepository<Feedback> _feedbackRepo;

        public TicketAccessService(IBaseRepository<UserDetail> userRepo, IBaseRepository<Feedback> feedbackRepo)
        {
            _userRepo = userRepo;
            _feedbackRepo = feedbackRepo;
        }

        public async Task<TicketViewer> GetViewerAsync(int userId)
        {
            // Client users are always created from a registration request; admins never are.
            return await _userRepo.GetQueryableWithNoTracking()
                .Where(a => a.Id == userId && !a.IsDeleted)
                .Select(a => new TicketViewer
                {
                    UserId = a.Id,
                    IsAdmin = a.RegistrationRequestId == null,
                    ClientId = a.RegistrationRequest == null ? null : a.RegistrationRequest.ClientId,
                    ApplicationIds = a.AllowedApplications.Select(b => b.ApplicationId).ToList()
                })
                .FirstOrDefaultAsync() ?? throw new UnauthorisedException();
        }

        public async Task EnsureCanAccessAsync(int userId, int feedbackId)
        {
            var viewer = await GetViewerAsync(userId);
            var canAccess = await _feedbackRepo.GetQueryableWithNoTracking()
                .Where(a => a.Id == feedbackId)
                .Where(viewer.CanView())
                .AnyAsync();
            if (!canAccess) throw new ItemNotFoundException("Feedback not found.");
        }
    }
}
