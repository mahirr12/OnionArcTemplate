

namespace MHS.OnionArcTemplate.Contracts.DTOs;

public record AuthResponseDto(string Token, DateTime Expiration, string RefreshToken, string FullName, string Role);
