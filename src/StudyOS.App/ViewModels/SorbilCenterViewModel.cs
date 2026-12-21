using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Integration.Sorbil;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Sorbil Merkezi: Sorbil Premium üyelik metadata'sı, manuel kurs katalogu,
/// manuel ilerleme etkinlikleri, kullanıcı onaylı müfredat eşleştirmeleri ve
/// rota bazlı kaynak modu ayarları. Gerçek API senkronizasyonu yoktur;
/// harici kurs ilerlemesi Study OS'taki yerel ustalığı değiştirmez.
/// </summary>
public sealed partial class SorbilCenterViewModel : ObservableObject
{
    private readonly SorbilIntegrationService _sorbil;
    private readonly ExternalLearningService _external;
    private readonly StudyPlanService _plans;

    public SorbilCenterViewModel(SorbilIntegrationService sorbil, StudyPlanService plans, ExternalLearningService external)
    {
        _sorbil = sorbil;
        _plans = plans;
        _external = external;
        Categories = SorbilIntegrationService.Categories;
        ActivityTypes = ExternalLearningDefaults.ActivityTypes;
        MappingTypes = ExternalLearningDefaults.MappingTypes;
        RouteModeOptions = ["StudyOSPrimary", "SorbilPrimary", "Hybrid", "Disabled"];
        NewCourseCategory = Categories[0];
        NewEventType = ActivityTypes[1];
        MappingType = "supplementary";
    }

    public IReadOnlyList<string> Categories { get; }
    public IReadOnlyList<string> ActivityTypes { get; }
    public IReadOnlyList<string> MappingTypes { get; }
    public IReadOnlyList<string> RouteModeOptions { get; }

    public ObservableCollection<ExternalCourseItem> Courses { get; } = [];
    public ObservableCollection<ExternalLearningEventItem> Events { get; } = [];
    public ObservableCollection<ExternalCourseMappingItem> Mappings { get; } = [];
    public ObservableCollection<RouteModeItem> RouteModes { get; } = [];

    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;

    // Üyelik (yalnızca manuel metadata; otomatik doğrulama yoktur)
    [ObservableProperty] private string package = "Sorbil Premium";
    [ObservableProperty] private string packageType = "Yıllık";
    [ObservableProperty] private string? startDate;
    [ObservableProperty] private string? endDate;
    [ObservableProperty] private string? nextRenewalDate;
    [ObservableProperty] private string membershipStatus = "unknown";
    [ObservableProperty] private string membershipNote = "Üyelik manuel kaydedilir; otomatik doğrulanmaz. Ödeme/parola saklanmaz.";

    // Yeni kurs formu
    [ObservableProperty] private string newCourseTitle = "";
    [ObservableProperty] private string newCourseCategory = "";
    [ObservableProperty] private string? newCourseLevel;
    [ObservableProperty] private string newCourseUrl = "";

    // Hızlı etkinlik kaydı
    [ObservableProperty] private string newEventType = "";
    [ObservableProperty] private string newEventDuration = "25";
    [ObservableProperty] private string newEventNote = "";

    // Eşleştirme formu
    [ObservableProperty] private string mappingTopicKey = "";
    [ObservableProperty] private string mappingSkillKey = "";
    [ObservableProperty] private string mappingType = "";
    [ObservableProperty] private bool mappingConfirmed;

    [ObservableProperty] private ExternalCourseItem? selectedCourse;
    [ObservableProperty] private RouteModeItem? selectedRoute;

    [ObservableProperty] private string externalMinutesLabel = "Harici süre: 0 dk";
    [ObservableProperty] private string internalMinutesLabel = "Study OS süresi: 0 dk";
    [ObservableProperty] private string combinedLabel = "Toplam: 0 dk";
    [ObservableProperty] private string activeCoursesLabel = "Aktif kurs: 0";
    [ObservableProperty] private string syncNote = "Otomatik senkronizasyon yok — tüm ilerleme manuel kayıtlıdır.";

    public bool HasCourses => Courses.Count > 0;
    public bool HasEvents => Events.Count > 0;
    public bool HasMappings => Mappings.Count > 0;
    public bool HasSelectedCourse => SelectedCourse is not null;

    partial void OnSelectedCourseChanged(ExternalCourseItem? value)
    {
        OnPropertyChanged(nameof(HasSelectedCourse));
        _ = LoadMappingsAsync();
    }

