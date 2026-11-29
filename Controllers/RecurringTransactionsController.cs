using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[Route("api/recurring-transactions")]
public class RecurringTransactionsController : BaseApiController
{
    private readonly IRecurringTransactionService _service;
    public RecurringTransactionsController(IRecurringTransactionService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<RecurringTransactionResponse>>>> GetAll(CancellationToken ct) =>
        Success(await _service.GetAllAsync(UserId, ct));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<RecurringTransactionResponse>>> Create(CreateRecurringTransactionRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(UserId, request, ct);
        return CreatedSuccess($"/api/recurring-transactions/{created.RecurringId}", created);
    }

    /// <summary>Stops a schedule (soft delete; generated transactions are kept).</summary>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Deactivate(int id, CancellationToken ct)
    {
        await _service.DeactivateAsync(UserId, id, ct);
        return Success("Recurring transaction deactivated.");
    }
}
