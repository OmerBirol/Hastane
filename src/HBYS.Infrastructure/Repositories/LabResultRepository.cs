using System.Data;
using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Repositories;

public class LabResultRepository : ILabResultRepository
{
    private readonly IOracleConnectionFactory _factory;

    public LabResultRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<LabResult?> GetByRequestItemIdAsync(decimal labRequestItemId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, lab_request_item_id AS LabRequestItemId, result_value AS ResultValue, result_unit AS ResultUnit, reference_range AS ReferenceRange, status, performed_at AS PerformedAt, entered_by AS EnteredBy, notes, created_at AS CreatedAt FROM lab_results WHERE lab_request_item_id = :labRequestItemId";
        return await conn.QueryFirstOrDefaultAsync<LabResult>(new CommandDefinition(sql, new { labRequestItemId }, cancellationToken: cancellationToken));
    }

    public async Task<decimal> InsertAsync(LabResult result, CancellationToken cancellationToken = default)
    {
        await using var conn = (OracleConnection)_factory.CreateConnection();
        const string sql = @"INSERT INTO lab_results (id, lab_request_item_id, result_value, result_unit, reference_range, status, performed_at, entered_by, notes) VALUES (seq_lab_results.NEXTVAL, :labRequestItemId, :resultValue, :resultUnit, :referenceRange, :status, :performedAt, :enteredBy, :notes) RETURNING id INTO :id";
        var cmd = new OracleCommand(sql, conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("labRequestItemId", result.LabRequestItemId);
        cmd.Parameters.Add("resultValue", result.ResultValue ?? (object)DBNull.Value);
        cmd.Parameters.Add("resultUnit", result.ResultUnit ?? (object)DBNull.Value);
        cmd.Parameters.Add("referenceRange", result.ReferenceRange ?? (object)DBNull.Value);
        cmd.Parameters.Add("status", result.Status);
        cmd.Parameters.Add("performedAt", result.PerformedAt ?? (object)DBNull.Value);
        cmd.Parameters.Add("enteredBy", result.EnteredBy.HasValue ? (object)result.EnteredBy.Value : DBNull.Value);
        cmd.Parameters.Add("notes", result.Notes ?? (object)DBNull.Value);
        var idParam = new OracleParameter("id", OracleDbType.Decimal, ParameterDirection.Output);
        cmd.Parameters.Add(idParam);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return OracleHelper.ToDecimal(idParam.Value);
    }

    public async Task UpdateAsync(LabResult result, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "UPDATE lab_results SET result_value = :resultValue, result_unit = :resultUnit, reference_range = :referenceRange, status = :status, performed_at = :performedAt, notes = :notes WHERE id = :id";
        await conn.ExecuteAsync(new CommandDefinition(sql, new { result.ResultValue, result.ResultUnit, result.ReferenceRange, result.Status, result.PerformedAt, result.Notes, result.Id }, cancellationToken: cancellationToken));
    }
}
