using System.Text;
using FinTrack.API.Common;
using FinTrack.API.Data;
using FinTrack.API.DTOs;

namespace FinTrack.API.Repositories;

public interface ITransactionRepository
{
    Task<PagedResult<TransactionResponse>> SearchAsync(int userId, TransactionFilter filter, CancellationToken ct);
    Task<List<TransactionResponse>> GetRecentAsync(int userId, int count, CancellationToken ct);
    Task<TransactionResponse?> GetByIdAsync(int userId, int transactionId, CancellationToken ct);
    Task<int> CreateAsync(int userId, CreateTransactionRequest request, DateTime date, CancellationToken ct);
    Task<bool> UpdateAsync(int userId, int transactionId, UpdateTransactionRequest request, DateTime date, CancellationToken ct);
    Task<bool> DeleteAsync(int userId, int transactionId, CancellationToken ct);
}

public class TransactionRepository : ITransactionRepository
{
    private readonly IDbExecutor _db;
    public TransactionRepository(IDbExecutor db) => _db = db;

    private const string Select = @"
        SELECT t.transaction_id, t.account_id, a.account_name, t.category_id, c.category_name,
               t.amount, t.transaction_type, t.description, t.transaction_date, t.created_at
        FROM transactions t
        JOIN accounts a   ON a.account_id = t.account_id
        JOIN categories c ON c.category_id = t.category_id";

    public async Task<PagedResult<TransactionResponse>> SearchAsync(int userId, TransactionFilter f, CancellationToken ct)
    {
        var where = new StringBuilder("t.user_id = @UserId");
        var p = new Dictionary<string, object?> { ["UserId"] = userId };

        if (f.From.HasValue) { where.Append(" AND t.transaction_date >= @From"); p["From"] = f.From.Value.Date; }
        if (f.To.HasValue) { where.Append(" AND t.transaction_date < @To"); p["To"] = f.To.Value.Date.AddDays(1); }
        if (f.AccountId.HasValue) { where.Append(" AND t.account_id = @AccountId"); p["AccountId"] = f.AccountId.Value; }
        if (f.CategoryId.HasValue) { where.Append(" AND t.category_id = @CategoryId"); p["CategoryId"] = f.CategoryId.Value; }
        if (!string.IsNullOrWhiteSpace(f.Type)) { where.Append(" AND t.transaction_type = @Type"); p["Type"] = f.Type; }

        var total = await _db.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM transactions t WHERE {where}", p, ct);

        var page = Math.Max(f.Page, 1);
        var size = Math.Clamp(f.PageSize, 1, 100);
        p["Limit"] = size;
        p["Offset"] = (page - 1) * size;

        var items = await _db.QueryAsync<TransactionResponse>(
            $"{Select} WHERE {where} ORDER BY t.transaction_date DESC, t.transaction_id DESC LIMIT @Limit OFFSET @Offset", p, ct);

        return new PagedResult<TransactionResponse> { Items = items, Page = page, PageSize = size, TotalCount = total };
    }

    public Task<List<TransactionResponse>> GetRecentAsync(int userId, int count, CancellationToken ct) =>
        _db.QueryAsync<TransactionResponse>(
            $"{Select} WHERE t.user_id = @UserId ORDER BY t.transaction_date DESC, t.transaction_id DESC LIMIT @Count",
            new { UserId = userId, Count = count }, ct);

    public Task<TransactionResponse?> GetByIdAsync(int userId, int transactionId, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<TransactionResponse>(
            $"{Select} WHERE t.user_id = @UserId AND t.transaction_id = @TransactionId",
            new { UserId = userId, TransactionId = transactionId }, ct);

    public async Task<int> CreateAsync(int userId, CreateTransactionRequest r, DateTime date, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<int>(
            @"INSERT INTO transactions (user_id, account_id, category_id, amount, transaction_type, description, transaction_date)
              VALUES (@UserId, @AccountId, @CategoryId, @Amount, @TransactionType, @Description, @Date)
              RETURNING transaction_id",
            new { UserId = userId, r.AccountId, r.CategoryId, r.Amount, r.TransactionType, r.Description, Date = date }, ct);

    public async Task<bool> UpdateAsync(int userId, int transactionId, UpdateTransactionRequest r, DateTime date, CancellationToken ct) =>
        await _db.ExecuteAsync(
            @"UPDATE transactions
              SET account_id = @AccountId, category_id = @CategoryId, amount = @Amount,
                  transaction_type = @TransactionType, description = @Description, transaction_date = @Date
              WHERE transaction_id = @TransactionId AND user_id = @UserId",
            new { UserId = userId, TransactionId = transactionId, r.AccountId, r.CategoryId, r.Amount, r.TransactionType, r.Description, Date = date }, ct) > 0;

    public async Task<bool> DeleteAsync(int userId, int transactionId, CancellationToken ct) =>
        await _db.ExecuteAsync("DELETE FROM transactions WHERE transaction_id = @TransactionId AND user_id = @UserId",
            new { UserId = userId, TransactionId = transactionId }, ct) > 0;
}
