namespace HBYS.Application.DTOs.Lab;

public class LabRequestDto
{
    public decimal Id { get; set; }
    public decimal PatientId { get; set; }
    public string? PatientName { get; set; }
    public decimal? DoctorId { get; set; }
    public DateTime RequestDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<LabRequestItemDto> Items { get; set; } = [];
}

public class LabRequestItemDto
{
    public decimal Id { get; set; }
    public decimal TestTypeId { get; set; }
    public string? TestName { get; set; }
    public string? TestCode { get; set; }
    public LabResultDto? Result { get; set; }
}

public class LabResultDto
{
    public decimal Id { get; set; }
    public string? ResultValue { get; set; }
    public string? ResultUnit { get; set; }
    public string? ReferenceRange { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? PerformedAt { get; set; }
}

public class CreateLabRequestDto
{
    /// <summary>Doktor akışında randevu; sekreter akışında gönderilmez.</summary>
    public decimal? AppointmentId { get; set; }
    /// <summary>Sekreter akışında hasta; doktor akışında randevudan çıkarılır.</summary>
    public decimal? PatientId { get; set; }
    public string? Notes { get; set; }
    public List<decimal> TestTypeIds { get; set; } = [];
}

public class EnterLabResultRequest
{
    public decimal LabRequestItemId { get; set; }
    public string? ResultValue { get; set; }
    public string? ResultUnit { get; set; }
    public string? ReferenceRange { get; set; }
    public string? Notes { get; set; }
}
