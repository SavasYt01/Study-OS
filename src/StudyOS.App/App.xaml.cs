using System.Windows;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using StudyOS.App.Views;

namespace StudyOS.App;

public partial class App : Application
{
    private IStudentProfileRepository? _repository;
    private IOnboardingService? _onboardingService;
    private DatabaseContext? _databaseContext;
    private BackupService? _backupService;
    private WindowPreferencesService? _windowPreferences;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        IReadOnlyList<string> warnings;
        try
        {
            warnings = await DatabaseInitializer.InitializeAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Study OS yerel veritabanını hazırlayamadı.\n\nAyrıntı: {ex.Message}",
                "Study OS – Başlatma hatası",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        _databaseContext = new DatabaseContext(DatabaseInitializer.DatabasePath);
        _repository = new StudentProfileRepository(_databaseContext);
        _onboardingService = new OnboardingService(_repository);
        _backupService = new BackupService(_databaseContext);
        _windowPreferences = new WindowPreferencesService(_databaseContext);

        try
        {
            var entities = new EntityRepository(_databaseContext);
            var seedService = new SeedDataService(entities);
            await seedService.SeedAsync();
            var contentSeed = new EducationContentSeedService(entities);
            await contentSeed.SeedAsync();
        }
        catch (Exception ex)
        {
            warnings = [.. warnings, "Başlangıç konu verisi hazırlanamadı: " + ex.Message];
        }

        if (warnings.Count > 0)
        {
            MessageBox.Show(
                "Veritabanı migration'ı tamamlandı ancak bazı uyarılar var:\n\n" +
                string.Join("\n", warnings),
                "Study OS – Veritabanı uyarısı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        var hasProfile = await _repository.HasProfileAsync();
        var deferred = await _repository.IsDeferredAsync();

        // Sihirbaz ilk pencere olduğu için WPF onu otomatik MainWindow yapar ve
        // kapanınca uygulamayı kapatır. Ana ekran açılana kadar kapanmayı ertele.
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        // Profil yok ve erteleme yoksa kurulum sihirbazını aç. Kullanıcı pencereyi
        // kapatırsa uygulama çıkar; "Daha sonra" seçerse ana ekran uyarıyla açılır.
        if (!hasProfile && !deferred)
        {
            var result = await ShowOnboardingAsync();
            if (OnboardingFlowDecider.ShouldExitAfterOnboarding(hasProfile, deferred, result))
            {
                Shutdown();
                return;
            }
        }

        await ShowMainWindowAsync();
    }

    private async Task ShowMainWindowAsync()
    {
        var mainViewModel = new MainViewModel(_repository!, _databaseContext!, _backupService!);
        await mainViewModel.InitializeAsync();
        var preferences = await _windowPreferences!.LoadAsync();
        var mainWindow = new MainWindow(preferences) { DataContext = mainViewModel };
        mainWindow.Closing += (_, _) => SaveWindowPreferences(mainWindow);
        mainViewModel.RequestSetup += async () =>
        {
            await ShowOnboardingAsync();
            await mainViewModel.InitializeAsync();
        };

        MainWindow = mainWindow;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        mainWindow.Show();
    }

    private void SaveWindowPreferences(MainWindow window)
    {
        try
        {
            _windowPreferences!.Save(new WindowPreferences(
                window.ActualWidth,
                window.ActualHeight,
                window.WindowState == WindowState.Maximized));
        }
        catch
        {
            // Pencere tercihi yazılamadı; uygulama kapanışı etkilenmesin.
        }
    }

    private async Task<OnboardingResult> ShowOnboardingAsync()
    {
        var viewModel = new OnboardingViewModel(_repository!, _onboardingService!);
        await viewModel.LoadAsync();

        var window = new OnboardingWindow { DataContext = viewModel };
        viewModel.Completed += () => window.DialogResult = true;
        viewModel.Deferred += () => window.DialogResult = true;

        var dialogResult = window.ShowDialog();
        if (dialogResult != true && viewModel.Result == OnboardingResult.None)
        {
            viewModel.MarkCancelled();
        }

        return viewModel.Result;
    }
}
