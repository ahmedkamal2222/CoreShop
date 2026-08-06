using CoreShop.Application.DTOs.Identity;

namespace CoreShop.Application.Interfaces.Identity
{
    public interface IIdentityService
    {
        Task<AuthResultDto> RegisterAsync(RegisterDto dto, string clientIp);
        Task<AuthResultDto> LoginAsync(LoginDto dto, string clientIp);
        Task<AuthResultDto> RefreshTokenAsync(string refreshToken, string clientIp);
        Task<bool> RevokeRefreshTokenAsync(string refreshToken, string clientIp);

        Task<bool> ConfirmEmailAsync(Guid userId, string token);
        Task<bool> SendEmailConfirmationAsync(string email);

        Task<bool> ForgotPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(ResetPasswordDto dto);
    }
}
