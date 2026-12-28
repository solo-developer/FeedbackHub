using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;

namespace FeedbackHub.Tests
{
    public class ConflictTests
    {
        [Fact]
        public void Saving_over_a_newer_change_is_refused()
        {
            var ticket = TestData.Ticket();
            var loaded = ticket.Version;
            ticket.EnsureUnchangedSince(loaded);

            ticket.UpdateStatus(1, TicketStatus.InProgress);

            Assert.Throws<ConflictException>(() => ticket.EnsureUnchangedSince(loaded));
            ticket.EnsureUnchangedSince(ticket.Version);
        }

        [Fact]
        public void Editing_changes_the_version_but_commenting_does_not()
        {
            var ticket = TestData.Ticket();
            ticket.UpdateByAdmin(1, ticket.FeedbackTypeId, TicketPriority.High, ticket.Title, ticket.Description, ticket.Status, null, null);
            var edited = ticket.Version;
            ticket.AddComment("Hello", 1);

            Assert.Equal(2, edited);
            ticket.RecordAttachmentsAdded(new[] { "a.png" }, 1);
            Assert.Equal(edited, ticket.Version);
        }
    }
}
