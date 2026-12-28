namespace FeedbackHub.Domain.Entities
{
    /// <summary>A browser or device where a user is logged in. It ends when it is not used for some days.</summary>
    public class UserSession : BaseEntity
    {
        protected UserSession() { }

        public UserSession(int appUserId, string tokenHash, DateTime expiresAt)
        {
            this.AppUserId = appUserId;
            this.TokenHash = tokenHash;
            this.ExpiresAt = expiresAt;
        }

        public int AppUserId { get; private set; }
        /// <summary>Only a hash of the refresh token is stored, so a database leak does not expose usable tokens.</summary>
        public string TokenHash { get; private set; }
        /// <summary>In UTC.</summary>
        public DateTime ExpiresAt { get; private set; }

        public virtual ApplicationUser User { get; private set; }
    }
}
