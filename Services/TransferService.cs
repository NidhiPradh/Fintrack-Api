using FinTrack.API.Common;
using FinTrack.API.Data;
using FinTrack.API.DTOs;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

public interface ITransferService
{
    Task<TransferResponse> CreateAsync(int userId, CreateTransferRequest request, CancellationToken ct);
    Task<PagedResult<TransferResponse>> GetHistoryAsync(int userId, int page, int pageSize, CancellationToken ct);
}

public class TransferService : ITransferService
{
    private readonly IAccountRepository _accounts;
    private readonly ITransferRepository _transfers;
    private readonly IUnitOfWork _uow;

    public TransferService(IAccountRepository accounts, ITransferRepository transfers, IUnitOfWork uow)
    {
        _accounts = accounts; _transfers = transfers; _uow = uow;
    }

    public Task<PagedResult<TransferResponse>> GetHistoryAsync(int userId, int page, int pageSize, CancellationToken ct) =>
        _transfers.GetHistoryAsync(userId, page, pageSize, ct);

    public async Task<TransferResponse> CreateAsync(int userId, CreateTransferRequest request, CancellationToken ct)
    {
        if (request.FromAccountId == request.ToAccountId)
            throw new BadRequestException("Source and destination accounts must be different.");

        // One database transaction: lock both accounts -> check balance -> insert.
        // Locking (in id order) serialises concurrent transfers so the balance check cannot be raced.
        var transferId = await _uow.ExecuteInTransactionAsync(async () =>
        {
            var locked = await _accounts.GetForUpdateAsync(userId, new[] { request.FromAccountId, request.ToAccountId }, ct);
            var from = locked.FirstOrDefault(a => a.AccountId == request.FromAccountId)
                       ?? throw new NotFoundException("Source account not found.");
            var to = locked.FirstOrDefault(a => a.AccountId == request.ToAccountId)
                     ?? throw new NotFoundException("Destination account not found.");

            if (!from.IsActive || !to.IsActive)
                throw new BusinessRuleException("Both accounts must be active.");

            if (!string.Equals(from.CurrencyCode.Trim(), to.CurrencyCode.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException("Transfers between accounts with different currencies are not supported.");

            var balance = await _accounts.GetBalanceAsync(userId, from.AccountId, ct);
            if (balance < request.Amount)
                throw new BusinessRuleException($"Insufficient balance in '{from.AccountName}'. Available: {balance:0.00}.");

            return await _transfers.CreateAsync(userId, request, request.TransferDate ?? Clock.UtcNow, ct);
        }, ct);

        return (await _transfers.GetByIdAsync(userId, transferId, ct))!;
    }
}
