using System.ComponentModel.DataAnnotations;
using FinTrack.API.Common;

namespace FinTrack.API.DTOs;

public class CreateAccountRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string AccountName { get; set; } = string.Empty;

    [Required, RegularExpression(AccountTypes.Pattern, ErrorMessage = "AccountType must be Bank, Cash or Wallet.")]
    public string AccountType { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", Limits.MaxAmount, ErrorMessage = "OpeningBalance cannot be negative.")]
    public decimal OpeningBalance { get; set; }
    [StringLength(3, MinimumLength = 3), RegularExpression("^[A-Za-z]{3}$")]
    public string CurrencyCode { get; set; } = "INR";
}

public class UpdateAccountRequest
{
    [Required, StringLength(100, MinimumLength = 1)] public string AccountName { get; set; } = string.Empty;
    [Required, RegularExpression(AccountTypes.Pattern)] public string AccountType { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", Limits.MaxAmount)] public decimal OpeningBalance { get; set; }
}

public class AccountResponse
{
    public int AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public decimal CurrentBalance { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}

public class AccountBalanceResponse
{
    public int AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "INR";
    public decimal CurrentBalance { get; set; }
}
