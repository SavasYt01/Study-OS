using System.IO;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Kullanıcı tarafından tetiklenen yerel yedekleme ve güvenli geri yükleme.
/// Yedekler VACUUM INTO ile oluşturulur, salt-okunur doğrulanır; geri yükleme
/// mevcut DB'yi doğrulanmış bir koruyucu yedeğe yedekler, File.Replace ile atomik
/// olarak değiştirir ve sonraki bir hata olursa otomatik olarak geri alır.
/// </summary>
public sealed class BackupService
{
    private readonly DatabaseContext _context;
    private readonly Func<string, CancellationToken, Task> _migrateAfterRestore;
    private readonly Action<string, string, string?> _replaceFile;

    public BackupService(DatabaseContext context)
        : this(context, MigrateAfterRestoreDefault, File.Replace)
    {
    }

    /// <summary>
    /// Testler için dosya değiştirme ve migrasyon adımlarını enjekte edilebilir kılar.
    /// Varsayılan davranış üretim koduyla birebir aynıdır.
    /// </summary>
    public BackupService(
        DatabaseContext context,
        Func<string, CancellationToken, Task> migrateAfterRestore,
        Action<string, string, string?> replaceFile)
    {
        _context = context;
        _migrateAfterRestore = migrateAfterRestore ?? throw new ArgumentNullException(nameof(migrateAfterRestore));
        _replaceFile = replaceFile ?? throw new ArgumentNullException(nameof(replaceFile));
    }

    public Task<string> CreateBackupAsync(
        string? directory = null, CancellationToken cancellationToken = default) =>
        CreateBackupAsync(directory, DatabaseSchema.CurrentVersion, cancellationToken);

    /// <summary>Koruyucu yedek, mevcut dosyanın kendi sürümüyle doğrulanır.</summary>
    private async Task<string> CreateBackupAsync(
        string? directory, int expectedVersion, CancellationToken cancellationToken)
    {
        var targetDirectory = directory ?? Path.Combine(
            Path.GetDirectoryName(_context.DatabasePath)!, "backups");
        Directory.CreateDirectory(targetDirectory);
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var path = Path.Combine(targetDirectory, $"studyos_manual_{stamp}.db");
        if (File.Exists(path))
        {
            path = Path.Combine(targetDirectory, $"studyos_manual_{stamp}_{Guid.NewGuid():N}.db");
        }

        await using (var connection = await _context.CreateConnectionAsync(cancellationToken))
        await using (var command = connection.CreateCommand())
        {
            var escaped = path.Replace("'", "''", StringComparison.Ordinal);
            command.CommandText = $"VACUUM INTO '{escaped}';";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await DatabaseMigrationService.VerifyBackupAsync(path, expectedVersion, cancellationToken);
        return path;
    }

    /// <summary>
    /// Doğrulanmış bir yedeği geri yükler. Daha yeni veya bozuk yedek reddedilir;
    /// mevcut veritabanı doğrulanmış bir yedeğe alınır ve değiştirme sonrası
    /// herhangi bir hata olursa otomatik olarak geri konur.
    /// </summary>
    public async Task RestoreAsync(string backupPath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(backupPath) || !File.Exists(backupPath))
        {
            throw new InvalidOperationException("Geri yüklenecek yedek dosyası bulunamadı.");
        }

        var backupVersion = await ReadBackupVersionAsync(backupPath, cancellationToken);
        if (backupVersion < 0)
        {
            throw new InvalidOperationException(
                $"Yedek sürümü v{backupVersion} geçersiz. Geri yükleme durduruldu.");
        }
        if (backupVersion > DatabaseSchema.CurrentVersion)
        {
            throw new InvalidOperationException(
                $"Yedek v{backupVersion}, uygulamanın desteklediği v{DatabaseSchema.CurrentVersion} " +
                "sürümünden daha yeni. Geri yükleme durduruldu.");
        }
        await DatabaseMigrationService.VerifyBackupAsync(backupPath, backupVersion, cancellationToken);

        var databasePath = _context.DatabasePath;
        var directory = Path.GetDirectoryName(databasePath)!;
        Directory.CreateDirectory(directory);
        var tempPath = Path.Combine(directory, $"studyos.restore.{Guid.NewGuid():N}.db");
        var copiedSideFiles = new List<string>();
        string? protectiveBackupPath = null;
        var hadTarget = File.Exists(databasePath);
        // Koruyucu yedek mevcut dosyanın sürümünü taşır; geri alma doğrulaması
        // "güncel sürüm" varsayımıyla yapılırsa eski sürümlü hedef geri getirilemez.
        var originalVersion = hadTarget
            ? await DatabaseMigrationService.ReadVersionAsync(_context, cancellationToken)
            : 0;
        var targetReplaced = false;

        try
        {
            CopyDatabaseWithSideFiles(backupPath, tempPath, copiedSideFiles);
            await CheckpointAsync(tempPath, cancellationToken);
            await DatabaseMigrationService.VerifyBackupAsync(tempPath, backupVersion, cancellationToken);

            if (hadTarget)
            {
                protectiveBackupPath = await CreateBackupAsync(
                    Path.Combine(directory, "backups"), originalVersion, cancellationToken);
                await DatabaseMigrationService.CheckpointAndVerifyAsync(databasePath, cancellationToken);
                using (await DatabaseFileGate.EnterExclusiveAsync(databasePath, cancellationToken))
                {
                    DeleteSideFiles(databasePath);

                    var replaceBackup = Path.Combine(directory,
                        $"studyos_prerestore_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.db");
                    _replaceFile(tempPath, databasePath, replaceBackup);
                    targetReplaced = true;
                    DeleteSideFiles(databasePath);
                }
            }
            else
            {
                // Hedef yokken de kilit alınır; tamamlanmamış dosya bırakılmaz.
                using (await DatabaseFileGate.EnterExclusiveAsync(databasePath, cancellationToken))
                {
                    File.Move(tempPath, databasePath, overwrite: false);
                    targetReplaced = true;
                }
            }

            await _migrateAfterRestore(databasePath, cancellationToken);
            await DatabaseMigrationService.VerifyBackupAsync(
                databasePath, DatabaseSchema.CurrentVersion, cancellationToken);
        }
        catch (Exception exception)
        {
            if (hadTarget && targetReplaced)
            {
                if (protectiveBackupPath is null || !File.Exists(protectiveBackupPath))
                {
                    throw new InvalidOperationException(
                        "Geri yükleme başarısız oldu ve koruyucu yedek bulunamadı. " +
                        $"Mevcut dosya korunmuş olabilir; elle müdahale etmeyin. {exception.Message}", exception);
                }

                try
                {
                    await RollbackToProtectiveBackupAsync(
                        protectiveBackupPath, databasePath, originalVersion, cancellationToken);
                }
                catch (Exception rollbackException)
                {
                    throw new InvalidOperationException(
                        "Geri yükleme başarısız oldu ve otomatik geri alma da başarısız. " +
                        $"Özgür hata: {exception.Message} | Geri alma hatası: {rollbackException.Message}",
                        new AggregateException(exception, rollbackException));
                }

                throw new InvalidOperationException(
                    $"Geri yükleme başarısız oldu; mevcut veritabanı otomatik olarak geri konuldu. {exception.Message}",
                    exception);
            }

            if (!hadTarget && targetReplaced)
            {
                // Korunacak önceki veri yok; yarı yüklenmiş dosyayı bırakmayalım.
                using (await DatabaseFileGate.EnterExclusiveAsync(databasePath, cancellationToken))
                {
                    DeleteSideFiles(databasePath);
                    DeleteIfExists(databasePath);
                }
            }

            throw;
        }
        finally
        {
            foreach (var sideFile in copiedSideFiles)
            {
                DeleteIfExists(sideFile);
            }
            DeleteIfExists(tempPath);
            DeleteSideFiles(tempPath);
        }
    }

