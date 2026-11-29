namespace FinTrack.API.DTOs;

public class MonthTotals
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
}

public class CategoryExpenseResponse
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal Percentage { get; set; }
}

public class DashboardResponse
{
    public DateOnly Month { get; set; }
    public decimal TotalBalance { get; set; }
    public decimal MonthlyIncome { get; set; }
    public decimal MonthlyExpenses { get; set; }
    public decimal MonthlySavings { get; set; }
    /// <summary>Null when monthly income is zero.</summary>
    public decimal? SavingsRate { get; set; }
    public IReadOnlyList<TransactionResponse> RecentTransactions { get; set; } = Array.Empty<TransactionResponse>();
    public IReadOnlyList<CategoryExpenseResponse> ExpenseBreakdown { get; set; } = Array.Empty<CategoryExpenseResponse>();
    public IReadOnlyList<BudgetResponse> Budgets { get; set; } = Array.Empty<BudgetResponse>();
    public IReadOnlyList<SavingsGoalResponse> ActiveGoals { get; set; } = Array.Empty<SavingsGoalResponse>();
}
