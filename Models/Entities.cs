namespace FinTrack.API.Models;

public class User
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public int StateId { get; set; }
    public int CountryId { get; set; }
    public int DistrictId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public IFormFile? ProfilePicture { get; set; }

}

public class Account
{
    public int AccountId { get; set; }
    public int UserId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public string CurrencyCode { get; set; } = "INR";
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}

public class Category
{
    public int CategoryId { get; set; }
    public int? UserId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class RefreshToken
{
    public int RefreshTokenId { get; set; }
    public int UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}

public class RecurringTransaction
{
    public int RecurringId { get; set; }
    public int UserId { get; set; }
    public int AccountId { get; set; }
    public int CategoryId { get; set; }
    public decimal Amount { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public DateOnly NextDueDate { get; set; }
    public bool IsActive { get; set; }
}
public class Country
{
    public int CountryId { get; set; }

    public string CountryName { get; set; } = string.Empty;

    public string CountryCode { get; set; } = string.Empty;

    // One country can have multiple states
    public List<State> States { get; set; } = new();
}
public class State
{
    public int StateId { get; set; }

    public string StateName { get; set; } = string.Empty;

    // Foreign key
    public int CountryId { get; set; }

    // Navigation property
    public Country? Country { get; set; }

    // One state can have multiple districts
    public List<District> Districts { get; set; } = new();
}
public class District
{
    public int DistrictId { get; set; }

    public string DistrictName { get; set; } = string.Empty;

    // Foreign key
    public int StateId { get; set; }

    // Navigation property
    public State? State { get; set; }
}
