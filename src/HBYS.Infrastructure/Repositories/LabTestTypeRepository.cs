using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;

namespace HBYS.Infrastructure.Repositories;

public class LabTestTypeRepository : ILabTestTypeRepository
{
    private readonly IOracleConnectionFactory _factory;

    public LabTestTypeRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<IReadOnlyList<LabTestType>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, code, name, unit, reference_range AS ReferenceRange, is_active AS IsActive FROM lab_test_types WHERE is_active = 1 ORDER BY code";
        var list = await conn.QueryAsync<LabTestType>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return list.ToList();
    }
}
