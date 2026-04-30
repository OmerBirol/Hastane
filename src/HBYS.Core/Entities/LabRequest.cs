namespace HBYS.Core.Entities;

public class LabRequest
{
    public decimal Id { get; set; }
    public decimal? AppointmentId { get; set; }
    public decimal PatientId { get; set; }
    public decimal? DoctorId { get; set; }
    public DateTime RequestDate { get; set; }
    public string Status { get; set; } = "PENDING";
    public string? Notes { get; set; }

    public Appointment? Appointment { get; set; }
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public List<LabRequestItem>? Items { get; set; }
}
