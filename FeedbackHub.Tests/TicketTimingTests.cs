using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class TicketTimingTests
    {
        private static readonly DateTime Raised = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

        /// <summary>Reads "InProgress@2 Resolved@5" as changes made that many hours after the ticket was raised.</summary>
        private static List<(DateTime, string?, string?)> Changes(string text)
        {
            var changes = new List<(DateTime, string?, string?)>();
            var status = "Open";
            foreach (var part in text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(a => a.Split('@')))
            {
                changes.Add((Raised.AddHours(int.Parse(part[1])), status, part[0]));
                status = part[0];
            }
            return changes;
        }

        [Theory]
        [InlineData("", null)]
        [InlineData("InProgress@2", null)]
        [InlineData("InProgress@2 Resolved@5", 5)]
        [InlineData("Resolved@5 Closed@9", 5)] // confirmed later
        [InlineData("Closed@3", 3)]
        [InlineData("Resolved@5 Open@6", null)] // reopened
        [InlineData("Resolved@5 Open@6 Resolved@8 Closed@9", 8)]
        [InlineData("Declined@4", null)]
        public void Finished_is_when_it_was_resolved_for_the_last_time(string changes, int? hours) =>
            Assert.Equal(hours == null ? null : Raised.AddHours(hours.Value), TicketTiming.FinishedAt(Changes(changes)));

        [Theory]
        [InlineData("InProgress@2 Resolved@5", 5)]
        [InlineData("InProgress@2 WaitingForClient@3 InProgress@7 Resolved@10", 6)]
        [InlineData("WaitingForClient@1 InProgress@2 WaitingForClient@4 InProgress@7 Resolved@10", 6)]
        [InlineData("WaitingForClient@4 Resolved@10", 4)] // finished without an answer
        [InlineData("InProgress@1 OnHold@2 InProgress@8 Resolved@10", 10)]
        public void Waiting_for_the_client_does_not_count(string text, int hours)
        {
            var changes = Changes(text);
            Assert.Equal(TimeSpan.FromHours(hours), TicketTiming.TimeToFinish(Raised, TicketTiming.FinishedAt(changes)!.Value, changes));
        }

        [Fact]
        public void Median_is_the_middle_value()
        {
            Assert.Null(TicketTiming.Median(Array.Empty<double>()));
            Assert.Equal(3, TicketTiming.Median(new double[] { 500, 1, 3 }));
            Assert.Equal(2.5, TicketTiming.Median(new double[] { 4, 1, 2, 3 }));
        }
    }
}
