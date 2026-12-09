using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;

namespace StudyOS.App.ViewModels;

/// <summary>Kanıta dayalı zihin antrenmanı yolu; açıklamalar araştırma bulgularına dayanır.</summary>
public sealed record MindPath(
    string Key,
    string Title,
    string Description,
    string Evidence,
    string HowTo)
{
    public string Glyph => Key switch
    {
        "memory" => "\uE95E",   //咸 yin-yang yerine: çalışma belleği → E95E (Diagnostic)
        "logic" => "\uE9D5",    // tanı/akıl yürütme
        "math" => "\uE8EF",     // hesapla
        "language" => "\uE8C1", // dünya/dil
        _ => "\uE95F"           // uyku/yaşam → kalp ritmi
    };
}

public sealed partial class MindPathStatus : ObservableObject
{
    public MindPathStatus(MindPath path, int todayMinutes)
    {
        Path = path;
        TodayMinutes = todayMinutes;
    }

    public MindPath Path { get; }
    public int TodayMinutes { get; private set; }
    public string TodayLabel => TodayMinutes > 0 ? $"bugün {TodayMinutes} dk" : "bugün kayıt yok";

    public void SetToday(int minutes)
    {
        TodayMinutes = minutes;
        OnPropertyChanged(nameof(TodayLabel));
    }
}

public partial class MindGymViewModel : ObservableObject
{
    private readonly EntityRepository _entities;

    public static readonly IReadOnlyList<MindPath> Paths =
    [
        new("memory", "Çalışma Belleği",
            "Bilgiyi kısa sürede tutup işleme almak; sınav başarısının en güçlü yordayıcılarından.",
            "20 çalışmalık meta-analiz: n-back antrenmanının akıcı zekâya küçük ama anlamlı olumlu etkisi var.",
            "Dual n-back veya sayı-dizi geriye sayma; günde 10–15 dk, düzenli."),
        new("logic", "Mantık ve Desen",
            "Örüntü tanıma ve akıl yürütme; matris soruları ve sıralama problemleri bu alanı hedefler.",
            "Satranç ve strateji oyunları planlama + desen tanımayı geliştirir; çocuklarda matematik/okuma kazanımları raporlandı.",
            "Satranç bulmacaları, akıl yürütme soruları, yeni strateji oyunları."),
        new("math", "Mental Aritmetik",
            "Kafadan hızlı ve doğru hesap; çalışma belleğiyle doğrudan bağlantılı.",
            "Yüksek tekrarlı, odaklı sayısal pratik bilişsel kontrolü güçlendirir (transfer seçicidir: sayısal alana yoğun).",
            "Günde 5–10 dk kafadan işlem: çarpanlara ayırma, yüzde, tahmin."),
        new("language", "Dil ve Kelime",
            "Yeni dil öğrenmek beyin için en zengin çok yönlü egzersizlerden biri.",
            "Yeni dil öğrenimi bağlantı kurma, hafıza ve dikkat ağlarını aynı anda çalıştırır; bilişsel rezervi artırır.",
            "İngilizce sekmesindeki kartlar + geniş okuma; yeni kelimeleri bağlamla öğren."),
        new("lifestyle", "Yaşam Temelleri",
            "Egzersiz, uyku ve yeni beceri; antrenman kazanımlarını çoğaltan zemin.",
            "Aerobik egzersiz en geniş ve tutarlı kanıta sahip: neredeyse tüm bilişsel alanları aynı anda iyileştirir. Uyku pekiştirmenin merkezindedir.",
            "Haftada 3+ gün aerobik hareket, düzenli uyku saati, yeni beceri (enstrüman vb.)."),
    ];

    [ObservableProperty] private ObservableCollection<MindPathStatus> pathStatuses = [];
    [ObservableProperty] private string selectedCategory = "memory";
    [ObservableProperty] private string minutesInput = string.Empty;
    [ObservableProperty] private string noteInput = string.Empty;
    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private string statusMessage = string.Empty;
    [ObservableProperty] private bool isBusy;

    [ObservableProperty] private int todayMinutes;
    [ObservableProperty] private int weekMinutes;
    [ObservableProperty] private int streakDays;
    [ObservableProperty] private int totalSessions;
    [ObservableProperty] private string dailySuggestion = string.Empty;

    public MindGymViewModel(EntityRepository entities)
    {
        _entities = entities;
        NBack = new DualNBackViewModel(entities);
        MathDrill = new MathDrillViewModel(entities);
        NBack.SessionCompleted += OnChildSessionCompleted;
        MathDrill.SessionCompleted += OnChildSessionCompleted;
    }

    public DualNBackViewModel NBack { get; }
    public MathDrillViewModel MathDrill { get; }
    [ObservableProperty] private bool showNBack;
    [ObservableProperty] private bool showMath;

    [RelayCommand]
    private void ToggleNBack()
    {
        ShowNBack = !ShowNBack;
        ShowMath = false;
    }

    [RelayCommand]
    private void ToggleMath()
    {
        ShowMath = !ShowMath;
        ShowNBack = false;
    }

    private void OnChildSessionCompleted(string category, int minutes) =>
        _ = LogMinutesAsync(category, minutes);

