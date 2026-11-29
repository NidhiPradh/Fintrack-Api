using FinTrack.API.Data;
using FinTrack.API.DTOs;

namespace FinTrack.API.Repositories;

public interface ISavingsGoalRepository
{
    Task<List<SavingsGoalResponse>> GetAllAsync(int userId, string? status, CancellationToken ct);
    Task<SavingsGoalResponse?> GetByIdAsync(int userId, int goalId, CancellationToken ct);
    Task<int> CreateAsync(int userId, CreateSavingsGoalRequest request, string status, CancellationToken ct);
    Task<bool> UpdateAsync(int userId, int goalId, UpdateSavingsGoalRequest request, string status, CancellationToken ct);
}

public class SavingsGoalRepository : ISavingsGoalRepository
{
    private readonly IDbExecutor _db;
    public SavingsGoalRepository(IDbExecutor db) => _db = db;

    private const string Select =
        "SELECT goal_id, goal_name, target_amount, current_amount, target_date, status FROM savings_goals";

    public Task<List<SavingsGoalResponse>> GetAllAsync(int userId, string? status, CancellationToken ct)
    {
        var p = new Dictionary<string, object?> { ["UserId"] = userId };
        var filter = "";
        if (!string.IsNullOrWhiteSpace(status)) { filter = " AND status = @Status"; p["Status"] = status; }
        return _db.QueryAsync<SavingsGoalResponse>($"{Select} WHERE user_id = @UserId{filter} ORDER BY target_date NULLS LAST, goal_id", p, ct);
    }

    public Task<SavingsGoalResponse?> GetByIdAsync(int userId, int goalId, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<SavingsGoalResponse>($"{Select} WHERE user_id = @UserId AND goal_id = @GoalId",
            new { UserId = userId, GoalId = goalId }, ct);

    public async Task<int> CreateAsync(int userId, CreateSavingsGoalRequest r, string status, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<int>(
            @"INSERT INTO savings_goals (user_id, goal_name, target_amount, current_amount, target_date, status)
              VALUES (@UserId, @GoalName, @TargetAmount, @CurrentAmount, @TargetDate, @Status) RETURNING goal_id",
            new { UserId = userId, r.GoalName, r.TargetAmount, r.CurrentAmount, r.TargetDate, Status = status }, ct);

    public async Task<bool> UpdateAsync(int userId, int goalId, UpdateSavingsGoalRequest r, string status, CancellationToken ct) =>
        await _db.ExecuteAsync(
            @"UPDATE savings_goals
              SET goal_name = @GoalName, target_amount = @TargetAmount, current_amount = @CurrentAmount,
                  target_date = @TargetDate, status = @Status
              WHERE goal_id = @GoalId AND user_id = @UserId",
            new { UserId = userId, GoalId = goalId, r.GoalName, r.TargetAmount, r.CurrentAmount, r.TargetDate, Status = status }, ct) > 0;
}
