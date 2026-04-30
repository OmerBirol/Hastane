namespace HBYS.Core.Entities;

public class Role
{
    public decimal Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? CreatedAt { get; set; }
}
