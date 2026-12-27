using FeedbackHub.Domain.Dto;

namespace FeedbackHub.Tests
{
    public class TicketViewerTests
    {
        private static readonly TicketViewer Client = new() { UserId = 1, ClientId = 10, Accesses = { new(10, 100), new(20, 300) } };

        // The in-memory rule and the database rule must agree.
        private static void AssertSees(TicketViewer viewer, int clientId, int applicationId, bool expected)
        {
            Assert.Equal(expected, viewer.CanView().Compile()(TestData.Ticket(clientId, applicationId)));
            Assert.Equal(expected, viewer.CanSee(clientId, applicationId));
        }

        [Theory]
        [InlineData(10, 100, true)]
        [InlineData(20, 100, false)] // another organization using the same application
        [InlineData(10, 200, false)] // own organization, application without access
        [InlineData(20, 300, false)] // a stray access row for another organization is ignored
        public void Client_sees_only_own_organization_and_applications(int clientId, int applicationId, bool expected) =>
            AssertSees(Client, clientId, applicationId, expected);

        [Fact]
        public void User_without_a_client_sees_nothing() =>
            AssertSees(new TicketViewer { UserId = 1, Accesses = { new(10, 100) } }, 10, 100, false);

        [Fact]
        public void Client_is_never_treated_as_seeing_everything() =>
            AssertSees(new TicketViewer { UserId = 1, ClientId = 10, CanViewAllTickets = true }, 20, 200, false);

        [Fact]
        public void Full_admin_sees_every_ticket() => AssertSees(TestData.AdminViewer(1, true), 20, 200, true);

        [Theory]
        [InlineData(10, 100, true)]
        [InlineData(10, 101, true)]
        [InlineData(20, 200, true)]
        [InlineData(10, 200, false)] // right client and right application, but not together
        [InlineData(30, 100, false)]
        public void Restricted_admin_sees_only_assigned_pairs(int clientId, int applicationId, bool expected) =>
            AssertSees(TestData.AdminViewer(1, false, new(10, 100), new(10, 101), new(20, 200)), clientId, applicationId, expected);

        [Fact]
        public void Restricted_admin_without_assignments_sees_nothing() => AssertSees(TestData.AdminViewer(1, false), 10, 100, false);

        [Fact]
        public void Client_can_raise_only_for_allowed_applications()
        {
            Assert.True(Client.CanRaiseFor(100));
            Assert.False(Client.CanRaiseFor(200));
            Assert.False(Client.CanRaiseFor(300));
        }
    }
}
