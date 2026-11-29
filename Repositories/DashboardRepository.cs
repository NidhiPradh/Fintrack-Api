using FinTrack.API.Common;
using FinTrack.API.Data;
using FinTrack.API.DTOs;

namespace FinTrack.API.Repositories;

public interface IDashboardRepository
{
    Task<decimal> GetTotalBalanceAsync(int userId, CancellationToken ct);
    Task<MonthTotals> GetMonthTotalsAsync(int userId, DateTime start, DateTime end, CancellationToken ct);
    Task<List<CategoryExpenseResponse>> GetExpenseBreakdownAsync(int userId, DateTime start, DateTime end, CancellationToken ct);
}

public class DashboardRepository : IDashboardRepository
{
    private readonly IDbExecutor _db;
    public DashboardRepository(IDbExecutor db) => _db = db;

    public async Task<decimal> GetTotalBalanceAsync(int userId, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<decimal>(
            $"SELECT COALESCE(SUM({SqlFragments.AccountBalance("a")}), 0) FROM accounts a WHERE a.user_id = @UserId AND a.is_active",
            new { UserId = userId }, ct);

    // Transfers are intentionally excluded: they are not income or expense.
    public async Task<MonthTotals> GetMonthTotalsAsync(int userId, DateTime start, DateTime end, CancellationToken ct) =>
        await _db.QueryFirstOrDefaultAsync<MonthTotals>(
            @"SELECT COALESCE(SUM(amount) FILTER (WHERE transaction_type = 'Income'), 0)  AS total_income,
                     COALESCE(SUM(amount) FILTER (WHERE transaction_type = 'Expense'), 0) AS total_expenses
              FROM transactions
              WHERE user_id = @UserId AND transaction_date >= @Start AND transaction_date < @End",
            new { UserId = userId, Start = start, End = end }, ct) ?? new MonthTotals();

    public Task<List<CategoryExpenseResponse>> GetExpenseBreakdownAsync(int userId, DateTime start, DateTime end, CancellationToken ct) =>
        _db.QueryAsync<CategoryExpenseResponse>(
            @"SELECT c.category_id, c.category_name, SUM(t.amount) AS total_amount
              FROM transactions t
              JOIN categories c ON c.category_id = t.category_id
              WHERE t.user_id = @UserId AND t.transaction_type = 'Expense'
                AND t.transaction_date >= @Start AND t.transaction_date < @End
              GROUP BY c.category_id, c.category_name
              ORDER BY total_amount DESC",
            new { UserId = userId, Start = start, End = end }, ct);
}
