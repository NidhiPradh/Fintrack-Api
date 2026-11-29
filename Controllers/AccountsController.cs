using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[Route("api/accounts")]
public class AccountsController : BaseApiController
{
    private readonly IAccountService _service;
    public AccountsController(IAccountService service) => _service = service;

    //[HttpGet]
    //public async Task<ActionResult<ApiResponse<List<AccountResponse>>>> GetAll([FromQuery] bool includeInactive, CancellationToken ct) =>
    //    Success(await _service.GetAllAsync(UserId, includeInactive, ct));
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AccountResponse>>>> GetAll([FromQuery] bool includeInactive, CancellationToken ct) 
    {
        var obj = await _service.GetAllAsync(UserId, includeInactive, ct);
        return Success(obj);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<AccountResponse>>> Get(int id, CancellationToken ct) =>
        Success(await _service.GetByIdAsync(UserId, id, ct));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AccountResponse>>> Create(CreateAccountRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(UserId, request, ct);
        return CreatedSuccess($"/api/accounts/{created.AccountId}", created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<AccountResponse>>> Update(int id, UpdateAccountRequest request, CancellationToken ct) =>
        Success(await _service.UpdateAsync(UserId, id, request, ct));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Deactivate(int id, CancellationToken ct)
    {
        await _service.DeactivateAsync(UserId, id, ct);
        return Success("Account deactivated.");
    }

    [HttpGet("{id:int}/balance")]
    public async Task<ActionResult<ApiResponse<AccountBalanceResponse>>> Balance(int id, CancellationToken ct) =>
        Success(await _service.GetBalanceAsync(UserId, id, ct));
}
