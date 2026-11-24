using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public class StartupInfrastructureTests
{
    [Fact]
    public async Task StartupDiagnostics_LogsFailureToAppErrors()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);

        var logged = await StartupDiagnostics.TryLogAsync(
            temp.Context, "profil kontrolü", new InvalidOperationException("test hatası"));

        Assert.True(logged);
        var rows = await repository.QueryAsync("SELECT message, source FROM app_errors;");
        var row = Assert.Single(rows);
        Assert.Contains("profil kontrolü", row.Values["message"]?.ToString());
        Assert.Equal("AppStartup", row.Values["source"]?.ToString());
    }

    [Fact]
    public void SingleInstanceGuard_AllowsOnlyOneOwner()
    {
        var name = $@"Local\StudyOS.Test.{Guid.NewGuid():N}";
        var first = SingleInstanceGuard.TryAcquire(name);
        Assert.NotNull(first);
        Assert.Null(SingleInstanceGuard.TryAcquire(name));

        first.Dispose();
        var third = SingleInstanceGuard.TryAcquire(name);
        Assert.NotNull(third);
        third.Dispose();
    }
}
