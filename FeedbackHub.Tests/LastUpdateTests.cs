using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Tests
{
    public class LastUpdateTests
    {
        private static readonly DateTime LongAgo = new(2020, 1, 1);

        private static void AssertUpdates(bool forClient, Action<Feedback> change)
        {
            var ticket = TestData.Ticket(status: TicketStatus.InProgress);
            TestData.Set(ticket, nameof(Feedback.ModifiedDate), LongAgo);
            TestData.Set(ticket, nameof(Feedback.ClientUpdatedDate), LongAgo);

            change(ticket);

            Assert.NotEqual(LongAgo, ticket.ModifiedDate);
            Assert.Equal(forClient ? ticket.ModifiedDate : LongAgo, ticket.ClientUpdatedDate);
        }

        [Fact]
        public void Clients_do_not_notice_what_they_are_not_shown()
        {
            AssertUpdates(false, t => t.AddComment("Note", 7, isInternal: true));
            AssertUpdates(false, t => t.UpdateWorkflow(7, t.Status, TestData.Admin(7, "Ravi"), t.DueDate));
            AssertUpdates(false, t => t.UpdateWorkflow(7, t.Status, null, new DateOnly(2027, 1, 15)));
            AssertUpdates(false, t => t.UpdateByAdmin(7, t.FeedbackTypeId, t.Priority, t.Title, t.Description, t.Status, null, null)); // nothing changed
        }

        [Fact]
        public void Clients_notice_everything_else()
        {
            AssertUpdates(true, t => t.AddComment("Hello", 7));
            AssertUpdates(true, t => t.UpdateStatus(7, TicketStatus.Resolved));
            AssertUpdates(true, t => t.UpdateWorkflow(7, TicketStatus.Resolved, TestData.Admin(7, "Ravi"), t.DueDate));
            AssertUpdates(true, t => t.UpdateByAdmin(7, t.FeedbackTypeId, TicketPriority.High, t.Title, t.Description, t.Status, null, null));
            AssertUpdates(true, t => t.RecordAttachmentsAdded(new[] { "a.png" }, 1));
            AssertUpdates(true, t => t.RecordAttachmentRemoved("a.png", 1));
        }
    }
}
