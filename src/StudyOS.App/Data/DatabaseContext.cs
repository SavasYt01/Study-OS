using System.Data;
using Microsoft.Data.Sqlite;

namespace StudyOS.App.Data;

/// <summary>
/// Tek bir SQLite dosyasına bağlantı üretir. Her bağlantıda foreign_keys açılır;
/// WAL ise veritabanı seviyesinde, transaction dışında etkinleştirilir. Açılan
/// her bağlantı DatabaseFileGate üzerinde sayılır; dosya değiştirmeden önce
/// sayaç sıfır beklenir ve dosya başına özel kilit yeni bağlantıları durdurur.
/// </summary>
public sealed class DatabaseContext(string databasePath)
{
    public string DatabasePath { get; } = databasePath;

    public SqliteConnection CreateConnection()
    {
        var lease = ConnectionLease.Register(DatabasePath);
        var connection = new SqliteConnection(BuildConnectionString());
        TrackClosure(connection, lease);
        try
        {
            connection.Open();
            ApplyConnectionPragmas(connection);
            return connection;
        }
        catch
        {
            lease.Release();
            connection.Dispose();
            throw;
        }
    }

    public async Task<SqliteConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var lease = await ConnectionLease.RegisterAsync(DatabasePath, cancellationToken);
        var connection = new SqliteConnection(BuildConnectionString());
        TrackClosure(connection, lease);
        try
        {
            await connection.OpenAsync(cancellationToken);
            ApplyConnectionPragmas(connection);
            return connection;
        }
        catch
        {
            lease.Release();
            await connection.DisposeAsync();
            throw;
        }
    }

    public string BuildConnectionString() => new SqliteConnectionStringBuilder
    {
        DataSource = DatabasePath,
        Mode = SqliteOpenMode.ReadWriteCreate,
        Cache = SqliteCacheMode.Private,
        Pooling = false
    }.ToString();

    private static void TrackClosure(SqliteConnection connection, ConnectionLease lease)
    {
        connection.StateChange += (_, args) =>
        {
            if (args.CurrentState == ConnectionState.Closed)
            {
                lease.Release();
            }
        };
    }

    private static void ApplyConnectionPragmas(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;";
        command.ExecuteNonQuery();
    }

    private sealed class ConnectionLease
    {
        private readonly string _databasePath;
        private int _released;

        private ConnectionLease(string databasePath) => _databasePath = databasePath;

        public static ConnectionLease Register(string databasePath)
        {
            DatabaseFileGate.Enter(databasePath);
            return new ConnectionLease(databasePath);
        }

        public static async Task<ConnectionLease> RegisterAsync(
            string databasePath, CancellationToken cancellationToken = default)
        {
            await DatabaseFileGate.EnterAsync(databasePath, cancellationToken);
            return new ConnectionLease(databasePath);
        }

        public void Release()
        {
            if (Interlocked.Exchange(ref _released, 1) == 0)
            {
                DatabaseFileGate.Exit(_databasePath);
            }
        }
    }
}
