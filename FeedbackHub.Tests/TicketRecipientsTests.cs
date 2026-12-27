using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Tests
{
    public class TicketRecipientsTests
    {
        private const int Full = 1, Given = 2, Elsewhere = 3;
        private static readonly TicketViewer[] Admins =
        {
            TestData.AdminViewer(Full, true),
            TestData.AdminViewer(Given, false, new ClientApplication(10, 100)),
            TestData.AdminViewer(Elsewhere, false, new ClientApplication(20, 100))
        };

        [Theory]
        [InlineData(10, null, Given)]       // admins given the client and application
        [InlineData(30, null, Full)]        // nobody given it: admins who can view all
        [InlineData(10, Full, Full)]        // the assignee only
        [InlineData(10, Elsewhere, Given)]  // the assignee lost access
        [InlineData(10, 99, Given)]         // the assignee left
        public void Client_activity_goes_to(int clientId, int? assigneeId, int expected) =>
            Assert.Equal(new[] { expected }, TicketRecipients.ForClientActivity(clientId, 100, assigneeId, Admins));

        [Fact]
        public void Assignee_is_told_unless_they_did_it_themselves()
        {
            Assert.Equal(new[] { Given }, TicketRecipients.ForAssignee(10, 100, Given, Full, Admins));
            Assert.Empty(TicketRecipients.ForAssignee(10, 100, Given, Given, Admins));
            Assert.Empty(TicketRecipients.ForAssignee(10, 100, null, Full, Admins));
        }
    }
}
