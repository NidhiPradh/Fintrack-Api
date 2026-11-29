using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[Route("api/savings-goals")]
public class SavingsGoalsController : BaseApiController
{
    private readonly ISavingsGoalService _service;
    public SavingsGoalsController(ISavingsGoalService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<SavingsGoalResponse>>>> GetAll([FromQuery] string? status, CancellationToken ct) =>
        Success(await _service.GetAllAsync(UserId, status, ct));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<SavingsGoalResponse>>> Create(CreateSavingsGoalRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(UserId, request, ct);
        return CreatedSuccess($"/api/savings-goals/{created.GoalId}", created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<SavingsGoalResponse>>> Update(int id, UpdateSavingsGoalRequest request, CancellationToken ct) =>
        Success(await _service.UpdateAsync(UserId, id, request, ct));
}
