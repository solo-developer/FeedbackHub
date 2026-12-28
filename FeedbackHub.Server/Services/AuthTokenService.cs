using FeedbackHub.Domain.Entities;
using FeedbackHub.Domain.Repositories.Interface;
using FeedbackHub.Domain.Services.Interface;
using FeedbackHub.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace FeedbackHub.Server.Services
{
    public class AuthTokenService : IAuthTokenService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserService _userService;
        private readonly IUserSessionRepository _sessionRepo;
        private readonly JwtSettings _jwtSettings;

        public AuthTokenService(UserManager<ApplicationUser> userManager, IUserService userService, IUserSessionRepository sessionRepo, IOptions<JwtSettings> jwtSettings)
        {
            _userManager = userManager;
            _userService = userService;
            _sessionRepo = sessionRepo;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<AuthTokens> IssueAsync(ApplicationUser user)
        {
            var accessToken = await GenerateJwtTokenAsync(user);
            var refreshToken = NewRefreshToken();
            await _sessionRepo.AddAsync(new UserSession(user.Id, Hash(refreshToken), NewExpiry()));
            return new AuthTokens(accessToken, refreshToken);
        }

        public async Task<AuthTokens?> RefreshAsync(string accessToken, string refreshToken)
        {
            var userDetailId = ReadUserId(accessToken);
            if (userDetailId is null) return null;

            var user = await _userManager.FindByIdAsync((await _userService.GetAspUserByUserDetailId(userDetailId.Value)).ToString());
            if (user is null) return null;

            var userDetail = await _userService.GetUserDetailByAspUserIdAsync(user.Id);
            if (userDetail is null || !userDetail.CanSignIn) return null;

            var newRefreshToken = NewRefreshToken();
            if (!await _sessionRepo.RenewAsync(user.Id, Hash(refreshToken), Hash(newRefreshToken), NewExpiry())) return null;

            return new AuthTokens(await GenerateJwtTokenAsync(user), newRefreshToken);
        }

        public Task EndAsync(string refreshToken) => _sessionRepo.EndAsync(Hash(refreshToken));

        private static string NewRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        private DateTime NewExpiry() => DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);

        private int? ReadUserId(string accessToken)
        {
            try
            {
                var principal = new JwtSecurityTokenHandler().ValidateToken(accessToken, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false, // the access token is normally expired by the time it is renewed
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _jwtSettings.Issuer,
                    ValidAudience = _jwtSettings.Audience,
                    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                    IssuerSigningKey = SigningKey()
                }, out _);

                return int.TryParse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;
            }
            catch (Exception ex) when (ex is SecurityTokenException or ArgumentException)
            {
                return null;
            }
        }

        private async Task<string> GenerateJwtTokenAsync(ApplicationUser applicationUser)
        {
            var user = await _userService.GetUserDetailByAspUserIdAsync(applicationUser.Id);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, applicationUser.Email!),
                new Claim("Client", user.Client ?? string.Empty),
                new Claim("ClientId", user.ClientId?.ToString() ?? string.Empty),
                new Claim("role", (await _userManager.GetRolesAsync(applicationUser)).First()),
            };

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpiryMinutes),
                signingCredentials: new SigningCredentials(SigningKey(), SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private SymmetricSecurityKey SigningKey() => new(Encoding.UTF8.GetBytes(_jwtSettings.Secret));

        private static string Hash(string value) => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}
