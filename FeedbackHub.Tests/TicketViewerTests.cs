using FeedbackHub.Domain.Dto;

namespace FeedbackHub.Tests
{
    public class TicketViewerTests
    {
        private static readonly TicketViewer Client = new() { UserId = 1, ClientId = 10, ApplicationIds = { 100 } };

        [Theory]
        [InlineData(10, 100, true)]
        [InlineData(20, 100, false)] // another organization using the same application
        [InlineData(10, 200, false)] // own organization, application without access
        public void Client_sees_only_own_organization_and_applications(int clientId, int applicationId, bool expected)
        {
            Assert.Equal(expected, Client.CanView().Compile()(TestData.Ticket(clientId, applicationId)));
        }

        [Fact]
        public void User_without_a_client_sees_nothing()
        {
            var viewer = new TicketViewer { UserId = 1, ApplicationIds = { 100 } };
            Assert.False(viewer.CanView().Compile()(TestData.Ticket(10, 100)));
        }

        [Fact]
        public void Admin_sees_every_ticket()
        {
            Assert.True(new TicketViewer { UserId = 1, IsAdmin = true }.CanView().Compile()(TestData.Ticket(20, 200)));
        }

        [Fact]
        public void Client_can_raise_only_for_allowed_applications()
        {
            Assert.True(Client.CanRaiseFor(100));
            Assert.False(Client.CanRaiseFor(200));
        }
    }
}
