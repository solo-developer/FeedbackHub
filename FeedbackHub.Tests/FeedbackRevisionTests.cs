using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;

namespace FeedbackHub.Tests
{
    public class FeedbackRevisionTests
    {
        private static void AdminSave(Feedback t, UserDetail? assignee = null, DateOnly? due = null, TicketPriority? priority = null) =>
            t.UpdateByAdmin(1, t.FeedbackTypeId, priority ?? t.Priority, t.Title, t.Description, t.Status, assignee, due);

        [Fact]
        public void Description_edit_is_saved_and_recorded()
        {
            var ticket = TestData.Ticket();
            ticket.UpdateByClient(1, ticket.FeedbackTypeId, ticket.Priority, ticket.Title, "New text", ticket.Status);

            Assert.Equal("New text", ticket.Description);
            var change = Assert.Single(Assert.Single(ticket.Revisions).ChangedFields);
            Assert.Equal(nameof(TrackedField.Description), change.FieldName);
        }

        [Fact]
        public void Saving_without_changes_records_nothing()
        {
            var ticket = TestData.Ticket();
            AdminSave(ticket);
            Assert.Empty(ticket.Revisions);
        }

        [Fact]
        public void Assignee_and_due_date_are_recorded_when_set_and_cleared()
        {
            var ticket = TestData.Ticket();
            AdminSave(ticket, TestData.Admin(7, "Asha"), new DateOnly(2027, 1, 5));
            Assert.Equal(7, ticket.AssignedToId);
            AdminSave(ticket);
            Assert.Null(ticket.AssignedToId);

            var changes = ticket.Revisions.SelectMany(a => a.ChangedFields).Select(a => (a.FieldName, a.OldValue, a.NewValue)).ToArray();
            Assert.Equal(new (string, string?, string?)[]
            {
                ("AssignedTo", null, "Asha"), ("DueDate", null, "2027-01-05"),
                ("AssignedTo", "Asha", null), ("DueDate", "2027-01-05", null)
            }, changes);
        }

        [Fact]
        public void Client_save_keeps_the_assignee_and_due_date()
        {
            var ticket = TestData.Ticket();
            AdminSave(ticket, TestData.Admin(7, "Asha"), new DateOnly(2027, 1, 5));
            ticket.UpdateByClient(1, ticket.FeedbackTypeId, ticket.Priority, "Other", ticket.Description, ticket.Status);
            Assert.Equal(7, ticket.AssignedToId);
            Assert.Equal(new DateOnly(2027, 1, 5), ticket.DueDate);
        }

        [Fact]
        public void Unknown_priority_is_refused() =>
            Assert.Throws<InvalidValueException>(() => AdminSave(TestData.Ticket(), priority: (TicketPriority)9));
    }
}
