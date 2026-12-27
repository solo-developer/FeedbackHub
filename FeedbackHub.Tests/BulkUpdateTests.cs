using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Tests
{
    public class BulkUpdateTests
    {
        private static readonly DateOnly DueDate = new(2027, 1, 15);

        [Fact]
        public void Records_only_what_changed()
        {
            var ticket = TestData.Ticket();
            Assert.True(ticket.UpdateWorkflow(7, TicketStatus.InProgress, TestData.Admin(7, "Ravi"), DueDate));

            Assert.Equal((TicketStatus.InProgress, (int?)7, (DateOnly?)DueDate, 2), (ticket.Status, ticket.AssignedToId, ticket.DueDate, ticket.Version));
            Assert.Equal(new[] { "Status", "AssignedTo", "DueDate" }, Assert.Single(ticket.Revisions).ChangedFields.Select(a => a.FieldName));
        }

        [Fact]
        public void A_ticket_that_already_is_as_asked_is_left_alone()
        {
            var ticket = TestData.Ticket(status: TicketStatus.Closed, dueDate: DueDate);
            var modified = ticket.ModifiedDate;

            Assert.False(ticket.UpdateWorkflow(7, TicketStatus.Closed, null, DueDate));
            Assert.Equal((1, modified, 0), (ticket.Version, ticket.ModifiedDate, ticket.Revisions.Count));
        }
    }
}
