using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using System.Linq.Expressions;

namespace FeedbackHub.Domain.Helpers
{
    public static class TicketRules
    {
        public static readonly string[] AdminOnlyFields = { nameof(TrackedField.AssignedTo), nameof(TrackedField.DueDate) };

        /// <summary>Still being worked on, so it can be overdue.</summary>
        public static bool IsActive(TicketStatus status) => status == TicketStatus.Open || status == TicketStatus.InProgress;

        public static bool IsOverdue(TicketStatus status, DateOnly? dueDate, DateOnly today) =>
            dueDate < today && IsActive(status);

        /// <summary>Same rule as <see cref="IsOverdue"/>, in a form the database can run.</summary>
        public static Expression<Func<Feedback, bool>> OverdueOn(DateOnly today) =>
            a => a.DueDate != null && a.DueDate < today && (a.Status == TicketStatus.Open || a.Status == TicketStatus.InProgress);

        /// <summary>
        /// A change that finishes a ticket. Closing a ticket that is already resolved is not counted again.
        /// </summary>
        public static readonly Expression<Func<FeedbackRevision, bool>> ResolvesTicket =
            a => a.ChangedFields.Any(b => b.FieldName == nameof(TrackedField.Status)
                && (b.NewValue == nameof(TicketStatus.Resolved) || b.NewValue == nameof(TicketStatus.Closed))
                && b.OldValue != nameof(TicketStatus.Resolved) && b.OldValue != nameof(TicketStatus.Closed));

        /// <summary>What a client may do to a ticket's status: confirm that a resolved ticket is done, or reopen it.</summary>
        public static bool CanClientMove(TicketStatus from, TicketStatus to) =>
            from == TicketStatus.Resolved && (to == TicketStatus.Closed || to == TicketStatus.Open);
    }
}
