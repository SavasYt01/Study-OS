using System.IO;
using System.Reflection;

namespace StudyOS.Tests;

/// <summary>
/// Repo kökü MSBuild tarafından assembly metadata olarak geçirilir; testler
/// AppContext.BaseDirectory üzerinden sabit sayıda ".." varsaymaz.
/// </summary>
internal static class TestPaths
{
    public static string RepositoryRoot { get; } =
        typeof(TestPaths).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .First(attribute => attribute.Key == "RepositoryRoot")
            .Value!;

    public static string AppFile(params string[] parts) =>
        Path.GetFullPath(Path.Combine([RepositoryRoot, "src", "StudyOS.App", .. parts]));
}
