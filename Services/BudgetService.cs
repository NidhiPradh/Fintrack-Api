using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

public interface IBudgetService
{
    Task<List<BudgetResponse>> GetByMonthAsync(int userId, DateOnly? month, CancellationToken ct);
    Task<BudgetResponse> CreateAsync(int userId, CreateBudgetRequest request, CancellationToken ct);
}

public class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _budgets;
    private readonly ICategoryRepository _categories;

    public BudgetService(IBudgetRepository budgets, ICategoryRepository categories)
    {
        _budgets = budgets; _categories = categories;
    }

    private static DateOnly FirstOfMonth(DateOnly d) => new(d.Year, d.Month, 1);

    public Task<List<BudgetResponse>> GetByMonthAsync(int userId, DateOnly? month, CancellationToken ct) =>
        _budgets.GetByMonthAsync(userId, FirstOfMonth(month ?? Clock.Today), ct);

    public async Task<BudgetResponse> CreateAsync(int userId, CreateBudgetRequest request, CancellationToken ct)
    {
        var month = FirstOfMonth(request.BudgetMonth);

        var category = await _categories.GetAccessibleAsync(userId, request.CategoryId, ct)
                       ?? throw new NotFoundException("Category not found.");

        if (category.CategoryType != TransactionTypes.Expense)
            throw new BusinessRuleException("Budgets can only be created for Expense categories.");
        if (!category.IsActive)
            throw new BusinessRuleException("Category is inactive.");

        if (await _budgets.ExistsAsync(userId, request.CategoryId, month, ct))
            throw new ConflictException($"A budget for '{category.CategoryName}' already exists for {month:yyyy-MM}.");

        var id = await _budgets.CreateAsync(userId, request.CategoryId, month, request.BudgetAmount, ct);
        return (await _budgets.GetByIdAsync(userId, id, ct))!;
    }
}
