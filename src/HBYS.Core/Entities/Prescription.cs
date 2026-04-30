namespace HBYS.Core.Entities;

public class Prescription
{
    public decimal Id { get; set; }
    public decimal AppointmentId { get; set; }
    public decimal PatientId { get; set; }
    public decimal DoctorId { get; set; }
    public string? PrescriptionNo { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public Appointment? Appointment { get; set; }
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public List<PrescriptionItem>? Items { get; set; }
}
