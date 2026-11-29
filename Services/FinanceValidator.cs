using FinTrack.API.Common;
using FinTrack.API.Models;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

/// <summary>
/// Shared business validation used by transactions and recurring schedules (README section 5).
/// </summary>
public interface IFinanceValidator
{
    Task<(Account Account, Category Category)> ValidateTransactionAsync(
        int userId, int accountId, int categoryId, string transactionType, decimal amount, CancellationToken ct);
}

public class FinanceValidator : IFinanceValidator
{
    private readonly IAccountRepository _accounts;
    private readonly ICategoryRepository _categories;

    public FinanceValidator(IAccountRepository accounts, ICategoryRepository categories)
    {
        _accounts = accounts; _categories = categories;
    }

    public async Task<(Account, Category)> ValidateTransactionAsync(
        int userId, int accountId, int categoryId, string transactionType, decimal amount, CancellationToken ct)
    {
        if (amount <= 0)
            throw new BadRequestException("Amount must be greater than zero.");

        if (transactionType is not (TransactionTypes.Income or TransactionTypes.Expense))
            throw new BadRequestException("Transaction type must be Income or Expense.");

        // 1-2: exists AND belongs to the logged-in user (repository filters by user id,
        //      so another user's account is indistinguishable from a missing one)
        var account = await _accounts.GetEntityAsync(userId, accountId, ct)
                      ?? throw new NotFoundException("Account not found.");

        // 3
        if (!account.IsActive)
            throw new BusinessRuleException("Account is inactive and cannot be used for new transactions.");

        // 4-5: exists and is a shared default or owned by this user
        var category = await _categories.GetAccessibleAsync(userId, categoryId, ct)
                       ?? throw new NotFoundException("Category not found.");

        if (!category.IsActive)
            throw new BusinessRuleException("Category is inactive and cannot be used for new transactions.");

        // 6
        if (!string.Equals(category.CategoryType, transactionType, StringComparison.Ordinal))
            throw new BusinessRuleException($"Category '{category.CategoryName}' is an {category.CategoryType} category and cannot be used for an {transactionType} transaction.");

        return (account, category);
    }
}
