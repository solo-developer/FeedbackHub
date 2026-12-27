namespace FeedbackHub.Domain
{
    public class Constants
    {
        public const string CLIENT_ROLE = "application_client";
        public const string ADMIN_ROLE = "superadmin";

        public const string EMAIL_SETTING_GROUP = "EmailSettings";
        public const string EMAIL_HOST_SETTINGS_KEY = "EmailHost";
        public const string EMAIL_PORT_SETTINGS_KEY = "EmailPort";
        public const string EMAIL_ENCRYPTION_METHOD_SETTINGS_KEY = "EmailEncryptionMethod";
        public const string EMAIL_USERNAME_SETTINGS_KEY = "EmailUsername";
        public const string EMAIL_PASSWORD_SETTINGS_KEY = "EmailPassword";
        public const string EMAIL_SENDER_SETTINGS_KEY = "SenderEmail";

        public const string RESPONSE_TARGET_GROUP = "ResponseTargets";

        public const string USER_AVATAR_FOLDER = "Avatars";
        public const string FEEDBACK_ATTACHMENTS_FOLDERS = "feedbacks";

        public const string TOKEN_PROVIDER = "JWT";
        public const string REFRESH_TOKEN_NAME = "RefreshToken";

        public const int MAX_FAILED_LOGINS = 5;
        public const int LOGIN_PAUSE_MINUTES = 15;
        public const int PASSWORD_RESET_LINK_HOURS = 1;

    }
}
