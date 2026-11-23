using Microsoft.Data.Sqlite;

namespace StudyOS.App.Data;

/// <summary>
/// Tek bir SQLite dosyasına bağlantı üretir. Her bağlantıda foreign_keys açılır;
/// WAL ise veritabanı seviyesinde, transaction dışında etkinleştirilir.
/// </summary>
public sealed class DatabaseContext(string databasePath)
{
    public string DatabasePath { get; } = databasePath;

    public SqliteConnection CreateConnection()
    {
        var connection = new SqliteConnection(BuildConnectionString());
        connection.Open();
        ApplyConnectionPragmas(connection);
        return connection;
    }

    public async Task<SqliteConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqliteConnection(BuildConnectionString());
        await connection.OpenAsync(cancellationToken);
        ApplyConnectionPragmas(connection);
        return connection;
    }

    public string BuildConnectionString() => new SqliteConnectionStringBuilder
    {
        DataSource = DatabasePath,
        Mode = SqliteOpenMode.ReadWriteCreate,
        Cache = SqliteCacheMode.Shared,
        Pooling = false
    }.ToString();

    private static void ApplyConnectionPragmas(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;";
        command.ExecuteNonQuery();
    }
}
