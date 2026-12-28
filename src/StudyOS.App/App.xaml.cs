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
    private AppServices? _services;
    private DatabaseContext? _databaseContext;
    private BackupService? _backupService;
    private WindowPreferencesService? _windowPreferences;
    private SingleInstanceGuard? _singleInstance;
    private string _startupStage = "başlatma";
    private bool _handlingDispatcherException;

    public App()
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
    }

    private async void OnDispatcherUnhandledException(
        object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        if (_handlingDispatcherException) return;
        _handlingDispatcherException = true;
        e.Handled = true;
        try
        {
            if (_databaseContext is not null)
                await StartupDiagnostics.TryLogAsync(_databaseContext, "arayüz", e.Exception);
        }
        finally
        {
            MessageBox.Show(
                "Beklenmeyen bir hata oluştu ve günlüğe kaydedildi. Açık formdaki kaydedilmemiş değişiklikleri kontrol et; sorun sürerse uygulamayı yeniden başlat.\n\n" + e.Exception.Message,
                "Study OS – Beklenmeyen hata",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            _handlingDispatcherException = false;
        }
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _singleInstance = SingleInstanceGuard.TryAcquire();
        if (_singleInstance is null)
        {
            MessageBox.Show(
                "Study OS zaten çalışıyor. Açık pencereyi kullanın.",
                "Study OS",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Shutdown(0);
            return;
        }

        try
        {
            await RunStartupAsync();
        }
        catch (Exception ex)
        {
            await FailStartupAsync(ex);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.AutomaticBackup.Dispose();
        _singleInstance?.Dispose();
        base.OnExit(e);
    }

    private async Task RunStartupAsync()
    {
        _databaseContext = new DatabaseContext(DatabaseInitializer.DatabasePath);

        IReadOnlyList<string> warnings;
        try
        {
            _startupStage = "veritabanı migration";
            warnings = await DatabaseInitializer.InitializeAsync();
        }
        catch (Exception ex)
        {
            warnings = [];
            await StartupDiagnostics.TryLogAsync(_databaseContext, _startupStage, ex);
            throw;
        }

        _services = new AppServices(_databaseContext);
        _repository = _services.Profiles;
        _onboardingService = _services.Onboarding;
        _backupService = _services.Backup;
        _windowPreferences = _services.WindowPreferences;

        try
        {
            _startupStage = "başlangıç içeriği";
            var entities = _services!.Entities;
            await new SeedDataService(entities).SeedAsync();
            var contentSeed = new EducationContentSeedService(entities);
            await contentSeed.SeedAsync();
            warnings = [.. warnings, .. contentSeed.Warnings];
        }
        catch (Exception ex)
        {
            await StartupDiagnostics.TryLogAsync(_databaseContext, _startupStage, ex);
            warnings = [.. warnings, "Başlangıç konu verisi hazırlanamadı: " + ex.Message];
        }

        if (warnings.Count > 0)
        {
            // Bu uyarılar (ör. katalog dışı kaynak bağlantıları) her açılışta yeniden
            // üretilir; kullanıcı her seferinde popup görmesin diye kayıt defterine yazılır.
            // Gerçek başlatma hataları FailStartupAsync'te hâlâ MessageBox ile gösterilir.
            try
            {
                var entities = _services!.Entities;
                await entities.LogErrorAsync(string.Join("\n", warnings), "startup.warnings");
            }
            catch
            {
                // Uyarı kaydı yazılamazsa başlatmayı engelleme.
            }
        }

        _startupStage = "profil kontrolü";
        var hasProfile = await _repository.HasProfileAsync();
        var deferred = await _repository.IsDeferredAsync();

        // Sihirbaz ilk pencere olduğu için WPF onu otomatik MainWindow yapar ve
        // kapanınca uygulamayı kapatır. Ana ekran açılana kadar kapanmayı ertele.
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        // Profil yok ve erteleme yoksa kurulum sihirbazını aç. Kullanıcı pencereyi
        // kapatırsa uygulama çıkar; "Daha sonra" seçerse ana ekran uyarıyla açılır.
        if (!hasProfile && !deferred)
        {
            _startupStage = "kurulum sihirbazı";
            var result = await ShowOnboardingAsync();
            if (OnboardingFlowDecider.ShouldExitAfterOnboarding(hasProfile, deferred, result))
            {
                Shutdown();
                return;
            }
        }

        _startupStage = "ana ekran";
        await ShowMainWindowAsync();
    }

    private async Task FailStartupAsync(Exception exception)
    {
        if (_databaseContext is not null)
        {
            await StartupDiagnostics.TryLogAsync(_databaseContext, _startupStage, exception);
        }

        MessageBox.Show(
            $"Study OS başlatılamadı ({_startupStage}).\n\nAyrıntı: {exception.Message}",
            "Study OS – Başlatma hatası",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        Shutdown(1);
    }

    private async Task ShowMainWindowAsync()
    {
        var mainViewModel = new MainViewModel(_repository!, _databaseContext!, _backupService!, _services);
        await mainViewModel.InitializeAsync();
        var preferences = await _windowPreferences!.LoadAsync();
        var mainWindow = new MainWindow(preferences) { DataContext = mainViewModel };
        mainWindow.Closing += (_, _) => SaveWindowPreferences(mainWindow);
        mainViewModel.RequestSetup += async () =>
        {
            try
            {
                await ShowOnboardingAsync();
                await mainViewModel.InitializeAsync();
            }
            catch (Exception ex)
            {
                await StartupDiagnostics.TryLogAsync(_databaseContext!, "Kurulum", ex);
                MessageBox.Show(
                    $"Kurulum tamamlanamadı: {ex.Message}",
                    "Study OS – Kurulum hatası",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        };

        MainWindow = mainWindow;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        mainWindow.Show();
        _services?.AutomaticBackup.Start();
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
