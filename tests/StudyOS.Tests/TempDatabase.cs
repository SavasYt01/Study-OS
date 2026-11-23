using System.IO;
using StudyOS.App.Data;

namespace StudyOS.Tests;

/// <summary>
/// Her test için benzersiz geçici dizin. Üretim veritabanına erişim ayırd edilir ve engellenir.
/// </summary>
public sealed class TempDatabase : IDisposable
{
    public TempDatabase()
    {
        var id = Guid.NewGuid().ToString("N");
        DirectoryPath = Path.Combine(Path.GetTempPath(), "StudyOS.Tests", id);
        Directory.CreateDirectory(DirectoryPath);
        DatabasePath = Path.Combine(DirectoryPath, "studyos.db");
        BackupDirectory = Path.Combine(DirectoryPath, "backups");

        if (string.Equals(Path.GetFullPath(DatabasePath), Path.GetFullPath(DatabaseInitializer.DatabasePath),
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Testler üretim veritabanını kullanamaz.");
        }

        Context = new DatabaseContext(DatabasePath);
    }

    public string DirectoryPath { get; }
    public string DatabasePath { get; }
    public string BackupDirectory { get; }
    public DatabaseContext Context { get; }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        if (Directory.Exists(DirectoryPath))
        {
            Directory.Delete(DirectoryPath, recursive: true);
        }
    }
}
