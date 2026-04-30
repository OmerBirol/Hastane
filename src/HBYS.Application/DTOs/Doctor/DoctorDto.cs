namespace HBYS.Application.DTOs.Doctor;

public class DoctorDto
{
    public decimal Id { get; set; }
    public decimal UserId { get; set; }
    public decimal BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? Title { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? Phone { get; set; }
}

public class CreateDoctorRequest
{
    public decimal UserId { get; set; }
    public decimal BranchId { get; set; }
    public string? Title { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
}
