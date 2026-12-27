using FeedbackHub.Domain.Services.Interface;

namespace FeedbackHub.Server.Services
{
    public class ApplicationInfoProvider : IApplicationInfoProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _environment;
        private readonly string? _configuredUrl;

        public ApplicationInfoProvider(IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IWebHostEnvironment environment)
        {
            _httpContextAccessor = httpContextAccessor;
            _environment = environment;
            _configuredUrl = configuration["SiteUrl"]?.TrimEnd('/');
        }

        public async Task<string> GetLoginPageUrl()
        {
            var siteUrl = await GetSiteUrl();
            return siteUrl == string.Empty ? string.Empty : $"{siteUrl}/login";
        }

        public Task<string> GetSiteUrl()
        {
            if (!string.IsNullOrEmpty(_configuredUrl)) return Task.FromResult(_configuredUrl);

            var request = _httpContextAccessor.HttpContext?.Request;
            return Task.FromResult(request == null ? string.Empty : $"{request.Scheme}://{request.Host}");
        }

        public async Task<string?> GetTrustedSiteUrl() =>
            string.IsNullOrEmpty(_configuredUrl) && !_environment.IsDevelopment() ? null : await GetSiteUrl();
    }
}
