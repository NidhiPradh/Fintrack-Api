namespace FinTrack.API.Common;

public static class TransactionTypes
{
    public const string Income = "Income";
    public const string Expense = "Expense";
    public const string Pattern = "^(Income|Expense)$";
}

public static class AccountTypes
{
    public const string Pattern = "^(Bank|Cash|Wallet)$";
}

public static class Frequencies
{
    public const string Weekly = "Weekly";
    public const string Monthly = "Monthly";
    public const string Yearly = "Yearly";
    public const string Pattern = "^(Weekly|Monthly|Yearly)$";
}

public static class GoalStatuses
{
    public const string Active = "Active";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public const string Pattern = "^(Active|Completed|Cancelled)$";
}

public static class Limits
{
    public const string MinAmount = "0.01";
    public const string MaxAmount = "9999999999999999.99"; // NUMERIC(18,2)
}
