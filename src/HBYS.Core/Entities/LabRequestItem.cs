namespace HBYS.Core.Entities;

public class LabRequestItem
{
    public decimal Id { get; set; }
    public decimal LabRequestId { get; set; }
    public decimal TestTypeId { get; set; }

    public LabRequest? LabRequest { get; set; }
    public LabTestType? TestType { get; set; }
    public LabResult? LabResult { get; set; }
}
