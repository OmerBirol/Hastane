namespace HBYS.Application.DTOs.Statistics;

public class DailyPatientCountDto
{
    public DateTime VisitDate { get; set; }
    public int PatientCount { get; set; }
    public int AppointmentCount { get; set; }
}

public class DoctorPatientStatsDto
{
    public decimal DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public int TotalPatients { get; set; }
    public int PatientsLast30Days { get; set; }
    public int TotalAppointments { get; set; }
    public int AppointmentsLast30Days { get; set; }
}
