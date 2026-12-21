using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

public sealed record BackupAttachmentEntry(
    string RelativePath,
    long SizeBytes,
    string Sha256);

public sealed record BackupManifest(
    int FormatVersion,
    string CreatedAt,
    int DatabaseSchemaVersion,
    string DatabaseEntry,
    IReadOnlyList<BackupAttachmentEntry> Attachments);

public sealed record BackupRestoreReport(
    string BackupPath,
    int RestoredAttachments,
    IReadOnlyList<string> MissingAttachments,
    IReadOnlyList<string> UnreferencedAttachments);

/// <summary>
/// Kullanıcı tarafından tetiklenen yerel yedekleme ve güvenli geri yükleme.
/// Yedekler VACUUM INTO ile oluşturulur, salt-okunur doğrulanır; geri yükleme
/// mevcut DB'yi doğrulanmış bir koruyucu yedeğe yedekler, File.Replace ile atomik
/// olarak değiştirir ve sonraki bir hata olursa otomatik olarak geri alır.
/// Tam yedek paketi (.zip) veritabanıyla birlikte ek görselleri ve manifesti taşır.
/// </summary>
public sealed class BackupService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };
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

    /// <summary>
    /// Veritabanını, attachment dosyalarını ve SHA-256 manifestini tek bir .zip
    /// arşivinde paketler. Mevcut DB-only yedek formatıyla uyumlu kalır.
    /// </summary>
    public async Task<string> CreateFullBackupAsync(
        string? directory = null,
        AttachmentStorageService? attachments = null,
        CancellationToken cancellationToken = default)
    {
        var targetDirectory = directory ?? Path.Combine(
            Path.GetDirectoryName(_context.DatabasePath)!, "backups");
        Directory.CreateDirectory(targetDirectory);
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var zipPath = Path.Combine(targetDirectory, $"studyos_full_{stamp}.zip");
        if (File.Exists(zipPath))
        {
            zipPath = Path.Combine(targetDirectory, $"studyos_full_{stamp}_{Guid.NewGuid():N}.zip");
        }

        var storage = attachments ?? new AttachmentStorageService();
        var tempDbPath = Path.Combine(targetDirectory, $"studyos_stage_{Guid.NewGuid():N}.db");
        var tempZipPath = zipPath + ".tmp";
        try
        {
            await using (var connection = await _context.CreateConnectionAsync(cancellationToken))
            await using (var command = connection.CreateCommand())
            {
                var escaped = tempDbPath.Replace("'", "''", StringComparison.Ordinal);
                command.CommandText = $"VACUUM INTO '{escaped}';";
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            var schemaVersion = await DatabaseMigrationService.ReadVersionAsync(_context, cancellationToken);
            await DatabaseMigrationService.VerifyBackupAsync(tempDbPath, schemaVersion, cancellationToken);

            var entries = new List<BackupAttachmentEntry>();
            await using (var stream = new FileStream(tempZipPath, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
            {
                archive.CreateEntryFromFile(tempDbPath, "database.db", CompressionLevel.Optimal);

                foreach (var relative in storage.ListRelativeFiles())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var sourceFile = storage.TryResolveExisting(relative);
                    if (sourceFile is null) continue;

                    var info = new FileInfo(sourceFile);
                    var sha256 = await ComputeSha256Async(sourceFile, cancellationToken);
                    entries.Add(new BackupAttachmentEntry(relative, info.Length, sha256));
                    archive.CreateEntryFromFile(
                        sourceFile, $"attachments/{relative}", CompressionLevel.Optimal);
                }

                var manifest = new BackupManifest(
                    FormatVersion: 1,
                    CreatedAt: DateTime.Now.ToString("O"),
                    DatabaseSchemaVersion: schemaVersion,
                    DatabaseEntry: "database.db",
                    Attachments: entries);
                var manifestEntry = archive.CreateEntry("manifest.json", CompressionLevel.Optimal);
                await using var writer = manifestEntry.Open();
                await JsonSerializer.SerializeAsync(writer, manifest, JsonOptions, cancellationToken);
            }

            File.Move(tempZipPath, zipPath, overwrite: false);
            return zipPath;
        }
        catch
        {
            DeleteIfExists(tempZipPath);
            throw;
        }
        finally
        {
            DeleteIfExists(tempDbPath);
        }
    }

    public Task RestoreAsync(string backupPath, CancellationToken cancellationToken = default) =>
        RestoreWithReportAsync(backupPath, attachments: null, cancellationToken);

    /// <summary>
    /// Doğrulanmış bir .db veya .zip yedeğini geri yükler ve ek dosyaların durumunu
    /// raporlar. Eksik veya manifestte bozulmuş ekler varsa listelenir; DB geri yükleme
    /// işlemi yine atomik olarak tamamlanır.
    /// </summary>
    public async Task<BackupRestoreReport> RestoreWithReportAsync(
        string backupPath,
        AttachmentStorageService? attachments = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(backupPath) || !File.Exists(backupPath))
        {
            throw new InvalidOperationException("Geri yüklenecek yedek dosyası bulunamadı.");
        }

        var storage = attachments ?? new AttachmentStorageService();
        if (string.Equals(Path.GetExtension(backupPath), ".zip", StringComparison.OrdinalIgnoreCase))
        {
            return await RestoreZipPackageAsync(backupPath, storage, cancellationToken);
        }

        await RestoreDatabaseFileAsync(backupPath, cancellationToken);
        var missing = await FindMissingDatabaseAttachmentsAsync(storage, cancellationToken);
        return new BackupRestoreReport(backupPath, 0, missing, []);
    }

    private async Task<BackupRestoreReport> RestoreZipPackageAsync(
        string zipPath, AttachmentStorageService storage, CancellationToken cancellationToken)
    {
        var extractRoot = Path.Combine(
            Path.GetTempPath(), "studyos_restore_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(extractRoot);
        var attachmentJournal = new AttachmentRestoreJournal();
        try
        {
            var fullExtractRoot = Path.GetFullPath(extractRoot) + Path.DirectorySeparatorChar;
            using (var archive = ZipFile.OpenRead(zipPath))
            {
                foreach (var entry in archive.Entries)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (string.IsNullOrEmpty(entry.Name)) continue;
                    var normalized = entry.FullName.Replace('/', Path.DirectorySeparatorChar);
                    var destination = Path.GetFullPath(Path.Combine(extractRoot, normalized));
                    if (!destination.StartsWith(fullExtractRoot, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException("Yedek arşivinde geçersiz dosya yolu bulundu.");
                    }
                    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                    entry.ExtractToFile(destination, overwrite: true);
                }
            }

            BackupManifest? manifest = null;
            var manifestPath = Path.Combine(extractRoot, "manifest.json");
            if (File.Exists(manifestPath))
            {
                await using var manifestStream = File.OpenRead(manifestPath);
                manifest = await JsonSerializer.DeserializeAsync<BackupManifest>(
                    manifestStream, JsonOptions, cancellationToken);
            }

            var dbEntry = manifest?.DatabaseEntry;
            var dbCandidate = !string.IsNullOrWhiteSpace(dbEntry)
                ? Path.GetFullPath(Path.Combine(extractRoot, dbEntry.Replace('/', Path.DirectorySeparatorChar)))
                : Path.Combine(extractRoot, "database.db");
            if (!dbCandidate.StartsWith(fullExtractRoot, StringComparison.OrdinalIgnoreCase) || !File.Exists(dbCandidate))
            {
                var dbCandidates = Directory.GetFiles(extractRoot, "*.db", SearchOption.TopDirectoryOnly);
                dbCandidate = dbCandidates.Length switch
                {
                    0 => throw new InvalidOperationException("Yedek paketinde veritabanı dosyası bulunamadı."),
                    1 => dbCandidates[0],
                    _ => throw new InvalidOperationException(
                        "Yedek paketinde birden fazla veritabanı adayı var; manifest.json eksik veya bozuk olabilir. Geri yükleme durduruldu.")
                };
            }

            // Ek dosyalar DB'den önce güncellenir; AttachmentRestoreJournal sayesinde
            // herhangi bir hata durumunda önceki ek dosyalar da geri alınır.
            // Eksik ek kontrolü hedef DB değil, geri yüklenecek DB üzerinden yapılır.

            var restoredCount = 0;
            var restoredRelativePaths = new List<string>();
            var missing = new List<string>();
            var attachmentsExtractDir = Path.Combine(extractRoot, "attachments");
            if (manifest is not null)
            {
                foreach (var entry in manifest.Attachments)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var source = Path.GetFullPath(Path.Combine(
                        attachmentsExtractDir, entry.RelativePath.Replace('/', Path.DirectorySeparatorChar)));
                    if (!source.StartsWith(fullExtractRoot, StringComparison.OrdinalIgnoreCase) || !File.Exists(source))
                    {
                        missing.Add(entry.RelativePath);
                        continue;
                    }

                    var actualHash = await ComputeSha256Async(source, cancellationToken);
                    if (!string.IsNullOrWhiteSpace(entry.Sha256) &&
                        !string.Equals(actualHash, entry.Sha256, StringComparison.OrdinalIgnoreCase))
                    {
                        missing.Add($"{entry.RelativePath} (bozuk sağlama)");
                        continue;
                    }

                    var destination = attachmentJournal.Prepare(storage, entry.RelativePath);
                    File.Copy(source, destination, overwrite: true);
                    restoredRelativePaths.Add(entry.RelativePath);
                    restoredCount++;
                }
            }
            else if (Directory.Exists(attachmentsExtractDir))
            {
                foreach (var file in Directory.EnumerateFiles(attachmentsExtractDir, "*", SearchOption.AllDirectories))
                {
                    var relative = Path.GetRelativePath(attachmentsExtractDir, file).Replace('\\', '/');
                    var destination = attachmentJournal.Prepare(storage, relative);
                    File.Copy(file, destination, overwrite: true);
                    restoredRelativePaths.Add(relative);
                    restoredCount++;
                }
            }

            var restoreContext = new DatabaseContext(dbCandidate);
            var missingInDb = await FindMissingDatabaseAttachmentsAsync(
                restoreContext, storage, cancellationToken);
            foreach (var item in missingInDb)
            {
                if (!missing.Contains(item, StringComparer.OrdinalIgnoreCase))
                {
                    missing.Add(item);
                }
            }

            // Paketten geri gelen eklerin DB'de gerçekten referanslı olup olmadığını
            // raporla; referanssız (eski/yetim) ekler sessizce saklanmasın.
            var referencedPaths = await GetReferencedAttachmentPathsAsync(restoreContext, cancellationToken);
            var referencedSet = new HashSet<string>(
                referencedPaths.Select(NormalizeRelativePath), StringComparer.OrdinalIgnoreCase);
            var unreferenced = restoredRelativePaths
                .Where(path => !referencedSet.Contains(NormalizeRelativePath(path)))
                .ToArray();

            // En riskli adım en sonda: DB değişimi başarısız olursa kendi rollback
            // zinciri eski veritabanını korur (bkz. yukarıdaki sıra açıklaması).
            await RestoreDatabaseFileAsync(dbCandidate, cancellationToken);

            return new BackupRestoreReport(zipPath, restoredCount, missing, unreferenced);
        }
        catch (Exception exception)
        {
            try
            {
                attachmentJournal.Rollback();
            }
            catch (Exception rollbackException)
            {
                throw new InvalidOperationException(
                    $"Geri yükleme başarısız oldu ve ek dosyalar geri alınamadı. Özgün hata: {exception.Message} | Geri alma hatası: {rollbackException.Message}",
                    new AggregateException(exception, rollbackException));
            }
            throw;
        }
        finally
        {
            attachmentJournal.Cleanup();
            if (Directory.Exists(extractRoot))
            {
                try { Directory.Delete(extractRoot, recursive: true); }
                catch (IOException) { }
            }
        }
    }

    private sealed class AttachmentRestoreJournal
    {
        private sealed record Entry(string DestinationPath, string? BackupPath);

        private readonly string _backupRoot = Path.Combine(
            Path.GetTempPath(), "studyos_restore_attachments_" + Guid.NewGuid().ToString("N"));
        private readonly List<Entry> _entries = [];
        private bool _rollbackFailed;

        public AttachmentRestoreJournal() => Directory.CreateDirectory(_backupRoot);

        public string Prepare(AttachmentStorageService storage, string relativePath)
        {
            var destination = GetAttachmentDestination(storage, relativePath);
            string? backupPath = null;
            if (File.Exists(destination))
            {
                backupPath = Path.GetFullPath(Path.Combine(
                    _backupRoot, relativePath.Replace('/', Path.DirectorySeparatorChar)));
                Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
                File.Copy(destination, backupPath, overwrite: false);
            }

            // Kopyalama başarısız olsa bile bu giriş rollback listesine eklenir;
            // kısmen yazılmış yeni dosya da temizlenebilir.
            _entries.Add(new Entry(destination, backupPath));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            return destination;
        }

        public void Rollback()
        {
            var errors = new List<Exception>();
            for (var i = _entries.Count - 1; i >= 0; i--)
            {
                var entry = _entries[i];
                try
                {
                    if (entry.BackupPath is null)
                    {
                        if (File.Exists(entry.DestinationPath)) File.Delete(entry.DestinationPath);
                    }
                    else
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(entry.DestinationPath)!);
                        File.Copy(entry.BackupPath, entry.DestinationPath, overwrite: true);
                    }
                }
                catch (Exception exception)
                {
                    _rollbackFailed = true;
                    errors.Add(exception);
                }
            }

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(
                    "Bazı ek dosyalar geri alınamadı. Geçici geri alma kopyaları saklandı.",
                    new AggregateException(errors));
            }
        }

        public void Cleanup()
        {
            // Geri alma kısmen başarısızsa kanıt olarak yedek kopyayı bırakıyoruz.
            if (_rollbackFailed) return;
            try
            {
                if (Directory.Exists(_backupRoot)) Directory.Delete(_backupRoot, recursive: true);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static string GetAttachmentDestination(AttachmentStorageService storage, string relativePath)
    {
        var root = Path.GetFullPath(storage.RootDirectory);
        var destination = Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        if (!destination.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Ek dosya yolu kök dizinin dışına çıkamaz.");
        }
        return destination;
    }

    private Task<IReadOnlyList<string>> FindMissingDatabaseAttachmentsAsync(
        AttachmentStorageService storage, CancellationToken cancellationToken) =>
        FindMissingDatabaseAttachmentsAsync(_context, storage, cancellationToken);

    private static async Task<IReadOnlyList<string>> FindMissingDatabaseAttachmentsAsync(
        DatabaseContext context, AttachmentStorageService storage, CancellationToken cancellationToken)
    {
        var referenced = await GetReferencedAttachmentPathsAsync(context, cancellationToken);
        return referenced.Where(path => !storage.Exists(path)).ToArray();
    }

    private static string NormalizeRelativePath(string path) => path.Replace('\\', '/');

    private static async Task<IReadOnlyList<string>> GetReferencedAttachmentPathsAsync(
        DatabaseContext context, CancellationToken cancellationToken)
    {
        var paths = new List<string>();
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT image_path AS p FROM question_errors WHERE image_path IS NOT NULL AND trim(image_path) <> ''
            UNION
            SELECT solution_image_path AS p FROM question_error_details WHERE solution_image_path IS NOT NULL AND trim(solution_image_path) <> '';
            """;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            paths.Add(reader.GetString(0));
        }
        return paths;
    }

    private static async Task<string> ComputeSha256Async(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken);
        return Convert.ToHexString(hash);
    }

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
        PruneOldBackups(targetDirectory);
        return path;
    }

    /// <summary>
    /// Disk dolmasını engellemek için her başarılı yedekten sonra eski yedek
    /// dosyalarını temizler: her türden (studyos_manual_*.db, studyos_full_*.zip)
    /// en yeni 20 dosya kalır. Geçici/staging dosyaları ve restore koruyucu
    /// yedekleri studyos_ öneki dışındaysa zaten eşleşmez; yalnızca kendi
    /// ürettiği desenler silinir. Silme hataları yedeği başarısız saymaz.
    /// </summary>
    private static void PruneOldBackups(string directory, int keep = 20)
    {
        try
        {
            foreach (var pattern in new[] { "studyos_manual_*.db", "studyos_full_*.zip" })
            {
                var files = Directory.GetFiles(directory, pattern)
                    .OrderByDescending(File.GetLastWriteTime)
                    .ToArray();
                foreach (var file in files.Skip(keep))
                {
                    try { File.Delete(file); }
                    catch (IOException) { /* kullanımda olabilir; bir sonraki yedekte denenir */ }
                    catch (UnauthorizedAccessException) { /* erişim yok; atla */ }
                }
            }
        }
        catch (DirectoryNotFoundException)
        {
            // yedek dizini bu arada silindiyse sorun değil.
        }
    }

    private async Task RestoreDatabaseFileAsync(string backupPath, CancellationToken cancellationToken = default)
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
