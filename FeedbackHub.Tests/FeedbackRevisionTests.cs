using FeedbackHub.Domain.Enums;

namespace FeedbackHub.Tests
{
    public class FeedbackRevisionTests
    {
        [Fact]
        public void Description_edit_is_saved_and_recorded()
        {
            var ticket = TestData.Ticket(10, 100);
            ticket.UpdateFeedback(1, ticket.FeedbackTypeId, ticket.Priority, ticket.Title, "New text", ticket.Status);

            Assert.Equal("New text", ticket.Description);
            var change = Assert.Single(Assert.Single(ticket.Revisions).ChangedFields);
            Assert.Equal(nameof(TrackedField.Description), change.FieldName);
        }

        [Fact]
        public void Saving_without_changes_records_nothing()
        {
            var ticket = TestData.Ticket(10, 100);
            ticket.UpdateFeedback(1, ticket.FeedbackTypeId, ticket.Priority, ticket.Title, ticket.Description, ticket.Status);
            Assert.Empty(ticket.Revisions);
        }
    }
}
