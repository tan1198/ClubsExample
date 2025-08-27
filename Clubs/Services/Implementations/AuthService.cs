using AutoMapper;
using Clubs.DTOs;
using Clubs.Services.Interfaces;
using EFCoreCommon.Model;
using EFCoreCommon.UnitOfWork;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Clubs.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<TokenResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(loginDto.Username);
            
            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            if (!VerifyPassword(loginDto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            // Update last login time
            await _unitOfWork.Users.UpdateLastLoginTimeAsync(user.Id, DateTime.UtcNow);
            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            userDto.LastLoginTime = DateTime.UtcNow;

            var token = GenerateJwtToken(userDto);
            var expiresAt = DateTime.UtcNow.AddHours(24); // Token expires in 24 hours

            return new TokenResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = userDto
            };
        }

        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
            // Check if user already exists
            if (await _unitOfWork.Users.ExistsByUsernameAsync(registerDto.Username))
            {
                throw new InvalidOperationException("Username already exists.");
            }

            if (await _unitOfWork.Users.ExistsByEmailAsync(registerDto.Email))
            {
                throw new InvalidOperationException("Email already exists.");
            }

            var user = _mapper.Map<User>(registerDto);
            user.PasswordHash = HashPassword(registerDto.Password);

            _unitOfWork.Users.Add(user);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> UserExistsAsync(string username, string email)
        {
            var usernameExists = await _unitOfWork.Users.ExistsByUsernameAsync(username);
            var emailExists = await _unitOfWork.Users.ExistsByEmailAsync(email);
            
            return usernameExists || emailExists;
        }

        public string GenerateJwtToken(UserDto user)
        {
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("JWT Secret Key not found"));
            var issuer = _configuration["JwtSettings:Issuer"];
            var audience = _configuration["JwtSettings:Audience"];

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("username", user.Username),
                new Claim("userId", user.Id.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(24),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}