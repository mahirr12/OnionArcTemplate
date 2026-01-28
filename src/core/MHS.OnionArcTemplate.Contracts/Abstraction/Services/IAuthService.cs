
using MHS.OnionArcTemplate.Contracts.DTOs;

namespace MHS.OnionArcTemplate.Contracts.Abstraction.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
        Task<AuthResponseDto> RefreshTokenAsync(TokenRequestDto dto);
        Task LogoutAsync(string userId);
    }
}
