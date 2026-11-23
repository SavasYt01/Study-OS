using System.IO;

namespace StudyOS.App.Data;

public static class DatabaseInitializer
{
    public static string DatabasePath { get; } = BuildDatabasePath();

    public static string BackupsDirectory { get; } = Path.Combine(
        Path.GetDirectoryName(DatabasePath)!, "backups");

    private static string BuildDatabasePath()
    {
        var appFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StudyOS");

        Directory.CreateDirectory(appFolder);
        return Path.Combine(appFolder, "studyos.db");
    }

    public static async Task<IReadOnlyList<string>> InitializeAsync(
        string? databasePath = null,
        string? backupDirectory = null,
        CancellationToken cancellationToken = default)
    {
        var target = databasePath ?? DatabasePath;
        var service = new DatabaseMigrationService(target, backupDirectory);
        await service.MigrateAsync(cancellationToken);
        return service.Warnings;
    }
}
