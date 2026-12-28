using FeedbackHub.Domain.Dto.Feedback;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;

namespace FeedbackHub.Tests
{
    public class SatisfactionTests
    {
        private static void Confirm(Feedback ticket, int score, string? comment = null) =>
            ticket.UpdateStatusByClient(1, TicketStatus.Closed, satisfaction: new SatisfactionDto { Score = score, Comment = comment });

        [Fact]
        public void A_client_can_rate_a_ticket_when_confirming_it()
        {
            var ticket = TestData.Ticket(status: TicketStatus.Resolved);
            Confirm(ticket, 4, " Quick fix ");

            Assert.Equal((TicketStatus.Closed, 4, "Quick fix"), (ticket.Status, ticket.SatisfactionScore, ticket.SatisfactionComment));
            var revision = Assert.Single(ticket.Revisions);
            Assert.Equal(revision.ChangedAt, ticket.RatedAt);
            Assert.Equal("Quick fix", revision.Reason);
            Assert.Equal(new[] { ("Status", "Closed"), ("Satisfaction", "4") }, revision.ChangedFields.Select(a => (a.FieldName, a.NewValue!)));
        }

        [Fact]
        public void Rating_is_not_required()
        {
            var ticket = TestData.Ticket(status: TicketStatus.Resolved);
            ticket.UpdateStatusByClient(1, TicketStatus.Closed);
            Assert.Equal(TicketStatus.Closed, ticket.Status);
            Assert.Null(ticket.SatisfactionScore);
            Assert.Null(ticket.RatedAt);
        }

        [Theory]
        [InlineData(TicketStatus.Resolved, TicketStatus.Open)]
        [InlineData(TicketStatus.Resolved, TicketStatus.Resolved)]
        [InlineData(TicketStatus.Closed, TicketStatus.Closed)]
        [InlineData(TicketStatus.InProgress, TicketStatus.InProgress)]
        public void A_ticket_is_rated_only_when_it_is_confirmed(TicketStatus from, TicketStatus to)
        {
            var ticket = TestData.Ticket(status: from);
            Assert.Throws<InvalidStateTransitionException>(() => ticket.UpdateStatusByClient(1, to, reason: "Because", satisfaction: new SatisfactionDto { Score = 5 }));
            Assert.Equal(from, ticket.Status);
            Assert.Null(ticket.SatisfactionScore);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(6, 0)]
        [InlineData(-1, 0)]
        [InlineData(5, FeedbackRevision.MaxReasonLength + 1)]
        public void A_wrong_score_or_a_long_comment_changes_nothing(int score, int commentLength)
        {
            var ticket = TestData.Ticket(status: TicketStatus.Resolved);
            Assert.Throws<InvalidValueException>(() => Confirm(ticket, score, new string('a', commentLength)));
            Assert.Equal(TicketStatus.Resolved, ticket.Status);
            Assert.Empty(ticket.Revisions);
        }

        [Fact]
        public void A_later_rating_replaces_the_first_and_the_history_keeps_both()
        {
            var ticket = TestData.Ticket(status: TicketStatus.Resolved);
            Confirm(ticket, 2, "Slow");
            ticket.UpdateStatus(7, TicketStatus.Open);
            ticket.UpdateStatus(7, TicketStatus.Resolved);
            Assert.Equal(2, ticket.SatisfactionScore);

            Confirm(ticket, 5);
            Assert.Equal((5, null), (ticket.SatisfactionScore, ticket.SatisfactionComment));
            Assert.Equal(new[] { "2", "5" }, ticket.Revisions.SelectMany(a => a.ChangedFields).Where(a => a.FieldName == "Satisfaction").Select(a => a.NewValue));
        }
    }
}
