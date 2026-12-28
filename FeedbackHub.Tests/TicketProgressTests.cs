using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class TicketProgressTests
    {
        private static readonly DateTime Raised = new(2026, 12, 1, 9, 0, 0);

        /// <summary>Writes the steps as "Open:done InProgress:now(1) Resolved", with the number of the change that reached each step.</summary>
        private static string Describe(params TicketStatus[] changes)
        {
            var start = new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc);
            var steps = TicketProgress.Build(changes.LastOrDefault(TicketStatus.Open), Raised, changes.Select((a, index) => (start.AddDays(index), (string?)a.ToString())));
            Assert.Equal(Raised.ToUniversalTime(), steps[0].ReachedAt);
            return string.Join(" ", steps.Select((a, index) => a.Status + (a.IsDone ? ":done" : a.IsCurrent ? ":now" : "")
                + (index > 0 && a.ReachedAt != null ? $"({(a.ReachedAt.Value - start).Days + 1})" : "")));
        }

        [Fact]
        public void New_ticket_has_everything_ahead() => Assert.Equal("Open:now InProgress Resolved Closed", Describe());

        [Fact]
        public void Finished_ticket_shows_when_each_step_was_reached() =>
            Assert.Equal("Open:done InProgress:done(1) Resolved:done(2) Closed:now(3)", Describe(TicketStatus.InProgress, TicketStatus.Resolved, TicketStatus.Closed));

        [Theory]
        [InlineData(TicketStatus.WaitingForClient)]
        [InlineData(TicketStatus.OnHold)]
        public void Paused_ticket_stays_at_in_progress_and_keeps_its_date(TicketStatus paused)
        {
            Assert.Equal("Open:done InProgress:now(1) Resolved Closed", Describe(TicketStatus.InProgress, paused));
            Assert.Equal("Open:done InProgress:now(1) Resolved Closed", Describe(TicketStatus.InProgress, paused, TicketStatus.InProgress));
            Assert.Equal("Open:done InProgress:now Resolved Closed", Describe(paused)); // work had not started
        }

        [Fact]
        public void Reopening_puts_the_later_steps_ahead_again()
        {
            Assert.Equal("Open:now InProgress Resolved Closed", Describe(TicketStatus.InProgress, TicketStatus.Resolved, TicketStatus.Open));
            Assert.Equal("Open:done InProgress:now(4) Resolved Closed", Describe(TicketStatus.InProgress, TicketStatus.Resolved, TicketStatus.Open, TicketStatus.InProgress));
        }

        [Fact]
        public void Skipped_steps_are_left_out()
        {
            Assert.Equal("Open:done Closed:now(1)", Describe(TicketStatus.Closed));
            Assert.Equal("Open:done Declined:now(1)", Describe(TicketStatus.Declined));
            Assert.Equal("Open:done InProgress:done(1) Declined:now(2)", Describe(TicketStatus.InProgress, TicketStatus.Declined));
        }
    }
}
