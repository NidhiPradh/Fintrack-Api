using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[Route("api/categories")]
public class CategoriesController : BaseApiController
{
    private readonly ICategoryService _service;
    public CategoriesController(ICategoryService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CategoryResponse>>>> GetAll([FromQuery] string? type, CancellationToken ct) =>
        Success(await _service.GetAvailableAsync(UserId, type, ct));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CategoryResponse>>> Create(CreateCategoryRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(UserId, request, ct);
        return CreatedSuccess("/api/categories", created);
    }
}
