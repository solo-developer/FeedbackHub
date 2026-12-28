using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Dto.Feedback;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using System.Transactions;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IBaseRepository<Feedback> _repo;
        private readonly ITicketSequenceRepository _ticketSequenceRepo;
        private readonly IAttachmentService _attachmentService;
        private readonly ITicketAccessService _ticketAccessService;
        private readonly ITicketNotificationService _ticketNotificationService;
        private readonly IBaseRepository<UserDetail> _userRepo;
        private readonly IBaseRepository<FeedbacksLink> _feedbacksLinkRepo;
        private readonly IResponseTargetService _responseTargetService;
        private readonly INotificationRepository _notificationRepo;

        public FeedbackService(IBaseRepository<Feedback> repo, ITicketSequenceRepository ticketSequenceRepo, IAttachmentService attachmentService, ITicketAccessService ticketAccessService, ITicketNotificationService ticketNotificationService, IBaseRepository<UserDetail> userRepo, IBaseRepository<FeedbacksLink> feedbacksLinkRepo, IResponseTargetService responseTargetService, INotificationRepository notificationRepo)
        {
            _repo = repo;
            _ticketSequenceRepo = ticketSequenceRepo;
            _attachmentService = attachmentService;
            _ticketAccessService = ticketAccessService;
            _ticketNotificationService = ticketNotificationService;
            _userRepo = userRepo;
            _feedbacksLinkRepo = feedbacksLinkRepo;
            _responseTargetService = responseTargetService;
            _notificationRepo = notificationRepo;
        }

        public async Task<PaginatedDataResponseDto<FeedbackBasicDetailDto>> GetAsync<TFilterDto>(GenericDto<TFilterDto> request) where TFilterDto : FeedbackFilterDto
        {
            var viewer = await _ticketAccessService.GetViewerAsync(request.LoggedInUserId);
            var queryable = _repo.GetQueryable().Where(viewer.CanView());

            if (request is GenericDto<FeedbackFilterDto>)
            {
                if (request.ApplicationId.GetValueOrDefault() == 0)
                    throw new InvalidValueException("You are not authorized to view feedbacks");

                queryable = queryable.Where(a => a.ApplicationId == request.ApplicationId);
            }
            else
            {
                var adminFilter = request as GenericDto<AdminFeedbackFilterDto>;
                if (adminFilter!.Model.UserId.HasValue)
                {
                    queryable = queryable.Where(a => a.UserId == adminFilter.Model.UserId);
                }

                if (adminFilter.Model.ApplicationId > 0)
                {
                    queryable = queryable.Where(a => a.ApplicationId == adminFilter.Model.ApplicationId);
                }

                if (adminFilter.Model.ClientId > 0)
                {
                    queryable = queryable.Where(a => a.User.RegistrationRequest.ClientId == adminFilter.Model.ClientId);
                }

                var assignedToId = adminFilter.Model.AssignedToMe ? request.LoggedInUserId : adminFilter.Model.AssignedToId;
                if (assignedToId > 0)
                {
                    queryable = queryable.Where(a => a.AssignedToId == assignedToId);
                }

                if (adminFilter.Model.Unassigned)
                {
                    queryable = queryable.Where(a => a.AssignedToId == null);
                }

                if (adminFilter.Model.Overdue)
                {
                    queryable = queryable.Where(TicketRules.OverdueOn(DateOnly.FromDateTime(DateTime.Today)));
                }

                if (adminFilter.Model.DueSoon)
                {
                    queryable = queryable.Where(TicketRules.DueSoonOn(DateOnly.FromDateTime(DateTime.Today)));
                }
            }


            if (request.Model.FeedbackTypeId > 0)
            {
                queryable = queryable.Where(a => a.FeedbackTypeId == request.Model.FeedbackTypeId);
            }

            if (request.Model.Priority.HasValue)
            {
                queryable = queryable.Where(a => a.Priority == request.Model.Priority);
            }

            if (request.Model.Status.HasValue)
            {
                queryable = queryable.Where(a => a.Status == request.Model.Status);
            }
            if (request.Model.FromDate.HasValue)
            {
                queryable = queryable.Where(a => a.CreatedDate.Date >= request.Model.FromDate.Value.Date);
            }
            if (request.Model.ToDate.HasValue)
            {
                queryable = queryable.Where(a => a.CreatedDate.Date <= request.Model.ToDate.Value.Date);
            }
            if (!string.IsNullOrWhiteSpace(request.Model.Search))
            {
                queryable = queryable.Where(TicketRules.HasText(request.Model.Search, viewer));
            }

            return await GetPageAsync(queryable, viewer, request.Model.Skip, request.Model.Take, request.Model.IsForExport);
        }

        public async Task<PaginatedDataResponseDto<FeedbackBasicDetailDto>> SearchAsync(GenericDto<TicketSearchDto> request)
        {
            var viewer = await _ticketAccessService.GetViewerAsync(request.LoggedInUserId);
            var queryable = _repo.GetQueryable().Where(viewer.CanView());
            if (!viewer.IsAdmin)
            {
                queryable = queryable.Where(a => a.ApplicationId == request.ApplicationId);
            }
            queryable = queryable.Where(TicketQuery.Parse(request.Model.Query, viewer, DateOnly.FromDateTime(DateTime.Today)));

            return await GetPageAsync(queryable, viewer, request.Model.Skip, request.Model.Take, request.Model.IsForExport);
        }

        public async Task<List<FeedbackBasicDetailDto>> GetSimilarAsync(string? title, int? applicationId, int userId)
        {
            const int maxCandidates = 200, maxResults = 5;

            var words = SimilarTickets.SignificantWords(title);
            if (words.Count == 0) return new List<FeedbackBasicDetailDto>();

            var viewer = await _ticketAccessService.GetViewerAsync(userId);
            var visible = _repo.GetQueryableWithNoTracking().Where(viewer.CanView()).Where(a => a.ApplicationId == applicationId);
            var candidates = await visible.Where(SimilarTickets.HasAnyOf(words)).OrderByDescending(a => a.CreatedDate).Take(maxCandidates)
                .Select(a => new { a.Id, a.Title }).ToListAsync();

            var ids = SimilarTickets.Rank(words, candidates.Select(a => (a.Id, a.Title)), maxResults);
            var tickets = await visible.Where(a => ids.Contains(a.Id)).Select(MapToFeedbackBasicDetail(viewer)).ToListAsync();
            tickets.ForEach(SetTimeZone);
            return tickets.OrderBy(a => ids.IndexOf(a.Id)).ToList();
        }

        private async Task<PaginatedDataResponseDto<FeedbackBasicDetailDto>> GetPageAsync(IQueryable<Feedback> queryable, TicketViewer viewer, int skip, int take, bool isForExport)
        {
            var totalCount = await queryable.CountAsync();

            queryable = viewer.IsAdmin ? queryable.OrderByDescending(a => a.ModifiedDate) : queryable.OrderByDescending(a => a.ClientUpdatedDate);
            if (!isForExport)
            {
                queryable = queryable.Skip(skip).Take(take);
            }

            var feedbacks = await queryable.Select(MapToFeedbackBasicDetail(viewer)).ToListAsync();
            feedbacks.ForEach(SetTimeZone);

            return new PaginatedDataResponseDto<FeedbackBasicDetailDto>
            {
                TotalCount = totalCount,
                Data = feedbacks
            };

        }

        /// <summary>Stored in server time; sent in UTC so browsers show it in local time.</summary>
        private static void SetTimeZone(FeedbackBasicDetailDto ticket) =>
            ticket.LastUpdated = DateTime.SpecifyKind(ticket.LastUpdated, DateTimeKind.Local).ToUniversalTime();

        private Expression<Func<Feedback, FeedbackBasicDetailDto>> MapToFeedbackBasicDetail(TicketViewer viewer)
        {
            var forAdmin = viewer.IsAdmin;
            var userId = viewer.UserId;
            var unread = _notificationRepo.GetQueryableWithNoTracking().Where(a => a.UserId == userId && a.ReadAt == null);
            return a => new FeedbackBasicDetailDto
            {
                Id = a.Id,
                TicketId = a.TicketId,
                Title = a.Title,
                CreatedBy = a.User.FullName,
                CreatedDate = a.CreatedDate,
                FeedbackType = a.FeedbackType.Type,
                Client = a.User.RegistrationRequest.Client.Name,
                Application = a.Application.Name,
                Priority = a.Priority,
                Status = a.Status,
                LastUpdated = forAdmin ? a.ModifiedDate : a.ClientUpdatedDate,
                HasNews = unread.Any(b => b.FeedbackId == a.Id),
                AssignedToId = forAdmin ? a.AssignedToId : null,
                AssignedTo = forAdmin && a.AssignedTo != null ? a.AssignedTo.FullName : null,
                DueDate = a.DueDate
            };
        }

        private Expression<Func<Feedback, FeedbackDetailDto>> MapToFeedbackDetail(bool forAdmin)
        {
            return a => new FeedbackDetailDto
            {
                Id = a.Id,
                TicketId = a.TicketId,
                Title = a.Title,
                CreatedBy = a.User.FullName,
                CreatedDate = a.CreatedDate,
                FeedbackTypeId = a.FeedbackTypeId,
                FeedbackType = a.FeedbackType.Type,
                Client = a.User.RegistrationRequest.Client.Name,
                Application = a.Application.Name,
                Priority = a.Priority,
                Status = a.Status,
                LastUpdated = forAdmin ? a.ModifiedDate : a.ClientUpdatedDate,
                Description = a.Description,
                Version = a.Version,
                EnteredBy = a.EnteredBy != null ? a.EnteredBy.FullName : null,
                HasAutomaticDueDate = forAdmin ? a.DueDate != null && a.AutomaticDueDateFrom != null : null,
                Satisfaction = a.SatisfactionScore == null ? null : new SatisfactionDto { Score = a.SatisfactionScore.Value, Comment = a.SatisfactionComment },
                AssignedToId = forAdmin ? a.AssignedToId : null,
                AssignedTo = forAdmin && a.AssignedTo != null ? a.AssignedTo.FullName : null,
                DueDate = a.DueDate
            };
        }

        public async Task<int> SaveAsync(GenericDto<SaveFeedbackDto> dto)
        {
            var applicationId = dto.ApplicationId.GetValueOrDefault();
            var viewer = await _ticketAccessService.GetViewerAsync(dto.LoggedInUserId);
            if (!viewer.CanRaiseFor(applicationId))
                throw new InvalidValueException("You do not have access to the selected application.");

            return await RaiseAsync(dto.Model, dto.LoggedInUserId, applicationId, enteredById: null);
        }

        public async Task<int> SaveForClientAsync(GenericDto<SaveClientFeedbackDto> dto)
        {
            var model = dto.Model;
            var raisers = await GetRaisersAsync(dto.LoggedInUserId);
            if (!raisers.Any(a => a.UserId == model.UserId && a.ApplicationId == model.ApplicationId))
                throw new InvalidValueException("You cannot raise a ticket for this person and application. Choose them again.");

            return await RaiseAsync(model, model.UserId, model.ApplicationId, enteredById: dto.LoggedInUserId);
        }

        public async Task<List<TicketRaiserDto>> GetRaisersAsync(int userId)
        {
            var viewer = await _ticketAccessService.GetViewerAsync(userId);
            if (!viewer.IsAdmin) throw new UnauthorisedException();

            var raisers = await _userRepo.GetQueryableWithNoTracking()
                .Where(a => !a.IsDeleted && a.RegistrationRequest != null && a.RegistrationRequest.Client.IsEnabled)
                .SelectMany(a => a.AllowedApplications.Where(b => b.ClientId == a.RegistrationRequest.ClientId), (a, b) => new TicketRaiserDto
                {
                    UserId = a.Id,
                    User = a.FullName,
                    ClientId = b.ClientId,
                    Client = b.Client.Name,
                    ApplicationId = b.ApplicationId,
                    Application = b.Application.Name
                }).ToListAsync();
            return raisers.Where(a => viewer.CanSee(a.ClientId, a.ApplicationId)).DistinctBy(a => (a.UserId, a.ApplicationId))
                .OrderBy(a => a.Client).ThenBy(a => a.Application).ThenBy(a => a.User).ToList();
        }

        private async Task<int> RaiseAsync(SaveFeedbackDto model, int userId, int applicationId, int? enteredById)
        {
            if (string.IsNullOrWhiteSpace(model.Title)) throw new InvalidValueException("Enter a title.");
            if (string.IsNullOrWhiteSpace(model.Description)) throw new InvalidValueException("Enter a description.");

            var targets = await _responseTargetService.GetAsync();
            int feedbackId;
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var ticketNumber = await _ticketSequenceRepo.GetNewSequenceNumber();

                var entity = new Feedback(userId, model.FeedbackTypeId, applicationId, model.Priority, model.Title, model.Description, enteredById);

                entity.TicketId = ticketNumber;
                entity.StartResponseTarget(targets, DateOnly.FromDateTime(DateTime.Today));

                await _repo.InsertAsync(entity);

                await _attachmentService.SaveAsync(entity.Id, enteredById ?? userId, model.Attachments);

                feedbackId = entity.Id;
                tx.Complete();
            }

            await _ticketNotificationService.TicketRaisedAsync(feedbackId);
            return feedbackId;
        }

        public async Task<FeedbackDetailDto> GetByIdAsync(int id, int userId)
        {
            var viewer = await _ticketAccessService.EnsureCanAccessAsync(userId, id);
            var feedback = await _repo.GetQueryable().Where(a => a.Id == id).Select(MapToFeedbackDetail(viewer.IsAdmin)).FirstOrDefaultAsync();
            if (feedback == null) throw new ItemNotFoundException("Feedback detail not found.");

            SetTimeZone(feedback);

            var changes = await _repo.GetQueryableWithNoTracking().Where(a => a.Id == id).SelectMany(a => a.Revisions).Where(TicketRules.ChangesStatus)
                .OrderBy(a => a.ChangedAt).ThenBy(a => a.Id)
                .Select(a => new { a.ChangedAt, a.Reason, NewStatus = a.ChangedFields.Where(b => b.FieldName == nameof(TrackedField.Status)).Select(b => b.NewValue).First() })
                .ToListAsync();
            // What a client writes with a rating is not the reason for closing the ticket.
            feedback.StatusReason = feedback.Status == TicketStatus.Closed && feedback.Satisfaction != null ? null : changes.LastOrDefault()?.Reason;
            feedback.Progress = TicketProgress.Build(feedback.Status, feedback.CreatedDate, changes.Select(a => (a.ChangedAt, a.NewStatus)));
            return feedback;
        }

        public async Task<PaginatedDataResponseDto<TicketToAnswerDto>> GetNeedsAttentionAsync(int userId)
        {
            const int mostShown = 20;
            var viewer = await _ticketAccessService.GetViewerAsync(userId);
            var tickets = _repo.GetQueryableWithNoTracking().Where(viewer.CanView())
                .Where(a => a.UserId == userId && (a.Status == TicketStatus.WaitingForClient || a.Status == TicketStatus.Resolved));

            var changesStatus = TicketRules.ChangesStatus;
            var items = await tickets.Select(a => new TicketToAnswerDto
            {
                Id = a.Id,
                TicketId = a.TicketId,
                Title = a.Title,
                Application = a.Application.Name,
                Status = a.Status,
                Since = a.Revisions.AsQueryable().Where(changesStatus).Max(b => (DateTime?)b.ChangedAt),
                Reason = a.Revisions.AsQueryable().Where(changesStatus).OrderByDescending(b => b.ChangedAt).Select(b => b.Reason).FirstOrDefault()
            }).OrderBy(a => a.Since).Take(mostShown).ToListAsync();
            // Stored in UTC; marked as such so browsers show it in local time.
            items.ForEach(a => a.Since = a.Since == null ? null : DateTime.SpecifyKind(a.Since.Value, DateTimeKind.Utc));

            return new PaginatedDataResponseDto<TicketToAnswerDto> { TotalCount = await tickets.CountAsync(), Data = items };
        }

        public async Task UpdateAsync(GenericDto<FeedbackUpdateDto> dto)
        {
            var model = dto.Model;
            var viewer = await _ticketAccessService.EnsureCanAccessAsync(dto.LoggedInUserId, model.Id);
            var entity = await _repo.GetByIdAsync(model.Id) ?? throw new ItemNotFoundException("Feedback not found.");
            entity.EnsureUnchangedSince(model.Version);
            var targets = await _responseTargetService.GetAsync();

            var oldStatus = entity.Status;
            var oldAssigneeId = entity.AssignedToId;
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                if (viewer.IsAdmin)
                {
                    var assignee = await GetAssigneeAsync(entity, model.AssignedToId);
                    entity.UpdateByAdmin(dto.LoggedInUserId, model.FeedbackTypeId, model.Priority, model.Title, model.Description, model.Status, assignee, model.DueDate, targets, model.StatusReason);
                }
                else
                {
                    entity.UpdateByClient(dto.LoggedInUserId, model.FeedbackTypeId, model.Priority, model.Title, model.Description, model.Status, targets, model.StatusReason);
                }

                await SaveChangesAsync(entity);

                tx.Complete();
            }

            if (entity.AssignedToId != oldAssigneeId)
                await _ticketNotificationService.AssignedAsync(entity.Id, dto.LoggedInUserId);
            await _ticketNotificationService.StatusChangedAsync(entity.Id, dto.LoggedInUserId, oldStatus, model.StatusReason);
        }

        private async Task SaveChangesAsync(Feedback ticket)
        {
            try
            {
                await _repo.UpdateAsync(ticket, ticket.Id);
            }
            catch (DbUpdateConcurrencyException)
            {
                // Changed by someone else after it was read above.
                throw new ConflictException();
            }
        }

        private async Task<UserDetail?> GetAssigneeAsync(Feedback ticket, int? assignedToId)
        {
            // An unchanged assignee is kept even if they have since lost access.
            if (assignedToId == ticket.AssignedToId) return ticket.AssignedTo;
            if (assignedToId == null) return null;

            var admins = await _ticketAccessService.GetActiveAdminsAsync();
            if (!CanBeAssigned(ticket, admins.FirstOrDefault(a => a.UserId == assignedToId)))
                throw new InvalidValueException("The selected assignee does not have access to this ticket.");
            return await _userRepo.GetByIdAsync(assignedToId.Value);
        }

        private static bool CanBeAssigned(Feedback ticket, TicketViewer? activeAdmin) =>
            activeAdmin != null && activeAdmin.CanSee(ticket.User.RegistrationRequest.ClientId!.Value, ticket.ApplicationId);

        public async Task<FeedbackBulkUpdateResultDto> BulkUpdateAsync(GenericDto<FeedbackBulkUpdateDto> dto)
        {
            var model = dto.Model;
            var ids = model.Ids.Distinct().ToList();
            if (ids.Count == 0) throw new InvalidValueException("Select at least one ticket.");
            if (ids.Count > FeedbackBulkUpdateDto.MaxTickets) throw new InvalidValueException($"Select at most {FeedbackBulkUpdateDto.MaxTickets} tickets.");
            if (model.Status == null && !model.ChangeAssignee && !model.ChangeDueDate) throw new InvalidValueException("Choose what to change.");

            var viewer = await _ticketAccessService.GetViewerAsync(dto.LoggedInUserId);
            if (!viewer.IsAdmin) throw new UnauthorisedException();

            TicketViewer? newAssignee = null;
            UserDetail? newAssigneeUser = null;
            if (model.ChangeAssignee && model.AssignedToId.HasValue)
            {
                newAssignee = (await _ticketAccessService.GetActiveAdminsAsync()).FirstOrDefault(a => a.UserId == model.AssignedToId)
                    ?? throw new InvalidValueException("The selected assignee is no longer available.");
                newAssigneeUser = await _userRepo.GetByIdAsync(newAssignee.UserId);
            }

            var tickets = await _repo.GetQueryable().Where(a => ids.Contains(a.Id)).Where(viewer.CanView())
                .Include(a => a.AssignedTo).Include(a => a.User).ThenInclude(a => a.RegistrationRequest).ToListAsync();
            var result = new FeedbackBulkUpdateResultDto
            {
                Failures = ids.Except(tickets.Select(a => a.Id))
                    .Select(a => new FeedbackBulkUpdateFailureDto { FeedbackId = a, Reason = "This ticket is no longer available." }).ToList()
            };

            var targets = await _responseTargetService.GetAsync();
            var changed = new List<(Feedback Ticket, TicketStatus OldStatus, int? OldAssigneeId)>();
            foreach (var ticket in tickets)
            {
                if (newAssignee != null && ticket.AssignedToId != newAssignee.UserId && !CanBeAssigned(ticket, newAssignee))
                {
                    result.Failures.Add(new FeedbackBulkUpdateFailureDto { FeedbackId = ticket.Id, TicketId = ticket.TicketId, Reason = $"{newAssigneeUser!.FullName} does not have access to this ticket." });
                    continue;
                }

                result.UpdatedCount++;
                var before = (ticket, ticket.Status, ticket.AssignedToId);
                if (ticket.UpdateWorkflow(dto.LoggedInUserId, model.Status ?? ticket.Status, model.ChangeAssignee ? newAssigneeUser : ticket.AssignedTo, model.ChangeDueDate ? model.DueDate : ticket.DueDate, targets, model.StatusReason))
                    changed.Add(before);
            }

            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                foreach (var (ticket, _, _) in changed) await SaveChangesAsync(ticket);
                tx.Complete();
            }

            foreach (var (ticket, oldStatus, oldAssigneeId) in changed)
            {
                if (ticket.AssignedToId != oldAssigneeId)
                    await _ticketNotificationService.AssignedAsync(ticket.Id, dto.LoggedInUserId);
                await _ticketNotificationService.StatusChangedAsync(ticket.Id, dto.LoggedInUserId, oldStatus, model.StatusReason);
            }
            return result;
        }

        public async Task<List<GenericDropdownDto<int, string>>> GetAssigneeOptionsAsync(int? feedbackId, int userId)
        {
            var admins = await _ticketAccessService.GetActiveAdminsAsync();
            if (feedbackId.HasValue)
            {
                await _ticketAccessService.EnsureCanAccessAsync(userId, feedbackId.Value);
                var ticket = await _repo.GetQueryableWithNoTracking().Where(a => a.Id == feedbackId)
                    .Select(a => new { ClientId = a.User.RegistrationRequest.ClientId!.Value, a.ApplicationId }).SingleAsync();
                admins = admins.Where(a => a.CanSee(ticket.ClientId, ticket.ApplicationId)).ToList();
            }

            var ids = admins.Select(a => a.UserId).ToList();
            return await _userRepo.GetQueryableWithNoTracking().Where(a => ids.Contains(a.Id)).OrderBy(a => a.FullName)
                .Select(a => new GenericDropdownDto<int, string> { Label = a.FullName, Value = a.Id }).ToListAsync();
        }

        public async Task AddCommentAsync(GenericDto<AddFeedbackCommentDto> dto)
        {
            var viewer = await _ticketAccessService.EnsureCanAccessAsync(dto.LoggedInUserId, dto.Model.FeedbackId);
            if (dto.Model.IsInternal && !viewer.IsAdmin) throw new UnauthorisedException();

            var entity = await _repo.GetByIdAsync(dto.Model.FeedbackId) ?? throw new ItemNotFoundException("Feedback not found.");
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                entity.AddComment(dto.Model.Comment, dto.LoggedInUserId, dto.Model.IsInternal, isFromClient: !viewer.IsAdmin);
                await SaveChangesAsync(entity);

                tx.Complete();
            }

            await _ticketNotificationService.CommentAddedAsync(entity.Id, dto.LoggedInUserId, dto.Model.Comment, dto.Model.IsInternal);
        }

        public async Task<List<FeedbackCommentDto>> GetCommentsAsync(int feedbackId, int userId)
        {
            var viewer = await _ticketAccessService.EnsureCanAccessAsync(userId, feedbackId);
            var feedback = await _repo.GetQueryableWithNoTracking().FirstOrDefaultAsync(a => a.Id == feedbackId) ?? throw new ItemNotFoundException("Feedback not found");

            return feedback.Histories.Where(a => viewer.IsAdmin || !a.IsInternal).OrderByDescending(a => a.CreatedDate).Select(a => new FeedbackCommentDto
            {
                Comment = a.Comment,
                IsInternal = viewer.IsAdmin ? a.IsInternal : null,
                EnteredDate = a.CreatedDate,
                EnteredBy = a.User.FullName
            }).ToList();
        }

        public async Task<List<FeedbackAttachmentDto>> GetAttachmentsAsync(int feedbackId, int userId)
        {
            var viewer = await _ticketAccessService.EnsureCanAccessAsync(userId, feedbackId);
            var feedback = await _repo.GetQueryableWithNoTracking().FirstOrDefaultAsync(a => a.Id == feedbackId) ?? throw new ItemNotFoundException("Feedback not found");

            return feedback.Attachments.OrderByDescending(a => a.CreatedDate).Select(a => new FeedbackAttachmentDto
            {
                Id = a.Id,
                FeedbackId = a.FeedbackId,
                AttachmentIdentifier = a.AttachmentIdentifier,
                DisplayName = a.DisplayName,
                EnteredDate = a.CreatedDate,
                EnteredBy = a.User.FullName,
                CanRemove = AttachmentRules.CanRemove(a.CreatedBy, userId, viewer.IsAdmin)
            }).ToList();
        }

        public async Task AddAttachmentsAsync(GenericDto<SaveFeedbackAttachmentDto> dto)
        {
            await _ticketAccessService.EnsureCanAccessAsync(dto.LoggedInUserId, dto.Model.FeedbackId);
            if (dto.Model.Attachments is not { Count: > 0 } files) throw new InvalidValueException("Choose a file to attach.");

            var entity = await _repo.GetByIdAsync(dto.Model.FeedbackId) ?? throw new ItemNotFoundException("Feedback not found.");
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _attachmentService.SaveAsync(entity.Id, dto.LoggedInUserId, files);
                entity.RecordAttachmentsAdded(files.Select(a => Path.GetFileName(a.FileName)), dto.LoggedInUserId);
                await SaveChangesAsync(entity);

                tx.Complete();
            }
        }

        public async Task<List<FeedbackCountResponseDto>> GetFeedbackCountAsync(GenericDto<FeedbackCountFilterDto> model)
        {
            var dto = model.Model;
            var fromDate = dto.FromDate.ToDateTime(TimeOnly.MinValue);
            var toDate = dto.ToDate.ToDateTime(TimeOnly.MaxValue);

            var viewer = await _ticketAccessService.GetViewerAsync(model.LoggedInUserId);
            var queryable = _repo.GetQueryable().Where(viewer.CanView()).Where(a => a.CreatedDate.Date >= fromDate.Date && a.CreatedDate.Date <= toDate.Date);
            if (model.ApplicationId > 0)
            {
                queryable = queryable.Where(a => a.ApplicationId == model.ApplicationId);
            }

            return await queryable.GroupBy(a => a.Status)
                .Select(a => new FeedbackCountResponseDto
                {
                    Status = a.Key,
                    Count = a.Count()
                }).ToListAsync();
        }

        public async Task<FeedbackSummaryDto> GetSummaryAsync(GenericDto<FeedbackCountFilterDto> dto)
        {
            var viewer = await _ticketAccessService.GetViewerAsync(dto.LoggedInUserId);
            var visible = _repo.GetQueryableWithNoTracking().Where(viewer.CanView());
            if (dto.ApplicationId > 0)
            {
                visible = visible.Where(a => a.ApplicationId == dto.ApplicationId);
            }
            if (dto.Model.ClientId > 0)
            {
                visible = visible.Where(a => a.User.RegistrationRequest.ClientId == dto.Model.ClientId);
            }

            var from = dto.Model.FromDate.ToDateTime(TimeOnly.MinValue);
            var until = dto.Model.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
            var raised = await visible.Where(a => a.CreatedDate >= from && a.CreatedDate < until)
                .Select(a => new { a.FeedbackTypeId, a.FeedbackType.Type, a.CreatedDate }).ToListAsync();

            // Revisions are stored in UTC, tickets in server time.
            var fromUtc = from.ToUniversalTime();
            var untilUtc = until.ToUniversalTime();
            var resolved = await visible.SelectMany(a => a.Revisions)
                .Where(a => a.ChangedAt >= fromUtc && a.ChangedAt < untilUtc)
                .Where(TicketRules.ResolvesTicket)
                .Select(a => new { a.FeedbackId, a.ChangedAt }).ToListAsync();

            var raisedPerDay = raised.GroupBy(a => DateOnly.FromDateTime(a.CreatedDate)).ToDictionary(a => a.Key, a => a.Count());
            var resolvedPerDay = resolved.Select(a => new { a.FeedbackId, Date = DateOnly.FromDateTime(DateTime.SpecifyKind(a.ChangedAt, DateTimeKind.Utc).ToLocalTime()) })
                .Distinct().GroupBy(a => a.Date).ToDictionary(a => a.Key, a => a.Count());

            var summary = new FeedbackSummaryDto
            {
                FromDate = dto.Model.FromDate,
                ToDate = dto.Model.ToDate,
                Statuses = await visible.GroupBy(a => a.Status).Select(a => new FeedbackCountResponseDto { Status = a.Key, Count = a.Count() }).ToListAsync(),
                Types = raised.GroupBy(a => new { a.FeedbackTypeId, a.Type })
                    .Select(a => new FeedbackTypeCountDto { FeedbackTypeId = a.Key.FeedbackTypeId, Type = a.Key.Type, Count = a.Count() })
                    .OrderByDescending(a => a.Count).ThenBy(a => a.Type).ToList(),
                Trend = Enumerable.Range(0, dto.Model.ToDate.DayNumber - dto.Model.FromDate.DayNumber + 1).Select(dto.Model.FromDate.AddDays)
                    .Select(a => new FeedbackTrendDto { Date = a, Raised = raisedPerDay.GetValueOrDefault(a), Resolved = resolvedPerDay.GetValueOrDefault(a) }).ToList()
            };

            if (viewer.IsAdmin)
            {
                summary.UnassignedCount = await visible.CountAsync(a => a.Status == TicketStatus.Open && a.AssignedToId == null);
                summary.DueSoonCount = await visible.CountAsync(TicketRules.DueSoonOn(DateOnly.FromDateTime(DateTime.Today)));
                summary.OverdueCount = await visible.CountAsync(TicketRules.OverdueOn(DateOnly.FromDateTime(DateTime.Today)));
            }

            return summary;
        }

        public async Task<List<BoardFeedbackDto>> GetBoardFeedbacksAsync(GenericDto<BoardFeedbackFilterDto> dto)
        {
            var feedbacksQueryable = _repo.GetQueryable().Where(a => a.Status != TicketStatus.OnHold);
            (feedbacksQueryable, List<BoardFeedbackDto> feedbacks) = await GetFilteredBoardFeedbacks(dto, feedbacksQueryable);

            return feedbacks;
        }
        public async Task<List<BoardFeedbackDto>> GetBoardBacklogsAsync(GenericDto<BoardFeedbackFilterDto> dto)
        {
            var feedbacksQueryable = _repo.GetQueryable().Where(a => a.Status == TicketStatus.OnHold);
            (feedbacksQueryable, List<BoardFeedbackDto> feedbacks) = await GetFilteredBoardFeedbacks(dto, feedbacksQueryable);

            return feedbacks;
        }

        private async Task<(IQueryable<Feedback> feedbacksQueryable, List<BoardFeedbackDto> feedbacks)> GetFilteredBoardFeedbacks(GenericDto<BoardFeedbackFilterDto> dto, IQueryable<Feedback> feedbacksQueryable)
        {
            var viewer = await _ticketAccessService.GetViewerAsync(dto.LoggedInUserId);
            feedbacksQueryable = feedbacksQueryable.Where(viewer.CanView());

            if (dto.Model.FromDate.HasValue)
            {
                var fromDate = dto.Model.FromDate.Value;
                feedbacksQueryable = feedbacksQueryable.Where(a => a.CreatedDate.Date >= fromDate.Date);
            }
            if (dto.Model.ToDate.HasValue)
            {
                var toDate = dto.Model.ToDate.Value;
                feedbacksQueryable = feedbacksQueryable.Where(a => a.CreatedDate.Date <= toDate.Date);
            }

            var feedbacks = await feedbacksQueryable.GroupBy(a => new { a.Application.ShortName, a.User.RegistrationRequest.Client.Code }).Select(a => new BoardFeedbackDto
            {
                Client = a.Key.Code,
                Application = a.Key.ShortName,
                Feedbacks = a.Select(b => new BoardFeedbackDetailDto
                {
                    Id = b.Id,
                    TicketId = b.TicketId,
                    Title = b.Title,
                    Status = b.Status,
                    RaisedBy = b.User.FullName,
                    RaisedDate = b.CreatedDate,
                    Priority = b.Priority,
                    AssignedTo = b.AssignedTo == null ? null : b.AssignedTo.FullName,
                    DueDate = b.DueDate,
                    FeedbackType = new FeedbackTypeDto
                    {
                        Id = b.FeedbackTypeId,
                        Type = b.FeedbackType.Type,
                        Color = b.FeedbackType.Color
                    }
                })

            }).ToListAsync();
            return (feedbacksQueryable, feedbacks);
        }

        public async Task<List<FeedbackRevisionDto>> GetRevisionsAsync(int feedbackId, int userId)
        {
            var viewer = await _ticketAccessService.EnsureCanAccessAsync(userId, feedbackId);
            var feedback = await _repo.GetQueryable()
                .Include(a => a.Revisions)
                .ThenInclude(a => a.ChangedFields)
                .AsSplitQuery().FirstOrDefaultAsync(a => a.Id == feedbackId) ?? throw new ItemNotFoundException("Feedback not found");

            return feedback.Revisions.OrderByDescending(a => a.ChangedAt).Select(a => new FeedbackRevisionDto
            {
                Id = a.Id,
                FeedbackId = a.FeedbackId,
                ChangedBy = a.User.FullName,
                // Stored in UTC; marked as such so browsers show it in local time.
                ChangedAt = DateTime.SpecifyKind(a.ChangedAt, DateTimeKind.Utc),
                Reason = a.Reason,
                ChangedFields = a.ChangedFields.Where(b => viewer.IsAdmin || !TicketRules.AdminOnlyFields.Contains(b.FieldName)).Select(b => new FeedbackChangedFieldDto
                {
                    FieldName = b.FieldName,
                    OldValue = b.OldValue,
                    NewValue = b.NewValue,
                    DisplayName = b.GetDisplayName()
                }).ToList()
            }).Where(a => a.ChangedFields.Count > 0).ToList();
        }

        public async Task UpdateStatusAsync(GenericDto<FeedbackStatusUpdateDto> dto)
        {
            var viewer = await _ticketAccessService.EnsureCanAccessAsync(dto.LoggedInUserId, dto.Model.FeedbackId);
            var entity = await _repo.GetByIdAsync(dto.Model.FeedbackId) ?? throw new ItemNotFoundException("Feedback not found.");

            var oldStatus = entity.Status;
            if (dto.Model.OldStatus.HasValue && dto.Model.OldStatus != oldStatus)
                throw new ConflictException("Someone else already changed the status of this ticket. Reload to see the latest version.");
            if (viewer.IsAdmin && dto.Model.Satisfaction != null) throw new InvalidValueException("Only the client can rate a ticket.");
            var targets = await _responseTargetService.GetAsync();
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                if (viewer.IsAdmin) entity.UpdateStatus(dto.LoggedInUserId, dto.Model.NewStatus, targets, dto.Model.StatusReason);
                else entity.UpdateStatusByClient(dto.LoggedInUserId, dto.Model.NewStatus, targets, dto.Model.StatusReason, dto.Model.Satisfaction);

                await SaveChangesAsync(entity);

                tx.Complete();
            }

            await _ticketNotificationService.StatusChangedAsync(entity.Id, dto.LoggedInUserId, oldStatus, dto.Model.StatusReason);
            if (dto.Model.Satisfaction != null) await _ticketNotificationService.RatedAsync(entity.Id, dto.LoggedInUserId, dto.Model.Satisfaction.Score);
        }

        public async Task LinkFeedbackAsync(GenericDto<LinkFeedbackDto> dto)
        {
            await _ticketAccessService.EnsureCanAccessAsync(dto.LoggedInUserId, dto.Model.SourceId);
            await _ticketAccessService.EnsureCanAccessAsync(dto.LoggedInUserId, dto.Model.TargetId);
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var sourceFeedback = await _repo.GetByIdAsync(dto.Model.SourceId) ?? throw new ItemNotFoundException("Source feedback not found.");
                var targetFeedback = await _repo.GetByIdAsync(dto.Model.TargetId) ?? throw new ItemNotFoundException("Target feedback not found.");
                sourceFeedback.LinkFeedback(targetFeedback, dto.LoggedInUserId, dto.Model.LinkType);
                await _repo.UpdateAsync(sourceFeedback, sourceFeedback.Id);
                tx.Complete();
            }
        }

        public async Task<List<LinkedFeedbackDto>> GetLinkedFeedbacks(int feedbackId, int userId)
        {
            await _ticketAccessService.EnsureCanAccessAsync(userId, feedbackId);
            var links = await _feedbacksLinkRepo.GetQueryable().Where(a => a.SourceFeedbackId == feedbackId || a.TargetFeedbackId == feedbackId).ToListAsync();

            // Older links may point at another client's ticket; leave out any the user may not see.
            var viewer = await _ticketAccessService.GetViewerAsync(userId);
            var relatedIds = links.Select(a => a.SourceFeedbackId == feedbackId ? a.TargetFeedbackId : a.SourceFeedbackId).ToList();
            var visibleIds = await _repo.GetQueryableWithNoTracking().Where(a => relatedIds.Contains(a.Id)).Where(viewer.CanView()).Select(a => a.Id).ToListAsync();
            links = links.Where(a => visibleIds.Contains(a.SourceFeedbackId == feedbackId ? a.TargetFeedbackId : a.SourceFeedbackId)).ToList();

            List<LinkedFeedbackDto> response = new();

            foreach (var link in links)
            {
                var relatedFeedback = link.SourceFeedbackId == feedbackId ? link.TargetFeedback : link.SourceFeedback;
                response.Add(new LinkedFeedbackDto()
                {
                    LinkId = link.Id,
                    SourceFeedbackId = link.SourceFeedbackId,
                    TargetFeedbackId = link.TargetFeedbackId,
                    RelatedTicketId = relatedFeedback.TicketId,
                    RelatedFeedbackTitle = relatedFeedback.Title,
                    LinkType =FeedbackLinkTypeHelper.GetLinkDisplayName(link.LinkType, link.TargetFeedbackId == feedbackId),
                    LinkedDate = link.CreatedDate,
                    LinkedBy = link.UserDetail.FullName
                });
            }

            return response;
        }

        public async Task<FeedbackBasicDetailDto> GetByTicketIdAsync(int ticketId, int userId)
        {
            var viewer = await _ticketAccessService.GetViewerAsync(userId);
            var feedback = await _repo.GetQueryable().Where(a => a.TicketId == ticketId).Where(viewer.CanView()).Select(MapToFeedbackBasicDetail(viewer)).FirstOrDefaultAsync()
                ?? throw new ItemNotFoundException("Ticket not found.");

            SetTimeZone(feedback);
            return feedback;
        }

        public async Task UnlinkFeedbackAsync(int linkId, int userId)
        {
            using (TransactionScope tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var link = await _feedbacksLinkRepo.GetByIdAsync(linkId) ?? throw new ItemNotFoundException("Link not found.");
                await _ticketAccessService.EnsureCanAccessAsync(userId, link.SourceFeedbackId);
                await _ticketAccessService.EnsureCanAccessAsync(userId, link.TargetFeedbackId);

                var sourceFeedback = link.SourceFeedback;
                var targetFeedback = link.TargetFeedback;

                sourceFeedback.RecordUnlinkFeedback(targetFeedback,userId);
                await _repo.UpdateAsync(sourceFeedback, sourceFeedback.Id);

                await _feedbacksLinkRepo.DeleteAsync(link);
                tx.Complete();
            }
        }
    }
}
