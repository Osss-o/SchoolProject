using Application.Dtos.Auth;
using Domain.Entities;

namespace Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
        Task<string> RefreshToken(string refreshTokenDto);
        Task ChangePassword(int userId, string newPassword);
        Task ResetPassword(ResetPasswordDto input);
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();

    }
}
