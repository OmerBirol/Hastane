namespace HBYS.Application.DTOs.Examination;

public class ExaminationNoteDto
{
    public decimal Id { get; set; }
    public decimal AppointmentId { get; set; }
    public decimal DoctorId { get; set; }
    public string? Complaint { get; set; }
    public string? Diagnosis { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateExaminationNoteRequest
{
    public decimal AppointmentId { get; set; }
    public string? Complaint { get; set; }
    public string? Diagnosis { get; set; }
    public string? Notes { get; set; }
}