    private async Task RollbackToProtectiveBackupAsync(
        string protectiveBackupPath, string databasePath, int expectedVersion, CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(databasePath)!;
        await DatabaseMigrationService.VerifyBackupAsync(
            protectiveBackupPath, expectedVersion, cancellationToken);

        var rollbackPath = Path.Combine(directory, $"studyos.rollback.{Guid.NewGuid():N}.db");
        var copiedSideFiles = new List<string>();
        try
        {
            CopyDatabaseWithSideFiles(protectiveBackupPath, rollbackPath, copiedSideFiles);
            await CheckpointAsync(rollbackPath, cancellationToken);
            await DatabaseMigrationService.VerifyBackupAsync(
                rollbackPath, expectedVersion, cancellationToken);

            using (await DatabaseFileGate.EnterExclusiveAsync(databasePath, cancellationToken))
            {
                DeleteSideFiles(databasePath);
                var failedRestorePath = Path.Combine(directory,
                    $"studyos_failed_restore_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.db");
                _replaceFile(rollbackPath, databasePath, failedRestorePath);
                DeleteSideFiles(databasePath);
            }

            await DatabaseMigrationService.VerifyBackupAsync(
                databasePath, expectedVersion, cancellationToken);
            await DatabaseMigrationService.EnableWalAsync(databasePath, cancellationToken);
        }
        finally
        {
            foreach (var sideFile in copiedSideFiles)
            {
                DeleteIfExists(sideFile);
            }
            DeleteIfExists(rollbackPath);
            DeleteSideFiles(rollbackPath);
        }
    }

    private static Task MigrateAfterRestoreDefault(string databasePath, CancellationToken cancellationToken) =>
        new DatabaseMigrationService(
            databasePath, Path.Combine(Path.GetDirectoryName(databasePath)!, "backups")).MigrateAsync(cancellationToken);

    private static async Task<int> ReadBackupVersionAsync(string path, CancellationToken cancellationToken)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadOnly,
            Cache = SqliteCacheMode.Private,
            Pooling = false
        };
        await using var connection = new SqliteConnection(builder.ToString());
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='schema_version';
            """;
        if (Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) == 0)
        {
            return 0;
        }

        command.CommandText = "SELECT version FROM schema_version ORDER BY rowid DESC LIMIT 1;";
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? 0 : Convert.ToInt32(result);
    }

    private static void CopyDatabaseWithSideFiles(string source, string destination, List<string> copiedSideFiles)
    {
        File.Copy(source, destination, overwrite: false);
        foreach (var suffix in new[] { "-wal", "-shm" })
        {
            var sideSource = source + suffix;
            if (!File.Exists(sideSource))
            {
                continue;
            }
            var sideDestination = destination + suffix;
            File.Copy(sideSource, sideDestination, overwrite: false);
            copiedSideFiles.Add(sideDestination);
        }
    }

    private static Task CheckpointAsync(string path, CancellationToken cancellationToken) =>
        DatabaseMigrationService.CheckpointAndVerifyAsync(path, cancellationToken);

    private static void DeleteSideFiles(string databasePath)
    {
        DeleteIfExists(databasePath + "-wal");
        DeleteIfExists(databasePath + "-shm");
    }

    private static void DeleteIfExists(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
