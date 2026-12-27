using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.AspNetCore.Http;
using System.Transactions;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class AttachmentService : IAttachmentService
    {
        private const string _feedbackPath = Constants.FEEDBACK_ATTACHMENTS_FOLDERS;
        private readonly IFileHelper _fileHelper;
        private readonly IBaseRepository<Attachment> _attachmentRepo;
        private readonly ITicketAccessService _ticketAccessService;
        public AttachmentService(IFileHelper fileHelper, IBaseRepository<Attachment> attachmentRepo, ITicketAccessService ticketAccessService)
        {
            _fileHelper = fileHelper;
            _attachmentRepo = attachmentRepo;
            _ticketAccessService = ticketAccessService;
        }

        public async Task SaveAsync(int feedbackId, int createdBy, List<IFormFile> files)
        {
            AttachmentRules.EnsureAllowed(files);
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                foreach (var file in files)
                {
                    var attachment = new Attachment(feedbackId, createdBy, file);

                    await _attachmentRepo.InsertAsync(attachment);

                    await _fileHelper.SaveFileAsync(file, _feedbackPath, attachment.AttachmentIdentifier);
                }
                tx.Complete();
            }
        }

        public string GetBasePath() => Path.Combine(_fileHelper.GetBasePath(), _feedbackPath);

        public async Task<string> GetFilePathAsync(string identifier, int userId)
        {
            var attachment = await _attachmentRepo.FindAsync(a => a.AttachmentIdentifier.Equals(identifier)) ?? throw new ItemNotFoundException("Attachment not found");
            await _ticketAccessService.EnsureCanAccessAsync(userId, attachment.FeedbackId);
            return Path.Combine(GetBasePath(), attachment.AttachmentIdentifier);
        }

        public async Task RemoveAsync(string identifier, int userId)
        {
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var attachment = await _attachmentRepo.FindAsync(a => a.AttachmentIdentifier.Equals(identifier)) ?? throw new ItemNotFoundException("Attachment not found");
                var viewer = await _ticketAccessService.EnsureCanAccessAsync(userId, attachment.FeedbackId);
                if (!AttachmentRules.CanRemove(attachment.CreatedBy, userId, viewer.IsAdmin))
                    throw new UnauthorisedException("Only the person who attached this file, or an admin, can remove it.");

                attachment.Feedback.RecordAttachmentRemoved(attachment.DisplayName, userId);
                await _attachmentRepo.DeleteAsync(attachment);

                await _fileHelper.DeleteFileAsync(_feedbackPath, attachment.AttachmentIdentifier);

                tx.Complete();
            }
        }
    }
}
