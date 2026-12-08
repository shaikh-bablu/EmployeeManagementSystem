using EMS.API.DTOs.Auth;

namespace EMS.API.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken = default);

        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default);

        Task LogoutAsync(int userId, CancellationToken cancellationToken = default);

        Task ChangePasswordAsync(int userId, ChangePasswordRequestDto dto, CancellationToken cancellationToken = default);
    }
}