using Dapper;
using HBYS.Application.DTOs.Statistics;
using HBYS.Application.Interfaces;
using HBYS.Infrastructure.Data;

namespace HBYS.Infrastructure.Services;

public class StatisticsService : IStatisticsService
{
    private readonly IOracleConnectionFactory _factory;

    public StatisticsService(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<IReadOnlyList<DailyPatientCountDto>> GetDailyPatientCountAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT visit_date AS VisitDate, patient_count AS PatientCount, appointment_count AS AppointmentCount FROM v_daily_patient_count WHERE visit_date >= :fromDate AND visit_date <= :toDate ORDER BY visit_date";
        var list = await conn.QueryAsync<DailyPatientCountDto>(new CommandDefinition(sql, new { fromDate = from.Date, toDate = to.Date }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<DoctorPatientStatsDto>> GetDoctorPatientStatsAsync(CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT doctor_id AS DoctorId, doctor_name AS DoctorName, branch_name AS BranchName, total_patients AS TotalPatients, patients_last_30_days AS PatientsLast30Days, total_appointments AS TotalAppointments, appointments_last_30_days AS AppointmentsLast30Days FROM v_doctor_patient_stats";
        var list = await conn.QueryAsync<DoctorPatientStatsDto>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return list.ToList();
    }
}
