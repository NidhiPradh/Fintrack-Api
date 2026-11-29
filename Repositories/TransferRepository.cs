using FinTrack.API.Common;
using FinTrack.API.Data;
using FinTrack.API.DTOs;

namespace FinTrack.API.Repositories;

public interface ITransferRepository
{
    Task<int> CreateAsync(int userId, CreateTransferRequest request, DateTime date, CancellationToken ct);
    Task<TransferResponse?> GetByIdAsync(int userId, int transferId, CancellationToken ct);
    Task<PagedResult<TransferResponse>> GetHistoryAsync(int userId, int page, int pageSize, CancellationToken ct);
}

public class TransferRepository : ITransferRepository
{
    private readonly IDbExecutor _db;
    public TransferRepository(IDbExecutor db) => _db = db;

    private const string Select = @"
        SELECT tr.transfer_id, tr.from_account_id, fa.account_name AS from_account_name,
               tr.to_account_id, ta.account_name AS to_account_name,
               tr.amount, tr.transfer_date, tr.description
        FROM transfers tr
        JOIN accounts fa ON fa.account_id = tr.from_account_id
        JOIN accounts ta ON ta.account_id = tr.to_account_id";

    public async Task<int> CreateAsync(int userId, CreateTransferRequest r, DateTime date, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<int>(
            @"INSERT INTO transfers (user_id, from_account_id, to_account_id, amount, transfer_date, description)
              VALUES (@UserId, @FromAccountId, @ToAccountId, @Amount, @Date, @Description)
              RETURNING transfer_id",
            new { UserId = userId, r.FromAccountId, r.ToAccountId, r.Amount, Date = date, r.Description }, ct);

    public Task<TransferResponse?> GetByIdAsync(int userId, int transferId, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<TransferResponse>(
            $"{Select} WHERE tr.user_id = @UserId AND tr.transfer_id = @TransferId",
            new { UserId = userId, TransferId = transferId }, ct);

    public async Task<PagedResult<TransferResponse>> GetHistoryAsync(int userId, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var total = await _db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM transfers WHERE user_id = @UserId", new { UserId = userId }, ct);
        var items = await _db.QueryAsync<TransferResponse>(
            $"{Select} WHERE tr.user_id = @UserId ORDER BY tr.transfer_date DESC, tr.transfer_id DESC LIMIT @Limit OFFSET @Offset",
            new { UserId = userId, Limit = pageSize, Offset = (page - 1) * pageSize }, ct);

        return new PagedResult<TransferResponse> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }
}
