using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class ResponseTargetTests
    {
        private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);
        private static readonly ResponseTargetsDto Targets = new() { Critical = 1, High = 3, Medium = 10 };

        /// <summary>A medium priority ticket raised some days ago, due 10 days after that.</summary>
        private static Feedback Ticket(int daysAgo = 0, TicketStatus status = TicketStatus.Open)
        {
            var ticket = TestData.Ticket(status: status);
            ticket.StartResponseTarget(Targets, Today.AddDays(-daysAgo));
            return ticket;
        }

        private static void Save(Feedback ticket, TicketPriority? priority = null, TicketStatus? status = null, DateOnly? dueDate = null, ResponseTargetsDto? targets = null, string? reason = null) =>
            ticket.UpdateByAdmin(7, 1, priority ?? ticket.Priority, ticket.Title, ticket.Description, status ?? ticket.Status, null, dueDate ?? ticket.DueDate, targets ?? Targets, reason);

        [Fact]
        public void New_tickets_are_due_by_their_priority()
        {
            Assert.Equal(Today.AddDays(10), Ticket().DueDate);
            var ticket = TestData.Ticket();
            ticket.StartResponseTarget(new ResponseTargetsDto(), Today);
            Assert.Null(ticket.DueDate);
        }

        [Fact]
        public void The_due_date_follows_the_priority()
        {
            var ticket = Ticket(daysAgo: 2);
            Save(ticket, TicketPriority.High);
            Assert.Equal(Today.AddDays(1), ticket.DueDate); // still counted from the day it was raised
            Assert.Equal(new[] { "Priority", "DueDate" }, Assert.Single(ticket.Revisions).ChangedFields.Select(a => a.FieldName));

            Save(ticket, TicketPriority.Low);
            Assert.Null(ticket.DueDate);
            Save(ticket, TicketPriority.Medium);
            Assert.Equal(Today.AddDays(8), ticket.DueDate);
        }

        [Fact]
        public void A_higher_priority_does_not_make_an_old_ticket_overdue()
        {
            var ticket = Ticket(daysAgo: 5);
            Save(ticket, TicketPriority.Critical);
            Assert.Equal(Today, ticket.DueDate);
        }

        [Fact]
        public void A_date_set_by_hand_is_left_alone()
        {
            var ticket = Ticket();
            Save(ticket, TicketPriority.High, dueDate: Today.AddDays(20));
            Assert.Equal(Today.AddDays(20), ticket.DueDate);
            Save(ticket, TicketPriority.Critical);
            Save(ticket, status: TicketStatus.Resolved);
            ticket.UpdateStatus(7, TicketStatus.Open, Targets);
            Assert.Equal(Today.AddDays(20), ticket.DueDate);
        }

        [Theory]
        [InlineData(TicketStatus.Resolved, true)]
        [InlineData(TicketStatus.Closed, true)]
        [InlineData(TicketStatus.Declined, true)]
        [InlineData(TicketStatus.OnHold, false)]
        [InlineData(TicketStatus.InProgress, false)]
        public void Reopening_a_finished_ticket_starts_again(TicketStatus from, bool startsAgain)
        {
            var viaStatus = Ticket(daysAgo: 30, status: from);
            viaStatus.UpdateStatus(7, TicketStatus.Open, Targets);
            var viaUpdate = Ticket(daysAgo: 30, status: from);
            Save(viaUpdate, status: TicketStatus.Open);

            var expected = Today.AddDays(startsAgain ? 10 : -20);
            Assert.Equal((expected, expected), (viaStatus.DueDate, viaUpdate.DueDate));
        }

        /// <summary>Makes a ticket that has been waiting for the client for some days.</summary>
        private static Feedback WaitingTicket(int days, DateOnly? dueDateByHand = null)
        {
            var ticket = Ticket(daysAgo: 8, status: TicketStatus.InProgress);
            if (dueDateByHand != null) Save(ticket, dueDate: dueDateByHand);
            ticket.UpdateStatus(7, TicketStatus.WaitingForClient, Targets, "Which browser?");
            Assert.Equal(Today, ticket.WaitingSince);
            TestData.Set(ticket, nameof(Feedback.WaitingSince), (DateOnly?)Today.AddDays(-days));
            return ticket;
        }

        [Fact]
        public void Days_spent_waiting_for_the_client_do_not_count()
        {
            // Due in 2 days, and waited 5.
            var viaComment = WaitingTicket(5);
            viaComment.AddComment("Safari", 1, isFromClient: true);
            var viaStatus = WaitingTicket(5);
            // The new target must not be used: only the days waited are added.
            viaStatus.UpdateStatus(7, TicketStatus.InProgress, new ResponseTargetsDto { Medium = 1 });
            var viaUpdate = WaitingTicket(5);
            Save(viaUpdate, status: TicketStatus.OnHold, reason: "Later");

            foreach (var ticket in new[] { viaComment, viaStatus, viaUpdate })
            {
                Assert.Equal(Today.AddDays(7), ticket.DueDate);
                Assert.Null(ticket.WaitingSince);
            }
        }

        [Fact]
        public void Waiting_leaves_a_date_set_by_hand_alone()
        {
            var ticket = WaitingTicket(5, dueDateByHand: Today.AddDays(3));
            ticket.AddComment("Safari", 1, isFromClient: true);
            Assert.Equal(Today.AddDays(3), ticket.DueDate);
        }

        [Fact]
        public void Editing_a_waiting_ticket_does_not_restart_the_wait()
        {
            var ticket = WaitingTicket(5);
            Save(ticket, TicketPriority.High);
            Assert.Equal(Today.AddDays(-5), ticket.WaitingSince);
        }

        [Fact]
        public void New_targets_do_not_change_tickets_by_themselves()
        {
            var ticket = Ticket();
            Save(ticket, status: TicketStatus.InProgress, targets: new ResponseTargetsDto { Medium = 2 });
            Assert.Equal(Today.AddDays(10), ticket.DueDate);
        }

        [Fact]
        public void Tickets_from_before_targets_existed_are_left_alone()
        {
            var ticket = TestData.Ticket();
            Save(ticket, TicketPriority.Critical);
            Assert.Null(ticket.DueDate);
        }

        [Theory]
        [InlineData(-1, TicketStatus.Open, false)]
        [InlineData(0, TicketStatus.Open, true)]
        [InlineData(1, TicketStatus.InProgress, true)]
        [InlineData(2, TicketStatus.Open, false)]
        [InlineData(0, TicketStatus.Resolved, false)]
        [InlineData(0, TicketStatus.OnHold, false)]
        [InlineData(null, TicketStatus.Open, false)]
        public void Due_soon_is_today_or_tomorrow(int? inDays, TicketStatus status, bool expected)
        {
            DateOnly? dueDate = inDays == null ? null : Today.AddDays(inDays.Value);
            Assert.Equal(expected, TicketRules.IsDueSoon(status, dueDate, Today));
            Assert.Equal(expected, TicketRules.DueSoonOn(Today).Compile()(TestData.Ticket(status: status, dueDate: dueDate)));
        }
    }
}
