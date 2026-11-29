using FinTrack.API.Data;
using FinTrack.API.DTOs;

namespace FinTrack.API.Repositories;

public interface IBudgetRepository
{
    Task<List<BudgetResponse>> GetByMonthAsync(int userId, DateOnly month, CancellationToken ct);
    Task<BudgetResponse?> GetByIdAsync(int userId, int budgetId, CancellationToken ct);
    Task<bool> ExistsAsync(int userId, int categoryId, DateOnly month, CancellationToken ct);
    Task<int> CreateAsync(int userId, int categoryId, DateOnly month, decimal amount, CancellationToken ct);
}

public class BudgetRepository : IBudgetRepository
{
    private readonly IDbExecutor _db;
    public BudgetRepository(IDbExecutor db) => _db = db;

    // Actual spend = expense transactions of the same user/category inside the budget month.
    private const string Select = @"
        SELECT b.budget_id, b.category_id, c.category_name, b.budget_month, b.budget_amount,
               COALESCE((SELECT SUM(t.amount) FROM transactions t
                         WHERE t.user_id = b.user_id AND t.category_id = b.category_id
                           AND t.transaction_type = 'Expense'
                           AND t.transaction_date >= b.budget_month
                           AND t.transaction_date <  (b.budget_month + INTERVAL '1 month')), 0) AS actual_expense
        FROM budgets b
        JOIN categories c ON c.category_id = b.category_id";

    public Task<List<BudgetResponse>> GetByMonthAsync(int userId, DateOnly month, CancellationToken ct) =>
        _db.QueryAsync<BudgetResponse>(
            $"{Select} WHERE b.user_id = @UserId AND b.budget_month = @Month ORDER BY c.category_name",
            new { UserId = userId, Month = month }, ct);

    public Task<BudgetResponse?> GetByIdAsync(int userId, int budgetId, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<BudgetResponse>(
            $"{Select} WHERE b.user_id = @UserId AND b.budget_id = @BudgetId",
            new { UserId = userId, BudgetId = budgetId }, ct);

    public async Task<bool> ExistsAsync(int userId, int categoryId, DateOnly month, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<bool>(
            "SELECT EXISTS (SELECT 1 FROM budgets WHERE user_id = @UserId AND category_id = @CategoryId AND budget_month = @Month)",
            new { UserId = userId, CategoryId = categoryId, Month = month }, ct);

    public async Task<int> CreateAsync(int userId, int categoryId, DateOnly month, decimal amount, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<int>(
            @"INSERT INTO budgets (user_id, category_id, budget_month, budget_amount)
              VALUES (@UserId, @CategoryId, @Month, @Amount) RETURNING budget_id",
            new { UserId = userId, CategoryId = categoryId, Month = month, Amount = amount }, ct);
}
