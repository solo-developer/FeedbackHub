using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Helpers;
using MailKit.Security;

namespace FeedbackHub.Tests
{
    public class EmailSecurityTests
    {
        [Theory]
        [InlineData(EmailEncryptionMethod.None, SecureSocketOptions.None)]
        [InlineData(EmailEncryptionMethod.SSL, SecureSocketOptions.SslOnConnect)]
        [InlineData(EmailEncryptionMethod.TLS, SecureSocketOptions.StartTls)]
        public void The_chosen_encryption_is_used(EmailEncryptionMethod method, SecureSocketOptions expected) =>
            Assert.Equal(expected, EmailSecurity.For(method));
    }
}