    private async Task LoadMappingsAsync()
    {
        Mappings.Clear();
        if (SelectedCourse is null) return;
        foreach (var mapping in await _external.ListMappingsAsync(SelectedCourse.Id))
        {
            Mappings.Add(mapping);
        }
        OnPropertyChanged(nameof(HasMappings));
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await LoadCoreAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Sorbil Merkezi yüklenemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Komutlar içinde IsBusy varken de çalışan yükleme çekirdeği.</summary>
    private async Task LoadCoreAsync()
    {
        var membership = await _sorbil.GetMembershipAsync();
        Package = membership.Package;
        PackageType = membership.PackageType;
        StartDate = membership.StartDate;
        EndDate = membership.EndDate;
        NextRenewalDate = membership.NextRenewalDate;
        MembershipStatus = membership.Status;

        Courses.Clear();
        foreach (var course in await _sorbil.ListCoursesAsync())
        {
            Courses.Add(course);
        }
        OnPropertyChanged(nameof(HasCourses));

        Events.Clear();
        foreach (var item in await _sorbil.ListEventsAsync())
        {
            Events.Add(item);
        }
        OnPropertyChanged(nameof(HasEvents));

        var summary = await _sorbil.GetSummaryAsync();
        ExternalMinutesLabel = $"Harici süre: {summary.TotalMinutes} dk";
        ActiveCoursesLabel = $"Aktif kurs: {summary.ActiveCourses}";
        var internalStats = await _external.GetInternalStudyStatsAsync();
        InternalMinutesLabel = $"Study OS süresi: {internalStats.Minutes} dk";
        CombinedLabel = $"Toplam: {summary.TotalMinutes + internalStats.Minutes} dk (harici + yerel ayrı kayıt)";

        RouteModes.Clear();
        foreach (var track in EducationContentCatalog.Tracks)
        {
            RouteModes.Add(new RouteModeItem(track.Key, track.Title,
                await _external.GetRouteModeAsync(track.Key),
                ExternalLearningService.IsRouteGuardEnforced(track.Key),
                ExternalLearningService.GetRouteGuardDescription(track.Key)));
        }
    }

    [RelayCommand]
    private async Task SaveMembershipAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await _sorbil.SaveMembershipAsync(new SorbilMembershipInfo(
                Package, PackageType, StartDate, EndDate, NextRenewalDate, MembershipStatus));
            StatusMessage = "Üyelik bilgileri kaydedildi (manuel, doğrulanmadı).";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Üyelik kaydedilemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddCourseAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await _sorbil.AddCourseAsync(NewCourseTitle, NewCourseCategory, NewCourseLevel, NewCourseUrl);
            NewCourseTitle = "";
            NewCourseLevel = null;
            NewCourseUrl = "";
            StatusMessage = "Kurs kataloğa eklendi. Ders içeriği kopyalanmadı.";
            await LoadCoreAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Kurs eklenemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddEventAsync()
    {
        if (IsBusy) return;
        if (SelectedCourse is not { } course)
        {
            ErrorMessage = "Önce bir kurs seçin.";
            return;
        }
        if (!int.TryParse(NewEventDuration, out var duration) || duration is < 0 or > 1440)
        {
            ErrorMessage = "Süre 0–1440 dakika arasında bir sayı olmalı.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await _sorbil.AddEventAsync(course.Id, NewEventType, DateTime.UtcNow, duration,
                string.IsNullOrWhiteSpace(NewEventNote) ? null : NewEventNote);
            NewEventNote = "";
            StatusMessage = $"Etkinlik kaydedildi: {course.Title} ({duration} dk). Harici ilerleme yerel ustalığı değiştirmez.";
            await LoadCoreAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Etkinlik kaydedilemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteEventAsync(ExternalLearningEventItem? item)
    {
        if (item is null || IsBusy) return;
        IsBusy = true;
        try
        {
            if (await _sorbil.DeleteEventAsync(item.Id))
            {
                StatusMessage = "Manuel etkinlik kaydı silindi.";
                await LoadCoreAsync();
            }
            else
            {
                ErrorMessage = "Yalnızca manuel kayıtlar silinebilir.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Etkinlik silinemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void SelectCourse(ExternalCourseItem? course) => SelectedCourse = course;

    [RelayCommand]
    private void OpenCourse(ExternalCourseItem? course)
    {
        var url = _sorbil.ResolveOpenUrl(course?.Url);
        if (!LibraryResourceOpener.TryOpen("url", url, out var message))
        {
            ErrorMessage = "Bağlantı açılamadı: " + message;
        }
        else
        {
            StatusMessage = "Sorbil'de açıldı: " + url;
        }
    }

    [RelayCommand]
    private async Task AddMappingAsync()
    {
        if (IsBusy) return;
        if (SelectedCourse is not { } course)
        {
            ErrorMessage = "Önce bir kurs seçin.";
            return;
        }
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await _external.AddMappingAsync(new ExternalCourseMappingDraft(
                course.Id, InternalTopicKey: MappingTopicKey, SkillKey: MappingSkillKey,
                MappingType: MappingType, IsConfirmedByUser: MappingConfirmed));
            MappingTopicKey = "";
            MappingSkillKey = "";
            MappingConfirmed = false;
            StatusMessage = "Eşleştirme kaydedildi; harici kurs tamamlanması yerel ustalığı değiştirmez.";
            await LoadMappingsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Eşleştirme kaydedilemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ToggleMappingConfirmedAsync(ExternalCourseMappingItem? mapping)
    {
        if (mapping is null || IsBusy) return;
        await _external.SetMappingConfirmedAsync(mapping.Id, !mapping.IsConfirmedByUser);
        await LoadMappingsAsync();
    }

    [RelayCommand]
    private async Task RemoveMappingAsync(ExternalCourseMappingItem? mapping)
    {
        if (mapping is null || IsBusy) return;
        await _external.RemoveMappingAsync(mapping.Id);
        await LoadMappingsAsync();
    }

    [RelayCommand]
    private async Task SetRouteModeAsync(RouteModeItem? route)
    {
        if (route is null || IsBusy) return;
        IsBusy = true;
        try
        {
            await _external.SetRouteModeAsync(route.TrackKey, route.Mode);
            StatusMessage = ExternalLearningService.IsRouteGuardEnforced(route.TrackKey)
                ? $"'{route.Title}' kaynak modu: {route.Mode}. Pasifleştirme guard'ı aktif; veriler korunur."
                : $"'{route.Title}' kaynak modu: {route.Mode} olarak kaydedildi. NOT: Bu rota için pasifleştirme guard'ı henüz entegre değil; seçim yalnızca tercih kaydıdır, yerel içerik üretimi değişmez.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Rota modu kaydedilemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddToPlanAsync(ExternalCourseItem? course)
    {
        if (course is null || IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var today = DateTime.Today;
            var weekStart = DateOnly.FromDateTime(today.AddDays(-(((int)today.DayOfWeek + 6) % 7)));
            var url = _sorbil.ResolveOpenUrl(course.Url);
            await _plans.AddBlockAsync(weekStart, 0, $"Sorbil: {course.Title}", "Sorbil",
                startTime: null, durationMinutes: 30,
                note: $"Harici eğitim — {url}. Tamamlanınca Sorbil Merkezi'nden manuel etkinlik kaydı girin.");
            StatusMessage = $"'Sorbil: {course.Title}' bugünkü plana eklendi. Harici ve yerel süre ayrı sayılır.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Plana eklenemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}

/// <summary>Rota bazlı harici/yerel kaynak modu satırı; varsayılan StudyOSPrimary'dır.
/// IsEnforced false ise modu değişmek yalnızca tercih kaydıdır; guard entegrasyonu eksiktir.</summary>
public sealed partial class RouteModeItem : ObservableObject
{
    public RouteModeItem(string trackKey, string title, string mode, bool isEnforced = false, string? guardDescription = null)
    {
        TrackKey = trackKey;
        Title = title;
        Mode = mode;
        IsEnforced = isEnforced;
        GuardDescription = guardDescription;
    }

    public string TrackKey { get; }
    public string Title { get; }
    public bool IsEnforced { get; }
    public string? GuardDescription { get; }

    public string EnforcementLabel => IsEnforced
        ? "Pasifleştirme guard'ı aktif"
        : "Yalnızca tercih kaydı — guard entegrasyonu eksik";

    [ObservableProperty] private string mode;
}
