using System.Data;

namespace HBYS.Infrastructure.Data;

public interface IOracleConnectionFactory
{
    IDbConnection CreateConnection();
}
