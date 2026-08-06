using CoreShop.Application.DTOs.Identity;
using CoreShop.Application.Interfaces.Identity;
using CoreShop.Application.Settings;
using CoreShop.Domain.Entities.Identity;
using CoreShop.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;


namespace CoreShop.Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _dbContext;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly JwtSettings _jwtSettings;
        private readonly EmailSettings _emailSettings;

        public IdentityService(
            UserManager<ApplicationUser> userManager,
            AppDbContext dbContext,
            ITokenService tokenService,
            IEmailService emailService,
            IOptions<JwtSettings> jwtSettings,
            IOptions<EmailSettings> emailSettings)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _tokenService = tokenService;
            _emailService = emailService;
            _jwtSettings = jwtSettings.Value;
            _emailSettings = emailSettings.Value;
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto dto, string clientIp)
        {
            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing is not null)
                return AuthResultDto.Fail("An account with this email already exists.");

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return AuthResultDto.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, "Customer");

            await SendEmailConfirmationAsync(dto.Email);

            return await IssueTokensAsync(user, clientIp);
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto dto, string clientIp)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user is null)
                return AuthResultDto.Fail("Invalid email or password.");

            if (await _userManager.IsLockedOutAsync(user))
                return AuthResultDto.Fail("Account locked due to multiple failed attempts. Try again later.");

            var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordValid)
            {
                await _userManager.AccessFailedAsync(user);
                return AuthResultDto.Fail("Invalid email or password.");
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            return await IssueTokensAsync(user, clientIp);
        }

        public async Task<AuthResultDto> RefreshTokenAsync(string refreshToken, string clientIp)
        {
            var hash = _tokenService.Hash(refreshToken);

            var stored = await _dbContext.RefreshTokens
                .Include(rt => rt.ApplicationUser)
                .FirstOrDefaultAsync(rt => rt.TokenHash == hash);

            if (stored is null || !stored.IsActive)
                return AuthResultDto.Fail("Invalid or expired refresh token.");

            // Rotate: revoke the old one, issue a new one.
            stored.RevokedAt = DateTime.UtcNow;

            var result = await IssueTokensAsync(stored.ApplicationUser, clientIp);
            stored.ReplacedByTokenHash = _tokenService.Hash(result.RefreshToken!);
            await _dbContext.SaveChangesAsync();

            return result;
        }

        public async Task<bool> RevokeRefreshTokenAsync(string refreshToken, string clientIp)
        {
            var hash = _tokenService.Hash(refreshToken);
            var stored = await _dbContext.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == hash);

            if (stored is null || !stored.IsActive)
                return false;

            stored.RevokedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SendEmailConfirmationAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null) return false;

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var link = $"{_emailSettings.ClientAppBaseUrl}/api/Auth/confirm-email?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailConfirmationAsync(email, link);
            return true;
        }

        public async Task<bool> ConfirmEmailAsync(Guid userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null) return false;

            var result = await _userManager.ConfirmEmailAsync(user, token);
            return result.Succeeded;
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            // Always return true to the caller to avoid leaking which emails are registered.
            if (user is null) return true;

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var link = $"{_emailSettings.ClientAppBaseUrl}/api/Auth/reset-password?userId={user.Id}&token={encodedToken}";

            await _emailService.SendPasswordResetAsync(email, link);
            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId.ToString());
            if (user is null) return false;

            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded) return false;

            // A password reset must invalidate any refresh tokens issued before the reset,
            // otherwise a compromised session survives the password change.
            var activeTokens = await _dbContext.RefreshTokens
                .Where(rt => rt.ApplicationUserId == user.Id && rt.RevokedAt == null)
                .ToListAsync();

            foreach (var token in activeTokens)
            {
                token.RevokedAt = DateTime.UtcNow;
            }

            if (activeTokens.Count > 0)
                await _dbContext.SaveChangesAsync();

            return true;
        }

        private async Task<AuthResultDto> IssueTokensAsync(ApplicationUser user, string clientIp)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var (accessToken, expiresAt) = _tokenService.CreateAccessToken(user, roles);
            var refreshTokenValue = _tokenService.GenerateRefreshTokenValue();

            _dbContext.RefreshTokens.Add(new RefreshToken
            {
                ApplicationUserId = user.Id,
                TokenHash = _tokenService.Hash(refreshTokenValue),
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays),
                CreatedByIp = clientIp
            });
            await _dbContext.SaveChangesAsync();

            return new AuthResultDto
            {
                Succeeded = true,
                Email = user.Email,
                DisplayName = $"{user.FirstName} {user.LastName}".Trim(),
                AccessToken = accessToken,
                AccessTokenExpiresAt = expiresAt,
                RefreshToken = refreshTokenValue
            };
        }
    }
}
