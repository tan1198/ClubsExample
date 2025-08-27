using Clubs.DTOs;

namespace Clubs.Services.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDto> LoginAsync(LoginDto loginDto);
        Task<UserDto> RegisterAsync(RegisterDto registerDto);
        Task<bool> UserExistsAsync(string username, string email);
        string GenerateJwtToken(UserDto user);
    }
}