using FeedbackHub.Domain.Enums;
using MailKit.Security;

namespace FeedbackHub.Domain.Helpers
{
    public static class EmailSecurity
    {
        /// <summary>How to connect to the mail server. Never falls back to a less secure way than the one chosen.</summary>
        public static SecureSocketOptions For(EmailEncryptionMethod method) => method switch
        {
            EmailEncryptionMethod.None => SecureSocketOptions.None,
            EmailEncryptionMethod.SSL => SecureSocketOptions.SslOnConnect,
            EmailEncryptionMethod.TLS => SecureSocketOptions.StartTls,
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
        };
    }
}
