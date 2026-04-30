using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;

namespace HBYS.Infrastructure.Repositories;

public class LabRequestItemRepository : ILabRequestItemRepository
{
    private readonly IOracleConnectionFactory _factory;

    public LabRequestItemRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<LabRequestItem?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, lab_request_id AS LabRequestId, test_type_id AS TestTypeId FROM lab_request_items WHERE id = :id";
        return await conn.QueryFirstOrDefaultAsync<LabRequestItem>(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<LabRequestItem>> GetByRequestIdAsync(decimal labRequestId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, lab_request_id AS LabRequestId, test_type_id AS TestTypeId FROM lab_request_items WHERE lab_request_id = :labRequestId";
        var list = await conn.QueryAsync<LabRequestItem>(new CommandDefinition(sql, new { labRequestId }, cancellationToken: cancellationToken));
        return list.ToList();
    }
}
