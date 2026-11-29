using System.ComponentModel.DataAnnotations;
using FinTrack.API.Common;

namespace FinTrack.API.DTOs;

public class CreateTransactionRequest
{
    [Required] public int AccountId { get; set; }
    [Required] public int CategoryId { get; set; }
    [Range(typeof(decimal), Limits.MinAmount, Limits.MaxAmount, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }
    [Required, RegularExpression(TransactionTypes.Pattern, ErrorMessage = "TransactionType must be Income or Expense.")]
    public string TransactionType { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
    public DateTime? TransactionDate { get; set; }
}

public class UpdateTransactionRequest : CreateTransactionRequest { }

public class TransactionFilter
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int? AccountId { get; set; }
    public int? CategoryId { get; set; }
    public string? Type { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class TransactionResponse
{
    public int TransactionId { get; set; }
    public int AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
