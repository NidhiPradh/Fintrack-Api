using FinTrack.API.Common;
using FinTrack.API.Data;
using FinTrack.API.DTOs;
using FinTrack.API.Models;

namespace FinTrack.API.Repositories;

public interface IAccountRepository
{
    Task<List<AccountResponse>> GetAllAsync(int userId, bool includeInactive, CancellationToken ct);
    Task<AccountResponse?> GetResponseByIdAsync(int userId, int accountId, CancellationToken ct);
    Task<Account?> GetEntityAsync(int userId, int accountId, CancellationToken ct);
    /// <summary>Locks the accounts (ordered by id to avoid deadlocks). Call inside a transaction.</summary>
    Task<List<Account>> GetForUpdateAsync(int userId, int[] accountIds, CancellationToken ct);
    Task<decimal> GetBalanceAsync(int userId, int accountId, CancellationToken ct);
    Task<int> CreateAsync(int userId, CreateAccountRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int userId, int accountId, UpdateAccountRequest request, CancellationToken ct);
    Task<bool> DeactivateAsync(int userId, int accountId, CancellationToken ct);
}

public class AccountRepository : IAccountRepository
{
    private readonly IDbExecutor _db;
    public AccountRepository(IDbExecutor db) => _db = db;

    private static readonly string ResponseSelect = $@"
        SELECT a.account_id, a.account_name, a.account_type, a.opening_balance, a.currency_code,
               a.created_at, a.is_active, {SqlFragments.AccountBalance("a")} AS current_balance
        FROM accounts a";

    private const string EntitySelect =
        "SELECT account_id, user_id, account_name, account_type, opening_balance, currency_code, created_at, is_active FROM accounts";

    public Task<List<AccountResponse>> GetAllAsync(int userId, bool includeInactive, CancellationToken ct) =>
        _db.QueryAsync<AccountResponse>(
            $"{ResponseSelect} WHERE a.user_id = @UserId {(includeInactive ? "" : "AND a.is_active")} ORDER BY a.account_name",
            new { UserId = userId }, ct);

    public Task<AccountResponse?> GetResponseByIdAsync(int userId, int accountId, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<AccountResponse>(
            $"{ResponseSelect} WHERE a.user_id = @UserId AND a.account_id = @AccountId",
            new { UserId = userId, AccountId = accountId }, ct);

    public Task<Account?> GetEntityAsync(int userId, int accountId, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<Account>(
            $"{EntitySelect} WHERE user_id = @UserId AND account_id = @AccountId",
            new { UserId = userId, AccountId = accountId }, ct);

    public Task<List<Account>> GetForUpdateAsync(int userId, int[] accountIds, CancellationToken ct) =>
        _db.QueryAsync<Account>(
            $"{EntitySelect} WHERE user_id = @UserId AND account_id = ANY(@Ids) ORDER BY account_id FOR UPDATE",
            new { UserId = userId, Ids = accountIds }, ct);

    public async Task<decimal> GetBalanceAsync(int userId, int accountId, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<decimal>(
            $"SELECT {SqlFragments.AccountBalance("a")} FROM accounts a WHERE a.user_id = @UserId AND a.account_id = @AccountId",
            new { UserId = userId, AccountId = accountId }, ct);

    public async Task<int> CreateAsync(int userId, CreateAccountRequest r, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<int>(
            @"INSERT INTO accounts (user_id, account_name, account_type, opening_balance, currency_code)
              VALUES (@UserId, @AccountName, @AccountType, @OpeningBalance, @CurrencyCode)
              RETURNING account_id",
            new { UserId = userId, r.AccountName, r.AccountType, r.OpeningBalance, CurrencyCode = r.CurrencyCode.ToUpperInvariant() }, ct);

    public async Task<bool> UpdateAsync(int userId, int accountId, UpdateAccountRequest r, CancellationToken ct) =>
        await _db.ExecuteAsync(
            @"UPDATE accounts SET account_name = @AccountName, account_type = @AccountType, opening_balance = @OpeningBalance
              WHERE account_id = @AccountId AND user_id = @UserId",
            new { UserId = userId, AccountId = accountId, r.AccountName, r.AccountType, r.OpeningBalance }, ct) > 0;

    public async Task<bool> DeactivateAsync(int userId, int accountId, CancellationToken ct) =>
        await _db.ExecuteAsync(
            "UPDATE accounts SET is_active = FALSE WHERE account_id = @AccountId AND user_id = @UserId",
            new { UserId = userId, AccountId = accountId }, ct) > 0;
}
