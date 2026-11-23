using Microsoft.Data.Sqlite;

namespace StudyOS.App.Data;

/// <summary>
/// Modüllerin ortak kullandığı küçük, parametreli SQLite erişim katmanı.
/// Tablo ve sütun adları yalnızca kod içindeki sabitlerden gelir; kullanıcı girdisi
/// her zaman parametre olarak bağlanır.
/// </summary>
public sealed class EntityRepository(DatabaseContext context)
{
    public async Task<IReadOnlyList<EntityRow>> QueryAsync(
        string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = await context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);
        var rows = new List<EntityRow>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < reader.FieldCount; i++)
            {
                values[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            rows.Add(new EntityRow(values));
        }
        return rows;
    }

    public async Task<long> InsertAsync(string table, IReadOnlyDictionary<string, object?> values)
    {
        var columns = string.Join(", ", values.Keys);
        var names = string.Join(", ", values.Keys.Select(k => "$" + k));
        await using var connection = await context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = $"INSERT INTO {table} ({columns}) VALUES ({names}); SELECT last_insert_rowid();";
        foreach (var (key, value) in values)
        {
            command.Parameters.AddWithValue("$" + key, value ?? DBNull.Value);
        }
        return Convert.ToInt64(await command.ExecuteScalarAsync());
    }

    public async Task<int> UpdateAsync(string table, long id, IReadOnlyDictionary<string, object?> values)
    {
        var assignments = string.Join(", ", values.Keys.Select(k => $"{k} = ${k}"));
        await using var connection = await context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = $"UPDATE {table} SET {assignments} WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);
        foreach (var (key, value) in values)
        {
            command.Parameters.AddWithValue("$" + key, value ?? DBNull.Value);
        }
        return await command.ExecuteNonQueryAsync();
    }

    public async Task<int> DeleteAsync(string table, long id)
    {
        await using var connection = await context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = $"DELETE FROM {table} WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return await command.ExecuteNonQueryAsync();
    }

    public async Task<int> ExecuteAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = await context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);
        return await command.ExecuteNonQueryAsync();
    }

    public async Task LogErrorAsync(string message, string source)
    {
        await InsertAsync("app_errors", new Dictionary<string, object?>
        {
            ["message"] = message,
            ["source"] = source
        });
    }

    private static void AddParameters(SqliteCommand command, (string Name, object? Value)[] parameters)
    {
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }
    }
}

public sealed class EntityRow(IReadOnlyDictionary<string, object?> values)
{
    public IReadOnlyDictionary<string, object?> Values { get; } = values;

    public long Id => Values.TryGetValue("id", out var value) && value is not null
        ? Convert.ToInt64(value)
        : 0;

    public string? Text(string key) =>
        Values.TryGetValue(key, out var value) && value is not null ? value.ToString() : null;

    public double Number(string key) =>
        Values.TryGetValue(key, out var value) && value is not null
            ? Convert.ToDouble(value)
            : 0;
}
