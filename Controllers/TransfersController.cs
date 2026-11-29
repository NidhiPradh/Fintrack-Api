using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[Route("api/transfers")]
public class TransfersController : BaseApiController
{
    private readonly ITransferService _service;
    public TransfersController(ITransferService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TransferResponse>>> Create(CreateTransferRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(UserId, request, ct);
        return CreatedSuccess("/api/transfers", created);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TransferResponse>>>> History(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default) =>
        Success(await _service.GetHistoryAsync(UserId, page, pageSize, ct));
}
