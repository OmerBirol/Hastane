using System.Data;
using Dapper;
using Oracle.ManagedDataAccess.Types;

namespace HBYS.Infrastructure.Data;

/// <summary>
/// Oracle output parameter (e.g. RETURNING id INTO :id) returns OracleDecimal; convert to decimal.
/// </summary>
public static class OracleHelper
{
    public static decimal ToDecimal(object? value)
    {
        if (value == null || value is DBNull) return 0m;
        if (value is decimal d) return d;
        if (value is OracleDecimal od) return od.IsNull ? 0m : od.Value;
        if (value is long l) return l;
        if (value is int i) return i;
        return Convert.ToDecimal(value);
    }
}

/// <summary>
/// Dapper type handler: Oracle NUMBER columns return OracleDecimal; map to System.Decimal.
/// </summary>
public sealed class OracleDecimalHandler : SqlMapper.TypeHandler<decimal>
{
    public override decimal Parse(object value)
    {
        if (value == null || value is DBNull)
            return 0m;
        if (value is decimal d)
            return d;
        if (value is OracleDecimal od)
            return od.IsNull ? 0m : od.Value;
        if (value is long l)
            return l;
        if (value is int i)
            return i;
        return Convert.ToDecimal(value);
    }

    public override void SetValue(IDbDataParameter parameter, decimal value)
    {
        if (parameter == null) throw new ArgumentNullException(nameof(parameter));
        parameter.Value = value;
    }
}

/// <summary>
/// Dapper type handler for nullable decimal (Oracle NUMBER NULL).
/// </summary>
public sealed class OracleNullableDecimalHandler : SqlMapper.TypeHandler<decimal?>
{
    public override decimal? Parse(object value)
    {
        if (value == null || value is DBNull)
            return null;
        if (value is OracleDecimal od)
            return od.IsNull ? null : od.Value;
        if (value is decimal d)
            return d;
        return Convert.ToDecimal(value);
    }

    public override void SetValue(IDbDataParameter parameter, decimal? value)
    {
        if (parameter == null) throw new ArgumentNullException(nameof(parameter));
        parameter.Value = (object?)value ?? DBNull.Value;
    }
}
