using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[Route("api/transactions")]
public class TransactionsController : BaseApiController
{
    private readonly ITransactionService _service;
    public TransactionsController(ITransactionService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TransactionResponse>>>> Search([FromQuery] TransactionFilter filter, CancellationToken ct) =>
        Success(await _service.SearchAsync(UserId, filter, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<TransactionResponse>>> Get(int id, CancellationToken ct) =>
        Success(await _service.GetByIdAsync(UserId, id, ct));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TransactionResponse>>> Create(CreateTransactionRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(UserId, request, ct);
        return CreatedSuccess($"/api/transactions/{created.TransactionId}", created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<TransactionResponse>>> Update(int id, UpdateTransactionRequest request, CancellationToken ct) =>
        Success(await _service.UpdateAsync(UserId, id, request, ct));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(UserId, id, ct);
        return Success("Transaction deleted.");
    }
}
