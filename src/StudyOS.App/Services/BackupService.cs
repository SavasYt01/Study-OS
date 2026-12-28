using System.IO;
using System.Globalization;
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

    /// <summary>Paketleme sırasında depolama kurallarına (boyut/imza) uymadığı
    /// için yedek paketine alınmayan dosyalar hakkında uyarılar. Sessiz atlama
    /// yerine açık raporlama yapılır; geri yüklemede bu dosyalar eksik olarak
    /// raporlanır.</summary>
    public List<string> Warnings { get; } = [];

    // ZIP geri yükleme limitleri: zip bomb / disk dolmasını engeller.
    private const int MaxRestoreEntryCount = 2048;
    private const long MaxRestoreEntrySizeBytes = 128L * 1024 * 1024;
    private const long MaxRestoreTotalSizeBytes = 512L * 1024 * 1024;
    public const int AutomaticBackupRetentionCount = 7;
    private const string AutomaticBackupFilePrefix = "studyos_auto";
    private readonly DatabaseContext _context;
    private readonly Func<string, CancellationToken, Task> _migrateAfterRestore;
    private readonly Action<string, string, string?> _replaceFile;

    private string DefaultBackupDirectory => Path.Combine(
        Path.GetDirectoryName(_context.DatabasePath)!, "backups");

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
    public Task<string> CreateFullBackupAsync(
        string? directory = null,
        AttachmentStorageService? attachments = null,
        CancellationToken cancellationToken = default) =>
        CreateFullBackupCoreAsync(directory, attachments, cancellationToken, "studyos_full");

    private async Task<string> CreateFullBackupCoreAsync(
        string? directory,
        AttachmentStorageService? attachments,
        CancellationToken cancellationToken,
        string filePrefix,
        DateTime? timestamp = null)
    {
        var targetDirectory = directory ?? DefaultBackupDirectory;
        var createdAt = timestamp ?? DateTime.Now;
        Directory.CreateDirectory(targetDirectory);
        var stamp = createdAt.ToString("yyyyMMdd_HHmmss");
        var zipPath = Path.Combine(targetDirectory, $"{filePrefix}_{stamp}.zip");
        if (File.Exists(zipPath))
        {
            zipPath = Path.Combine(targetDirectory, $"{filePrefix}_{stamp}_{Guid.NewGuid():N}.zip");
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

                    // Paketleme de depolama kurallarını uygular: boyut/imza
                    // doğrulaması olmayan dosya yedek paketine alınmaz.
                    if (!TryValidateAttachmentForBackup(sourceFile, relative)) continue;

                    var info = new FileInfo(sourceFile);
                    var sha256 = await ComputeSha256Async(sourceFile, cancellationToken);
                    entries.Add(new BackupAttachmentEntry(relative, info.Length, sha256));
                    archive.CreateEntryFromFile(
                        sourceFile, $"attachments/{relative}", CompressionLevel.Optimal);
                }

                // Eski kayıtlarda image_path mutlak yol olarak tutulmuş olabilir;
                // bu dosyalar kök dizinin dışında kaldığı için ListRelativeFiles
                // onları kapsamaz. Veritabanında referanslı olup dosya sistemi
                // üzerinde bulunan ekleri de ZIP/manifest'e dahil et. Kök dışındaki
                // dosyalar güvenli bir legacy göreli adla paketlenir; geri
                // yüklemede kök dizinin dışına hiçbir şey yazılmaz.
                var included = new HashSet<string>(
                    entries.Select(e => e.RelativePath), StringComparer.OrdinalIgnoreCase);
                var rootFull = Path.GetFullPath(storage.RootDirectory);
                foreach (var referenced in await GetReferencedAttachmentPathsAsync(_context, cancellationToken))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (string.IsNullOrWhiteSpace(referenced)) continue;
                    var resolved = storage.TryResolveExisting(referenced);
                    if (resolved is null) continue;

                    var fullResolved = Path.GetFullPath(resolved);
                    var info = new FileInfo(fullResolved);
                    // DB'de referansı olan dosya da aynı boyut/imza kurallarından
                    // geçmeli; uymuyorsa uyarıyla atlanır (geri yüklemede eksik
                    // olarak raporlanır, sahte başarı üretilmez).
                    if (!TryValidateAttachmentForBackup(fullResolved, referenced)) continue;

                    string relative;
                    if (fullResolved.StartsWith(rootFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    {
                        relative = Path.GetRelativePath(rootFull, fullResolved).Replace('\\', '/');
                    }
                    else
                    {
                        var nameHash = Convert.ToHexString(
                            SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(fullResolved)))[..16];
                        relative = "legacy/" + nameHash + info.Extension.ToLowerInvariant();
                    }

                    if (!included.Add(relative)) continue;
                    var sha256 = await ComputeSha256Async(fullResolved, cancellationToken);
                    entries.Add(new BackupAttachmentEntry(relative, info.Length, sha256));
                    archive.CreateEntryFromFile(
                        fullResolved, $"attachments/{relative}", CompressionLevel.Optimal);
                }

                var manifest = new BackupManifest(
                    FormatVersion: 1,
                    CreatedAt: createdAt.ToString("O"),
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

    /// <summary>
    /// Bugünden önce başarılı bir otomatik tam yedek yoksa DB + ek dosyaları
    /// ZIP olarak oluşturur ve yalnızca otomatik yedeklerde son 7 kaydı korur.
    /// </summary>
    public async Task<string?> RunAutomaticIfDueAsync(
        DateTime now,
        string? directory = null,
        AttachmentStorageService? attachments = null,
        CancellationToken cancellationToken = default)
    {
        var targetDirectory = directory ?? DefaultBackupDirectory;
        Directory.CreateDirectory(targetDirectory);
        if (HasAutomaticBackupOnOrAfter(targetDirectory, now.Date))
        {
            return null;
        }

        var path = await CreateFullBackupCoreAsync(
            targetDirectory, attachments, cancellationToken, AutomaticBackupFilePrefix, now);
        PruneAutomaticBackups(targetDirectory);
        return path;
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
                if (archive.Entries.Count > MaxRestoreEntryCount)
                {
                    throw new InvalidOperationException(
                        $"Yedek arşivinde {archive.Entries.Count} dosya var; en fazla {MaxRestoreEntryCount} dosya geri yüklenebilir.");
                }

                long declaredTotal = 0;
                foreach (var entry in archive.Entries)
                {
                    if (entry.Length > MaxRestoreEntrySizeBytes)
                    {
                        throw new InvalidOperationException(
                            $"Yedek arşivindeki '{entry.FullName}' dosyası boyut limitini aşıyor; geri yükleme durduruldu.");
                    }
                    declaredTotal += entry.Length;
                    if (declaredTotal > MaxRestoreTotalSizeBytes)
                    {
                        throw new InvalidOperationException(
                            "Yedek arşivinin toplam açılmamış boyutu limitini aşıyor; geri yükleme durduruldu.");
                    }
                }

                // Toplam limit header Length'e değil, GERÇEKTEN açılan bayt
                // sayısına uygulanır: her entry'nin gerçekten açılan boyutu
                // biriktirilir ve tüm entries toplamı 512 MB'ı aşamaz.
                long actualTotal = 0;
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
                    var remaining = MaxRestoreTotalSizeBytes - actualTotal;
                    var limit = Math.Min(MaxRestoreEntrySizeBytes, remaining);
                    actualTotal += ExtractEntryWithLimit(entry, destination, limit);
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

            var restoredCount = 0;
            var restoredRelativePaths = new List<string>();
            var missing = new List<string>();
            var attachmentsExtractDir = Path.Combine(extractRoot, "attachments");
            var manifestEntries = manifest?.Attachments ?? [];
            var hasExtractedAttachments = Directory.Exists(attachmentsExtractDir)
                && Directory.EnumerateFiles(attachmentsExtractDir, "*", SearchOption.AllDirectories).Any();
            if (hasExtractedAttachments && manifestEntries.Count == 0)
            {
                // manifest.json eksik/boşken pakette ek dosyaları var: bu dosyaların
                // sağlama (ve tip) doğrulaması yapılamaz. Legacy paketi güvenli
                // şekilde reddet; DB'ye ve mevcut eklere dokunulmasın.
                throw new InvalidOperationException(
                    "Yedek paketinde manifest.json eksik veya ek listesi boş olmasına rağmen ek dosyaları var. " +
                    "Sağlama doğrulaması yapılamadığı için legacy paket geri yüklenmedi.");
            }

            // Geri yüklenecek DB'deki referansları oku ve legacy mutlak yolların
            // paketteki karşılığını eşle (kök-içi göreli yol veya legacy/<hash>).
            // Eşleme yalnız manifestte gerçekten listelenen dosyalar için kurulur.
            var restoreContext = new DatabaseContext(dbCandidate);
            var referencedPaths = await GetReferencedAttachmentPathsAsync(restoreContext, cancellationToken);
            var legacyMap = BuildLegacyPathMap(referencedPaths, manifestEntries, storage);

            // Ek dosyalar DB'den önce güncellenir; AttachmentRestoreJournal sayesinde
            // herhangi bir hata durumunda önceki ek dosyalar da geri alınır.
            // Eksik ek kontrolü hedef DB değil, geri yüklenecek DB üzerinden yapılır.
            foreach (var entry in manifestEntries)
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
                if (string.IsNullOrWhiteSpace(entry.Sha256))
                {
                    // Manifestte sağlama yoksa içerik doğrulanamaz; dosyayı
                    // sessizce geri koymak yerine eksik/bozuk olarak raporla.
                    missing.Add($"{entry.RelativePath} (manifestte sağlama eksik)");
                    continue;
                }
                if (!string.Equals(actualHash, entry.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    missing.Add($"{entry.RelativePath} (bozuk sağlama)");
                    continue;
                }

                // Manifestte listeli HER ek için paketlemeyle aynı boyut/imza
                // kuralları uygulanır. Referanssız/yetim dosya da depolama
                // alanına zararlı veya bozuk içerik olarak kopyalanamaz.
                try
                {
                    AttachmentStorageService.ValidateImageFile(source);
                }
                catch (Exception exception) when (exception is InvalidOperationException
                                                  or IOException or UnauthorizedAccessException)
                {
                    missing.Add($"{entry.RelativePath} (geçersiz içerik: {exception.Message})");
                    continue;
                }

                var destination = attachmentJournal.Prepare(storage, entry.RelativePath);
                File.Copy(source, destination, overwrite: true);
                restoredRelativePaths.Add(entry.RelativePath);
                restoredCount++;
            }

            // Legacy mutlak yol ekleri legacy/<hash> olarak paketlenmişse restored
            // DB'deki mutlak referansı da aynı göreli yola çevir. Dosyası geri
            // yüklenememiş kayıtlar değiştirilmez; eksiklik açıkça raporlanır,
            // sahte başarı üretilmez.
            await RewriteLegacyReferencesAsync(
                restoreContext, legacyMap, restoredRelativePaths, cancellationToken);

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
            // Referanslar legacy yazımından sonra yeniden okunur.
            referencedPaths = await GetReferencedAttachmentPathsAsync(restoreContext, cancellationToken);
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

    /// <summary>
    /// DB'deki mutlak (rooted) ek yollarının paketteki karşılığını eşler: kök
    /// içindeyse kök-görece yolu, dışındaysa yedekleme sırasında üretilen
    /// legacy/&lt;hash&gt;&lt;ext&gt; adını aynı algoritmayla yeniden hesaplar.
    /// Karşılık yalnız manifestte gerçekten listeleniyorsa eşleme kurulur; böylece
    /// restore'da DB referansı gerçekten geri gelen dosyaya çevrilebilir.
    /// Dönüş anahtarı DB'deki özgün (mutlak) yol metnidir.
    /// </summary>
    private static Dictionary<string, string> BuildLegacyPathMap(
        IReadOnlyList<string> referencedPaths,
        IReadOnlyList<BackupAttachmentEntry> manifestEntries,
        AttachmentStorageService storage)
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        if (referencedPaths.Count == 0 || manifestEntries.Count == 0) return map;

        var manifestSet = new HashSet<string>(
            manifestEntries.Select(e => NormalizeRelativePath(e.RelativePath)),
            StringComparer.OrdinalIgnoreCase);
        var rootFull = Path.GetFullPath(storage.RootDirectory);

        foreach (var referenced in referencedPaths)
        {
            var trimmed = referenced.Trim();
            if (!Path.IsPathRooted(trimmed)) continue;

            string fullResolved;
            try
            {
                fullResolved = Path.GetFullPath(trimmed);
            }
            catch (Exception)
            {
                // Geçersiz yol metni; eşleme kurulmaz, eksik olarak raporlanır.
                continue;
            }

            string candidate;
            if (fullResolved.StartsWith(rootFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                candidate = Path.GetRelativePath(rootFull, fullResolved)
                    .Replace(Path.DirectorySeparatorChar, '/');
            }
            else
            {
                // CreateFullBackupAsync ile aynı karma algoritması.
                var nameHash = Convert.ToHexString(
                    SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(fullResolved)))[..16];
                candidate = "legacy/" + nameHash + Path.GetExtension(fullResolved).ToLowerInvariant();
            }

            if (manifestSet.Contains(NormalizeRelativePath(candidate)))
            {
                map[referenced] = candidate;
            }
        }
        return map;
    }

    /// <summary>
    /// Restore edilen DB kopyasındaki mutlak ek referanslarını, paketten gerçekten
    /// geri yüklenen göreli yollara çevirir. Eşlemesi olup dosyası geri
    /// yüklenememiş kayıtlar değiştirilmez; eksiklik rapora yazılır.
    /// </summary>
    private static async Task RewriteLegacyReferencesAsync(
        DatabaseContext context,
        IReadOnlyDictionary<string, string> legacyMap,
        IReadOnlyList<string> restoredRelativePaths,
        CancellationToken cancellationToken)
    {
        if (legacyMap.Count == 0) return;

        var restoredSet = new HashSet<string>(restoredRelativePaths, StringComparer.OrdinalIgnoreCase);
        var applied = legacyMap
            .Where(pair => restoredSet.Contains(NormalizeRelativePath(pair.Value)))
            .ToList();
        if (applied.Count == 0) return;

        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var (table, column) in new[]
                     {
                         ("question_errors", "image_path"),
                         ("question_error_details", "solution_image_path")
                     })
            {
                foreach (var (original, relative) in applied)
                {
                    await using var command = connection.CreateCommand();
                    command.Transaction = transaction;
                    command.CommandText =
                        $"UPDATE \"{table}\" SET \"{column}\" = $p WHERE \"{column}\" = $o;";
                    command.Parameters.AddWithValue("$p", NormalizeRelativePath(relative));
                    command.Parameters.AddWithValue("$o", original);
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
            }
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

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

    /// <summary>
    /// ZIP entry'yi gerçek bayt sayısını sınırlarken çıkarır; başlıktaki boyut
    /// alanının sahte olması durumunda bile zip bomb'ını durdurur. <paramref
    /// name="limit"/>, bu entry için izin verilen GERÇEK açılan bayt sınırıdır
    /// (entry limiti ve kalan toplam bütçesinin küçüğü). Dönüş değeri gerçekten
    /// açılan bayt sayısıdır; caller toplamı biriktirir.
    /// </summary>
    private static long ExtractEntryWithLimit(ZipArchiveEntry entry, string destination, long limit)
    {
        using var input = entry.Open();
        using var output = new FileStream(destination, FileMode.Create, FileAccess.Write, FileShare.None);
        var buffer = new byte[81920];
        long total = 0;
        int read;
        while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
        {
            total += read;
            if (total > limit)
            {
                if (limit < MaxRestoreEntrySizeBytes)
                {
                    throw new InvalidOperationException(
                        "Yedek arşivinin tüm entries toplamı için izin verilen gerçek açılmış boyut limitini aşıyor; geri yükleme durduruldu.");
                }
                throw new InvalidOperationException(
                    $"Yedek arşivindeki '{entry.FullName}' dosyası boyut limitini aşıyor; geri yükleme durduruldu.");
            }
            output.Write(buffer, 0, read);
        }
        return total;
    }

    /// <summary>Dosyayı AttachmentStorageService'in boyut/imza kurallarından
    /// geçirir; uymuyorsa uyarı üretir ve false döner (paketlenmez).</summary>
    private bool TryValidateAttachmentForBackup(string path, string displayName)
    {
        try
        {
            AttachmentStorageService.ValidateImageFile(path);
            return true;
        }
        catch (Exception exception) when (exception is InvalidOperationException
                                          or IOException or UnauthorizedAccessException)
        {
            Warnings.Add($"Yedek paketine alınamadı '{displayName}': {exception.Message} " +
                         "Depolama kurallarına uymadığı için atlandı.");
            return false;
        }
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

    private static bool HasAutomaticBackupOnOrAfter(string directory, DateTime date)
    {
        return Directory.EnumerateFiles(directory, AutomaticBackupFilePrefix + "_*.zip")
            .Select(GetAutomaticBackupDate)
            .Any(candidate => candidate >= date);
    }

    private static DateTime GetAutomaticBackupDate(string path)
    {
        const string prefix = AutomaticBackupFilePrefix + "_";
        var name = Path.GetFileNameWithoutExtension(path);
        if (name.StartsWith(prefix, StringComparison.Ordinal) &&
            name.Length >= prefix.Length + 15 &&
            DateTime.TryParseExact(
                name.Substring(prefix.Length, 15), "yyyyMMdd_HHmmss",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return parsed;
        }

        // Dosya adı bozulmuşsa bile mevcut otomatik yedeği yok saymayalım.
        return File.GetLastWriteTime(path);
    }

    private static void PruneAutomaticBackups(string directory)
    {
        try
        {
            var files = Directory.GetFiles(directory, AutomaticBackupFilePrefix + "_*.zip")
                .OrderByDescending(GetAutomaticBackupDate)
                .ThenByDescending(path => path, StringComparer.Ordinal)
                .ToArray();
            foreach (var file in files.Skip(AutomaticBackupRetentionCount))
            {
                try { DeleteIfExists(file); }
                catch (IOException) { /* kullanımda olabilir; sonraki yedekte denenir */ }
                catch (UnauthorizedAccessException) { /* erişim yok; atla */ }
            }
        }
        catch (DirectoryNotFoundException)
        {
            // Yedek dizini bu arada silindiyse sonraki çalıştırmada yeniden oluşturulur.
        }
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
        var replaceAttempted = false;

        try
        {
            CopyDatabaseWithSideFiles(backupPath, tempPath, copiedSideFiles);
            await CheckpointAsync(tempPath, cancellationToken);
            await DatabaseMigrationService.VerifyBackupAsync(tempPath, backupVersion, cancellationToken);

            if (hadTarget)
            {
                await DatabaseMigrationService.CheckpointAndVerifyAsync(databasePath, cancellationToken);
                using (await DatabaseFileGate.EnterExclusiveAsync(databasePath, cancellationToken))
                {
                    // Koruyucu anlık görüntü ve dosya değişimi aynı özel kilit
                    // altında yapılır: kilit tutulurken yeni bağlantı giremediği
                    // için snapshot ile replace arasında yazar yarışı oluşmaz;
                    // rollback, replace'e kadar yapılan TÜM yazıları kapsar.
                    protectiveBackupPath = await CreateProtectiveBackupUnderGateAsync(
                        databasePath, Path.Combine(directory, "backups"), originalVersion, cancellationToken);
                    DeleteSideFiles(databasePath);

                    var replaceBackup = Path.Combine(directory,
                        $"studyos_prerestore_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.db");
                    replaceAttempted = true;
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
                    replaceAttempted = true;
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
            // File.Replace başarılı olduktan SONRA exception fırlatılmış olabilir;
            // bu durumda targetReplaced bayrağı false kalır ama tempPath,
            // File.Replace tarafından silinmiş olur. Rollback kararını bayrağa
            // değil gerçek dosya durumuna göre ver: hedef artık geri yüklenen
            // içerikse orijinal hedef mutlaka koruyucu yedekten geri konmalıdır.
            var replaceMayHaveCompleted = targetReplaced || (replaceAttempted && !File.Exists(tempPath));
            if (hadTarget && replaceMayHaveCompleted)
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

            if (!hadTarget && replaceMayHaveCompleted)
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

    /// <summary>
    /// Exclusive gate TUTULURKEN koruyucu anlık görüntü alır. DatabaseContext
    /// bağlantıları DatabaseFileGate'e kayıt olduğu için kilit tutulurken
    /// açılamaz (kilitlenebilir); bu nedenle doğrudan SqliteConnection ile
    /// VACUUM INTO yapılır. Kilit altındaki snapshot, replace'e kadar hiçbir
    /// yazarın dokunamayacağı tutarlı bir durumun yedeğidir.
    /// </summary>
    private static async Task<string> CreateProtectiveBackupUnderGateAsync(
        string databasePath, string targetDirectory, int expectedVersion, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(targetDirectory);
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var path = Path.Combine(targetDirectory, $"studyos_manual_{stamp}.db");
        if (File.Exists(path))
        {
            path = Path.Combine(targetDirectory, $"studyos_manual_{stamp}_{Guid.NewGuid():N}.db");
        }

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWrite,
            Cache = SqliteCacheMode.Private,
            Pooling = false
        };
        await using (var connection = new SqliteConnection(builder.ToString()))
        {
            await connection.OpenAsync(cancellationToken);
            await using var command = connection.CreateCommand();
            var escaped = path.Replace("'", "''", StringComparison.Ordinal);
            command.CommandText = $"VACUUM INTO '{escaped}';";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await DatabaseMigrationService.VerifyBackupAsync(path, expectedVersion, cancellationToken);
        PruneOldBackups(targetDirectory);
        return path;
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
