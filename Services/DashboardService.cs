using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

public interface IDashboardService
{
    Task<DashboardResponse> GetAsync(int userId, DateTime? month, CancellationToken ct);
}

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboard;
    private readonly ITransactionRepository _transactions;
    private readonly IBudgetRepository _budgets;
    private readonly ISavingsGoalRepository _goals;

    public DashboardService(IDashboardRepository dashboard, ITransactionRepository transactions,
                            IBudgetRepository budgets, ISavingsGoalRepository goals)
    {
        _dashboard = dashboard; _transactions = transactions; _budgets = budgets; _goals = goals;
    }

    public async Task<DashboardResponse> GetAsync(int userId, DateTime? month, CancellationToken ct)
    {
        var reference = month ?? DateTime.Now;
        var start = new DateTime(reference.Year, reference.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var end = start.AddMonths(1);

        var totals = await _dashboard.GetMonthTotalsAsync(userId, start, end, ct);
        var savings = totals.TotalIncome - totals.TotalExpenses;

        var breakdown = await _dashboard.GetExpenseBreakdownAsync(userId, start, end, ct);
        foreach (var item in breakdown)
            item.Percentage = totals.TotalExpenses == 0 ? 0 : Math.Round(item.TotalAmount / totals.TotalExpenses * 100, 2);

        return new DashboardResponse
        {
            Month = DateOnly.FromDateTime(start),
            TotalBalance = await _dashboard.GetTotalBalanceAsync(userId, ct),
            MonthlyIncome = totals.TotalIncome,
            MonthlyExpenses = totals.TotalExpenses,
            MonthlySavings = savings,
            SavingsRate = totals.TotalIncome == 0 ? null : Math.Round(savings / totals.TotalIncome * 100, 2),
            RecentTransactions = await _transactions.GetRecentAsync(userId, 10, ct),
            ExpenseBreakdown = breakdown,
            Budgets = await _budgets.GetByMonthAsync(userId, DateOnly.FromDateTime(start), ct),
            ActiveGoals = await _goals.GetAllAsync(userId, GoalStatuses.Active, ct)
        };
    }
}
