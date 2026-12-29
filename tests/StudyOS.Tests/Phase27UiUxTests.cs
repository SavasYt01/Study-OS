using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using StudyOS.App.Views;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P27 — UI/UX: Genel Bakış haftalık grafik (gerçek study_sessions verisi),
/// hatırlatma bildirim şeridi (vade başına tek duyuru, erteleme/kapatma/
/// öncelik) ve statik görünüm sözleşmeleri (AutomationId + komut bağları).
/// </summary>
public sealed class Phase27UiUxTests : IDisposable
{
    private readonly TempDatabase _temp = new();

    public void Dispose() => _temp.Dispose();

    // ---- Genel Bakış: son 7 gün grafiği ----

    [Fact]
    public async Task Dashboard_WeeklyChart_ShowsRealMinutesOfLastSevenDays()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var entities = new EntityRepository(_temp.Context);
        await entities.ExecuteAsync("""
            INSERT INTO study_sessions (started_at, ended_at, duration_seconds)
            VALUES (datetime('now', 'localtime'), datetime('now', 'localtime'), 1800),
                   (datetime('now', 'localtime', '-2 days'), datetime('now', 'localtime', '-2 days'), 3600),
                   (datetime('now', 'localtime', '-10 days'), datetime('now', 'localtime', '-10 days'), 7200);
            """);

        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();

        Assert.Equal(7, dashboard.WeeklyBars.Count);
        Assert.True(dashboard.HasWeeklyActivity);

        // Grafik eski → yeni sıralı: son eleman bugün.
        var today = dashboard.WeeklyBars[^1];
        Assert.True(today.IsToday);
        Assert.Equal(30, today.Minutes);
        Assert.Equal("30 dk", today.MinutesLabel);
        Assert.Equal(48d, today.BarHeight); // 30/60 dk, en yoğun gün 60 dk → tam yükseklik 96

        var twoDaysAgo = dashboard.WeeklyBars[^3];
        Assert.False(twoDaysAgo.IsToday);
        Assert.Equal(60, twoDaysAgo.Minutes);
        Assert.Equal(96d, twoDaysAgo.BarHeight);

        // 10 gün önceki kayıt yedi günün dışında kalmalı.
        var oldest = dashboard.WeeklyBars[0];
        Assert.Equal(0, oldest.Minutes);
        Assert.Equal(0d, oldest.BarHeight);
        Assert.Equal("—", oldest.MinutesLabel);

        // 7 ardışık gün = 7 farklı gün etiketi.
        Assert.Equal(7, dashboard.WeeklyBars.Select(b => b.DayLabel).Distinct().Count());
        // Toplam 30 + 60 = 90 dakika özet metninde görünür.
        Assert.Contains("90 dk", dashboard.WeeklyChartSummary, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Dashboard_WeeklyChart_NoSessions_AllZeroWithHint()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var dashboard = new DashboardViewModel(new EntityRepository(_temp.Context));

        await dashboard.LoadAsync();

        Assert.Equal(7, dashboard.WeeklyBars.Count);
        Assert.All(dashboard.WeeklyBars, bar =>
        {
            Assert.Equal(0, bar.Minutes);
            Assert.Equal(0d, bar.BarHeight);
        });
        Assert.False(dashboard.HasWeeklyActivity);
        Assert.Contains("yok", dashboard.WeeklyChartSummary, StringComparison.Ordinal);
    }

    // ---- Hatırlatma bildirim şeridi ----

    [Fact]
    public async Task ReminderBanner_SurfacesDueOncePerSlot_AndDismissSticks()
    {
        var (viewModel, entities) = await CreateMainViewModelAsync();
        await InsertDailyReminderAsync(entities, "Vitamin al", "00:00", "high");
        var noon = DateTime.Today.AddHours(12);

        var notified = await viewModel.CheckDueRemindersAsync(noon);

        Assert.Equal(1, notified);
        Assert.True(viewModel.ReminderBannerVisible);
        Assert.Contains("00:00", viewModel.ReminderBannerTitle, StringComparison.Ordinal);
        Assert.Contains("Vitamin al", viewModel.ReminderBannerMessage, StringComparison.Ordinal);

        // Aynı vade ikinci kez duyurulmaz (spam yok).
        Assert.Equal(0, await viewModel.CheckDueRemindersAsync(noon));
        Assert.True(viewModel.ReminderBannerVisible);

        // Kapatma kalıcıdır: aynı vade içinde yeniden çıkmaz.
        viewModel.DismissReminderBannerCommand.Execute(null);
        Assert.False(viewModel.ReminderBannerVisible);
        Assert.Equal(0, await viewModel.CheckDueRemindersAsync(noon));
        Assert.False(viewModel.ReminderBannerVisible);
    }

