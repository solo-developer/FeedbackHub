using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class ClientLimitTests
    {
        public static IEnumerable<object[]> EveryMove() =>
            from a in Enum.GetValues<TicketStatus>() from b in Enum.GetValues<TicketStatus>() where a != b select new object[] { a, b };

        [Theory]
        [MemberData(nameof(EveryMove))]
        public void Client_can_only_confirm_or_reopen_a_resolved_ticket(TicketStatus from, TicketStatus to)
        {
            var allowed = from == TicketStatus.Resolved && (to == TicketStatus.Closed || to == TicketStatus.Open);

            // Both the status and the update endpoint must apply the limit.
            var viaStatus = TestData.Ticket(status: from);
            var viaUpdate = TestData.Ticket(status: from);
            var actions = new Action[]
            {
                () => viaStatus.UpdateStatusByClient(1, to, reason: "Because"),
                () => viaUpdate.UpdateByClient(1, viaUpdate.FeedbackTypeId, viaUpdate.Priority, viaUpdate.Title, viaUpdate.Description, to, reason: "Because")
            };

            foreach (var act in actions)
            {
                if (allowed) act();
                else Assert.Throws<InvalidStateTransitionException>(act);
            }
            Assert.Equal(allowed ? to : from, viaStatus.Status);
            Assert.Equal(allowed ? to : from, viaUpdate.Status);
        }

        [Theory]
        [InlineData(TicketStatus.Open, true)]
        [InlineData(TicketStatus.InProgress, false)]
        [InlineData(TicketStatus.OnHold, false)]
        [InlineData(TicketStatus.WaitingForClient, false)]
        [InlineData(TicketStatus.Resolved, false)]
        [InlineData(TicketStatus.Closed, false)]
        [InlineData(TicketStatus.Declined, false)]
        public void Client_can_edit_details_only_while_open(TicketStatus status, bool allowed)
        {
            var ticket = TestData.Ticket(status: status);
            Action edit = () => ticket.UpdateByClient(1, ticket.FeedbackTypeId, TicketPriority.High, "New", ticket.Description, status);

            if (allowed) edit();
            else Assert.Throws<InvalidStateTransitionException>(edit);
            Assert.Equal(allowed ? "New" : "Title", ticket.Title);
        }

        [Fact]
        public void Overdue_needs_a_past_date_and_an_active_status()
        {
            var today = new DateOnly(2027, 1, 10);
            var inDatabase = TicketRules.OverdueOn(today).Compile();
            foreach (var status in Enum.GetValues<TicketStatus>())
            {
                var active = status is TicketStatus.Open or TicketStatus.InProgress;
                foreach (var (due, expected) in new (DateOnly?, bool)[] { (null, false), (today.AddDays(-1), active), (today, false), (today.AddDays(1), false) })
                {
                    Assert.Equal(expected, TicketRules.IsOverdue(status, due, today));
                    Assert.Equal(expected, inDatabase(TestData.Ticket(status: status, dueDate: due)));
                }
            }
        }
    }
}
