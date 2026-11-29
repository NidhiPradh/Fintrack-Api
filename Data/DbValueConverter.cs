using System.Globalization;

namespace FinTrack.API.Data;

/// <summary>Converts raw provider values to CLR property types (nullable, DateOnly, enum aware).</summary>
public static class DbValueConverter
{
    public static object? Convert(object? value, Type targetType)
    {
        if (value is null or DBNull) return null;

        var type = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (type.IsInstanceOfType(value)) return value;
        if (type == typeof(DateOnly) && value is DateTime dt) return DateOnly.FromDateTime(dt);
        if (type == typeof(DateTime) && value is DateOnly d) return d.ToDateTime(TimeOnly.MinValue);
        if (type == typeof(string)) return value.ToString();
        if (type.IsEnum) return value is string s ? Enum.Parse(type, s, true) : Enum.ToObject(type, value);

        return System.Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
    }
}
