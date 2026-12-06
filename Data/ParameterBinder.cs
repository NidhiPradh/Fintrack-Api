using Dapper;

namespace FinTrack.API.Data;

/// <summary>
/// Converts parameter values before passing them to Dapper.
/// </summary>
internal static class ParameterBinder
{
    public static DynamicParameters Build(object? param)
    {
        var parameters = new DynamicParameters();
        if (param is null) return parameters;

        if (param is IDictionary<string, object?> dict)
        {
            foreach (var (key, value) in dict) parameters.Add(key, Normalize(value));
            return parameters;
        }

        foreach (var prop in param.GetType().GetProperties())
            parameters.Add(prop.Name, Normalize(prop.GetValue(param)));

        return parameters;
    }

    private static object? Normalize(object? value)
    {
        return value switch
        {
            // timestamp WITHOUT time zone cannot accept Kind=Utc
            DateTime { Kind: DateTimeKind.Utc or DateTimeKind.Local } dt => DateTime.SpecifyKind(dt.Kind == DateTimeKind.Local ? dt.ToUniversalTime() : dt, DateTimeKind.Unspecified),
            Enum e => e.ToString(),
            _ => value
        };
    }
}
