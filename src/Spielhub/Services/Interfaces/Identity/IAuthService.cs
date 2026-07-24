using Spielhub.DTOs.Identity;

namespace Spielhub.Services.Interfaces.Identity
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);

        // xu dung cho log out
        Task RevokeTokensAsync(string refreshToken);
        
    }
}

