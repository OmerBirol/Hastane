using System.Data;
using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Repositories;

public class LabRequestRepository : ILabRequestRepository
{
    private readonly IOracleConnectionFactory _factory;

    public LabRequestRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<LabRequest?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, appointment_id AS AppointmentId, patient_id AS PatientId, doctor_id AS DoctorId, request_date AS RequestDate, status, notes FROM lab_requests WHERE id = :id";
        return await conn.QueryFirstOrDefaultAsync<LabRequest>(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<LabRequest>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, appointment_id AS AppointmentId, patient_id AS PatientId, doctor_id AS DoctorId, request_date AS RequestDate, status, notes FROM lab_requests WHERE status IN ('PENDING', 'IN_PROGRESS') ORDER BY request_date";
        var list = await conn.QueryAsync<LabRequest>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<LabRequest>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, appointment_id AS AppointmentId, patient_id AS PatientId, doctor_id AS DoctorId, request_date AS RequestDate, status, notes FROM lab_requests ORDER BY request_date DESC";
        var list = await conn.QueryAsync<LabRequest>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<LabRequest>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, appointment_id AS AppointmentId, patient_id AS PatientId, doctor_id AS DoctorId, request_date AS RequestDate, status, notes FROM lab_requests WHERE patient_id = :patientId ORDER BY request_date DESC";
        var list = await conn.QueryAsync<LabRequest>(new CommandDefinition(sql, new { patientId }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<LabRequest>> GetByDoctorAsync(decimal doctorId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, appointment_id AS AppointmentId, patient_id AS PatientId, doctor_id AS DoctorId, request_date AS RequestDate, status, notes FROM lab_requests WHERE doctor_id = :doctorId ORDER BY request_date DESC";
        var list = await conn.QueryAsync<LabRequest>(new CommandDefinition(sql, new { doctorId }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task UpdateStatusAsync(decimal id, string status, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "UPDATE lab_requests SET status = :status WHERE id = :id";
        await conn.ExecuteAsync(new CommandDefinition(sql, new { id, status }, cancellationToken: cancellationToken));
    }

    public async Task<decimal> InsertAsync(LabRequest request, CancellationToken cancellationToken = default)
    {
        await using var conn = (OracleConnection)_factory.CreateConnection();
        const string sql = @"INSERT INTO lab_requests (id, appointment_id, patient_id, doctor_id, status, notes) VALUES (seq_lab_requests.NEXTVAL, :appointmentId, :patientId, :doctorId, :status, :notes) RETURNING id INTO :id";
        var cmd = new OracleCommand(sql, conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("appointmentId", request.AppointmentId.HasValue ? (object)request.AppointmentId.Value : DBNull.Value);
        cmd.Parameters.Add("patientId", request.PatientId);
        cmd.Parameters.Add("doctorId", request.DoctorId.HasValue ? (object)request.DoctorId.Value : DBNull.Value);
        cmd.Parameters.Add("status", request.Status);
        cmd.Parameters.Add("notes", request.Notes ?? (object)DBNull.Value);
        var idParam = new OracleParameter("id", OracleDbType.Decimal, ParameterDirection.Output);
        cmd.Parameters.Add(idParam);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return OracleHelper.ToDecimal(idParam.Value);
    }

    public async Task InsertItemAsync(LabRequestItem item, CancellationToken cancellationToken = default)
    {
        await using var conn = (OracleConnection)_factory.CreateConnection();
        const string sql = @"INSERT INTO lab_request_items (id, lab_request_id, test_type_id) VALUES (seq_lab_request_items.NEXTVAL, :labRequestId, :testTypeId) RETURNING id INTO :id";
        var cmd = new OracleCommand(sql, conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("labRequestId", item.LabRequestId);
        cmd.Parameters.Add("testTypeId", item.TestTypeId);
        var idParam = new OracleParameter("id", OracleDbType.Decimal, ParameterDirection.Output);
        cmd.Parameters.Add(idParam);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }
}
