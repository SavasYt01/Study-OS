using System.IO;
using Microsoft.Data.Sqlite;

namespace StudyOS.App.Data;

/// <summary>
/// Eski veritabanını koruyucu yedek ve transaction ile güncel sürüme taşır.
/// Bazı migration'lar eklemeli ALTER, bazıları kontrollü tablo rebuild içerir.
/// Önce bütünlük kontrolü ve doğrulanmış yedek alınır; gerekirse dosya
/// File.Replace ile atomik olarak değiştirilir ve hata durumunda geri alınır.
/// </summary>
public sealed class DatabaseMigrationService
{
    private readonly string _databasePath;
    private readonly string _backupDirectory;
    private readonly Action<string, string, string?> _replaceFile;
    private readonly Func<string, CancellationToken, Task>? _migrationHook;

    public DatabaseMigrationService(string databasePath, string? backupDirectory = null)
        : this(databasePath, backupDirectory, File.Replace, null)
    {
    }

    /// <summary>
    /// Testlerde dosya değiştirme veya migration adımlarında hata enjekte etmek için kullanılır.
    /// Varsayılan davranış üretim koduyla birebir aynıdır.
    /// </summary>
    public DatabaseMigrationService(
        string databasePath,
        string? backupDirectory,
        Action<string, string, string?> replaceFile,
        Func<string, CancellationToken, Task>? migrationHook = null)
    {
        _databasePath = databasePath;
        _backupDirectory = backupDirectory ?? Path.Combine(Path.GetDirectoryName(databasePath)!, "backups");
        _replaceFile = replaceFile ?? throw new ArgumentNullException(nameof(replaceFile));
        _migrationHook = migrationHook;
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
        if (existingVersion > DatabaseSchema.CurrentVersion || existingVersion < 0)
        {
            throw new InvalidOperationException(
                $"Veritabanı sürümü v{existingVersion}, uygulamanın desteklediği " +
                $"v{DatabaseSchema.CurrentVersion} sürümünden daha yeni. Veri kaybını önlemek için " +
                "migration durduruldu; uygulamayı güncelleyin veya veritabanını olduğu gibi saklayın.");
        }

        await VerifyDatabaseHealthAsync(context, "Mevcut veritabanı", cancellationToken);

        if (existingVersion == DatabaseSchema.CurrentVersion)
        {
            await EnsureUniqueIndexAsync(context, cancellationToken);
            await VerifyCurrentSchemaAsync(context, null, cancellationToken);
            await EnableWalAsync(_databasePath, cancellationToken);
            return;
        }

        var sourceCounts = await SnapshotVersionOneCountsAsync(context, cancellationToken);
        // Bu kontrol yalnızca v0/v1 rebuild yolunda anlamlıdır. v2+ yolları
        // koruyucu yedek ve transaction kullanır; sonraki script'ler ALTER/rebuild içerebilir.
        if (existingVersion <= DatabaseSchema.Version1)
        {
            await VerifySourceIsVersionOneAsync(context, cancellationToken);
        }

        // v2+ -> güncel sürüm: doğrulanmış yedek alınıp script'ler tek transaction
        // içinde uygulanır. Later sürümler ALTER/rebuild içerebilir; şema ve satır
        // sayımı doğrulamaları veri bütünlüğünü denetler.
        if (existingVersion >= DatabaseSchema.Version2 && existingVersion < DatabaseSchema.CurrentVersion)
        {
            await UpgradeInPlaceSafelyAsync(
                context, existingVersion, sourceCounts,
                ScriptsFrom(existingVersion), cancellationToken);
            return;
        }

        var backupPath = await CreateBackupAsync(context, existingVersion, cancellationToken);

        var tempPath = Path.Combine(directory, $"studyos.migrate.{Guid.NewGuid():N}.db");
        try
        {
            await BuildMigratedDatabaseAsync(context, tempPath, cancellationToken);
            await VerifyMigratedDatabaseAsync(context, tempPath, sourceCounts, cancellationToken);
            await ReplaceDatabaseAsync(
                context, tempPath, backupPath, existingVersion, sourceCounts, cancellationToken);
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

        // v1 etiketi taşıyan bir dosyada v2+ tablo varsa rebuild yolu yalnızca v1
        // tablolarını kopyalar ve kullanıcı verisini sessizce kaybeder. Bilinmeyen
        // tablolar da aynı şekilde korunamaz; migration durdurulmalıdır.
        var futureTables = DatabaseSchema.RequiredTables
            .Where(t => !DatabaseSchema.Version1Tables.Contains(t, StringComparer.OrdinalIgnoreCase))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var unexpected = tables
            .Where(t => !t.Equals("schema_version", StringComparison.OrdinalIgnoreCase)
                        && !t.StartsWith("sqlite_", StringComparison.OrdinalIgnoreCase)
                        && !DatabaseSchema.Version1Tables.Contains(t, StringComparer.OrdinalIgnoreCase))
            .ToList();
        if (unexpected.Count > 0)
        {
            var known = unexpected.Where(t => futureTables.Contains(t)).ToList();
            var unknown = unexpected.Where(t => !futureTables.Contains(t)).ToList();
            var detail = string.Empty;
            if (known.Count > 0)
            {
                detail += "Beklenmeyen v2+ tabloları: " + string.Join(", ", known) + ". ";
            }
            if (unknown.Count > 0)
            {
                detail += "Bilinmeyen tablolar: " + string.Join(", ", unknown) + ". ";
            }

            throw new InvalidOperationException(
                "Veritabanı sürümü v1 olarak işaretli olmasına rağmen daha yeni tablolar içeriyor. " +
                detail + "Bu veriler güvenli biçimde taşınamadığı için migration durduruldu; " +
                "hiçbir dosya değiştirilmedi.");
        }

        for (var i = 0; i < DatabaseSchema.Version1Tables.Length; i++)
        {
            var table = DatabaseSchema.Version1Tables[i];
            var availableColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            await using var pragma = connection.CreateCommand();
            pragma.CommandText = $"PRAGMA table_info({table});";
            await using var pragmaReader = await pragma.ExecuteReaderAsync(cancellationToken);
            while (await pragmaReader.ReadAsync(cancellationToken))
            {
                availableColumns.Add(pragmaReader.GetString(1));
            }

            var missingColumns = DatabaseSchema.Version1TableColumns[i]
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Where(column => !availableColumns.Contains(column))
                .ToList();
            if (missingColumns.Count > 0)
            {
                throw new InvalidOperationException(
                    $"'{table}' tablosunda dönüşüm için gerekli sütunlar eksik: {string.Join(", ", missingColumns)}. " +
                    "Veriler olduğu gibi bırakıldı.");
            }
        }
    }

    private async Task<string> CreateBackupAsync(
        DatabaseContext context, int expectedVersion, CancellationToken cancellationToken)
    {
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupPath = Path.Combine(_backupDirectory, $"studyos_pre_v{DatabaseSchema.CurrentVersion}_{stamp}.db");
        if (File.Exists(backupPath))
        {
            backupPath = Path.Combine(_backupDirectory,
                $"studyos_pre_v{DatabaseSchema.CurrentVersion}_{stamp}_{Guid.NewGuid():N}.db");
        }

        await using (var connection = await context.CreateConnectionAsync(cancellationToken))
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = $"VACUUM INTO '{EscapeLiteral(backupPath)}';";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await VerifyBackupAsync(backupPath, expectedVersion, cancellationToken);
        return backupPath;
    }

    private async Task UpgradeInPlaceSafelyAsync(
        DatabaseContext context,
        int existingVersion,
        IReadOnlyDictionary<string, int> sourceCounts,
        IReadOnlyList<string> scripts,
        CancellationToken cancellationToken)
    {
        var backupPath = await CreateBackupAsync(context, existingVersion, cancellationToken);
        try
        {
            await UpgradeInPlaceAsync(context, scripts, cancellationToken);
            await VerifyCurrentSchemaAsync(context, sourceCounts, cancellationToken);
            await EnableWalAsync(_databasePath, cancellationToken);
        }
        catch (Exception exception)
        {
            await RollbackAfterFailedMigrationAsync(backupPath, existingVersion, exception, cancellationToken);
            throw;
        }
    }

    private async Task UpgradeInPlaceAsync(
        DatabaseContext context, IReadOnlyList<string> scripts, CancellationToken cancellationToken)
    {
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            for (var i = 0; i < scripts.Count; i++)
            {
                // v39 ön kontrolü: (provider_id, external_event_id) mükerreri varsa
                // UNIQUE indeks kurulmaz; migration durdurulur ve transaction
                // geri alınır. Hiçbir kullanıcı verisi silinmez.
                if (string.Equals(scripts[i], DatabaseSchema.Version39Script, StringComparison.Ordinal))
                {
                    await EnsureNoDuplicateExternalEventIdsAsync(connection, transaction, cancellationToken);
                }
                await ExecuteScriptIdempotentAsync(connection, transaction, scripts[i], cancellationToken);
                if (_migrationHook is not null)
                {
                    await _migrationHook($"script:{i}", cancellationToken);
                }
            }

            await ExecuteAsync(connection, transaction,
                $"UPDATE schema_version SET version = {DatabaseSchema.CurrentVersion}, applied_at = CURRENT_TIMESTAMP;",
                cancellationToken);
            if (_migrationHook is not null)
            {
                await _migrationHook("after-version", cancellationToken);
            }
            await transaction.CommitAsync(cancellationToken);
            if (_migrationHook is not null)
            {
                await _migrationHook("after-commit", cancellationToken);
            }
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

            foreach (var script in ScriptsFrom(DatabaseSchema.Version1))
            {
                await ExecuteAsync(connection, transaction, script, cancellationToken);
            }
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
            foreach (var script in ScriptsFrom(DatabaseSchema.Version1))
            {
                await ExecuteAsync(connection, transaction, script, cancellationToken);
            }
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

    private static IReadOnlyList<string> ScriptsFrom(int existingVersion)
    {
        var scripts = new List<string>();
        if (existingVersion < DatabaseSchema.Version2) scripts.Add(DatabaseSchema.Version2Script);
        if (existingVersion < DatabaseSchema.Version3) scripts.Add(DatabaseSchema.Version3Script);
        if (existingVersion < DatabaseSchema.Version4) scripts.Add(DatabaseSchema.Version4Script);
        if (existingVersion < DatabaseSchema.Version5) scripts.Add(DatabaseSchema.Version5Script);
        if (existingVersion < DatabaseSchema.Version6)
        {
            scripts.Add(DatabaseSchema.Version6Script);
            scripts.Add(DatabaseSchema.Version6BackfillScript);
        }
        if (existingVersion < DatabaseSchema.Version7) scripts.Add(DatabaseSchema.Version7Script);
        if (existingVersion < DatabaseSchema.Version8) scripts.Add(DatabaseSchema.Version8Script);
        if (existingVersion < DatabaseSchema.Version9) scripts.Add(DatabaseSchema.Version9Script);
        if (existingVersion < DatabaseSchema.Version10) scripts.Add(DatabaseSchema.Version10Script);
        if (existingVersion < DatabaseSchema.Version11) scripts.Add(DatabaseSchema.Version11Script);
        if (existingVersion < DatabaseSchema.Version12) scripts.Add(DatabaseSchema.Version12Script);
        if (existingVersion < DatabaseSchema.Version13) scripts.Add(DatabaseSchema.Version13Script);
        if (existingVersion < DatabaseSchema.Version14) scripts.Add(DatabaseSchema.Version14Script);
        if (existingVersion < DatabaseSchema.Version15) scripts.Add(DatabaseSchema.Version15Script);
        if (existingVersion < DatabaseSchema.Version16) scripts.Add(DatabaseSchema.Version16Script);
        if (existingVersion < DatabaseSchema.Version17) scripts.Add(DatabaseSchema.Version17Script);
        if (existingVersion < DatabaseSchema.Version18) scripts.Add(DatabaseSchema.Version18Script);
        if (existingVersion < DatabaseSchema.Version19) scripts.Add(DatabaseSchema.Version19Script);
        if (existingVersion < DatabaseSchema.Version20) scripts.Add(DatabaseSchema.Version20Script);
        if (existingVersion < DatabaseSchema.Version21) scripts.Add(DatabaseSchema.Version21Script);
        if (existingVersion < DatabaseSchema.Version22) scripts.Add(DatabaseSchema.Version22Script);
        if (existingVersion < DatabaseSchema.Version23) scripts.Add(DatabaseSchema.Version23Script);
        if (existingVersion < DatabaseSchema.Version24) scripts.Add(DatabaseSchema.Version24Script);
        if (existingVersion < DatabaseSchema.Version25) scripts.Add(DatabaseSchema.Version25Script);
        if (existingVersion < DatabaseSchema.Version26) scripts.Add(DatabaseSchema.Version26Script);
        if (existingVersion < DatabaseSchema.Version27) scripts.Add(DatabaseSchema.Version27Script);
        if (existingVersion < DatabaseSchema.Version28) scripts.Add(DatabaseSchema.Version28Script);
        if (existingVersion < DatabaseSchema.Version29) scripts.Add(DatabaseSchema.Version29Script);
        if (existingVersion < DatabaseSchema.Version30) scripts.Add(DatabaseSchema.Version30Script);
        if (existingVersion < DatabaseSchema.Version31) scripts.Add(DatabaseSchema.Version31Script);
        if (existingVersion < DatabaseSchema.Version32) scripts.Add(DatabaseSchema.Version32Script);
        if (existingVersion < DatabaseSchema.Version33) scripts.Add(DatabaseSchema.Version33Script);
        if (existingVersion < DatabaseSchema.Version34) scripts.Add(DatabaseSchema.Version34Script);
        if (existingVersion < DatabaseSchema.Version35) scripts.Add(DatabaseSchema.Version35Script);
        if (existingVersion < DatabaseSchema.Version36) scripts.Add(DatabaseSchema.Version36Script);
        if (existingVersion < DatabaseSchema.Version37) scripts.Add(DatabaseSchema.Version37Script);
        if (existingVersion < DatabaseSchema.Version38) scripts.Add(DatabaseSchema.Version38Script);
        if (existingVersion < DatabaseSchema.Version39) scripts.Add(DatabaseSchema.Version39Script);
        return scripts;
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

    /// <summary>
    /// v39 ön kontrolü: external_event_id için mükerrer grup varsa migration'ı
    /// açık hata ile durdurur. Veri silme veya birleştirme yapılmaz; kullanıcı
    /// mükerrer kayıtları kendisi çözdüğünde migration yeniden çalıştırılabilir.
    /// </summary>
    private static async Task EnsureNoDuplicateExternalEventIdsAsync(
        SqliteConnection connection, SqliteTransaction? transaction, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT provider_id, external_event_id, COUNT(*) AS c
            FROM external_learning_events
            WHERE external_event_id IS NOT NULL AND external_event_id <> ''
            GROUP BY provider_id, external_event_id
            HAVING COUNT(*) > 1
            LIMIT 5;
            """;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var duplicates = new List<string>();
        while (await reader.ReadAsync(cancellationToken))
        {
            duplicates.Add($"{reader.GetString(0)}/{reader.GetString(1)} ({reader.GetInt32(2)} kayıt)");
        }
        if (duplicates.Count > 0)
        {
            throw new InvalidOperationException(
                "v39 migration durduruldu: external_event_id mükerrer kayıtlar var (" +
                string.Join("; ", duplicates) + "). Veri silinmedi; mükerrerleri çözümledikten sonra tekrar deneyin.");
        }
    }

    private static async Task VerifyDatabaseHealthAsync(
        DatabaseContext context, string label, CancellationToken cancellationToken)
    {
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await VerifyConnectionHealthAsync(connection, label, cancellationToken);
    }

    private static async Task VerifyConnectionHealthAsync(
        SqliteConnection connection, string label, CancellationToken cancellationToken)
    {
        await using var integrity = connection.CreateCommand();
        integrity.CommandText = "PRAGMA integrity_check;";
        var integrityResult = (await integrity.ExecuteScalarAsync(cancellationToken))?.ToString();
        if (!string.Equals(integrityResult, "ok", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"{label} bütünlük kontrolünden geçemedi: {integrityResult}");
        }

        await using var fk = connection.CreateCommand();
        fk.CommandText = "PRAGMA foreign_key_check;";
        await using var fkReader = await fk.ExecuteReaderAsync(cancellationToken);
        if (await fkReader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException($"{label} geçersiz foreign key kaydı içeriyor; işlem durduruldu.");
        }
    }

    private static async Task<Dictionary<string, int>> SnapshotVersionOneCountsAsync(
        DatabaseContext context, CancellationToken cancellationToken)
    {
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var table in DatabaseSchema.Version1Tables)
        {
            counts[table] = await CountAsync(connection, table, cancellationToken);
        }
        return counts;
    }

    private static async Task VerifyCurrentSchemaAsync(
        DatabaseContext context, IReadOnlyDictionary<string, int>? expectedCounts, CancellationToken cancellationToken)
    {
        await VerifyDatabaseHealthAsync(context, "Güncellenen veritabanı", cancellationToken);
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await VerifySchemaObjectsAsync(connection, "Güncellenen veritabanı", cancellationToken);

        var version = await ReadVersionFromConnectionAsync(connection, cancellationToken);
        if (version != DatabaseSchema.CurrentVersion)
        {
            throw new InvalidOperationException(
                $"Migration sonrası sürüm v{version}; beklenen v{DatabaseSchema.CurrentVersion}.");
        }

        await CompareVersionOneCountsAsync(connection, expectedCounts, cancellationToken);
    }

    private static async Task VerifySchemaObjectsAsync(
        SqliteConnection connection, string label, CancellationToken cancellationToken)
    {
        var objects = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE name IS NOT NULL;";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            objects.Add(reader.GetString(0));
        }

        var missingTables = DatabaseSchema.RequiredTables.Where(t => !objects.Contains(t)).ToList();
        if (missingTables.Count > 0)
        {
            throw new InvalidOperationException(
                $"{label} eksik tablo içeriyor: {string.Join(", ", missingTables)}.");
        }

        var missingIndexes = DatabaseSchema.RequiredIndexes.Where(i => !objects.Contains(i)).ToList();
        if (missingIndexes.Count > 0)
        {
            throw new InvalidOperationException(
                $"{label} eksik index içeriyor: {string.Join(", ", missingIndexes)}.");
        }
    }

    private static async Task CompareVersionOneCountsAsync(
        SqliteConnection connection, IReadOnlyDictionary<string, int>? expectedCounts, CancellationToken cancellationToken)
    {
        if (expectedCounts is null)
        {
            return;
        }

        foreach (var table in DatabaseSchema.Version1Tables)
        {
            var expected = expectedCounts[table];
            var actual = await CountAsync(connection, table, cancellationToken);
            if (expected != actual)
            {
                throw new InvalidOperationException(
                    $"'{table}' tablosunda migration sonrası satır sayısı değişti: {expected} -> {actual}.");
            }
        }
    }

    private static async Task VerifyMigratedDatabaseAsync(
        DatabaseContext source,
        string tempPath,
        IReadOnlyDictionary<string, int> sourceCounts,
        CancellationToken cancellationToken)
    {
        var target = new DatabaseContext(tempPath);
        await using var sourceConnection = await source.CreateConnectionAsync(cancellationToken);
        await using var targetConnection = await target.CreateConnectionAsync(cancellationToken);

        await VerifyConnectionHealthAsync(targetConnection, "Yeni veritabanı", cancellationToken);
        await VerifySchemaObjectsAsync(targetConnection, "Yeni veritabanı", cancellationToken);
        var version = await ReadVersionFromConnectionAsync(targetConnection, cancellationToken);
        if (version != DatabaseSchema.CurrentVersion)
        {
            throw new InvalidOperationException(
                $"Yeni veritabanı sürümü v{version}; beklenen v{DatabaseSchema.CurrentVersion}.");
        }

        await CompareVersionOneCountsAsync(targetConnection, sourceCounts, cancellationToken);

        for (var i = 0; i < DatabaseSchema.Version1Tables.Length; i++)
        {
            var table = DatabaseSchema.Version1Tables[i];
            var identity = DatabaseSchema.Version1TableIdentityColumns[i];
            var sourceIds = await ReadIdentityValuesAsync(sourceConnection, table, identity, cancellationToken);
            var targetIds = await ReadIdentityValuesAsync(targetConnection, table, identity, cancellationToken);
            if (!sourceIds.SequenceEqual(targetIds, StringComparer.Ordinal))
            {
                throw new InvalidOperationException($"'{table}' tablosunda satır kimlikleri korunamadı.");
            }
        }
    }

    private static async Task<List<string>> ReadIdentityValuesAsync(
        SqliteConnection connection, string table, string column, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT \"{column}\" FROM \"{table}\" ORDER BY \"{column}\";";
        var values = new List<string>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            values.Add(reader.IsDBNull(0) ? "<NULL>" : reader.GetValue(0).ToString() ?? string.Empty);
        }
        return values;
    }

    private static async Task<int> ReadVersionFromConnectionAsync(
        SqliteConnection connection, CancellationToken cancellationToken)
    {
        await using var exists = connection.CreateCommand();
        exists.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='schema_version';";
        if (Convert.ToInt32(await exists.ExecuteScalarAsync(cancellationToken)) == 0)
        {
            return 0;
        }

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT version FROM schema_version ORDER BY rowid DESC LIMIT 1;";
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? 0 : Convert.ToInt32(result);
    }

    private static async Task<int> CountAsync(SqliteConnection connection, string table, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM \"{table}\";";
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    public static async Task VerifyBackupAsync(
        string backupPath, int expectedVersion, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(backupPath))
        {
            throw new InvalidOperationException("Yedek dosyası bulunamadı.");
        }
        if (new FileInfo(backupPath).Length == 0)
        {
            throw new InvalidOperationException("Yedek dosyası boş.");
        }

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = backupPath,
            Mode = SqliteOpenMode.ReadOnly,
            Cache = SqliteCacheMode.Private,
            Pooling = false
        };
        await using var connection = new SqliteConnection(builder.ToString());
        await connection.OpenAsync(cancellationToken);
        await VerifyConnectionHealthAsync(connection, "Yedek", cancellationToken);

        var version = await ReadVersionFromConnectionAsync(connection, cancellationToken);
        if (version != expectedVersion)
        {
            throw new InvalidOperationException($"Yedek sürümü v{version}; beklenen v{expectedVersion}.");
        }

        if (expectedVersion == DatabaseSchema.CurrentVersion)
        {
            await VerifySchemaObjectsAsync(connection, "Yedek", cancellationToken);
            return;
        }

        var tables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type='table';";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            tables.Add(reader.GetString(0));
        }
        var missing = DatabaseSchema.Version1Tables.Where(t => !tables.Contains(t)).ToList();
        if (missing.Count > 0)
        {
            throw new InvalidOperationException("Yedekte beklenen v1 tabloları eksik: " + string.Join(", ", missing));
        }
    }

    private async Task ReplaceDatabaseAsync(
        DatabaseContext source,
        string tempPath,
        string backupPath,
        int existingVersion,
        IReadOnlyDictionary<string, int> expectedCounts,
        CancellationToken cancellationToken)
    {
        if (!File.Exists(backupPath))
        {
            throw new InvalidOperationException("Yedek dosyası oluşturulmadan veritabanı değiştirilemez.");
        }

        // WAL içeriğini ana dosyaya yaz ve bağlantıların kapandığını doğrula;
        // Pooling kapalı olduğu için ClearAllPools() yerine gerçek sayaç kullanılır.
        await CheckpointAndVerifyAsync(source.DatabasePath, cancellationToken);

        var replaceBackupPath = Path.Combine(Path.GetDirectoryName(source.DatabasePath)!,
            $"studyos_replace_backup_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.db");
        try
        {
            // Özel kilit quiescence'dan ÖNCE alınır: sayaç sıfırlanırken yeni
            // bağlantılar giremez. Kilit yalnızca dosya işlemlerini kapsar;
            // doğrulama/WAL bağlantıları kilit bırakıldıktan sonra açılır.
            using (await DatabaseFileGate.EnterExclusiveAsync(source.DatabasePath, cancellationToken))
            {
                DeleteSideFiles(source.DatabasePath);
                _replaceFile(tempPath, source.DatabasePath, replaceBackupPath);
                DeleteSideFiles(source.DatabasePath);
            }
            await VerifyCurrentSchemaAsync(source, expectedCounts, cancellationToken);
            await EnableWalAsync(source.DatabasePath, cancellationToken);
        }
        catch (Exception exception)
        {
            if (!await TargetLooksMigratedAsync(source.DatabasePath, cancellationToken))
            {
                throw;
            }

            await RollbackAfterFailedMigrationAsync(backupPath, existingVersion, exception, cancellationToken);
            throw;
        }
    }

    private static async Task<bool> TargetLooksMigratedAsync(
        string databasePath, CancellationToken cancellationToken)
    {
        try
        {
            return await ReadVersionAsync(new DatabaseContext(databasePath), cancellationToken)
                == DatabaseSchema.CurrentVersion;
        }
        catch
        {
            // Hedef okunamıyorsa değiştirilmiş sayıp koruyucu yedeğe dönmek daha güvenli.
            return true;
        }
    }

    private async Task RollbackAfterFailedMigrationAsync(
        string backupPath, int expectedVersion, Exception originalException, CancellationToken cancellationToken)
    {
        try
        {
            await RollbackFromVerifiedBackupAsync(backupPath, _databasePath, expectedVersion, cancellationToken);
        }
        catch (Exception rollbackException)
        {
            throw new InvalidOperationException(
                "Migration başarısız oldu ve otomatik geri alma da başarısız. " +
                $"Özgür hata: {originalException.Message} | Geri alma hatası: {rollbackException.Message}",
                new AggregateException(originalException, rollbackException));
        }

        throw new InvalidOperationException(
            $"Migration başarısız oldu; önceki veritabanı otomatik olarak geri konuldu. {originalException.Message}",
            originalException);
    }

    private async Task RollbackFromVerifiedBackupAsync(
        string backupPath,
        string databasePath,
        int expectedVersion,
        CancellationToken cancellationToken)
    {
        await VerifyBackupAsync(backupPath, expectedVersion, cancellationToken);

        var directory = Path.GetDirectoryName(databasePath)!;
        var rollbackPath = Path.Combine(directory, $"studyos.rollback.{Guid.NewGuid():N}.db");
        var copiedSideFiles = new List<string>();
        try
        {
            File.Copy(backupPath, rollbackPath, overwrite: false);
            foreach (var suffix in new[] { "-wal", "-shm" })
            {
                var sideSource = backupPath + suffix;
                if (!File.Exists(sideSource))
                {
                    continue;
                }
                var sideDestination = rollbackPath + suffix;
                File.Copy(sideSource, sideDestination, overwrite: false);
                copiedSideFiles.Add(sideDestination);
            }

            await CheckpointAndVerifyAsync(rollbackPath, cancellationToken);
            await VerifyBackupAsync(rollbackPath, expectedVersion, cancellationToken);

            using (await DatabaseFileGate.EnterExclusiveAsync(databasePath, cancellationToken))
            {
                DeleteSideFiles(databasePath);
                var failedMigrationPath = Path.Combine(directory,
                    $"studyos_failed_migration_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.db");
                _replaceFile(rollbackPath, databasePath, failedMigrationPath);
                DeleteSideFiles(databasePath);
            }

            await VerifyBackupAsync(databasePath, expectedVersion, cancellationToken);
            await EnableWalAsync(databasePath, cancellationToken);
        }
        finally
        {
            foreach (var sideFile in copiedSideFiles)
            {
                DeleteIfExists(sideFile);
            }
            DeleteDatabaseFiles(rollbackPath);
        }
    }

    /// <summary>
    /// WAL içeriğini ana dosyaya yazar ve checkpoint sonucunu doğrular. busy dönerse
    /// dosya değiştirilmeden önce hata verilir; yan dosyalar koşulsuz silinmez.
    /// </summary>
    public static async Task CheckpointAndVerifyAsync(
        string databasePath, CancellationToken cancellationToken = default)
    {
        var context = new DatabaseContext(databasePath);
        await using var connection = await context.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("WAL checkpoint sonucu okunamadı; dosya değiştirilmedi.");
        }

        var busy = Convert.ToInt32(reader.GetValue(0));
        if (busy != 0)
        {
            throw new InvalidOperationException(
                $"WAL checkpoint tamamlanamadı (busy={busy}); dosya değiştirilmedi.");
        }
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


    /// <summary>
    /// Script'i statement statement yürütür; "ALTER TABLE x ADD COLUMN y" satırlarını
    /// yalnızca kolon henüz yoksa uygular. Böylece şema sürümü geride kalmış ama kolon
    /// mevcut olan veritabanlarında (ör. yedekten dönüş) migration çökmez.
    /// </summary>
    private static async Task ExecuteScriptIdempotentAsync(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        string sql,
        CancellationToken cancellationToken)
    {
        var statements = sql.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var statement in statements)
        {
            var trimmed = statement.Trim();
            if (trimmed.Length == 0)
            {
                continue;
            }
            var alterMatch = System.Text.RegularExpressions.Regex.Match(
                trimmed,
                @"^ALTER\s+TABLE\s+[`""\[]?([A-Za-z_][A-Za-z0-9_]*)[`""\]]?\s+ADD\s+COLUMN\s+[`""\[]?([A-Za-z_][A-Za-z0-9_]*)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (alterMatch.Success)
            {
                var table = alterMatch.Groups[1].Value;
                var column = alterMatch.Groups[2].Value;
                await using var check = connection.CreateCommand();
                check.Transaction = transaction;
                check.CommandText = $"SELECT COUNT(*) FROM pragma_table_info('{EscapeLiteral(table)}') WHERE name = '{EscapeLiteral(column)}';";
                var exists = Convert.ToInt32(await check.ExecuteScalarAsync(cancellationToken)) > 0;
                if (exists)
                {
                    continue;
                }
            }
            await ExecuteAsync(connection, transaction, trimmed + ";", cancellationToken);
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
