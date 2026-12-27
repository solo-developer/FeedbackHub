using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class TicketAccessService : ITicketAccessService
    {
        private readonly IBaseRepository<UserDetail> _userRepo;
        private readonly IBaseRepository<Feedback> _feedbackRepo;

        // Client users are always created from a registration request; admins never are.
        private static readonly Expression<Func<UserDetail, TicketViewer>> ToViewer = a => new TicketViewer
        {
            UserId = a.Id,
            IsAdmin = a.RegistrationRequestId == null,
            CanViewAllTickets = a.CanViewAllTickets,
            ClientId = a.RegistrationRequest == null ? null : a.RegistrationRequest.ClientId,
            Accesses = a.AllowedApplications.Select(b => new ClientApplication(b.ClientId, b.ApplicationId)).ToList()
        };

        public TicketAccessService(IBaseRepository<UserDetail> userRepo, IBaseRepository<Feedback> feedbackRepo)
        {
            _userRepo = userRepo;
            _feedbackRepo = feedbackRepo;
        }

        public async Task<TicketViewer> GetViewerAsync(int userId)
        {
            return await _userRepo.GetQueryableWithNoTracking().Where(a => a.Id == userId && !a.IsDeleted && (a.RegistrationRequest == null || a.RegistrationRequest.Client.IsEnabled)).Select(ToViewer).FirstOrDefaultAsync()
                ?? throw new UnauthorisedException();
        }

        public async Task<List<TicketViewer>> GetActiveAdminsAsync()
        {
            return await _userRepo.GetQueryableWithNoTracking().Where(a => a.RegistrationRequestId == null && !a.IsDeleted).Select(ToViewer).ToListAsync();
        }

        public async Task<TicketViewer> EnsureCanAccessAsync(int userId, int feedbackId)
        {
            var viewer = await GetViewerAsync(userId);
            var canAccess = await _feedbackRepo.GetQueryableWithNoTracking()
                .Where(a => a.Id == feedbackId)
                .Where(viewer.CanView())
                .AnyAsync();
            if (!canAccess) throw new ItemNotFoundException("Feedback not found.");
            return viewer;
        }
    }
}
