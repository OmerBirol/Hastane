namespace HBYS.Core.Entities;

public class ExaminationNote
{
    public decimal Id { get; set; }
    public decimal AppointmentId { get; set; }
    public decimal DoctorId { get; set; }
    public string? Complaint { get; set; }
    public string? Diagnosis { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public Appointment? Appointment { get; set; }
    public Doctor? Doctor { get; set; }
}
