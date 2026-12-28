using FeedbackHub.Domain.Dto;
using FeedbackHub.Domain.Dto.User;
using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Enums;
using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Domain.Templating;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace FeedbackHub.Domain.Services.Implementations
{
    public class PasswordResetService : IPasswordResetService
    {
        private static readonly TimeSpan TimeBetweenEmails = TimeSpan.FromMinutes(1);

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IBaseRepository<UserDetail> _userRepo;
        private readonly IUserService _userService;
        private readonly IUserSessionRepository _sessionRepo;
        private readonly IApplicationInfoProvider _applicationInfoProvider;
        private readonly IEmailContentComposer _emailContentComposer;
        private readonly IEmailSenderService _emailSenderService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<PasswordResetService> _logger;

        public PasswordResetService(UserManager<ApplicationUser> userManager, IBaseRepository<UserDetail> userRepo, IUserService userService, IUserSessionRepository sessionRepo, IApplicationInfoProvider applicationInfoProvider, IEmailContentComposer emailContentComposer, IEmailSenderService emailSenderService, IMemoryCache cache, ILogger<PasswordResetService> logger)
        {
            _userManager = userManager;
            _userRepo = userRepo;
            _userService = userService;
            _sessionRepo = sessionRepo;
            _applicationInfoProvider = applicationInfoProvider;
            _emailContentComposer = emailContentComposer;
            _emailSenderService = emailSenderService;
            _cache = cache;
            _logger = logger;
        }

        public async Task SendLinkAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId) ?? throw new ItemNotFoundException("User not found.");
            if (user.IsDeleted) throw new InvalidValueException("This user is disabled. Restore them first.");

            await _emailSenderService.SendEmailAsync(await ComposeAsync(user.ApplicationUser, user.FullName, await _applicationInfoProvider.GetSiteUrl()));
        }

        public async Task RequestLinkAsync(string email)
        {
            var user = string.IsNullOrWhiteSpace(email) ? null : await _userManager.FindByEmailAsync(email.Trim());
            if (user is null) return;
            var detail = await _userService.GetUserDetailByAspUserIdAsync(user.Id);
            if (detail is null || !detail.CanSignIn) return;

            var siteUrl = await _applicationInfoProvider.GetTrustedSiteUrl();
            if (siteUrl is null)
            {
                _logger.LogError("A password reset link was requested but not sent, because SiteUrl is not set in the configuration.");
                return;
            }

            // Stops someone from filling another person's inbox.
            var key = $"password-reset-{user.Id}";
            if (_cache.TryGetValue(key, out _)) return;
            _cache.Set(key, true, TimeBetweenEmails);

            // Not awaited: the time taken would tell that the user exists.
            _ = DeliverAsync(await ComposeAsync(user, detail.Fullname, siteUrl));
        }

        public async Task CompleteAsync(CompletePasswordResetDto dto)
        {
            if (string.IsNullOrEmpty(dto.NewPassword)) throw new InvalidValueException("Enter a new password.");
            if (dto.NewPassword != dto.ConfirmPassword) throw new InvalidValueException("The two passwords are not the same.");

            const string invalidLink = "This link is not valid or has expired. Please ask for a new one.";
            var user = await _userManager.FindByEmailAsync(dto.Email ?? string.Empty) ?? throw new InvalidValueException(invalidLink);

            var result = await _userManager.ResetPasswordAsync(user, dto.Token ?? string.Empty, dto.NewPassword);
            if (!result.Succeeded)
            {
                var isInvalidLink = result.Errors.Any(a => a.Code == nameof(IdentityErrorDescriber.InvalidToken));
                throw new InvalidValueException(isInvalidLink ? invalidLink : string.Join(" ", result.Errors.Select(a => a.Description)));
            }

            // Signs out other devices, and lets the user in at once if failed attempts had paused the account.
            await _sessionRepo.EndAllAsync(user.Id);
            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
        }

        private async Task<EmailMessageDto> ComposeAsync(ApplicationUser user, string fullName, string siteUrl)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var url = $"{siteUrl}/reset-password?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(token)}";
            var (subject, body) = await _emailContentComposer.ComposeAsync(TemplateType.PasswordResetLink, new PasswordResetLinkDto { FullName = fullName, Url = url });
            return new EmailMessageDto { Subject = subject, Body = body, IsHtml = true, To = new List<string> { user.Email! } };
        }

        private async Task DeliverAsync(EmailMessageDto message)
        {
            try
            {
                await _emailSenderService.SendEmailAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send a password reset link");
            }
        }
    }
}
