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
            this.ModifiedDate = DateTime.Now;
        }

        /// <summary>
        /// A client may edit the details while the ticket is open, and may confirm or reopen it once resolved.
        /// </summary>
        public void UpdateByClient(int userId, int feedbackTypeId, TicketPriority priority, string title, string description, TicketStatus status)
        {
            var detailsChanged = feedbackTypeId != this.FeedbackTypeId || priority != this.Priority || title != this.Title || description != this.Description;
            if (detailsChanged && this.Status != TicketStatus.Open)
                throw new InvalidStateTransitionException("This ticket can no longer be edited because work on it has started. Please add a comment instead.");
            EnsureClientCanMoveTo(status);

            Update(userId, feedbackTypeId, priority, title, description, status, this.AssignedTo, this.DueDate);
        }

        public void UpdateByAdmin(int userId, int feedbackTypeId, TicketPriority priority, string title, string description, TicketStatus status, UserDetail? assignedTo, DateOnly? dueDate)
        {
            Update(userId, feedbackTypeId, priority, title, description, status, assignedTo, dueDate);
        }

        /// <summary>Changes only what admins manage. Returns false, leaving the ticket untouched, when it already is as asked.</summary>
        public bool UpdateWorkflow(int userId, TicketStatus status, UserDetail? assignedTo, DateOnly? dueDate)
        {
            if (status == this.Status && assignedTo?.Id == this.AssignedToId && dueDate == this.DueDate) return false;
            Update(userId, this.FeedbackTypeId, this.Priority, this.Title, this.Description, status, assignedTo, dueDate);
            return true;
        }

        public void UpdateStatusByClient(int userId, TicketStatus status)
        {
            EnsureClientCanMoveTo(status);
            UpdateStatus(userId, status);
        }

        private void EnsureClientCanMoveTo(TicketStatus status)
        {
            if (status != this.Status && !TicketRules.CanClientMove(this.Status, status))
                throw new InvalidStateTransitionException("You can only confirm or reopen a ticket once it is resolved.");
        }

        private static void EnsureDefined<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(value)) throw new InvalidValueException($"'{value}' is not a valid {(value is TicketPriority ? "priority" : "status")}.");
        }

        private void Update(int userId, int feedbackTypeId, TicketPriority priority, string title, string description, TicketStatus status, UserDetail? assignedTo, DateOnly? dueDate)
        {
            EnsureDefined(priority);
            EnsureDefined(status);

            var revision = new FeedbackRevision(this.Id, userId);

            TrackChangeIfDifferent(revision, TrackedField.FeedbackTypeId, this.FeedbackTypeId.ToString(), feedbackTypeId.ToString());
            TrackChangeIfDifferent(revision, TrackedField.Priority, this.Priority.ToString(), priority.ToString());
            TrackChangeIfDifferent(revision, TrackedField.Title, this.Title, title);
            TrackChangeIfDifferent(revision, TrackedField.Description, this.Description, description);
            TrackChangeIfDifferent(revision, TrackedField.Status, this.Status.ToString(), status.ToString());
            if (this.AssignedToId != assignedTo?.Id)
                TrackChangeIfDifferent(revision, TrackedField.AssignedTo, this.AssignedTo?.FullName, assignedTo?.FullName);
            TrackChangeIfDifferent(revision, TrackedField.DueDate, this.DueDate?.ToString("yyyy-MM-dd"), dueDate?.ToString("yyyy-MM-dd"));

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
            MarkChanged();
        }

        public void UpdateStatus(int userId, TicketStatus status)
        {
            EnsureDefined(status);
            var revision = new FeedbackRevision(this.Id, userId);
            TrackChangeIfDifferent(revision, TrackedField.Status, this.Status.ToString(), status.ToString());
            if (revision.ChangedFields.Count > 0)
            {
                this.Revisions.Add(revision);
            }
            this.Status = status;
            MarkChanged();
        }

        private void SetDescription(string description)
        {
            this.Description = description;
            this.DescriptionText = HtmlText.ToPlainText(description);
        }

        private void MarkChanged()
        {
            this.ModifiedDate = DateTime.Now;
            this.Version++;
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
        /// <summary>Set by hand by an admin. Not shown to clients.</summary>
        public DateOnly? DueDate { get; private set; }

        public DateTime ModifiedDate { get; private set; }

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

        public void AddComment(string comment, int userId, bool isInternal = false)
        {
            this.Histories.Add(new FeedbackHistory(this.Id, userId, comment, DateTime.Now, isInternal));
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
        }

        public void RecordAttachmentRemoved(string fileName, int userId)
        {
            var revision = new FeedbackRevision(this.Id, userId);
            TrackChangeIfDifferent(revision, TrackedField.Attachment, fileName, null);
            this.Revisions.Add(revision);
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
