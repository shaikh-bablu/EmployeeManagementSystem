using EMS.API.Entities;

namespace EMS.API.Interfaces.Services
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(User user, IReadOnlyList<string> roles);

        int AccessTokenLifetimeSeconds { get; }
    }
}