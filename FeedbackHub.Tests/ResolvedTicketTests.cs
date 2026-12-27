using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class ResolvedTicketTests
    {
        private static readonly Func<FeedbackRevision, bool> ResolvesTicket = TicketRules.ResolvesTicket.Compile();

        [Theory]
        [InlineData("Status", "Open", "Resolved", true)]
        [InlineData("Status", "InProgress", "Closed", true)]
        [InlineData("Status", "Resolved", "Closed", false)]
        [InlineData("Status", "Closed", "Resolved", false)]
        [InlineData("Status", "Resolved", "Open", false)]
        [InlineData("Title", "Open", "Resolved", false)]
        public void Counts_only_changes_that_finish_a_ticket(string field, string oldValue, string newValue, bool expected)
        {
            var revision = new FeedbackRevision(1, 1);
            revision.ChangedFields.Add(new FeedbackChangedField(field, oldValue, newValue));

            Assert.Equal(expected, ResolvesTicket(revision));
        }
    }
}
