using System.ComponentModel.DataAnnotations;
using FinTrack.API.Common;

namespace FinTrack.API.DTOs;

public class CreateTransferRequest
{
    [Required] public int FromAccountId { get; set; }
    [Required] public int ToAccountId { get; set; }
    [Range(typeof(decimal), Limits.MinAmount, Limits.MaxAmount, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }
    public DateTime? TransferDate { get; set; }
    [StringLength(500)] public string? Description { get; set; }
}

public class TransferResponse
{
    public int TransferId { get; set; }
    public int FromAccountId { get; set; }
    public string FromAccountName { get; set; } = string.Empty;
    public int ToAccountId { get; set; }
    public string ToAccountName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime TransferDate { get; set; }
    public string? Description { get; set; }
}
