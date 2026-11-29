using System.ComponentModel.DataAnnotations;
using FinTrack.API.Common;

namespace FinTrack.API.DTOs;

public class CreateRecurringTransactionRequest
{
    [Required] public int AccountId { get; set; }
    [Required] public int CategoryId { get; set; }
    [Range(typeof(decimal), Limits.MinAmount, Limits.MaxAmount)] public decimal Amount { get; set; }
    [Required, RegularExpression(TransactionTypes.Pattern)] public string TransactionType { get; set; } = string.Empty;
    [Required, RegularExpression(Frequencies.Pattern, ErrorMessage = "Frequency must be Weekly, Monthly or Yearly.")]
    public string Frequency { get; set; } = string.Empty;
    [Required] public DateOnly NextDueDate { get; set; }
}

public class RecurringTransactionResponse
{
    public int RecurringId { get; set; }
    public int AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public DateOnly NextDueDate { get; set; }
    public bool IsActive { get; set; }
}
