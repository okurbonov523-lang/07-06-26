namespace Application.DTOs.AuthDto;

public class AuthResponseDto
{
    public string Token { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public DateTime ExpiresAt { get; set; }
}