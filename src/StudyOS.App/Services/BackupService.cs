using System.IO;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Kullanıcı tarafından tetiklenen yerel yedekleme ve dışa aktarma.</summary>
public sealed class BackupService(DatabaseContext context)
{
    public async Task<string> CreateBackupAsync(string? directory = null)
    {
        var targetDirectory = directory ?? Path.Combine(Path.GetDirectoryName(context.DatabasePath)!, "backups");
        Directory.CreateDirectory(targetDirectory);
        var path = Path.Combine(targetDirectory, $"studyos_manual_{DateTime.Now:yyyyMMdd_HHmmss}.db");
        await using var connection = await context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        var escaped = path.Replace("'", "''", StringComparison.Ordinal);
        command.CommandText = $"VACUUM INTO '{escaped}';";
        await command.ExecuteNonQueryAsync();
        return path;
    }
}
