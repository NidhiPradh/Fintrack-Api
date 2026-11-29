using System.ComponentModel.DataAnnotations;
using FinTrack.API.Common;

namespace FinTrack.API.DTOs;

public class CreateBudgetRequest
{
    [Required] public int CategoryId { get; set; }
    /// <summary>Any date in the month; it is normalised to the first day.</summary>
    [Required] public DateOnly BudgetMonth { get; set; }
    [Range(typeof(decimal), Limits.MinAmount, Limits.MaxAmount, ErrorMessage = "BudgetAmount must be greater than zero.")]
    public decimal BudgetAmount { get; set; }
}

public class BudgetResponse
{
    public int BudgetId { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateOnly BudgetMonth { get; set; }
    public decimal BudgetAmount { get; set; }
    public decimal ActualExpense { get; set; }

    // Computed (get-only => never written by the mapper)
    public decimal RemainingBudget => BudgetAmount - ActualExpense;
    public decimal UtilizationPercent => BudgetAmount == 0 ? 0 : Math.Round(ActualExpense / BudgetAmount * 100, 2);
    public bool IsOverspent => ActualExpense > BudgetAmount;
}
