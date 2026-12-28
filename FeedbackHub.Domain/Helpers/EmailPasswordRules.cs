using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Exceptions;

namespace FeedbackHub.Domain.Helpers
{
    public static class EmailPasswordRules
    {
        /// <summary>
        /// The password to save: the one entered, or the saved one when none is entered. That one is only kept for the
        /// same server and username, so that nobody can have it sent to a server of their own.
        /// </summary>
        public static string PasswordToSave(EmailSettingDto entered, EmailSettingDto saved)
        {
            if (!string.IsNullOrEmpty(entered.Password)) return entered.Password;
            if (string.IsNullOrEmpty(saved.Password)) throw new InvalidValueException("Enter the password.");
            if (!string.Equals(entered.Host, saved.Host, StringComparison.OrdinalIgnoreCase) || entered.Port != saved.Port || entered.Username != saved.Username)
                throw new InvalidValueException("Enter the password again, because the server, port or username has changed.");
            return saved.Password;
        }
    }
}
