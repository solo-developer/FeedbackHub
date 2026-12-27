namespace FeedbackHub.Domain.Enums
{
    public enum TemplateType
    {
        RegistrationRequestAccepted=1,
        PasswordReset=2, // No longer sent: it contained the password. Kept because older databases still hold the template.
        AccountCreated=3,
        FeedbackCommentAdded = 4,
        FeedbackStatusChanged = 5,
        TicketTeamAlert = 6,
        PasswordResetLink = 7,
    }
}
