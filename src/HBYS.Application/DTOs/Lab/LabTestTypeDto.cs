namespace HBYS.Application.DTOs.Lab;

public class LabTestTypeDto
{
    public decimal Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public string? ReferenceRange { get; set; }
}
