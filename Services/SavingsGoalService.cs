using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

public interface ISavingsGoalService
{
    Task<List<SavingsGoalResponse>> GetAllAsync(int userId, string? status, CancellationToken ct);
    Task<SavingsGoalResponse> CreateAsync(int userId, CreateSavingsGoalRequest request, CancellationToken ct);
    Task<SavingsGoalResponse> UpdateAsync(int userId, int goalId, UpdateSavingsGoalRequest request, CancellationToken ct);
}

public class SavingsGoalService : ISavingsGoalService
{
    private readonly ISavingsGoalRepository _goals;
    public SavingsGoalService(ISavingsGoalRepository goals) => _goals = goals;

    public Task<List<SavingsGoalResponse>> GetAllAsync(int userId, string? status, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(status) && !System.Text.RegularExpressions.Regex.IsMatch(status, GoalStatuses.Pattern))
            throw new BadRequestException("Status must be Active, Completed or Cancelled.");
        return _goals.GetAllAsync(userId, status, ct);
    }

    public async Task<SavingsGoalResponse> CreateAsync(int userId, CreateSavingsGoalRequest request, CancellationToken ct)
    {
        ValidateAmounts(request);
        var status = request.CurrentAmount >= request.TargetAmount ? GoalStatuses.Completed : GoalStatuses.Active;
        var id = await _goals.CreateAsync(userId, request, status, ct);
        return (await _goals.GetByIdAsync(userId, id, ct))!;
    }

    public async Task<SavingsGoalResponse> UpdateAsync(int userId, int goalId, UpdateSavingsGoalRequest request, CancellationToken ct)
    {
        _ = await _goals.GetByIdAsync(userId, goalId, ct) ?? throw new NotFoundException("Savings goal not found.");
        ValidateAmounts(request);

        var status = request.Status;
        if (status == GoalStatuses.Completed && request.CurrentAmount < request.TargetAmount)
            throw new BusinessRuleException("A goal can only be Completed when the current amount has reached the target.");
        if (status == GoalStatuses.Active && request.CurrentAmount >= request.TargetAmount)
            status = GoalStatuses.Completed;   // target reached -> complete automatically

        await _goals.UpdateAsync(userId, goalId, request, status, ct);
        return (await _goals.GetByIdAsync(userId, goalId, ct))!;
    }

    private static void ValidateAmounts(CreateSavingsGoalRequest r)
    {
        if (r.TargetAmount <= 0) throw new BadRequestException("Target amount must be greater than zero.");
        if (r.CurrentAmount < 0) throw new BadRequestException("Current amount cannot be negative.");
        if (r.CurrentAmount > r.TargetAmount) throw new BusinessRuleException("Current amount cannot exceed the target amount.");
    }
}
