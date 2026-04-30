namespace HBYS.Application.DTOs.User;

public class UserDto
{
    public decimal Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public decimal RoleId { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Email { get; set; }
    public decimal RoleId { get; set; }
    public decimal? AssignedDoctorId { get; set; }
}

public class UpdateUserRequest
{
    public string? Email { get; set; }
    public decimal? RoleId { get; set; }
    public string? NewPassword { get; set; }
    public decimal? AssignedDoctorId { get; set; }
}
