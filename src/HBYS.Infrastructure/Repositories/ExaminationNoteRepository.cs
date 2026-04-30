using System.Data;
using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Repositories;

public class ExaminationNoteRepository : IExaminationNoteRepository
{
    private readonly IOracleConnectionFactory _factory;

    public ExaminationNoteRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<ExaminationNote?> GetByAppointmentIdAsync(decimal appointmentId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, appointment_id AS AppointmentId, doctor_id AS DoctorId, complaint, diagnosis, notes, created_at AS CreatedAt FROM examination_notes WHERE appointment_id = :appointmentId";
        return await conn.QueryFirstOrDefaultAsync<ExaminationNote>(new CommandDefinition(sql, new { appointmentId }, cancellationToken: cancellationToken));
    }

    public async Task<decimal> InsertAsync(ExaminationNote note, CancellationToken cancellationToken = default)
    {
        await using var conn = (OracleConnection)_factory.CreateConnection();
        const string sql = @"INSERT INTO examination_notes (id, appointment_id, doctor_id, complaint, diagnosis, notes) VALUES (seq_examination_notes.NEXTVAL, :appointmentId, :doctorId, :complaint, :diagnosis, :notes) RETURNING id INTO :id";
        var cmd = new OracleCommand(sql, conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("appointmentId", note.AppointmentId);
        cmd.Parameters.Add("doctorId", note.DoctorId);
        cmd.Parameters.Add("complaint", note.Complaint ?? (object)DBNull.Value);
        cmd.Parameters.Add("diagnosis", note.Diagnosis ?? (object)DBNull.Value);
        cmd.Parameters.Add("notes", note.Notes ?? (object)DBNull.Value);
        var idParam = new OracleParameter("id", OracleDbType.Decimal, ParameterDirection.Output);
        cmd.Parameters.Add(idParam);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return OracleHelper.ToDecimal(idParam.Value);
    }

    public async Task UpdateAsync(ExaminationNote note, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "UPDATE examination_notes SET complaint = :complaint, diagnosis = :diagnosis, notes = :notes WHERE id = :id";
        await conn.ExecuteAsync(new CommandDefinition(sql, new { note.Complaint, note.Diagnosis, note.Notes, note.Id }, cancellationToken: cancellationToken));
    }
}
