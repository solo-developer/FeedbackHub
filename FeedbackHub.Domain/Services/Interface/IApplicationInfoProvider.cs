namespace FeedbackHub.Domain.Services.Interface
{
    public interface IApplicationInfoProvider
    {
        /// <summary>The configured SiteUrl, else the address of the current request.</summary>
        Task<string> GetSiteUrl();

        /// <summary>
        /// Like <see cref="GetSiteUrl"/>, but null when only the request address is known (except in development).
        /// Whoever sends a request can fake its address, so it must not end up in emails they can trigger without signing in.
        /// </summary>
        Task<string?> GetTrustedSiteUrl();
        Task<string> GetLoginPageUrl();
    }
}
