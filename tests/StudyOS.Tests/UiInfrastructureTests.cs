using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public class UiInfrastructureTests
{
    [Fact]
    public async Task WindowPreferences_RoundTripUsesTemporaryDatabase()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new WindowPreferencesService(temp.Context);

        await service.SaveAsync(new WindowPreferences(1366, 768, false));
        var loaded = await service.LoadAsync();

        Assert.Equal(1366, loaded.Width);
        Assert.Equal(768, loaded.Height);
        Assert.False(loaded.Maximized);
    }

    [Fact]
    public async Task WindowPreferences_SaveSynchronouslyForWindowClosing()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new WindowPreferencesService(temp.Context);

        service.Save(new WindowPreferences(1280, 720, true));
        var loaded = await service.LoadAsync();

        Assert.Equal(1280, loaded.Width);
        Assert.Equal(720, loaded.Height);
        Assert.True(loaded.Maximized);
    }

    [Fact]
    public async Task WindowPreferences_ClampsInvalidStoredSize()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await using var connection = await temp.Context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO app_settings (key, value, updated_at) VALUES ('window_preferences', '{"width":10,"height":20,"maximized":true}', CURRENT_TIMESTAMP);
            """;
        await command.ExecuteNonQueryAsync();

        var loaded = await new WindowPreferencesService(temp.Context).LoadAsync();

        Assert.Equal(1000, loaded.Width);
        Assert.Equal(600, loaded.Height);
        Assert.True(loaded.Maximized);
    }

    [Fact]
    public async Task ModuleViewModel_ReportsEmptyListAndLoadsFormValues()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var definition = ModuleCatalog.All["planner"];
        var viewModel = new ModuleViewModel(definition, new EntityRepository(temp.Context));

        Assert.True(viewModel.IsEmpty);
        await viewModel.LoadAsync();
        Assert.True(viewModel.IsEmpty);

        await new EntityRepository(temp.Context).InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "Matematik tekrarı",
            ["status"] = "planned"
        });
        await viewModel.LoadAsync();
        Assert.False(viewModel.IsEmpty);
        Assert.Single(viewModel.Items);
        Assert.Equal("Matematik tekrarı", viewModel.Items[0].DisplayText);

        viewModel.SelectedItem = viewModel.Items[0];
        Assert.Equal("Matematik tekrarı", viewModel.Fields.First(f => f.Key == "title").Value);
    }
}
