namespace HBYS.Application.DTOs.Branch;

public class BranchDto
{
    public decimal Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
