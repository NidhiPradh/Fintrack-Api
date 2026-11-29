using System.ComponentModel.DataAnnotations;
using FinTrack.API.Common;

namespace FinTrack.API.DTOs;

public class CreateSavingsGoalRequest
{
    [Required, StringLength(150, MinimumLength = 1)] public string GoalName { get; set; } = string.Empty;
    [Range(typeof(decimal), Limits.MinAmount, Limits.MaxAmount)] public decimal TargetAmount { get; set; }
    [Range(typeof(decimal), "0", Limits.MaxAmount)] public decimal CurrentAmount { get; set; }
    public DateOnly? TargetDate { get; set; }
}

public class UpdateSavingsGoalRequest : CreateSavingsGoalRequest
{
    [Required, RegularExpression(GoalStatuses.Pattern, ErrorMessage = "Status must be Active, Completed or Cancelled.")]
    public string Status { get; set; } = GoalStatuses.Active;
}

public class SavingsGoalResponse
{
    public int GoalId { get; set; }
    public string GoalName { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; }
    public DateOnly? TargetDate { get; set; }
    public string Status { get; set; } = string.Empty;

    public decimal ProgressPercent => TargetAmount == 0 ? 0 : Math.Round(CurrentAmount / TargetAmount * 100, 2);
}
