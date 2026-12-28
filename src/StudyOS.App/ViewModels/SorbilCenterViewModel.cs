using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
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

    // Manuel etkinlik formuna ait benzersiz gönderim anahtarı. Aynı form
    // tekrar gönderilirse (çift tık vs.) aynı kimlik mükerrer kaydı engeller;
    // başarılı kayıttan sonra Rotate edilir ki yeni çalışma ayrı kayıt olsun.
    private string _manualEventKey = NewManualEventKey();

    private static string NewManualEventKey() => "manual-" + Guid.NewGuid().ToString("N");

    public SorbilCenterViewModel(SorbilIntegrationService sorbil, StudyPlanService plans, ExternalLearningService external)
    {
        _sorbil = sorbil;
        _plans = plans;
        _external = external;
        Categories = SorbilIntegrationService.Categories;
        CategoryChips.Clear();
        CategoryChips.Add(new SorbilCategoryChip(AllCategoriesFilter));
        foreach (var category in Categories)
        {
            CategoryChips.Add(new SorbilCategoryChip(category));
        }

        // İlk yüklemede seçili çip senkronize edilir (değişiklik olayı eşit
        // değer nedeniyle tetiklenmez).
        foreach (var chip in CategoryChips)
        {
            chip.IsSelected = string.Equals(chip.Key, SelectedCategoryFilter, StringComparison.Ordinal);
        }

        ActivityTypes = ExternalLearningDefaults.ActivityTypes;
        MappingTypes = ExternalLearningDefaults.MappingTypes;
        ActivityTypeOptions = ActivityTypes
            .Select(value => new LookupItem(value, ExternalLearningDefaults.GetActivityTypeLabel(value)))
            .ToArray();
        MappingTypeOptions = MappingTypes
            .Select(value => new LookupItem(value, ExternalLearningDefaults.GetMappingTypeLabel(value)))
            .ToArray();
        RouteModeOptions = ExternalLearningService.RouteModes
            .Select(mode => new LookupItem(mode, ExternalLearningService.GetRouteModeLabel(mode)))
            .ToArray();
        NewCourseCategory = Categories[0];
        NewEventType = ActivityTypes[1];
        NewEventDate = DateTime.Today;
        MappingType = "supplementary";

        // Eşleştirme formu: elle anahtar yazılmaz; müfredat konularından seçim yapılır.
        var trackTitles = EducationContentCatalog.Tracks.ToDictionary(t => t.Key, t => t.Title);
        foreach (var topic in EducationContentCatalog.Topics)
        {
            var trackTitle = trackTitles.TryGetValue(topic.TrackKey, out var title) ? title : topic.TrackKey;
            MappingTopics.Add(new CurriculumTopicItem(topic.Key, topic.TrackKey, $"{trackTitle} → {topic.Title}"));
        }
    }

    public IReadOnlyList<string> Categories { get; }
    public IReadOnlyList<string> ActivityTypes { get; }
    public IReadOnlyList<string> MappingTypes { get; }
    public IReadOnlyList<LookupItem> ActivityTypeOptions { get; }
    public IReadOnlyList<LookupItem> MappingTypeOptions { get; }
    public IReadOnlyList<LookupItem> RouteModeOptions { get; }

    public ObservableCollection<ExternalCourseItem> Courses { get; } = [];
    public ObservableCollection<ExternalLearningEventItem> Events { get; } = [];
    public ObservableCollection<ExternalCourseMappingItem> Mappings { get; } = [];
    public ObservableCollection<RouteModeItem> RouteModes { get; } = [];
    public ObservableCollection<CurriculumTopicItem> MappingTopics { get; } = [];

    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;

    // Üyelik (yalnızca manuel metadata; otomatik doğrulama yoktur)
    [ObservableProperty] private string package = "Sorbil Premium";
    [ObservableProperty] private string packageType = "Yıllık";
    [ObservableProperty] private string? startDate;
    [ObservableProperty] private string? endDate;
    [ObservableProperty] private string? nextRenewalDate;
    // "unknown" servis varsayılanıdır; arayüzde boş bırakılır (etiket altında ipucu vardır).
    [ObservableProperty] private string membershipStatus = "";
    [ObservableProperty] private string membershipNote = "Üyelik manuel kaydedilir; otomatik doğrulanmaz. Ödeme/parola saklanmaz.";

    // Faz 29: kategori filtresi (sorbil.org Eğitimler çipleri gibi); gerçek kursları süzer.
    [ObservableProperty] private string selectedCategoryFilter = AllCategoriesFilter;
    public const string AllCategoriesFilter = "Tümü";

    // Yeni kurs formu
    [ObservableProperty] private string newCourseTitle = "";
    [ObservableProperty] private string newCourseCategory = "";
    [ObservableProperty] private string? newCourseLevel;
    [ObservableProperty] private string newCourseUrl = "";

    // Hızlı etkinlik kaydı
    [ObservableProperty] private string newEventType = "";
    [ObservableProperty] private string newEventDuration = "25";
    [ObservableProperty] private string newEventNote = "";
    [ObservableProperty] private DateTime? newEventDate = DateTime.Today;

    // Eşleştirme formu: konu, müfredat seçim listesinden gelir (elle anahtar yok).
    [ObservableProperty] private CurriculumTopicItem? selectedMappingTopic;
    [ObservableProperty] private string mappingSkillKey = "";
    [ObservableProperty] private string mappingType = "";
    [ObservableProperty] private bool mappingConfirmed;

    [ObservableProperty] private ExternalCourseItem? selectedCourse;
    [ObservableProperty] private RouteModeItem? selectedRoute;

    // Faz 29: özet KPI kartları (sorbil.org tarzı büyük sayı + küçük etiket).
    [ObservableProperty] private string externalMinutesValue = "0 dk";
    [ObservableProperty] private string internalMinutesValue = "0 dk";
    [ObservableProperty] private string combinedMinutesValue = "0 dk";
    [ObservableProperty] private string activeCoursesValue = "0";
    [ObservableProperty] private string syncNote = "Otomatik senkronizasyon yok — tüm ilerleme manuel kayıtlıdır.";

    /// <summary>Kategori çipleri: "Tümü" + gerçek Sorbil kategorileri; seçili çip vurgulanır.</summary>
    public ObservableCollection<SorbilCategoryChip> CategoryChips { get; } = [];

    /// <summary>Seçili kategoriye göre süzülmüş kurslar; "Tümü" seçiliyken tümü.</summary>
    public IEnumerable<ExternalCourseItem> FilteredCourses =>
        SelectedCategoryFilter == AllCategoriesFilter
            ? Courses
            : Courses.Where(c => string.Equals(c.Category, SelectedCategoryFilter, StringComparison.Ordinal));

    /// <summary>Çip tıklaması: seçili kategoriyi değiştirir.</summary>
    [RelayCommand]
    private void SetCategoryFilter(string? key) =>
        SelectedCategoryFilter = string.IsNullOrWhiteSpace(key) ? AllCategoriesFilter : key;

    partial void OnSelectedCategoryFilterChanged(string value)
    {
        foreach (var chip in CategoryChips)
        {
            chip.IsSelected = string.Equals(chip.Key, value, StringComparison.Ordinal);
        }

        OnPropertyChanged(nameof(FilteredCourses));
    }

    public bool HasCourses => Courses.Count > 0;
    public bool HasEvents => Events.Count > 0;
    public bool HasMappings => Mappings.Count > 0;
    public bool HasSelectedCourse => SelectedCourse is not null;

    partial void OnSelectedCourseChanged(ExternalCourseItem? value)
    {
        OnPropertyChanged(nameof(HasSelectedCourse));
        _manualEventKey = NewManualEventKey(); // Kurs değişince yeni gönderim anahtarı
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
        // Servis varsayılanı "unknown" İngilizce kalır; arayüzde boş gösterilir.
        MembershipStatus = membership.Status == "unknown" ? "" : membership.Status;

        Courses.Clear();
        foreach (var course in await _sorbil.ListCoursesAsync())
        {
            Courses.Add(course);
        }
        OnPropertyChanged(nameof(HasCourses));
        OnPropertyChanged(nameof(FilteredCourses));

        Events.Clear();
        foreach (var item in await _sorbil.ListEventsAsync())
        {
            Events.Add(item);
        }
        OnPropertyChanged(nameof(HasEvents));

        var summary = await _sorbil.GetSummaryAsync();
        ExternalMinutesValue = $"{summary.TotalMinutes} dk";
        ActiveCoursesValue = summary.ActiveCourses.ToString();
        var internalStats = await _external.GetInternalStudyStatsAsync();
        InternalMinutesValue = $"{internalStats.Minutes} dk";
        CombinedMinutesValue = $"{summary.TotalMinutes + internalStats.Minutes} dk";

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
                Package, PackageType, StartDate, EndDate, NextRenewalDate,
                string.IsNullOrWhiteSpace(MembershipStatus) ? "unknown" : MembershipStatus.Trim()));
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
            var eventDate = NewEventDate ?? DateTime.Today;
            if (eventDate.Date > DateTime.Today)
            {
                ErrorMessage = "Gelecek tarih için etkinlik kaydedilemez.";
                return;
            }
            // Seçilen güne, şu anki UTC saatiyle kayıt atılır; geçmiş tarihli çalışma da girilebilir.
            var nowUtc = DateTime.UtcNow;
            var eventUtc = new DateTime(eventDate.Year, eventDate.Month, eventDate.Day,
                nowUtc.Hour, nowUtc.Minute, nowUtc.Second, DateTimeKind.Utc);

            await _sorbil.AddEventAsync(course.Id, NewEventType, eventUtc, duration,
                string.IsNullOrWhiteSpace(NewEventNote) ? null : NewEventNote,
                externalEventId: _manualEventKey);
            _manualEventKey = NewManualEventKey(); // Sonraki çalışma ayrı kayıt olacak
            NewEventNote = "";
            NewEventNote = "";
            StatusMessage = $"Etkinlik kaydedildi: {course.Title} ({duration} dk, {eventDate:dd.MM.yyyy}). Harici ilerleme yerel ustalığı değiştirmez.";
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
        if (SelectedMappingTopic is not { } topic)
        {
            ErrorMessage = "Eşleştirmek için müfredat seçim listesinden bir iç konu seçin.";
            return;
        }
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await _external.AddMappingAsync(new ExternalCourseMappingDraft(
                course.Id, InternalTrackKey: topic.TrackKey, InternalTopicKey: topic.Key,
                SkillKey: MappingSkillKey, MappingType: MappingType, IsConfirmedByUser: MappingConfirmed));
            SelectedMappingTopic = null;
            MappingSkillKey = "";
            MappingConfirmed = false;
            StatusMessage = $"Eşleştirme kaydedildi: {course.Title} → {topic.Display}. Harici kurs tamamlanması yerel ustalığı değiştirmez.";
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
            var behavior = ExternalLearningService.GetRouteModeBehaviorLabel(route.Mode);
            var modeLabel = ExternalLearningService.GetRouteModeLabel(route.Mode);
            StatusMessage = ExternalLearningService.IsRouteGuardEnforced(route.TrackKey)
                ? $"'{route.Title}' kaynak modu: {modeLabel}. {behavior}"
                : $"'{route.Title}' kaynak modu: {modeLabel} olarak kaydedildi. {behavior} Bu rota için kaynak kısıtlaması etkin değil; seçim yalnızca tercih olarak kaydedilir, yerel içerik üretimi değişmez.";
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
            // Haftanın günü: Pazartesi=0 … Pazar=6. Sabit 0 gönderilmez;
            // kurs eklenen gün kendi gün bloğuna yazılır.
            var dayOffset = DayOffsetOf(today);
            var weekStart = DateOnly.FromDateTime(today.AddDays(-dayOffset));
            var url = _sorbil.ResolveOpenUrl(course.Url);

            // Kullanıcı onaylı eşleştirme varsa plan başlığına iç konu da eklenir
            // (AI öğretmen ve planlama bağlamında eşleştirme gerçekten kullanılır).
            var mappingTopic = (await _external.ListMappingsAsync(course.Id))
                .Where(m => m.IsConfirmedByUser && !string.IsNullOrWhiteSpace(m.InternalTopicKey))
                .Select(m => MappingTopics.FirstOrDefault(t => t.Key == m.InternalTopicKey)?.Display ?? m.InternalTopicKey)
                .FirstOrDefault();
            var title = mappingTopic is null ? $"Sorbil: {course.Title}" : $"Sorbil: {course.Title} → {mappingTopic}";

            await _plans.AddBlockAsync(weekStart, dayOffset, title, "Sorbil",
                startTime: null, durationMinutes: 30,
                note: $"Harici eğitim — {url}. Tamamlanınca Sorbil Merkezi'nden manuel etkinlik kaydı girin.");
            StatusMessage = $"'{title}' bugünün plan bloğuna eklendi (hafta günü offset: {dayOffset}). Harici ve yerel süre ayrı sayılır.";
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

    /// <summary>Haftanın günü offset'i: Pazartesi=0 … Pazar=6 (StudyPlanService dayOffset kuralıyla aynı).</summary>
    public static int DayOffsetOf(DateTime date) => ((int)date.DayOfWeek + 6) % 7;
}

/// <summary>Rota bazlı harici/yerel kaynak modu satırı; varsayılan StudyOS öncelikli modudur.
/// IsEnforced false ise modu değişmek yalnızca tercih kaydıdır; kaynak kısıtlaması entegre değildir.</summary>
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
        ? "Kaynak kısıtlaması aktif"
        : "Yalnızca tercih kaydı — bu rota için kaynak kısıtlaması etkin değil";

    [ObservableProperty] private string mode;
}

/// <summary>
/// Müfredat eşleştirme formu konu seçeneği. ToString, ComboBox seçim kutusunda
/// ham record metni yerine okunur "rota → konu" etiketini gösterir.
/// </summary>
public sealed record CurriculumTopicItem(string Key, string TrackKey, string Display)
{
    public override string ToString() => Display;
}

/// <summary>Sorbil kategori çipi; seçiliyken vurgulanır (sorbil.org Eğitimler filtresi).</summary>
public sealed partial class SorbilCategoryChip : ObservableObject
{
    public SorbilCategoryChip(string key) => Key = key;

    public string Key { get; }

    [ObservableProperty] private bool isSelected;
}
