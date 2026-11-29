using FinTrack.API.Data;
using FinTrack.API.DTOs;
using FinTrack.API.Models;

namespace FinTrack.API.Repositories;

public interface ICategoryRepository
{
    Task<List<CategoryResponse>> GetAvailableAsync(int userId, string? type, CancellationToken ct);
    /// <summary>Returns the category only if it is a shared default or owned by the user.</summary>
    Task<Category?> GetAccessibleAsync(int userId, int categoryId, CancellationToken ct);
    Task<bool> NameExistsAsync(int userId, string name, string type, CancellationToken ct);
    Task<int> CreateAsync(int userId, string name, string type, CancellationToken ct);
}

public class CategoryRepository : ICategoryRepository
{
    private readonly IDbExecutor _db;
    public CategoryRepository(IDbExecutor db) => _db = db;

    public Task<List<CategoryResponse>> GetAvailableAsync(int userId, string? type, CancellationToken ct)
    {
        var p = new Dictionary<string, object?> { ["UserId"] = userId };
        var typeFilter = "";
        if (!string.IsNullOrWhiteSpace(type)) { typeFilter = " AND category_type = @Type"; p["Type"] = type; }

        return _db.QueryAsync<CategoryResponse>(
            $@"SELECT category_id, category_name, category_type, is_active, (user_id IS NULL) AS is_default
               FROM categories
               WHERE (user_id IS NULL OR user_id = @UserId) AND is_active{typeFilter}
               ORDER BY category_type, category_name", p, ct);
    }

    public Task<Category?> GetAccessibleAsync(int userId, int categoryId, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<Category>(
            @"SELECT category_id, user_id, category_name, category_type, is_active
              FROM categories
              WHERE category_id = @CategoryId AND (user_id IS NULL OR user_id = @UserId)",
            new { UserId = userId, CategoryId = categoryId }, ct);

    public async Task<bool> NameExistsAsync(int userId, string name, string type, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<bool>(
            @"SELECT EXISTS (SELECT 1 FROM categories
                             WHERE (user_id IS NULL OR user_id = @UserId)
                               AND LOWER(category_name) = LOWER(@Name) AND category_type = @Type)",
            new { UserId = userId, Name = name, Type = type }, ct);

    public async Task<int> CreateAsync(int userId, string name, string type, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<int>(
            @"INSERT INTO categories (user_id, category_name, category_type)
              VALUES (@UserId, @Name, @Type) RETURNING category_id",
            new { UserId = userId, Name = name, Type = type }, ct);
}
