using Npgsql;

namespace FinTrack.API.Data;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly NpgsqlDataSource _dataSource;
    private NpgsqlConnection? _connection;

    public NpgsqlTransaction? Transaction { get; private set; }

    public UnitOfWork(NpgsqlDataSource dataSource) => _dataSource = dataSource;

    public async Task BeginAsync(CancellationToken ct = default)
    {
        if (Transaction is not null)
            throw new InvalidOperationException("A transaction is already active.");

        _connection = await _dataSource.OpenConnectionAsync(ct);
        Transaction = await _connection.BeginTransactionAsync(ct);
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (Transaction is null) return;
        await Transaction.CommitAsync(ct);
        await CleanupAsync();
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (Transaction is null) return;
        try { await Transaction.RollbackAsync(ct); }
        finally { await CleanupAsync(); }
    }

    public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> work, CancellationToken ct = default)
    {
        if (Transaction is not null)            // already inside a transaction -> join it
            return await work();

        await BeginAsync(ct);
        try
        {
            var result = await work();
            await CommitAsync(ct);
            return result;
        }
        catch
        {
            await RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task ExecuteInTransactionAsync(Func<Task> work, CancellationToken ct = default) =>
        await ExecuteInTransactionAsync<bool>(async () => { await work(); return true; }, ct);

    private async Task CleanupAsync()
    {
        if (Transaction is not null) { await Transaction.DisposeAsync(); Transaction = null; }
        if (_connection is not null) { await _connection.DisposeAsync(); _connection = null; }
    }

    public async ValueTask DisposeAsync()
    {
        if (Transaction is not null)
        {
            try { await Transaction.RollbackAsync(); } catch { /* connection may already be broken */ }
        }
        await CleanupAsync();
    }
}
