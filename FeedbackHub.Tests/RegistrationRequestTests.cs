using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.ValueObjects;

namespace FeedbackHub.Tests
{
    public class RegistrationRequestTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("  ")]
        public void A_company_is_needed(string? companyName) =>
            Assert.Throws<InvalidValueException>(() => new RegistrationRequest(null!, Email.Create("a@example.com"), companyName!, "Ann"));

        [Fact]
        public void The_company_cannot_be_longer_than_the_database_allows() =>
            Assert.Throws<InvalidValueException>(() => new RegistrationRequest(null!, Email.Create("a@example.com"), new string('a', RegistrationRequest.MaxCompanyNameLength + 1), "Ann"));

        [Fact]
        public void Accepting_sets_the_client_the_admin_chose()
        {
            var request = TestData.New<RegistrationRequest>();

            request.AcceptRegistration(TestData.Admin(5, "Ann"), clientId: 12);

            Assert.Equal(12, request.ClientId);
            Assert.Equal(5, request.ConvertedUserId);
        }
    }
}
