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

        public static IEnumerable<object[]> EveryMove() =>
            from a in Enum.GetValues<TicketStatus>() from b in Enum.GetValues<TicketStatus>() where a != b select new object[] { a, b };

        [Theory]
        [MemberData(nameof(EveryMove))]
        public void The_team_explains_why_a_ticket_stops_however_it_is_changed(TicketStatus from, TicketStatus to)
        {
            var needsReason = to is TicketStatus.WaitingForClient or TicketStatus.OnHold or TicketStatus.Declined;
            var ways = new Action<Feedback, string?>[]
            {
                (t, reason) => t.UpdateStatus(7, to, reason: reason),
                (t, reason) => t.UpdateWorkflow(7, to, null, null, reason: reason),
                (t, reason) => t.UpdateByAdmin(7, t.FeedbackTypeId, t.Priority, t.Title, t.Description, to, null, null, reason: reason)
            };

            foreach (var change in ways)
            {
                foreach (var missing in new[] { null, "  " })
                {
                    var ticket = TestData.Ticket(status: from);
                    if (needsReason) Assert.Throws<InvalidValueException>(() => change(ticket, missing));
                    else change(ticket, missing);
                    Assert.Equal(needsReason ? from : to, ticket.Status);
                }

                var explained = TestData.Ticket(status: from);
                change(explained, " Because ");
                Assert.Equal("Because", Assert.Single(explained.Revisions).Reason);
            }
        }

        [Fact]
        public void A_client_explains_why_a_ticket_is_reopened_but_not_why_it_is_done()
        {
            var ticket = TestData.Ticket(status: TicketStatus.Resolved);
            Assert.Throws<InvalidValueException>(() => ticket.UpdateStatusByClient(1, TicketStatus.Open));
            Assert.Throws<InvalidValueException>(() => ticket.UpdateByClient(1, ticket.FeedbackTypeId, ticket.Priority, ticket.Title, ticket.Description, TicketStatus.Open));
            Assert.Empty(ticket.Revisions);

            ticket.UpdateStatusByClient(1, TicketStatus.Closed);
            Assert.Equal(TicketStatus.Closed, ticket.Status);
        }

        [Fact]
        public void A_reason_is_kept_only_with_a_change_of_status_and_has_a_limit()
        {
            var ticket = TestData.Ticket();
            ticket.UpdateByAdmin(7, ticket.FeedbackTypeId, ticket.Priority, "New", ticket.Description, ticket.Status, null, null, reason: "Because");
            Assert.Null(Assert.Single(ticket.Revisions).Reason);
            Assert.Throws<InvalidValueException>(() => ticket.UpdateStatus(7, TicketStatus.OnHold, reason: new string('a', FeedbackRevision.MaxReasonLength + 1)));
        }

        [Theory]
        [InlineData(TicketStatus.WaitingForClient, false, true, TicketStatus.InProgress)]
        [InlineData(TicketStatus.WaitingForClient, false, false, TicketStatus.WaitingForClient)] // from the team
        [InlineData(TicketStatus.WaitingForClient, true, false, TicketStatus.WaitingForClient)] // an internal note
        [InlineData(TicketStatus.OnHold, false, true, TicketStatus.OnHold)]
        [InlineData(TicketStatus.Resolved, false, true, TicketStatus.Resolved)]
        public void Only_a_reply_from_the_client_ends_the_waiting(TicketStatus status, bool isInternal, bool isFromClient, TicketStatus expected)
        {
            var ticket = TestData.Ticket(status: status);
            ticket.AddComment("Safari", 1, isInternal, isFromClient);

            Assert.Equal(expected, ticket.Status);
            Assert.Equal(expected == status ? 0 : 1, ticket.Revisions.Count);
            Assert.Single(ticket.Histories);
        }

        [Fact]
        public void Unknown_priority_is_refused() =>
            Assert.Throws<InvalidValueException>(() => AdminSave(TestData.Ticket(), priority: (TicketPriority)9));
    }
}
