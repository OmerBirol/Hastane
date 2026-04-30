namespace HBYS.Core.Entities;

public class LabTestType
{
    public decimal Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public string? ReferenceRange { get; set; }
    public bool IsActive { get; set; } = true;
}
