namespace HBYS.Core.Entities;

public class PrescriptionItem
{
    public decimal Id { get; set; }
    public decimal PrescriptionId { get; set; }
    public string DrugName { get; set; } = string.Empty;
    public string? Dosage { get; set; }
    public string? Frequency { get; set; }
    public string? Duration { get; set; }
    public string? Instructions { get; set; }
}