    [Fact]
    public async Task ReminderBanner_SnoozeHidesAndReappearsOnNewSlot()
    {
        var (viewModel, entities) = await CreateMainViewModelAsync();
        await InsertDailyReminderAsync(entities, "Su iç", "00:00", "normal");

        Assert.Equal(1, await viewModel.CheckDueRemindersAsync(DateTime.Today.AddHours(12)));

        await viewModel.SnoozeReminderBannerCommand.ExecuteAsync(null);
        Assert.False(viewModel.ReminderBannerVisible);

        // Erteleme süresi dolmadan yeniden duyurulmaz (gerçek saat esas).
        Assert.Equal(0, await viewModel.CheckDueRemindersAsync(DateTime.Now));

        var rows = await entities.QueryAsync("SELECT snoozed_until FROM reminders;");
        var snoozedAt = DateTime.Parse(rows[0].Text("snoozed_until")!, CultureInfo.InvariantCulture);

        // Erteleme vadesi gelince yeni vade kimliğiyle yeniden duyurulur.
        Assert.Equal(1, await viewModel.CheckDueRemindersAsync(snoozedAt.AddMinutes(1)));
        Assert.True(viewModel.ReminderBannerVisible);
        Assert.Contains("Su iç", viewModel.ReminderBannerMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ReminderBanner_HighPriorityDueShownFirst()
    {
        var (viewModel, entities) = await CreateMainViewModelAsync();
        await InsertDailyReminderAsync(entities, "Alçak öncelikli iş", "00:00", "low");
        await InsertDailyReminderAsync(entities, "Yüksek öncelikli iş", "00:00", "high");

        var notified = await viewModel.CheckDueRemindersAsync(DateTime.Today.AddHours(12));

        Assert.Equal(2, notified);
        Assert.Contains("Yüksek öncelikli iş", viewModel.ReminderBannerMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ReminderBanner_OpenNavigatesToRemindersPanel()
    {
        var (viewModel, entities) = await CreateMainViewModelAsync();
        await InsertDailyReminderAsync(entities, "Deneme hatırlatması", "00:00", "normal");
        await viewModel.CheckDueRemindersAsync(DateTime.Today.AddHours(12));
        Assert.True(viewModel.ReminderBannerVisible);

        // Gezinme gerçek WPF görünümü açar: STA iş parçacığı gerekir.
        WpfTestRuntime.Run(() =>
        {
            var open = viewModel.OpenReminderBannerCommand.ExecuteAsync(null);
            Assert.True(open.Wait(TimeSpan.FromSeconds(20)),
                "Hatırlatma paneli gezinmesi zaman aşımına uğradı.");
        });

        Assert.False(viewModel.ReminderBannerVisible);
        Assert.Equal("focus", viewModel.CurrentPageKey);
        Assert.True(viewModel.Focus.IsRemindersTab);
    }

    [Fact]
    public async Task ClassicDashboard_IsReachableFromNavigation()
    {
        var (viewModel, _) = await CreateMainViewModelAsync();

        // Klasik dashboard ayrı rota olarak korunur; menüdeki açık tekrar kaldırılır.
        Assert.DoesNotContain("classic-dashboard", viewModel.WorkspaceNavItems.Select(i => i.Key));
        Assert.DoesNotContain("classic-dashboard", viewModel.ShellPrimaryNavItems.Select(i => i.Key));

        WpfTestRuntime.Run(() =>
        {
            var navigation = viewModel.NavigateCommand.ExecuteAsync("classic-dashboard");
            Assert.True(navigation.Wait(TimeSpan.FromSeconds(20)),
                "Genel Bakış gezinmesi zaman aşımına uğradı.");
        });

        Assert.Equal("classic-dashboard", viewModel.CurrentPageKey);
        Assert.Equal("Genel Bakış", viewModel.CurrentPageTitle);
        // Gezinme LoadAsync çağırır: haftalık grafik 7 gün dolu olur (veri yoksa sıfır bar).
        Assert.Equal(7, viewModel.Dashboard.WeeklyBars.Count);
    }

    [Fact]
    public async Task ClassicAi_Alias_UsesCanonicalBillyRoute()
    {
        var (viewModel, _) = await CreateMainViewModelAsync();

        WpfTestRuntime.Run(() =>
        {
            var navigation = viewModel.NavigateCommand.ExecuteAsync("classic-ai");
            Assert.True(navigation.Wait(TimeSpan.FromSeconds(20)),
                "Billy AI Öğretmen gezinmesi zaman aşımına uğradı.");
        });

        Assert.Equal("ai", viewModel.CurrentPageKey);
        Assert.IsType<BillyView>(viewModel.CurrentPage);
    }

    // ---- Statik görünüm sözleşmeleri ----

    [Fact]
    public void MainWindow_HasReminderBannerWithThreeCommands()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("MainWindow.xaml"));

        Assert.Contains("AutomationId=\"ReminderBanner\"", xaml);
        Assert.Contains("AutomationProperties.LiveSetting=\"Polite\"", xaml);
        Assert.Contains("Command=\"{Binding SnoozeReminderBannerCommand}\"", xaml);
        Assert.Contains("Command=\"{Binding OpenReminderBannerCommand}\"", xaml);
        Assert.Contains("Command=\"{Binding DismissReminderBannerCommand}\"", xaml);
        Assert.Contains("Binding ReminderBannerVisible", xaml);
    }

    [Fact]
    public void DashboardView_HasWeeklyChartBoundToRealData()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "DashboardView.xaml"));

        Assert.Contains("AutomationId=\"WeeklyActivityChart\"", xaml);
        Assert.Contains("ItemsSource=\"{Binding WeeklyBars}\"", xaml);
        Assert.Contains("Height=\"{Binding BarHeight}\"", xaml);
        Assert.Contains("Binding WeeklyChartSummary", xaml);
    }

    // ---- Yardımcılar ----

    private async Task<(MainViewModel ViewModel, EntityRepository Entities)> CreateMainViewModelAsync()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var profile = new StudentProfileRepository(_temp.Context);
        var entities = new EntityRepository(_temp.Context);
        var viewModel = new MainViewModel(profile, _temp.Context, new BackupService(_temp.Context));
        await viewModel.InitializeAsync();
        return (viewModel, entities);
    }

    private static async Task InsertDailyReminderAsync(
        EntityRepository entities, string title, string remindAt, string priority)
    {
        await entities.ExecuteAsync(
            """
            INSERT INTO reminders (title, description, schedule_kind, remind_at, priority, is_active)
            VALUES ($title, NULL, 'daily', $remindAt, $priority, 1);
            """,
            ("$title", title), ("$remindAt", remindAt), ("$priority", priority));
    }
}
