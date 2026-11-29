using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAvailableAsync(int userId, string? type, CancellationToken ct);
    Task<CategoryResponse> CreateAsync(int userId, CreateCategoryRequest request, CancellationToken ct);
}

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    public CategoryService(ICategoryRepository categories) => _categories = categories;

    public Task<List<CategoryResponse>> GetAvailableAsync(int userId, string? type, CancellationToken ct) =>
        _categories.GetAvailableAsync(userId, type, ct);

    public async Task<CategoryResponse> CreateAsync(int userId, CreateCategoryRequest request, CancellationToken ct)
    {
        var name = request.CategoryName.Trim();

        if (await _categories.NameExistsAsync(userId, name, request.CategoryType, ct))
            throw new ConflictException($"A {request.CategoryType} category named '{name}' already exists.");

        var id = await _categories.CreateAsync(userId, name, request.CategoryType, ct);
        return new CategoryResponse { CategoryId = id, CategoryName = name, CategoryType = request.CategoryType, IsDefault = false, IsActive = true };
    }
}
