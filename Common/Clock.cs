namespace FinTrack.API.Common;

/// <summary>
/// All timestamp columns are TIMESTAMP WITHOUT TIME ZONE, and Npgsql refuses DateTimeKind.Utc for them.
/// We store UTC values with Kind = Unspecified.
/// </summary>
public static class Clock
{
    public static DateTime UtcNow => DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);
}
