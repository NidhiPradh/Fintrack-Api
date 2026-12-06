using System.Diagnostics;
using Npgsql;

namespace FinTrack.API.Data;

public sealed class DbExecutor : IDbExecutor
{
    private const int SlowQueryMs = 500;

    private readonly NpgsqlDataSource _dataSource;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DbExecutor> _logger;

    public DbExecutor(NpgsqlDataSource dataSource, IUnitOfWork unitOfWork, ILogger<DbExecutor> logger)
    {
        _dataSource = dataSource;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }


    public async Task<List<T>> QueryAsync<T>(string sql,object? param = null,CancellationToken ct = default) where T : new()
    {
        try
        {
            List<T> result = await RunAsync(sql, param, async cmd =>
            {
                await using var reader = await cmd.ExecuteReaderAsync(ct);

                List<T> data = await EntityMapper.MapAllAsync<T>(reader, ct);

                return data;
            }, ct);

            return result;
        }
        catch (Exception ex)
        {
            LogDbError(nameof(QueryAsync), sql, param, ex);
            throw;
        }
    }


    public async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? param = null, CancellationToken ct = default) where T : class, new()
    {
        try
        {
            return await RunAsync(sql, param, async cmd =>
            {
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                return await EntityMapper.MapFirstAsync<T>(reader, ct);
            }, ct);
        }
        catch (Exception ex)
        {
            LogDbError(nameof(QueryFirstOrDefaultAsync), sql, param, ex);
            throw;
        }
    }

    public async Task<T?> ExecuteScalarAsync<T>(string sql, object? param = null, CancellationToken ct = default)
    {
        try
        {
            return await RunAsync(sql, param, async cmd =>
            {
                var value = await cmd.ExecuteScalarAsync(ct);
                return value is null or DBNull ? default : (T?)DbValueConverter.Convert(value, typeof(T));
            }, ct);
        }
        catch (Exception ex)
        {
            LogDbError(nameof(ExecuteScalarAsync), sql, param, ex);
            throw;
        }
    }

    public async Task<int> ExecuteAsync(string sql, object? param = null, CancellationToken ct = default)
    {
        try
        {
            return await RunAsync(sql, param, cmd => cmd.ExecuteNonQueryAsync(ct), ct);
        }
        catch (Exception ex)
        {
            LogDbError(nameof(ExecuteAsync), sql, param, ex);
            throw;
        }
    }

    /// <summary>
    /// Uses the active unit-of-work transaction when present; otherwise opens a short-lived
    /// pooled connection for this single command.
    /// </summary>
    private async Task<TResult> RunAsync<TResult>(string sql, object? param, Func<NpgsqlCommand, Task<TResult>> action, CancellationToken ct)
    {
        var tx = _unitOfWork.Transaction;
        var connection = tx?.Connection;
        NpgsqlConnection? owned = null;

        try
        {
            if (connection is null)
            {
                owned = await _dataSource.OpenConnectionAsync(ct);
                connection = owned;
            }

            await using var command = new NpgsqlCommand(sql, connection, tx);
            ParameterBinder.Bind(command, param);

            var sw = Stopwatch.StartNew();
            var result = await action(command);
            sw.Stop();

            if (sw.ElapsedMilliseconds >= SlowQueryMs)
            {
                _logger.LogWarning("Slow query ({Elapsed} ms): {Sql}", sw.ElapsedMilliseconds, sql);
            }
            else
            {
                _logger.LogDebug("SQL ({Elapsed} ms): {Sql}", sw.ElapsedMilliseconds, sql);
            }

            return result;
        }
        finally
        {
            if (owned is not null)
            {
                await owned.DisposeAsync();
            }
        }
    }

    /// <summary>
    /// Logs the full database error (SQL state, message, detail, hint, table, column, constraint),
    /// the SQL text and the parameter values. Cancellations are not errors, so they are skipped.
    /// </summary>
    private void LogDbError(string method, string sql, object? param, Exception ex)
    {
        if (ex is OperationCanceledException)
        {
            return;
        }

        var parameters = DescribeParameters(param);

        if (ex is PostgresException pg)
        {
            _logger.LogError(ex,
                "PostgreSQL error in {Method}. SqlState={SqlState} | Message={Message} | Detail={Detail} | Hint={Hint} | " +
                "Schema={Schema} | Table={Table} | Column={Column} | Constraint={Constraint} | Position={Position}" +
                "{NewLine}SQL: {Sql}{NewLine}Parameters: {Parameters}",
                method, pg.SqlState, pg.MessageText, pg.Detail, pg.Hint,
                pg.SchemaName, pg.TableName, pg.ColumnName, pg.ConstraintName, pg.Position,
                Environment.NewLine, sql, Environment.NewLine, parameters);
        }
        else if (ex is NpgsqlException)
        {
            _logger.LogError(ex,
                "Database connection/driver error in {Method}: {Message}{NewLine}SQL: {Sql}{NewLine}Parameters: {Parameters}",
                method, ex.Message, Environment.NewLine, sql, Environment.NewLine, parameters);
        }
        else
        {
            _logger.LogError(ex,
                "Unexpected error in {Method}: {Message}{NewLine}SQL: {Sql}{NewLine}Parameters: {Parameters}",
                method, ex.Message, Environment.NewLine, sql, Environment.NewLine, parameters);
        }
    }

    private static string DescribeParameters(object? param)
    {
        if (param is null)
        {
            return "(none)";
        }

        try
        {
            if (param is IDictionary<string, object?> dict)
            {
                return string.Join(", ", dict.Select(kv => $"{kv.Key}={kv.Value ?? "NULL"}"));
            }

            return string.Join(", ", param.GetType().GetProperties()
                .Select(p => $"{p.Name}={p.GetValue(param) ?? "NULL"}"));
        }
        catch
        {
            return "(could not read parameters)";
        }
    }
}