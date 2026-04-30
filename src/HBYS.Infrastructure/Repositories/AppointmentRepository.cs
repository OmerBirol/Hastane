using System.Data;
using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly IOracleConnectionFactory _factory;

    public AppointmentRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<Appointment?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, patient_id AS PatientId, doctor_id AS DoctorId, appointment_date AS AppointmentDate, start_time AS StartTime, end_time AS EndTime, status, notes, created_by AS CreatedBy, created_at AS CreatedAt, updated_at AS UpdatedAt FROM appointments WHERE id = :id";
        return await conn.QueryFirstOrDefaultAsync<Appointment>(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Appointment>> GetByDoctorAsync(decimal doctorId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        var sql = @"SELECT id, patient_id AS PatientId, doctor_id AS DoctorId, appointment_date AS AppointmentDate, start_time AS StartTime, end_time AS EndTime, status, notes, created_by AS CreatedBy, created_at AS CreatedAt, updated_at AS UpdatedAt FROM appointments WHERE doctor_id = :doctorId";
        if (from.HasValue) sql += " AND appointment_date >= :fromDate";
        if (to.HasValue) sql += " AND appointment_date <= :toDate";
        sql += " ORDER BY appointment_date, start_time";
        var list = await conn.QueryAsync<Appointment>(new CommandDefinition(sql, new { doctorId, fromDate = from, toDate = to }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<Appointment>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, patient_id AS PatientId, doctor_id AS DoctorId, appointment_date AS AppointmentDate, start_time AS StartTime, end_time AS EndTime, status, notes, created_by AS CreatedBy, created_at AS CreatedAt, updated_at AS UpdatedAt FROM appointments WHERE patient_id = :patientId ORDER BY appointment_date DESC, start_time";
        var list = await conn.QueryAsync<Appointment>(new CommandDefinition(sql, new { patientId }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<Appointment>> GetByDateAsync(DateTime date, decimal? doctorId, CancellationToken cancellationToken = default)
    {
        // yyyy-MM-dd string ile Oracle'da TO_DATE kullan; timezone kaynaklı görünmeme sorununu önler
        var dateStr = date.ToString("yyyy-MM-dd");
        return await GetByDateStringAsync(dateStr, doctorId, cancellationToken);
    }

    private async Task<IReadOnlyList<Appointment>> GetByDateStringAsync(string dateStr, decimal? doctorId, CancellationToken cancellationToken)
    {
        using var conn = _factory.CreateConnection();
        var sql = "SELECT id, patient_id AS PatientId, doctor_id AS DoctorId, appointment_date AS AppointmentDate, start_time AS StartTime, end_time AS EndTime, status, notes, created_by AS CreatedBy, created_at AS CreatedAt, updated_at AS UpdatedAt FROM appointments WHERE TRUNC(appointment_date) = TO_DATE(:dateStr, 'YYYY-MM-DD')";
        if (doctorId.HasValue) sql += " AND doctor_id = :doctorId";
        sql += " ORDER BY start_time";
        var list = await conn.QueryAsync<Appointment>(new CommandDefinition(sql, new { dateStr, doctorId }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<decimal> InsertAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        await using var conn = (OracleConnection)_factory.CreateConnection();
        const string sql = @"INSERT INTO appointments (id, patient_id, doctor_id, appointment_date, start_time, end_time, status, notes, created_by) VALUES (seq_appointments.NEXTVAL, :patientId, :doctorId, :appointmentDate, :startTime, :endTime, :status, :notes, :createdBy) RETURNING id INTO :id";
        var cmd = new OracleCommand(sql, conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("patientId", appointment.PatientId);
        cmd.Parameters.Add("doctorId", appointment.DoctorId);
        cmd.Parameters.Add("appointmentDate", appointment.AppointmentDate);
        cmd.Parameters.Add("startTime", appointment.StartTime);
        cmd.Parameters.Add("endTime", appointment.EndTime ?? (object)DBNull.Value);
        cmd.Parameters.Add("status", appointment.Status);
        cmd.Parameters.Add("notes", appointment.Notes ?? (object)DBNull.Value);
        cmd.Parameters.Add("createdBy", appointment.CreatedBy.HasValue ? (object)appointment.CreatedBy.Value : DBNull.Value);
        var idParam = new OracleParameter("id", OracleDbType.Decimal, ParameterDirection.Output);
        cmd.Parameters.Add(idParam);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return OracleHelper.ToDecimal(idParam.Value);
    }

    public async Task UpdateAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "UPDATE appointments SET status = :status, notes = :notes, updated_at = CURRENT_TIMESTAMP WHERE id = :id";
        await conn.ExecuteAsync(new CommandDefinition(sql, new { appointment.Status, appointment.Notes, appointment.Id }, cancellationToken: cancellationToken));
    }
}
