using FinTrack.API.Common;
using FinTrack.API.Data;
using FinTrack.API.DTOs;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

public interface IRecurringTransactionService
{
    Task<List<RecurringTransactionResponse>> GetAllAsync(int userId, CancellationToken ct);
    Task<RecurringTransactionResponse> CreateAsync(int userId, CreateRecurringTransactionRequest request, CancellationToken ct);
    Task DeactivateAsync(int userId, int recurringId, CancellationToken ct);

    /// <summary>Materialises every due schedule into real transactions. Safe to run repeatedly/concurrently.</summary>
    Task<int> ProcessDueAsync(DateOnly today, CancellationToken ct);
}

public class RecurringTransactionService : IRecurringTransactionService
{
    private const int MaxCatchUpPerRun = 366;

    private readonly IRecurringTransactionRepository _recurring;
    private readonly ITransactionRepository _transactions;
    private readonly IAccountRepository _accounts;
    private readonly ICategoryRepository _categories;
    private readonly IFinanceValidator _validator;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<RecurringTransactionService> _logger;

    public RecurringTransactionService(
        IRecurringTransactionRepository recurring, ITransactionRepository transactions,
        IAccountRepository accounts, ICategoryRepository categories,
        IFinanceValidator validator, IUnitOfWork uow, ILogger<RecurringTransactionService> logger)
    {
        _recurring = recurring; _transactions = transactions; _accounts = accounts;
        _categories = categories; _validator = validator; _uow = uow; _logger = logger;
    }

    public Task<List<RecurringTransactionResponse>> GetAllAsync(int userId, CancellationToken ct) =>
        _recurring.GetAllAsync(userId, ct);

    public async Task<RecurringTransactionResponse> CreateAsync(int userId, CreateRecurringTransactionRequest request, CancellationToken ct)
    {
        await _validator.ValidateTransactionAsync(userId, request.AccountId, request.CategoryId, request.TransactionType, request.Amount, ct);
        var id = await _recurring.CreateAsync(userId, request, ct);
        return (await _recurring.GetByIdAsync(userId, id, ct))!;
    }

    public async Task DeactivateAsync(int userId, int recurringId, CancellationToken ct)
    {
        if (!await _recurring.DeactivateAsync(userId, recurringId, ct))
            throw new NotFoundException("Recurring transaction not found.");
    }

    public async Task<int> ProcessDueAsync(DateOnly today, CancellationToken ct)
    {
        var dueIds = await _recurring.GetDueIdsAsync(today, ct);
        var created = 0;

        foreach (var id in dueIds)
        {
            try
            {
                // One DB transaction per schedule: a failing schedule never blocks the others.
                created += await _uow.ExecuteInTransactionAsync(() => ProcessOneAsync(id, today, ct), ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Failed to process recurring transaction {RecurringId}", id);
            }
        }
        return created;
    }

    private async Task<int> ProcessOneAsync(int recurringId, DateOnly today, CancellationToken ct)
    {
        // Idempotency: row lock + re-check "still due" inside the transaction.
        // A second worker either skips (SKIP LOCKED) or sees the already-advanced next_due_date.
        var schedule = await _recurring.GetDueForUpdateAsync(recurringId, today, ct);
        if (schedule is null) return 0;

        var account = await _accounts.GetEntityAsync(schedule.UserId, schedule.AccountId, ct);
        var category = await _categories.GetAccessibleAsync(schedule.UserId, schedule.CategoryId, ct);
        if (account is not { IsActive: true } || category is not { IsActive: true })
        {
            _logger.LogWarning("Recurring {RecurringId} skipped: account or category is inactive.", recurringId);
            return 0;
        }

        var created = 0;
        var due = schedule.NextDueDate;

        while (due <= today && created < MaxCatchUpPerRun)
        {
            var request = new CreateTransactionRequest
            {
                AccountId = schedule.AccountId,
                CategoryId = schedule.CategoryId,
                Amount = schedule.Amount,
                TransactionType = schedule.TransactionType,
                Description = $"Recurring {schedule.Frequency.ToLowerInvariant()} {schedule.TransactionType.ToLowerInvariant()}"
            };
            await _transactions.CreateAsync(schedule.UserId, request, due.ToDateTime(TimeOnly.MinValue), ct);

            due = Advance(due, schedule.Frequency);
            created++;
        }

        await _recurring.UpdateNextDueDateAsync(recurringId, due, ct);
        return created;
    }

    private static DateOnly Advance(DateOnly date, string frequency) => frequency switch
    {
        Frequencies.Weekly => date.AddDays(7),
        Frequencies.Monthly => date.AddMonths(1),
        Frequencies.Yearly => date.AddYears(1),
        _ => throw new InvalidOperationException($"Unknown frequency '{frequency}'.")
    };
}
