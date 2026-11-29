using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[Route("api/budgets")]
public class BudgetsController : BaseApiController
{
    private readonly IBudgetService _service;
    public BudgetsController(IBudgetService service) => _service = service;

    /// <summary>Budgets for a month (defaults to the current month) with actual spend and utilisation.</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<BudgetResponse>>>> Get([FromQuery] DateOnly? month, CancellationToken ct) =>
        Success(await _service.GetByMonthAsync(UserId, month, ct));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BudgetResponse>>> Create(CreateBudgetRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(UserId, request, ct);
        return CreatedSuccess("/api/budgets", created);
    }
}
