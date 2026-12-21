using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using System.Data.Common;

namespace Shared.Infra.Persistence.DbContext.Interceptors;

/// <summary>
/// Logs every EF Core SQL command executed, including parameters, at Debug level.
/// Used to trace what the seeders actually query/insert (e.g. WHERE FALSE vs real SQL).
/// </summary>
public sealed class SqlCommandLogger(ILogger<SqlCommandLogger> logger) : DbCommandInterceptor
{
    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        logger.LogDebug("SQL [Reader]: {CommandText}\nParameters: {Parameters}", command.CommandText, DescribeParameters(command));
        return result;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("SQL [Reader async]: {CommandText}\nParameters: {Parameters}", command.CommandText, DescribeParameters(command));
        return ValueTask.FromResult(result);
    }

    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
    {
        logger.LogDebug("SQL [NonQuery]: {CommandText}\nParameters: {Parameters}", command.CommandText, DescribeParameters(command));
        return result;
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("SQL [NonQuery async]: {CommandText}\nParameters: {Parameters}",
            command.CommandText, DescribeParameters(command));
        return ValueTask.FromResult(result);
    }

    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<object> result)
    {
        logger.LogDebug("SQL [Scalar]: {CommandText}\nParameters: {Parameters}", command.CommandText, DescribeParameters(command));
        return result;
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<object> result, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("SQL [Scalar async]: {CommandText}\nParameters: {Parameters}", command.CommandText, DescribeParameters(command));
        return ValueTask.FromResult(result);
    }

    private static string DescribeParameters(DbCommand command)
    {
        if (command.Parameters.Count == 0) return "(none)";
        var sb = new System.Text.StringBuilder();
        foreach (DbParameter p in command.Parameters)
        {
            sb.Append($"{p.ParameterName}={p.Value}, ");
        }
        return sb.ToString().TrimEnd(',', ' ');
    }
}