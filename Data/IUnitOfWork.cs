using Npgsql;

namespace FinTrack.API.Data;

/// <summary>
/// Scoped (per request / per job run) transaction boundary.
/// While a transaction is active, every IDbExecutor call automatically enlists in it.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    NpgsqlTransaction? Transaction { get; }
    Task BeginAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);

    /// <summary>Runs <paramref name="work"/> atomically. Joins the current transaction if one is already open.</summary>
    Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> work, CancellationToken ct = default);
    Task ExecuteInTransactionAsync(Func<Task> work, CancellationToken ct = default);
}
