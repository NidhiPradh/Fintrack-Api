using FinTrack.API.Data;
using FinTrack.API.DTOs;
using FinTrack.API.Models;

namespace FinTrack.API.Repositories;

public interface IRecurringTransactionRepository
{
    Task<List<RecurringTransactionResponse>> GetAllAsync(int userId, CancellationToken ct);
    Task<RecurringTransactionResponse?> GetByIdAsync(int userId, int recurringId, CancellationToken ct);
    Task<int> CreateAsync(int userId, CreateRecurringTransactionRequest request, CancellationToken ct);
    Task<bool> DeactivateAsync(int userId, int recurringId, CancellationToken ct);

    // ---- processing (background job) ----
    Task<List<int>> GetDueIdsAsync(DateOnly today, CancellationToken ct);
    /// <summary>Locks the schedule if it is still due. SKIP LOCKED => another worker already has it.</summary>
    Task<RecurringTransaction?> GetDueForUpdateAsync(int recurringId, DateOnly today, CancellationToken ct);
    Task UpdateNextDueDateAsync(int recurringId, DateOnly nextDueDate, CancellationToken ct);
}

public class RecurringTransactionRepository : IRecurringTransactionRepository
{
    private readonly IDbExecutor _db;
    public RecurringTransactionRepository(IDbExecutor db) => _db = db;

    private const string Select = @"
        SELECT r.recurring_id, r.account_id, a.account_name, r.category_id, c.category_name,
               r.amount, r.transaction_type, r.frequency, r.next_due_date, r.is_active
        FROM recurring_transactions r
        JOIN accounts a   ON a.account_id = r.account_id
        JOIN categories c ON c.category_id = r.category_id";

    public Task<List<RecurringTransactionResponse>> GetAllAsync(int userId, CancellationToken ct) =>
        _db.QueryAsync<RecurringTransactionResponse>($"{Select} WHERE r.user_id = @UserId ORDER BY r.next_due_date", new { UserId = userId }, ct);

    public Task<RecurringTransactionResponse?> GetByIdAsync(int userId, int recurringId, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<RecurringTransactionResponse>($"{Select} WHERE r.user_id = @UserId AND r.recurring_id = @Id",
            new { UserId = userId, Id = recurringId }, ct);

    public async Task<int> CreateAsync(int userId, CreateRecurringTransactionRequest r, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<int>(
            @"INSERT INTO recurring_transactions (user_id, account_id, category_id, amount, transaction_type, frequency, next_due_date)
              VALUES (@UserId, @AccountId, @CategoryId, @Amount, @TransactionType, @Frequency, @NextDueDate)
              RETURNING recurring_id",
            new { UserId = userId, r.AccountId, r.CategoryId, r.Amount, r.TransactionType, r.Frequency, r.NextDueDate }, ct);

    public async Task<bool> DeactivateAsync(int userId, int recurringId, CancellationToken ct) =>
        await _db.ExecuteAsync("UPDATE recurring_transactions SET is_active = FALSE WHERE recurring_id = @Id AND user_id = @UserId",
            new { UserId = userId, Id = recurringId }, ct) > 0;

    public async Task<List<int>> GetDueIdsAsync(DateOnly today, CancellationToken ct)
    {
        var rows = await _db.QueryAsync<DueId>(
            "SELECT recurring_id AS id FROM recurring_transactions WHERE is_active AND next_due_date <= @Today ORDER BY recurring_id",
            new { Today = today }, ct);
        return rows.Select(x => x.Id).ToList();
    }

    public Task<RecurringTransaction?> GetDueForUpdateAsync(int recurringId, DateOnly today, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<RecurringTransaction>(
            @"SELECT recurring_id, user_id, account_id, category_id, amount, transaction_type, frequency, next_due_date, is_active
              FROM recurring_transactions
              WHERE recurring_id = @Id AND is_active AND next_due_date <= @Today
              FOR UPDATE SKIP LOCKED",
            new { Id = recurringId, Today = today }, ct);

    public Task UpdateNextDueDateAsync(int recurringId, DateOnly nextDueDate, CancellationToken ct) =>
        _db.ExecuteAsync("UPDATE recurring_transactions SET next_due_date = @Next WHERE recurring_id = @Id",
            new { Id = recurringId, Next = nextDueDate }, ct);

    private sealed class DueId { public int Id { get; set; } }
}
