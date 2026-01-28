using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Contracts.Settings;
using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace MHS.OnionArcTemplate.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenHandler _tokenHandler;
        private readonly IEmployeeService _employeeService;
        private readonly JwtSettings _jwtSettings;
        private readonly IGenericRepository<RefreshToken> _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(UserManager<AppUser> userManager,
                     SignInManager<AppUser> signInManager,
                     ITokenHandler tokenHandler,
                     IEmployeeService employeeService,
                     IOptions<JwtSettings> jwtOptions,
                     IGenericRepository<RefreshToken> refreshTokenRepository,
                     IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenHandler = tokenHandler;
            _employeeService = employeeService;
            _jwtSettings = jwtOptions.Value;
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new UnauthorizedAccessException("User not found with the provided email address.");

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: false);
            if (!result.Succeeded)
                throw new UnauthorizedAccessException("Invalid password. Please try again.");

            // 1. Access Token & Refresh Token yaradılır
            var token = _tokenHandler.CreateAccessToken(user);
            var refreshToken = _tokenHandler.CreateRefreshToken(user.Id);

            // 2. Refresh Token DB-yə əlavə olunur
            await _refreshTokenRepository.AddAsync(refreshToken); //
            await _unitOfWork.SaveChangesAsync();                 //

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";

            var employeeResponse = await _employeeService.FindOneAsync(e => e.UserId == user.Id);
            if (!employeeResponse.IsSuccess)
                throw new Exception($"Associated employee record not found for user ID: {user.Id}. Details: {employeeResponse.Errors.FirstOrDefault()}");

            var employee = employeeResponse.Result;
            var fullName = $"{employee.Name} {employee.Surname}".Trim();

            return new AuthResponseDto(
                Token: token,
                Expiration: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes),
                RefreshToken: refreshToken.Token,
                FullName: fullName,
                Role: role
            );
        }




        public async Task LogoutAsync(string userId)
        {
            var tokens = await _refreshTokenRepository
                .FindByAsync(t => t.UserId.ToString() == userId && !t.IsRevoked && !t.IsExpired, CancellationToken.None);

            foreach (var token in tokens)
            {
                token.Revoked = DateTime.UtcNow;
            }

            await _unitOfWork.SaveChangesAsync();
        }



        public async Task<AuthResponseDto> RefreshTokenAsync(TokenRequestDto dto)
        {
            var oldToken = await _refreshTokenRepository
                .FirstOrDefaultAsync(t => t.Token == dto.RefreshToken);

            if (oldToken == null || oldToken.IsExpired || oldToken.IsRevoked)
                throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            var user = await _userManager.FindByIdAsync(oldToken.UserId.ToString());
            if (user == null)
                throw new UnauthorizedAccessException("User not found.");

            // Eski token'i revoke et
            oldToken.Revoked = DateTime.UtcNow;

            // Yeni tokenlər yarat
            var newAccessToken = _tokenHandler.CreateAccessToken(user);
            var newRefreshToken = _tokenHandler.CreateRefreshToken(user.Id);

            await _refreshTokenRepository.AddAsync(newRefreshToken);
            await _unitOfWork.SaveChangesAsync();

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";

            var employeeResponse = await _employeeService.FindOneAsync(e => e.UserId == user.Id);
            if (!employeeResponse.IsSuccess)
                throw new Exception($"Associated employee record not found for user ID: {user.Id}");

            var employee = employeeResponse.Result;
            var fullName = $"{employee.Name} {employee.Surname}".Trim();

            return new AuthResponseDto(
                Token: newAccessToken,
                Expiration: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes),
                RefreshToken: newRefreshToken.Token,
                FullName: fullName,
                Role: role
            );
        }


    }
}
