using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

public interface IAccountService
{
    Task<List<AccountResponse>> GetAllAsync(int userId, bool includeInactive, CancellationToken ct);
    Task<AccountResponse> GetByIdAsync(int userId, int accountId, CancellationToken ct);
    Task<AccountResponse> CreateAsync(int userId, CreateAccountRequest request, CancellationToken ct);
    Task<AccountResponse> UpdateAsync(int userId, int accountId, UpdateAccountRequest request, CancellationToken ct);
    Task DeactivateAsync(int userId, int accountId, CancellationToken ct);
    Task<AccountBalanceResponse> GetBalanceAsync(int userId, int accountId, CancellationToken ct);
}

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accounts;
    public AccountService(IAccountRepository accounts) => _accounts = accounts;

    public Task<List<AccountResponse>> GetAllAsync(int userId, bool includeInactive, CancellationToken ct) =>
        _accounts.GetAllAsync(userId, includeInactive, ct);

    public async Task<AccountResponse> GetByIdAsync(int userId, int accountId, CancellationToken ct) =>
        await _accounts.GetResponseByIdAsync(userId, accountId, ct) ?? throw new NotFoundException("Account not found.");

    public async Task<AccountResponse> CreateAsync(int userId, CreateAccountRequest request, CancellationToken ct)
    {
        request.AccountName = request.AccountName.Trim();
        var id = await _accounts.CreateAsync(userId, request, ct);
        return await GetByIdAsync(userId, id, ct);
    }

    public async Task<AccountResponse> UpdateAsync(int userId, int accountId, UpdateAccountRequest request, CancellationToken ct)
    {
        var existing = await _accounts.GetEntityAsync(userId, accountId, ct) ?? throw new NotFoundException("Account not found.");
        if (!existing.IsActive)
            throw new BusinessRuleException("Inactive accounts cannot be modified.");

        request.AccountName = request.AccountName.Trim();
        await _accounts.UpdateAsync(userId, accountId, request, ct);
        return await GetByIdAsync(userId, accountId, ct);
    }

    // Soft delete: financial history must be preserved.
    public async Task DeactivateAsync(int userId, int accountId, CancellationToken ct)
    {
        if (!await _accounts.DeactivateAsync(userId, accountId, ct))
            throw new NotFoundException("Account not found.");
    }

    public async Task<AccountBalanceResponse> GetBalanceAsync(int userId, int accountId, CancellationToken ct)
    {
        var account = await _accounts.GetEntityAsync(userId, accountId, ct) ?? throw new NotFoundException("Account not found.");
        return new AccountBalanceResponse
        {
            AccountId = account.AccountId,
            AccountName = account.AccountName,
            CurrencyCode = account.CurrencyCode,
            CurrentBalance = await _accounts.GetBalanceAsync(userId, accountId, ct)
        };
    }
}
