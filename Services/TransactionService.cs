using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

public interface ITransactionService
{
    Task<PagedResult<TransactionResponse>> SearchAsync(int userId, TransactionFilter filter, CancellationToken ct);
    Task<TransactionResponse> GetByIdAsync(int userId, int transactionId, CancellationToken ct);
    Task<TransactionResponse> CreateAsync(int userId, CreateTransactionRequest request, CancellationToken ct);
    Task<TransactionResponse> UpdateAsync(int userId, int transactionId, UpdateTransactionRequest request, CancellationToken ct);
    Task DeleteAsync(int userId, int transactionId, CancellationToken ct);
}

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactions;
    private readonly IFinanceValidator _validator;

    public TransactionService(ITransactionRepository transactions, IFinanceValidator validator)
    {
        _transactions = transactions; _validator = validator;
    }

    public Task<PagedResult<TransactionResponse>> SearchAsync(int userId, TransactionFilter filter, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(filter.Type) && filter.Type is not (TransactionTypes.Income or TransactionTypes.Expense))
            throw new BadRequestException("Type must be Income or Expense.");
        if (filter.From.HasValue && filter.To.HasValue && filter.From > filter.To)
            throw new BadRequestException("'From' must not be after 'To'.");

        return _transactions.SearchAsync(userId, filter, ct);
    }

    public async Task<TransactionResponse> GetByIdAsync(int userId, int transactionId, CancellationToken ct) =>
        await _transactions.GetByIdAsync(userId, transactionId, ct) ?? throw new NotFoundException("Transaction not found.");

    public async Task<TransactionResponse> CreateAsync(int userId, CreateTransactionRequest request, CancellationToken ct)
    {
        await _validator.ValidateTransactionAsync(userId, request.AccountId, request.CategoryId, request.TransactionType, request.Amount, ct);

        var id = await _transactions.CreateAsync(userId, request, request.TransactionDate ?? Clock.UtcNow, ct);
        return await GetByIdAsync(userId, id, ct);
    }

    public async Task<TransactionResponse> UpdateAsync(int userId, int transactionId, UpdateTransactionRequest request, CancellationToken ct)
    {
        var existing = await GetByIdAsync(userId, transactionId, ct);   // 404 if not the caller's
        await _validator.ValidateTransactionAsync(userId, request.AccountId, request.CategoryId, request.TransactionType, request.Amount, ct);

        await _transactions.UpdateAsync(userId, transactionId, request, request.TransactionDate ?? existing.TransactionDate, ct);
        return await GetByIdAsync(userId, transactionId, ct);
    }

    public async Task DeleteAsync(int userId, int transactionId, CancellationToken ct)
    {
        if (!await _transactions.DeleteAsync(userId, transactionId, ct))
            throw new NotFoundException("Transaction not found.");
    }
}
