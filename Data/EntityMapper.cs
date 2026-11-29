using System.Collections.Concurrent;
using System.Reflection;
using Npgsql;

namespace FinTrack.API.Data;

/// <summary>
/// Maps snake_case result columns to PascalCase properties (user_id -> UserId).
/// Property metadata is cached per type. Columns with no matching property are ignored;
/// get-only (computed) properties are never written.
/// </summary>
internal static class EntityMapper
{
    private static readonly ConcurrentDictionary<Type, Dictionary<string, PropertyInfo>> Cache = new();

    private static string Normalize(string name) => name.Replace("_", string.Empty).ToLowerInvariant();

    private static Dictionary<string, PropertyInfo> GetProperties(Type type) =>
        Cache.GetOrAdd(type, t => t
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.SetMethod is { IsPublic: true })
            .ToDictionary(p => Normalize(p.Name)));

    public static async Task<List<T>> MapAllAsync<T>(NpgsqlDataReader reader, CancellationToken ct) where T : new()
    {
        var list = new List<T>();
        PropertyInfo?[]? columns = null;

        while (await reader.ReadAsync(ct))
        {
            columns ??= BuildColumnMap(reader, typeof(T));
            list.Add(Map<T>(reader, columns));
        }
        return list;
    }

    public static async Task<T?> MapFirstAsync<T>(NpgsqlDataReader reader, CancellationToken ct) where T : class, new()
    {
        if (!await reader.ReadAsync(ct)) return null;
        return Map<T>(reader, BuildColumnMap(reader, typeof(T)));
    }

    private static PropertyInfo?[] BuildColumnMap(NpgsqlDataReader reader, Type type)
    {
        var props = GetProperties(type);
        var map = new PropertyInfo?[reader.FieldCount];
        for (var i = 0; i < reader.FieldCount; i++)
            map[i] = props.TryGetValue(Normalize(reader.GetName(i)), out var p) ? p : null;
        return map;
    }

    private static T Map<T>(NpgsqlDataReader reader, PropertyInfo?[] columns) where T : new()
    {
        var item = new T();
        for (var i = 0; i < columns.Length; i++)
        {
            var prop = columns[i];
            if (prop is null || reader.IsDBNull(i)) continue;
            prop.SetValue(item, DbValueConverter.Convert(reader.GetValue(i), prop.PropertyType));
        }
        return item;
    }
}
