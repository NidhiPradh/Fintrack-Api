namespace FinTrack.API.Data;

/// <summary>
/// The single generic gateway to PostgreSQL. All repositories use this and never touch Npgsql directly.
/// </summary>
public interface IDbExecutor
{
    /// <summary>Runs a query and maps every row to T.</summary>
    Task<List<T>> QueryAsync<T>(string sql, object? param = null, CancellationToken ct = default) where T : new();

    /// <summary>Runs a query and maps the first row to T (null if no rows).</summary>
    Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? param = null, CancellationToken ct = default) where T : class, new();

    /// <summary>Returns the first column of the first row converted to T (default if null / no rows).</summary>
    Task<T?> ExecuteScalarAsync<T>(string sql, object? param = null, CancellationToken ct = default);

    /// <summary>Runs INSERT/UPDATE/DELETE and returns affected rows.</summary>
    Task<int> ExecuteAsync(string sql, object? param = null, CancellationToken ct = default);
}
