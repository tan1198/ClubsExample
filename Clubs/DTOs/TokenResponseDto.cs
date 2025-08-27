namespace Clubs.DTOs
{
    public class TokenResponseDto
    {
        public string Token { get; set; }
        public string TokenType { get; set; } = "Bearer";
        public DateTime ExpiresAt { get; set; }
        public UserDto User { get; set; }
    }
}