using Npgsql;

namespace FinTrack.API.Data;

/// <summary>
/// Turns an anonymous object (new { UserId = 1 }) or a dictionary into parameterised
/// NpgsqlParameters. SQL text never contains user-supplied values -> no SQL injection.
/// </summary>
internal static class ParameterBinder
{
    public static void Bind(NpgsqlCommand command, object? param)
    {
        if (param is null) return;

        if (param is IDictionary<string, object?> dict)
        {
            foreach (var (key, value) in dict) Add(command, key, value);
            return;
        }

        foreach (var prop in param.GetType().GetProperties())
            Add(command, prop.Name, prop.GetValue(param));
    }

    private static void Add(NpgsqlCommand command, string name, object? value)
    {
        value = value switch
        {
            // timestamp WITHOUT time zone cannot accept Kind=Utc
            DateTime { Kind: DateTimeKind.Utc or DateTimeKind.Local } dt => DateTime.SpecifyKind(dt.Kind == DateTimeKind.Local ? dt.ToUniversalTime() : dt, DateTimeKind.Unspecified),
            Enum e => e.ToString(),
            _ => value
        };

        command.Parameters.Add(new NpgsqlParameter { ParameterName = name, Value = value ?? DBNull.Value });
    }
}
