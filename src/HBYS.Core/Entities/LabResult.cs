namespace HBYS.Core.Entities;

public class LabResult
{
    public decimal Id { get; set; }
    public decimal LabRequestItemId { get; set; }
    public string? ResultValue { get; set; }
    public string? ResultUnit { get; set; }
    public string? ReferenceRange { get; set; }
    public string Status { get; set; } = "PENDING";
    public DateTime? PerformedAt { get; set; }
    public decimal? EnteredBy { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public LabRequestItem? LabRequestItem { get; set; }
}
