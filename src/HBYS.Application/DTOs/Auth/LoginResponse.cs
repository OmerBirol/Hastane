namespace HBYS.Application.DTOs.Auth;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public decimal UserId { get; set; }
    public decimal? DoctorId { get; set; }
    public DateTime ExpiresAt { get; set; }
}
