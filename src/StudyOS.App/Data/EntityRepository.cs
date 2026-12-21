using Microsoft.Data.Sqlite;

namespace StudyOS.App.Data;

/// <summary>
/// Modüllerin ortak kullandığı küçük, parametreli SQLite erişim katmanı.
/// Tablo ve sütun adları yalnızca kod içindeki sabitlerden gelir; kullanıcı girdisi
/// her zaman parametre olarak bağlanır. Bir transaction içinde kullanıldığında
/// aynı connection/transaction örneği tüm komutlara bağlanır.
/// </summary>
public sealed class EntityRepository
{
    private readonly DatabaseContext _context;
    private readonly SqliteConnection? _sharedConnection;
    private readonly SqliteTransaction? _transaction;

    public EntityRepository(DatabaseContext context) : this(context, null, null)
    {
    }

    private EntityRepository(
        DatabaseContext context, SqliteConnection? sharedConnection, SqliteTransaction? transaction)
    {
        _context = context;
        _sharedConnection = sharedConnection;
        _transaction = transaction;
    }

    /// <summary>
    /// Verilen işlemleri tek connection/transaction içinde çalıştırır. Hata olursa
    /// hiçbir alt kayıt yarım kalmaz; transaction geri alınır.
    /// </summary>
    public async Task ExecuteInTransactionAsync(
        Func<EntityRepository, Task> action, CancellationToken cancellationToken = default)
    {
        if (_sharedConnection is not null && _transaction is not null)
        {
            // Zaten bir transaction içindeyiz; yeni bağlantı/transaction açmadan
            // aynı scoped repository üzerinden çalışıyoruz.
            await action(this);
            return;
        }

        await using var connection = await _context.CreateConnectionAsync(cancellationToken);
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
        var scoped = new EntityRepository(_context, connection, transaction);
        try
        {
            await action(scoped);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <summary>Transaction içinde işlem yapar ve sonucu döndürür; hata durumunda rollback atılır.</summary>
    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<EntityRepository, Task<T>> action, CancellationToken cancellationToken = default)
    {
        if (_sharedConnection is not null && _transaction is not null)
        {
            return await action(this);
        }

        await using var connection = await _context.CreateConnectionAsync(cancellationToken);
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
        var scoped = new EntityRepository(_context, connection, transaction);
        try
        {
            var result = await action(scoped);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <summary>Paylaşılan transaction bağlantısı varsa onu, yoksa yeni bir bağlantı açar.</summary>
    private async Task<(SqliteConnection Connection, bool OwnsConnection)> OpenConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_sharedConnection is not null)
        {
            return (_sharedConnection, false);
        }
        return (await _context.CreateConnectionAsync(cancellationToken), true);
    }

    public async Task<IReadOnlyList<EntityRow>> QueryAsync(
        string sql, params (string Name, object? Value)[] parameters)
    {
        var (connection, ownsConnection) = await OpenConnectionAsync();
        try
        {
            await using var command = connection.CreateCommand();
            command.Transaction = _transaction;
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
        finally
        {
            if (ownsConnection) await connection.DisposeAsync();
        }
    }

    public async Task<long> InsertAsync(string table, IReadOnlyDictionary<string, object?> values)
    {
        var columns = string.Join(", ", values.Keys);
        var names = string.Join(", ", values.Keys.Select(k => "$" + k));
        var (connection, ownsConnection) = await OpenConnectionAsync();
        try
        {
            await using var command = connection.CreateCommand();
            command.Transaction = _transaction;
            command.CommandText = $"INSERT INTO {table} ({columns}) VALUES ({names}); SELECT last_insert_rowid();";
            foreach (var (key, value) in values)
            {
                command.Parameters.AddWithValue("$" + key, value ?? DBNull.Value);
            }
            return Convert.ToInt64(await command.ExecuteScalarAsync());
        }
        finally
        {
            if (ownsConnection) await connection.DisposeAsync();
        }
    }

    public async Task<int> UpdateAsync(string table, long id, IReadOnlyDictionary<string, object?> values)
    {
        var assignments = string.Join(", ", values.Keys.Select(k => $"{k} = ${k}"));
        var (connection, ownsConnection) = await OpenConnectionAsync();
        try
        {
            await using var command = connection.CreateCommand();
            command.Transaction = _transaction;
            command.CommandText = $"UPDATE {table} SET {assignments} WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);
            foreach (var (key, value) in values)
            {
                command.Parameters.AddWithValue("$" + key, value ?? DBNull.Value);
            }
            return await command.ExecuteNonQueryAsync();
        }
        finally
        {
            if (ownsConnection) await connection.DisposeAsync();
        }
    }

    public async Task<int> DeleteAsync(string table, long id)
    {
        var (connection, ownsConnection) = await OpenConnectionAsync();
        try
        {
            await using var command = connection.CreateCommand();
            command.Transaction = _transaction;
            command.CommandText = $"DELETE FROM {table} WHERE id = $id;";
            command.Parameters.AddWithValue("$id", id);
            return await command.ExecuteNonQueryAsync();
        }
        finally
        {
            if (ownsConnection) await connection.DisposeAsync();
        }
    }

    public async Task<int> ExecuteAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        var (connection, ownsConnection) = await OpenConnectionAsync();
        try
        {
            await using var command = connection.CreateCommand();
            command.Transaction = _transaction;
            command.CommandText = sql;
            AddParameters(command, parameters);
            return await command.ExecuteNonQueryAsync();
        }
        finally
        {
            if (ownsConnection) await connection.DisposeAsync();
        }
    }

    public async Task LogErrorAsync(string message, string source)
    {
        // Faz 15: hassas veri temizliği — anahtar/token/parola asla kayıt defterine yazılmaz.
        await InsertAsync("app_errors", new Dictionary<string, object?>
        {
            ["message"] = SensitiveDataRedactor.Redact(message),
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
