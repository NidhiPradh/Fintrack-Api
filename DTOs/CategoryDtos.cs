using System.ComponentModel.DataAnnotations;
using FinTrack.API.Common;

namespace FinTrack.API.DTOs;

public class CreateCategoryRequest
{
    [Required, StringLength(100, MinimumLength = 1)] public string CategoryName { get; set; } = string.Empty;
    [Required, RegularExpression(TransactionTypes.Pattern, ErrorMessage = "CategoryType must be Income or Expense.")]
    public string CategoryType { get; set; } = string.Empty;
}

public class CategoryResponse
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryType { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
}
