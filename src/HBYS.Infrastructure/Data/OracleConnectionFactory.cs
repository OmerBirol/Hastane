using System.Data;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Data;

public class OracleConnectionFactory : IOracleConnectionFactory
{
    private readonly string _connectionString;

    public OracleConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Oracle") 
            ?? throw new InvalidOperationException("Oracle connection string 'Oracle' not found.");
    }

    public IDbConnection CreateConnection()
    {
        var connection = new OracleConnection(_connectionString);
        connection.Open();
        return connection;
    }
}
