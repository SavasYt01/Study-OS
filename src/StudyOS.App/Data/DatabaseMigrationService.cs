using System.IO;
using Microsoft.Data.Sqlite;

namespace StudyOS.App.Data;

/// <summary>
/// v1 veritabanını yıkıcı olmadan v2'ye taşır.
/// Mevcut dosyaya asla DROP / DELETE / ALTER uygulanmaz; yedek alınır,
/// yeni bir dosyada v1 şeması + veri kopyası + v2 şeması transaction içinde
/// kurulur, doğrulanır ve atomik olmayan ama kontrollü bir dosya değişimi yapılır.
/// </summary>
public sealed class DatabaseMigrationService
{
    private readonly string _databasePath;
    private readonly string _backupDirectory;

    public DatabaseMigrationService(string databasePath, string? backupDirectory = null)
    {
        _databasePath = databasePath;
        _backupDirectory = backupDirectory ?? Path.Combine(Path.GetDirectoryName(databasePath)!, "backups");
    }

    /// <summary>Migrasyon sırasında oluşan, kullanıcıya gösterilebilecek uyarılar.</summary>
    public List<string> Warnings { get; } = [];

    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_databasePath)!;
        Directory.CreateDirectory(directory);
        Directory.CreateDirectory(_backupDirectory);

        if (!File.Exists(_databasePath))
        {
            await CreateFreshDatabaseAsync(_databasePath, cancellationToken);
            await EnableWalAsync(_databasePath, cancellationToken);
            return;
        }

        var context = new DatabaseContext(_databasePath);
        var existingVersion = await ReadVersionAsync(context, cancellationToken);
        if (existingVersion == DatabaseSchema.CurrentVersion)
        {
            await EnsureUniqueIndexAsync(context, cancellationToken);
            await EnableWalAsync(_databasePath, cancellationToken);
            return;
        }

        // v2/v3/v4 -> güncel sürüm yalnızca eklemeli CREATE içerir; dosya değişimi
        // gerekmeden yedek alıp tek transaction içinde uygulanır. Mevcut tablolara
        // DROP/ALTER uygulanmaz; kullanıcı verileri yerinde kalır.
        if (existingVersion == DatabaseSchema.Version5)
        {
            await CreateBackupAsync(context, cancellationToken);
            await UpgradeInPlaceAsync(
                context, [DatabaseSchema.Version6Script, DatabaseSchema.Version6BackfillScript], cancellationToken);
            await EnableWalAsync(_databasePath, cancellationToken);
            return;
        }

        if (existingVersion == DatabaseSchema.Version4)
        {
            await CreateBackupAsync(context, cancellationToken);
            await UpgradeInPlaceAsync(
                context,
                [DatabaseSchema.Version5Script, DatabaseSchema.Version6Script, DatabaseSchema.Version6BackfillScript],
                cancellationToken);
            await EnableWalAsync(_databasePath, cancellationToken);
            return;
        }

        if (existingVersion is DatabaseSchema.Version2 or DatabaseSchema.Version3)
        {
            await CreateBackupAsync(context, cancellationToken);
            var scripts = existingVersion == DatabaseSchema.Version2
                ? new[]
                {
                    DatabaseSchema.Version3Script, DatabaseSchema.Version4Script,
                    DatabaseSchema.Version5Script, DatabaseSchema.Version6Script,
                    DatabaseSchema.Version6BackfillScript
                }
                : new[]
                {
                    DatabaseSchema.Version4Script, DatabaseSchema.Version5Script,
                    DatabaseSchema.Version6Script, DatabaseSchema.Version6BackfillScript
                };
            await UpgradeInPlaceAsync(context, scripts, cancellationToken);
            await EnableWalAsync(_databasePath, cancellationToken);
            return;
        }

        await VerifySourceIsVersionOneAsync(context, cancellationToken);
        var backupPath = await CreateBackupAsync(context, cancellationToken);

        var tempPath = Path.Combine(directory, $"studyos.migrate.{Guid.NewGuid():N}.db");
        try
        {
            await BuildMigratedDatabaseAsync(context, tempPath, cancellationToken);
            await VerifyMigratedDatabaseAsync(context, tempPath, cancellationToken);
            await ReplaceDatabaseAsync(context, tempPath, backupPath, cancellationToken);
            await EnableWalAsync(_databasePath, cancellationToken);
        }
        finally
        {
            DeleteDatabaseFiles(tempPath);
        }
    }

    public static async Task<int> ReadVersionAsync(DatabaseContext context, CancellationToken cancellationToken = default)
    {
        await using var connection = await context.CreateConnectionAsync(cancellationToken);

        await using var existsCommand = connection.CreateCommand();
        existsCommand.CommandText = """
            SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'schema_version';
            """;
        if (Convert.ToInt32(await existsCommand.ExecuteScalarAsync(cancellationToken)) == 0)
        {
            return 0;
        }

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT version FROM schema_version ORDER BY rowid DESC LIMIT 1;";
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? 0 : Convert.ToInt32(result);
    }

    private static async Task VerifySourceIsVersionOneAsync(DatabaseContext context, CancellationToken cancellationToken)
    {
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table';";
        var tables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            tables.Add(reader.GetString(0));
        }

        var missing = DatabaseSchema.Version1Tables.Where(t => !tables.Contains(t)).ToList();
        if (missing.Count > 0)
        {
            throw new InvalidOperationException(
                "Mevcut veritabanı beklenen v1 şemasına uymuyor. Eksik tablolar: " + string.Join(", ", missing));
        }
    }

    private async Task<string> CreateBackupAsync(DatabaseContext context, CancellationToken cancellationToken)
    {
        var backupPath = Path.Combine(_backupDirectory,
            $"studyos_pre_v{DatabaseSchema.CurrentVersion}_{DateTime.Now:yyyyMMdd_HHmmss}.db");
        if (File.Exists(backupPath))
        {
            backupPath = Path.Combine(_backupDirectory,
                $"studyos_pre_v{DatabaseSchema.CurrentVersion}_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.db");
        }

        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = $"VACUUM INTO '{EscapeLiteral(backupPath)}';";
        await command.ExecuteNonQueryAsync(cancellationToken);
        return backupPath;
    }

    private async Task UpgradeInPlaceAsync(
        DatabaseContext context, IReadOnlyList<string> scripts, CancellationToken cancellationToken)
    {
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var script in scripts)
            {
                await ExecuteAsync(connection, transaction, script, cancellationToken);
            }

            await ExecuteAsync(connection, transaction,
                $"UPDATE schema_version SET version = {DatabaseSchema.CurrentVersion}, applied_at = CURRENT_TIMESTAMP;",
                cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task BuildMigratedDatabaseAsync(DatabaseContext source, string tempPath, CancellationToken cancellationToken)
    {
        var target = new DatabaseContext(tempPath);
        await using var connection = await target.CreateConnectionAsync(cancellationToken);

        // ATTACH bir transaction içinde yapılamaz; bağlantı açılır açılmaz yapılır.
        await using (var attach = connection.CreateCommand())
        {
            attach.CommandText = $"ATTACH DATABASE '{EscapeLiteral(source.DatabasePath)}' AS src;";
            await attach.ExecuteNonQueryAsync(cancellationToken);
        }

        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version1Script, cancellationToken);
            for (var i = 0; i < DatabaseSchema.Version1Tables.Length; i++)
            {
                var table = DatabaseSchema.Version1Tables[i];
                var columns = DatabaseSchema.Version1TableColumns[i];
                await ExecuteAsync(connection, transaction,
                    $"INSERT INTO {table} ({columns}) SELECT {columns} FROM src.{table};", cancellationToken);
            }

            await ExecuteAsync(connection, transaction, DatabaseSchema.SchemaVersionTableScript, cancellationToken);
            await ExecuteAsync(connection, transaction,
                $"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});", cancellationToken);

            await ExecuteAsync(connection, transaction, DatabaseSchema.Version2Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version3Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version4Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version5Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version6Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version6BackfillScript, cancellationToken);
            await EnsureUniqueIndexAsync(connection, transaction, cancellationToken);
            await ExecuteAsync(connection, transaction,
                $"UPDATE schema_version SET version = {DatabaseSchema.CurrentVersion}, applied_at = CURRENT_TIMESTAMP;",
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        await using var detach = connection.CreateCommand();
        detach.CommandText = "DETACH DATABASE src;";
        await detach.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task CreateFreshDatabaseAsync(string path, CancellationToken cancellationToken)
    {
        var context = new DatabaseContext(path);
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version1Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.SchemaVersionTableScript, cancellationToken);
            await ExecuteAsync(connection, transaction,
                $"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});", cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version2Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version3Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version4Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version5Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version6Script, cancellationToken);
            await ExecuteAsync(connection, transaction, DatabaseSchema.Version6BackfillScript, cancellationToken);
            await EnsureUniqueIndexAsync(connection, transaction, cancellationToken);
            await ExecuteAsync(connection, transaction,
                $"UPDATE schema_version SET version = {DatabaseSchema.CurrentVersion}, applied_at = CURRENT_TIMESTAMP;",
                cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task EnsureUniqueIndexAsync(DatabaseContext context, CancellationToken cancellationToken)
    {
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await EnsureUniqueIndexAsync(connection, null, cancellationToken);
    }

    private async Task EnsureUniqueIndexAsync(SqliteConnection connection, SqliteTransaction? transaction, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT COUNT(*) FROM (
                SELECT name, category FROM subjects GROUP BY name, category HAVING COUNT(*) > 1
            );
            """;
        var duplicateGroups = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));

        if (duplicateGroups > 0)
        {
            Warnings.Add($"'subjects' tablosunda {duplicateGroups} grup yinelenen ders adı var. " +
                         "Benzersiz indeks kurulamadı; veri silinmedi. Tohumlama yine kopya oluşturmaz.");
            return;
        }

        await ExecuteAsync(connection, transaction, DatabaseSchema.SubjectUniqueIndexScript, cancellationToken);
    }

    private static async Task VerifyMigratedDatabaseAsync(DatabaseContext source, string tempPath, CancellationToken cancellationToken)
    {
        var target = new DatabaseContext(tempPath);
        await using var sourceConnection = await source.CreateConnectionAsync(cancellationToken);
        await using var targetConnection = await target.CreateConnectionAsync(cancellationToken);

        await using var integrity = targetConnection.CreateCommand();
        integrity.CommandText = "PRAGMA integrity_check;";
        var integrityResult = (await integrity.ExecuteScalarAsync(cancellationToken))?.ToString();
        if (!string.Equals(integrityResult, "ok", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Yeni veritabanı bütünlük kontrolünden geçemedi: {integrityResult}");
        }

        await using var fk = targetConnection.CreateCommand();
        fk.CommandText = "PRAGMA foreign_key_check;";
        await using (var fkReader = await fk.ExecuteReaderAsync(cancellationToken))
        {
            if (await fkReader.ReadAsync(cancellationToken))
            {
                throw new InvalidOperationException("Yeni veritabanında geçersiz foreign key kaydı var.");
            }
        }

        for (var i = 0; i < DatabaseSchema.Version1Tables.Length; i++)
        {
            var table = DatabaseSchema.Version1Tables[i];
            var sourceCount = await CountAsync(sourceConnection, table, cancellationToken);
            var targetCount = await CountAsync(targetConnection, table, cancellationToken);
            if (sourceCount != targetCount)
            {
                throw new InvalidOperationException(
                    $"'{table}' tablosu aktarılamadı: kaynak {sourceCount}, hedef {targetCount} satır.");
            }
        }
    }

    private static async Task<int> CountAsync(SqliteConnection connection, string table, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM {table};";
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task ReplaceDatabaseAsync(
        DatabaseContext source,
        string tempPath,
        string backupPath,
        CancellationToken cancellationToken)
    {
        if (!File.Exists(backupPath))
        {
            throw new InvalidOperationException("Yedek dosyası oluşturulmadan veritabanı değiştirilemez.");
        }

        // Kaynak bağlantıyı kapatıp WAL içeriğini ana dosyaya yaz; böylece kopyalanacak dosya tutarlı olur.
        await using (var checkpointConnection = await source.CreateConnectionAsync(cancellationToken))
        {
            await using var checkpoint = checkpointConnection.CreateCommand();
            checkpoint.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
            await checkpoint.ExecuteScalarAsync(cancellationToken);
        }

        File.Copy(tempPath, source.DatabasePath, overwrite: true);
        DeleteSideFiles(source.DatabasePath);
        await Task.CompletedTask;
    }

    public static async Task EnableWalAsync(string databasePath, CancellationToken cancellationToken = default)
    {
        var context = new DatabaseContext(databasePath);
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        // journal_mode bir transaction içinde değiştirilemez; bağlantı seviyesinde, transaction dışında uygulanır.
        command.CommandText = "PRAGMA journal_mode = WAL;";
        var mode = (await command.ExecuteScalarAsync(cancellationToken))?.ToString();
        if (!string.Equals(mode, "wal", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"WAL modu etkinleştirilemedi: {mode}");
        }
    }

    private static async Task ExecuteAsync(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        string sql,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string EscapeLiteral(string value) => value.Replace("'", "''", StringComparison.Ordinal);

    private static void DeleteSideFiles(string databasePath)
    {
        DeleteIfExists(databasePath + "-wal");
        DeleteIfExists(databasePath + "-shm");
    }

    private static void DeleteDatabaseFiles(string databasePath)
    {
        DeleteIfExists(databasePath);
        DeleteSideFiles(databasePath);
    }

    private static void DeleteIfExists(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
