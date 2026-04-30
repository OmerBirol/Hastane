namespace HBYS.Application.DTOs.Prescription;

public class PrescriptionDto
{
    public decimal Id { get; set; }
    public string? PrescriptionNo { get; set; }
    public decimal PatientId { get; set; }
    public string? PatientName { get; set; }
    public decimal DoctorId { get; set; }
    public string? DoctorName { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<PrescriptionItemDto> Items { get; set; } = [];
}

public class PrescriptionItemDto
{
    public string DrugName { get; set; } = string.Empty;
    public string? Dosage { get; set; }
    public string? Frequency { get; set; }
    public string? Duration { get; set; }
    public string? Instructions { get; set; }
}

public class CreatePrescriptionRequest
{
    public decimal AppointmentId { get; set; }
    public string? Notes { get; set; }
    public List<PrescriptionItemDto> Items { get; set; } = [];
}
