using CoreShop.Domain.Entities.Identity;

namespace CoreShop.Application.Interfaces.Identity
{
    public interface ITokenService
    {
        (string token, DateTime expiresAt) CreateAccessToken(ApplicationUser user, IList<string> roles);
        string GenerateRefreshTokenValue();
        string Hash(string value);
    }
}
