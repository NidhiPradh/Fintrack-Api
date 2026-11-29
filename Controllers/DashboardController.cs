using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[Route("api/dashboard")]
public class DashboardController : BaseApiController
{
    private readonly IDashboardService _service;
    public DashboardController(IDashboardService service) => _service = service;

    /// <param name="month">Any date inside the month to report on (defaults to the current month), e.g. 2026-11-01.</param>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<DashboardResponse>>> Get([FromQuery] DateTime? month, CancellationToken ct) =>
        Success(await _service.GetAsync(UserId, month, ct));
}
