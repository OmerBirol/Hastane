namespace HBYS.Core.Entities;

public class Appointment
{
    public decimal Id { get; set; }
    public decimal PatientId { get; set; }
    public decimal DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string? EndTime { get; set; }
    public string Status { get; set; } = "SCHEDULED";
    public string? Notes { get; set; }
    public decimal? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
}
