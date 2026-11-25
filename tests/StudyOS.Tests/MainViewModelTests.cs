using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public class MainViewModelTests
{
    [Fact]
    public async Task ProfileScope_PrioritizesMenu_ButKeepsAllModulesReachable()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new StudentProfileRepository(temp.Context);
        await repository.SaveAsync(new StudentProfile
        {
            DisplayName = "Test",
            ScopeSchool = false,
            ScopeTyt = true,
            ScopeAyt = false,
            ScopeEnglish = true,
            ScopeCoding = false
        }, [], []);

        var viewModel = new MainViewModel(repository, temp.Context, new BackupService(temp.Context));
        await viewModel.InitializeAsync();

        Assert.True(viewModel.HasRecommended);
        Assert.False(viewModel.ShowAllModules);
        Assert.Contains("TYT", viewModel.ScopeLabel, StringComparison.Ordinal);
        Assert.Contains("İngilizce", viewModel.ScopeLabel, StringComparison.Ordinal);
        var keys = viewModel.PrimaryNavItems.Select(item => item.Key).ToList();
        Assert.Contains("planner", keys);
        Assert.Contains("learning-hub", keys);
        Assert.Contains("english", keys);
        Assert.DoesNotContain("coding", keys);
        Assert.True(keys.Count <= 6);

        viewModel.ToggleAllModulesCommand.Execute(null);
        Assert.True(viewModel.ShowAllModules);
        Assert.Equal("Önerilenlere dön", viewModel.AllModulesToggleLabel);

        // WPF görünümü burada oluşturulmaz; erişilebilirlik menü ve katalog düzeyinde doğrulanır.
        Assert.True(ModuleCatalog.All.ContainsKey("coding"));
        Assert.True(viewModel.NavigateCommand.CanExecute("coding"));
    }

    [Fact]
    public async Task WithoutProfile_AllModulesStayVisible()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new StudentProfileRepository(temp.Context);
        var viewModel = new MainViewModel(repository, temp.Context, new BackupService(temp.Context));

        await viewModel.InitializeAsync();

        Assert.True(viewModel.NeedsSetup);
        Assert.False(viewModel.HasRecommended);
        Assert.True(viewModel.ShowAllModules);
        Assert.Empty(viewModel.PrimaryNavItems);
        Assert.Contains("tüm modüller", viewModel.ScopeLabel, StringComparison.OrdinalIgnoreCase);
    }
}
