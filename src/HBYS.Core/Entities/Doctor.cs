namespace HBYS.Core.Entities;

public class Doctor
{
    public decimal Id { get; set; }
    public decimal UserId { get; set; }
    public decimal BranchId { get; set; }
    public string? Title { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? IdentityNumber { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User? User { get; set; }
    public Branch? Branch { get; set; }
}
