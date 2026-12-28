using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Dto.Feedback;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Domain.Entities
{
    public class Feedback : BaseEntity
    {
        protected Feedback() { }

        public Feedback(int userId, int feedbackTypeId, int applicationId, TicketPriority priority, string title, string description, int? enteredById = null)
        {
            EnsureDefined(priority);
            this.EnteredById = enteredById;
            this.Priority = priority;
            this.FeedbackTypeId = feedbackTypeId;
            this.ApplicationId = applicationId;
            this.Title = title;
            SetDescription(description);
            this.UserId = userId;
            this.CreatedDate = DateTime.Now;
            this.ModifiedDate = this.CreatedDate;
            this.ClientUpdatedDate = this.CreatedDate;
        }

        /// <summary>Sets the due date of a new ticket from its priority.</summary>
        public void StartResponseTarget(ResponseTargetsDto targets, DateOnly today)
        {
            this.AutomaticDueDateFrom = today;
            this.DueDate = targets.DueDateFor(this.Priority, today, today);
        }

        /// <summary>
        /// A client may edit the details while the ticket is open, and may confirm or reopen it once resolved.
        /// </summary>
        public void UpdateByClient(int userId, int feedbackTypeId, TicketPriority priority, string title, string description, TicketStatus status, ResponseTargetsDto? targets = null, string? reason = null)
        {
            var detailsChanged = feedbackTypeId != this.FeedbackTypeId || priority != this.Priority || title != this.Title || description != this.Description;
            if (detailsChanged && this.Status != TicketStatus.Open)
                throw new InvalidStateTransitionException("This ticket can no longer be edited because work on it has started. Please add a comment instead.");
            EnsureClientCanMoveTo(status);

            Update(userId, feedbackTypeId, priority, title, description, status, this.AssignedTo, this.DueDate, targets, reason, isClient: true);
        }

        public void UpdateByAdmin(int userId, int feedbackTypeId, TicketPriority priority, string title, string description, TicketStatus status, UserDetail? assignedTo, DateOnly? dueDate, ResponseTargetsDto? targets = null, string? reason = null)
        {
            Update(userId, feedbackTypeId, priority, title, description, status, assignedTo, dueDate, targets, reason, isClient: false);
        }

        /// <summary>Changes only what admins manage. Returns false, leaving the ticket untouched, when it already is as asked.</summary>
        public bool UpdateWorkflow(int userId, TicketStatus status, UserDetail? assignedTo, DateOnly? dueDate, ResponseTargetsDto? targets = null, string? reason = null)
        {
            if (status == this.Status && assignedTo?.Id == this.AssignedToId && dueDate == this.DueDate) return false;
            Update(userId, this.FeedbackTypeId, this.Priority, this.Title, this.Description, status, assignedTo, dueDate, targets, reason, isClient: false);
            return true;
        }

        /// <param name="satisfaction">Can be given when confirming a resolved ticket. A later one replaces it, but the history keeps both.</param>
        public void UpdateStatusByClient(int userId, TicketStatus status, ResponseTargetsDto? targets = null, string? reason = null, SatisfactionDto? satisfaction = null)
        {
            EnsureClientCanMoveTo(status);
            if (satisfaction == null)
            {
                ChangeStatus(userId, status, targets, reason, isClient: true);
                return;
            }

            if (this.Status != TicketStatus.Resolved || status != TicketStatus.Closed)
                throw new InvalidStateTransitionException("You can only rate a ticket when you confirm that it is resolved.");
            if (satisfaction.Score is < 1 or > SatisfactionDto.BestScore)
                throw new InvalidValueException($"Choose a score from 1 to {SatisfactionDto.BestScore}.");
            var comment = string.IsNullOrWhiteSpace(satisfaction.Comment) ? null : satisfaction.Comment.Trim();
            if (comment?.Length > FeedbackRevision.MaxReasonLength)
                throw new InvalidValueException($"The comment is too long. Use at most {FeedbackRevision.MaxReasonLength} characters.");

            var revision = ChangeStatus(userId, status, targets, comment, isClient: true);
            TrackChangeIfDifferent(revision, TrackedField.Satisfaction, null, satisfaction.Score.ToString());
            this.SatisfactionScore = satisfaction.Score;
            this.SatisfactionComment = comment;
            this.RatedAt = revision.ChangedAt;
        }

        private void EnsureClientCanMoveTo(TicketStatus status)
        {
            if (status != this.Status && !TicketRules.CanClientMove(this.Status, status))
                throw new InvalidStateTransitionException("You can only confirm or reopen a ticket once it is resolved.");
        }

        private void EnsureExplained(TicketStatus status, string? reason, bool isClient)
        {
            if (reason?.Trim().Length > FeedbackRevision.MaxReasonLength)
                throw new InvalidValueException($"The reason is too long. Use at most {FeedbackRevision.MaxReasonLength} characters.");
            if (!string.IsNullOrWhiteSpace(reason) || !TicketRules.NeedsReason(this.Status, status, isClient)) return;
            throw new InvalidValueException(status switch
            {
                TicketStatus.WaitingForClient => "Write what you need from the client.",
                TicketStatus.Open => "Write what is still wrong, so the team knows what to look at.",
                _ => "Write a reason. The client will see it."
            });
        }

        private static void EnsureDefined<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(value)) throw new InvalidValueException($"'{value}' is not a valid {(value is TicketPriority ? "priority" : "status")}.");
        }

        private void Update(int userId, int feedbackTypeId, TicketPriority priority, string title, string description, TicketStatus status, UserDetail? assignedTo, DateOnly? dueDate, ResponseTargetsDto? targets, string? reason, bool isClient)
        {
            EnsureDefined(priority);
            EnsureDefined(status);
            EnsureExplained(status, reason, isClient);
            dueDate = ApplyResponseTarget(priority, status, dueDate, targets);

            var revision = new FeedbackRevision(this.Id, userId);

            TrackChangeIfDifferent(revision, TrackedField.FeedbackTypeId, this.FeedbackTypeId.ToString(), feedbackTypeId.ToString());
            TrackChangeIfDifferent(revision, TrackedField.Priority, this.Priority.ToString(), priority.ToString());
            TrackChangeIfDifferent(revision, TrackedField.Title, this.Title, title);
            TrackChangeIfDifferent(revision, TrackedField.Description, this.Description, description);
            TrackChangeIfDifferent(revision, TrackedField.Status, this.Status.ToString(), status.ToString());
            if (this.AssignedToId != assignedTo?.Id)
                TrackChangeIfDifferent(revision, TrackedField.AssignedTo, this.AssignedTo?.FullName, assignedTo?.FullName);
            TrackDueDate(revision, dueDate);
            if (this.Status != status) revision.Explain(reason);

            if (revision.ChangedFields.Count > 0)
            {
                this.Revisions.Add(revision);
            }

            this.Priority = priority;
            this.FeedbackTypeId = feedbackTypeId;
            this.Title = title;
            SetDescription(description);
            this.Status = status;
            this.AssignedTo = assignedTo;
            this.AssignedToId = assignedTo?.Id;
            this.DueDate = dueDate;
            MarkChanged(revision);
        }

        public void UpdateStatus(int userId, TicketStatus status, ResponseTargetsDto? targets = null, string? reason = null) =>
            ChangeStatus(userId, status, targets, reason, isClient: false);

        private FeedbackRevision ChangeStatus(int userId, TicketStatus status, ResponseTargetsDto? targets, string? reason, bool isClient)
        {
            EnsureDefined(status);
            EnsureExplained(status, reason, isClient);
            var dueDate = ApplyResponseTarget(this.Priority, status, this.DueDate, targets);
            var revision = new FeedbackRevision(this.Id, userId);
            TrackChangeIfDifferent(revision, TrackedField.Status, this.Status.ToString(), status.ToString());
            TrackDueDate(revision, dueDate);
            if (this.Status != status) revision.Explain(reason);
            if (revision.ChangedFields.Count > 0)
            {
                this.Revisions.Add(revision);
            }
            this.Status = status;
            this.DueDate = dueDate;
            MarkChanged(revision);
            return revision;
        }

        /// <summary>
        /// The due date to use. One set by hand always wins. Otherwise it follows the priority, counted from the day
        /// the ticket was raised, or reopened after it was finished. Days spent waiting for the client do not count.
        /// </summary>
        private DateOnly? ApplyResponseTarget(TicketPriority priority, TicketStatus status, DateOnly? dueDate, ResponseTargetsDto? targets)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var waitedSince = status == TicketStatus.WaitingForClient ? null : this.WaitingSince;
            this.WaitingSince = status == TicketStatus.WaitingForClient ? this.WaitingSince ?? today : null;

            if (dueDate != this.DueDate)
            {
                this.AutomaticDueDateFrom = null;
                return dueDate;
            }
            if (this.AutomaticDueDateFrom == null) return dueDate;

            if (waitedSince != null && !TicketRules.IsFinished(status))
            {
                // Moved instead of worked out again, because the targets may have changed since.
                var days = today.DayNumber - waitedSince.Value.DayNumber;
                this.AutomaticDueDateFrom = this.AutomaticDueDateFrom.Value.AddDays(days);
                dueDate = dueDate?.AddDays(days);
            }
            if (targets == null) return dueDate;

            var isReopened = TicketRules.IsActive(status) && TicketRules.IsFinished(this.Status);
            if (!isReopened && priority == this.Priority) return dueDate;

            if (isReopened) this.AutomaticDueDateFrom = today;
            return targets.DueDateFor(priority, this.AutomaticDueDateFrom.Value, today);
        }

        private void TrackDueDate(FeedbackRevision revision, DateOnly? dueDate) =>
            TrackChangeIfDifferent(revision, TrackedField.DueDate, this.DueDate?.ToString("yyyy-MM-dd"), dueDate?.ToString("yyyy-MM-dd"));

        private void SetDescription(string description)
        {
            this.Description = description;
            this.DescriptionText = HtmlText.ToPlainText(description);
        }

        private void MarkChanged(FeedbackRevision revision)
        {
            RecordActivity(isShownToClient: revision.ChangedFields.Any(a => !TicketRules.AdminOnlyFields.Contains(a.FieldName)));
            this.Version++;
        }

        private void RecordActivity(bool isShownToClient)
        {
            this.ModifiedDate = DateTime.Now;
            if (isShownToClient) this.ClientUpdatedDate = this.ModifiedDate;
        }

        /// <summary>Call before changing a ticket with what the user was looking at, so newer changes are not undone.</summary>
        public void EnsureUnchangedSince(int version)
        {
            if (version != this.Version) throw new ConflictException();
        }

        /// <summary>The client user whose ticket it is.</summary>
        public int UserId { get; private set; }
        /// <summary>The admin who entered the ticket for the client user, if it was not entered by that user.</summary>
        public int? EnteredById { get; private set; }
        public int FeedbackTypeId { get; private set; }
        public int ApplicationId { get; private set; }
        public TicketPriority Priority { get; private set; }
        public TicketStatus Status { get; private set; } = TicketStatus.Open;
        public string Title { get; private set; }
        public string Description { get; private set; }
        /// <summary>The description without formatting, for searching. Null on older tickets until the application has started once.</summary>
        public string? DescriptionText { get; private set; }
        public int TicketId { get; set; }
        public DateTime CreatedDate { get; private set; }
        public bool IsDeleted { get; private set; }

        public int? AssignedToId { get; private set; }
        /// <summary>Set by an admin, or from the priority. Clients see it as the target date, but not how it changed.</summary>
        public DateOnly? DueDate { get; private set; }
        /// <summary>The day the ticket started waiting for the client. Null when it is not.</summary>
        public DateOnly? WaitingSince { get; private set; }
        /// <summary>The day the due date is counted from while it follows the priority. Null once it is set by hand.</summary>
        public DateOnly? AutomaticDueDateFrom { get; private set; }
        /// <summary>The due date people were last reminded of.</summary>
        public DateOnly? DueReminderFor { get; private set; }

        /// <summary>From 1 to 5. Null when the client did not rate the ticket.</summary>
        public int? SatisfactionScore { get; private set; }
        public string? SatisfactionComment { get; private set; }
        /// <summary>In UTC.</summary>
        public DateTime? RatedAt { get; private set; }

        /// <summary>The last change, comment, internal note or file.</summary>
        public DateTime ModifiedDate { get; private set; }
        /// <summary>
        /// The last of those that clients can see. Kept apart, so that they do not notice internal notes and changes of assignee.
        /// </summary>
        public DateTime ClientUpdatedDate { get; private set; }

        /// <summary>Goes up with every change to the fields above. Comments, files and links do not count.</summary>
        public int Version { get; private set; } = 1;
        public virtual UserDetail User { get; set; }
        public virtual UserDetail? EnteredBy { get; private set; }
        public virtual UserDetail? AssignedTo { get; private set; }
        public virtual FeedbackType FeedbackType { get; set; }
        public virtual List<Attachment> Attachments { get; set; } = new();
        public virtual List<FeedbackHistory> Histories { get; set; } = new();
        public virtual List<FeedbackRevision> Revisions { get; set; } = new();
        public virtual List<FeedbacksLink> SourceLinks { get; set; } = new();
        public virtual List<FeedbacksLink> TargetLinks { get; set; } = new();

        public virtual Application Application { get; set; }

        public void MarkDeleted()
        {
            this.IsDeleted = true;
        }

        /// <param name="isFromClient">A client's comment answers the team's question, so work on a waiting ticket goes on.</param>
        public void AddComment(string comment, int userId, bool isInternal = false, bool isFromClient = false)
        {
            this.Histories.Add(new FeedbackHistory(this.Id, userId, comment, DateTime.Now, isInternal));
            RecordActivity(isShownToClient: !isInternal);
            if (isFromClient && this.Status == TicketStatus.WaitingForClient)
                ChangeStatus(userId, TicketStatus.InProgress, targets: null, reason: null, isClient: true);
        }

        public void LinkFeedback(Feedback targetFeedback, int userId, FeedbackLinkType linkType)
        {
            if (targetFeedback.Id == this.Id)
                throw new InvalidStateTransitionException("Cannot link with itself");
            var targetFeedbackId = targetFeedback.Id;
            if (this.SourceLinks.Any(a => a.SourceFeedbackId == this.Id && a.TargetFeedbackId == targetFeedbackId))
                throw new DuplicateItemException("The feedbacks are already linked.");
            if (this.TargetLinks.Any(a => a.SourceFeedbackId == targetFeedbackId && a.TargetFeedbackId == this.Id))
                throw new DuplicateItemException("The feedbacks are already linked.");
            this.SourceLinks.Add(new FeedbacksLink(this.Id, targetFeedbackId, userId, linkType));

            var revision = new FeedbackRevision(this.Id, userId);
            TrackChangeIfDifferent(revision, TrackedField.LinkedTicket, null, $"#{targetFeedback.TicketId} ({linkType.ToString()})");

            if (revision.ChangedFields.Count > 0)
            {
                this.Revisions.Add(revision);
            }
        }

        public void RecordUnlinkFeedback(Feedback otherFeedback, int userId)
        {
            var otherFeedbackId = otherFeedback.Id;
            var revision = new FeedbackRevision(this.Id, userId);

            FeedbacksLink linkToRemove = this.SourceLinks
                .FirstOrDefault(l => l.TargetFeedbackId == otherFeedbackId);

            bool isOutgoing = true;

            if (linkToRemove == null)
            {
                linkToRemove = this.TargetLinks
                    .FirstOrDefault(l => l.SourceFeedbackId == otherFeedbackId);
                isOutgoing = false;
            }

            if (linkToRemove == null)
            {
                throw new ItemNotFoundException("Link does not exist");
            }

            var linkType = linkToRemove.LinkType;

            TrackChangeIfDifferent(
                revision,
                TrackedField.LinkedTicket,
                $"#{otherFeedback.TicketId} ({linkType.ToString()})",
                null
            );

            if (revision.ChangedFields.Count > 0)
            {
                this.Revisions.Add(revision);
            }
        }


        public void RecordAttachmentsAdded(IEnumerable<string> fileNames, int userId)
        {
            var revision = new FeedbackRevision(this.Id, userId);
            foreach (var fileName in fileNames) TrackChangeIfDifferent(revision, TrackedField.Attachment, null, fileName);
            this.Revisions.Add(revision);
            RecordActivity(isShownToClient: true);
        }

        public void RecordAttachmentRemoved(string fileName, int userId)
        {
            var revision = new FeedbackRevision(this.Id, userId);
            TrackChangeIfDifferent(revision, TrackedField.Attachment, fileName, null);
            this.Revisions.Add(revision);
            RecordActivity(isShownToClient: true);
        }

        private void TrackChangeIfDifferent(FeedbackRevision revision, TrackedField field, string? oldValue, string? newValue)
        {
            if (oldValue != newValue)
            {
                revision.ChangedFields.Add(new FeedbackChangedField(
                    field.ToString(),
                    oldValue,
                    newValue
                ));
            }
        }
    }
}