    /// <summary>İnteraktif oturum sonunu günlüğe yazar ve özetleri tazeler.</summary>
    public async Task LogMinutesAsync(string categoryKey, int minutes)
    {
        // Fire-and-forget çağrıldığı için istisna burada yakalanmazsa
        // unobserved task exception olur; kalıcılık hatası sessiz kalmamalı.
        try
        {
            await _entities.InsertAsync("brain_training_logs", new Dictionary<string, object?>
            {
                ["category"] = categoryKey,
                ["minutes"] = Math.Clamp(minutes, 1, 600),
                ["practiced_date"] = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["note"] = "İnteraktif antrenman"
            });
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Antrenman kaydı günlüğe yazılamadı: " + ex.Message;
            try { await _entities.LogErrorAsync(ex.ToString(), "mindgym.logminutes"); }
            catch { /* log yazımı başarısız olursa sessiz geç */ }
        }
    }

    public IReadOnlyList<string> CategoryOptions => Paths.Select(p => p.Title).ToList();

    partial void OnSelectedCategoryChanged(string value)
    {
        // ComboBox başlık gösterir; kayıt anahtara çevrilir.
    }

    public string CategoryToKey(string title) =>
        Paths.FirstOrDefault(p => p.Title == title)?.Key ?? "memory";

    private static string DailySuggestionForDate(DateTime now)
    {
        // Gün sırasına göre döner: her gün farklı bir yol öne çıkar.
        string[] suggestions =
        [
            "Bugün 10 dk dual n-back veya sayı-dizi çalışma belleği egzersizi yap.",
            "Bugün 5 satranç bulmacası çöz; çözüm desenini sonuna kadar ara.",
            "Bugün 10 dk kafadan işlem: yüzde ve çarpanlara ayırma pratikleri yap.",
            "Bugün İngilizce kartlarından en az 5 kelimeyi bağlam cümlesiyle çalış.",
            "Bugün 20–30 dk hızlı yürüyüş veya koşu; sonra 7+ saat uyku hedefini kontrol et.",
        ];
        return suggestions[(int)(now.Date.Ticks / TimeSpan.TicksPerDay % suggestions.Length)];
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            var todayRows = await _entities.QueryAsync(
                "SELECT category, COALESCE(SUM(minutes), 0) AS minutes FROM brain_training_logs " +
                "WHERE practiced_date = $date GROUP BY category;",
                ("$date", today));
            var todayMap = todayRows.ToDictionary(
                r => r.Text("category") ?? string.Empty,
                r => Convert.ToInt32(r.Number("minutes")));

            PathStatuses.Clear();
            foreach (var path in Paths)
                PathStatuses.Add(new MindPathStatus(path, todayMap.GetValueOrDefault(path.Key)));

            var totals = await _entities.QueryAsync("""
                SELECT (SELECT COALESCE(SUM(minutes), 0) FROM brain_training_logs
                        WHERE practiced_date = date('now', 'localtime')) AS today,
                       (SELECT COALESCE(SUM(minutes), 0) FROM brain_training_logs
                        WHERE practiced_date >= date('now', 'localtime', '-6 days')) AS week,
                       (SELECT COUNT(*) FROM brain_training_logs) AS sessions;
                """);
            var row = totals.FirstOrDefault();
            TodayMinutes = row is null ? 0 : Convert.ToInt32(row.Number("today"));
            WeekMinutes = row is null ? 0 : Convert.ToInt32(row.Number("week"));
            TotalSessions = row is null ? 0 : Convert.ToInt32(row.Number("sessions"));

            // Seri: bugünden geriye kesintisiz kayıt olan gün sayısı.
            var dateRows = await _entities.QueryAsync(
                "SELECT DISTINCT practiced_date FROM brain_training_logs ORDER BY practiced_date DESC LIMIT 60;");
            var dates = dateRows.Select(r => r.Text("practiced_date") ?? string.Empty)
                .Where(d => d.Length > 0).ToHashSet();
            var streak = 0;
            var cursor = DateTime.Now.Date;
            if (!dates.Contains(cursor.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))
                cursor = cursor.AddDays(-1); // bugün henüz kayıt yoksa seriyi dünden sürdür
            while (dates.Contains(cursor.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))
            {
                streak++;
                cursor = cursor.AddDays(-1);
            }
            StreakDays = streak;

            DailySuggestion = DailySuggestionForDate(DateTime.Now);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Zihin antrenmanı verileri yüklenemedi: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task LogAsync()
    {
        ErrorMessage = string.Empty;
        if (!int.TryParse(MinutesInput.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var minutes) ||
            minutes <= 0 || minutes > 600)
        {
            ErrorMessage = "Dakika gir (1–600 arası bir sayı).";
            return;
        }

        await _entities.InsertAsync("brain_training_logs", new Dictionary<string, object?>
        {
            ["category"] = CategoryToKey(SelectedCategory),
            ["minutes"] = minutes,
            ["practiced_date"] = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["note"] = string.IsNullOrWhiteSpace(NoteInput) ? null : NoteInput.Trim()
        });
        StatusMessage = $"{minutes} dk “{SelectedCategory}” kaydedildi.";
        MinutesInput = string.Empty;
        NoteInput = string.Empty;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteLastAsync()
    {
        var rows = await _entities.QueryAsync("SELECT id FROM brain_training_logs ORDER BY id DESC LIMIT 1;");
        if (rows.FirstOrDefault() is not { } row) return;
        await _entities.ExecuteAsync("DELETE FROM brain_training_logs WHERE id = $id;", ("$id", row.Id));
        StatusMessage = "Son kayıt silindi.";
        await LoadAsync();
    }
}
