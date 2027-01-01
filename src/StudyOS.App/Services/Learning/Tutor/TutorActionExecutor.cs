using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning.Tutor;

/// <summary>Tür başına dürüst yürütme sonucu (✓ başarılı / ✗ başarısız).</summary>
public sealed record TutorActionResult(string Type, bool Success, string Message);

/// <summary>
/// Faz 34 — AI uygulama işlemi yürütücüsü ("doğrudan yapsın" yetkisi).
///
/// Kurallar: yalnızca beyaz liste tipleri (<c>add_task</c>, <c>add_plan_block</c>,
/// <c>add_memory_note</c>, <c>add_word</c>); yıkıcı işlem yoktur (silme/
/// güncelleme). Doğrulama: başlık ≤200 karakter, süre 5–480 dakika, tarih
/// <c>yyyy-MM-dd</c> ve bugün..+180 gün. Her başarılı işlem ayrıca
/// <c>learning_activities</c>'e "ai" kaynağıyla yazılır ve öğrenciye dürüstçe
/// raporlanır (başarısız işlem ✓ ile gösterilmez). Çevrimdışı sağlayıcıda
/// bu sınıf orkestratör tarafından hiç çağrılır — çevrimdışıda işlem yok.
/// </summary>
public sealed class TutorActionExecutor(EntityRepository repository)
{
    public const int MaxTitleChars = 200;
    public const int MinMinutes = 5;
    public const int MaxMinutes = 480;
    public const int MaxDueDaysAhead = 180;

    private static readonly string[] MemoryNoteTypes = ["mistake", "preference", "goal", "fact"];

    private readonly StudyPlanService _plans = new(repository);
    private readonly VocabularyService _vocabulary = new(repository);
    private readonly StudentMemoryService _memory = new(repository);
    private readonly LearningActivityService _activities = new(repository);

    /// <summary>
    /// Eylemleri sırayla yürütür (üst sınır 3). Her eylem kendi doğrulamasından
    /// geçer; bir eylemin reddi diğerini etkilemez. Beklenmeyen hata dürüstçe
    /// "eklenemedi" olarak raporlanır.
    /// </summary>
    public async Task<IReadOnlyList<TutorActionResult>> ExecuteAsync(
        IReadOnlyList<TutorAction> actions,
        string? topicKey,
        string activityKeyPrefix,
        DateOnly? today = null,
        CancellationToken cancellationToken = default)
    {
        var results = new List<TutorActionResult>();
        if (actions is not { Count: > 0 }) return results;

        var day = today ?? DateOnly.FromDateTime(DateTime.Now);
        var count = Math.Min(actions.Count, 3);
        for (var i = 0; i < count; i++)
        {
            var action = actions[i];
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                results.Add(await ExecuteOneAsync(
                    action, topicKey, $"{activityKeyPrefix}:{i}", day, cancellationToken));
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                // Dürüst rapor: işlem yapılmadıysa başarısız sayılır; hata
                // metni kısaltılır (ham yığın/PII bağlama girmez).
                results.Add(new TutorActionResult(action.Type, false,
                    $"✗ {ActionLabel(action.Type)} eklenemedi: {Cut(ex.Message, 120)}"));
            }
        }

        return results;
    }

    /// <summary>Yanıta eklenecek dürüst işlem raporu (sonuç yoksa boş).</summary>
    public static string BuildReport(IReadOnlyList<TutorActionResult> results)
    {
        if (results is not { Count: > 0 }) return string.Empty;
        return "YAPILAN İŞLEMLER (sistem kaydı):\n" +
               string.Join("\n", results.Select(r => r.Message));
    }

    private async Task<TutorActionResult> ExecuteOneAsync(
        TutorAction action, string? topicKey, string activityKey, DateOnly day,
        CancellationToken cancellationToken)
    {
        if (!TutorAction.IsSupportedType(action.Type))
        {
            return Fail(action, "desteklenmeyen işlem türü");
        }

        var title = (action.Title ?? string.Empty).Trim();
        if (title.Length == 0)
        {
            return Fail(action, "başlık boş");
        }

        if (title.Length > MaxTitleChars)
        {
            return Fail(action, $"başlık {MaxTitleChars} karakteri aşıyor");
        }

        var usesSchedule = action.Type is TutorAction.TypeAddTask or TutorAction.TypeAddPlanBlock;
        if (usesSchedule && action.Minutes is { } minutes && (minutes < MinMinutes || minutes > MaxMinutes))
        {
            return Fail(action, $"süre {MinMinutes}-{MaxMinutes} dakika dışında");
        }

        DateOnly? due = null;
        if (usesSchedule && !string.IsNullOrWhiteSpace(action.DueDate))
        {
            if (!DateOnly.TryParseExact(action.DueDate.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDue))
            {
                return Fail(action, "tarih biçimi yyyy-MM-dd olmalı");
            }

            if (parsedDue < day || parsedDue > day.AddDays(MaxDueDaysAhead))
            {
                return Fail(action, $"tarih bugün ile +{MaxDueDaysAhead} gün arasında olmalı");
            }

            due = parsedDue;
        }

        switch (action.Type)
        {
            case TutorAction.TypeAddTask:
                return await AddTaskAsync(title, due, action.Minutes, activityKey, cancellationToken);
            case TutorAction.TypeAddPlanBlock:
                return await AddPlanBlockAsync(title, due, action.Minutes, activityKey, cancellationToken);
            case TutorAction.TypeAddMemoryNote:
                return await AddMemoryNoteAsync(title, topicKey, action.Detail, activityKey, cancellationToken);
            case TutorAction.TypeAddWord:
                return await AddWordAsync(title, action.Translation, activityKey, cancellationToken);
            default:
                return Fail(action, "desteklenmeyen işlem türü");
        }
    }

    private async Task<TutorActionResult> AddTaskAsync(
        string title, DateOnly? due, int? minutes, string activityKey, CancellationToken cancellationToken)
    {
        await repository.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = title,
            ["subject_id"] = DBNull.Value,
            ["topic_id"] = DBNull.Value,
            ["planned_start"] = due is { } day
                ? day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                : DBNull.Value,
            ["planned_minutes"] = minutes ?? 25,
            ["status"] = "planned",
            ["created_at"] = DateTime.UtcNow.ToString("o")
        });
        await RecordActivityAsync(activityKey, TutorAction.TypeAddTask, "ai_task_added", title, cancellationToken);

        var suffix = due is { } d
            ? $" ({d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)})"
            : string.Empty;
        return Ok(TutorAction.TypeAddTask, $"✓ Görev eklendi: \"{Cut(title, 60)}\"{suffix}");
    }

    private async Task<TutorActionResult> AddPlanBlockAsync(
        string title, DateOnly? due, int? minutes, string activityKey, CancellationToken cancellationToken)
    {
        // Haftalık plan bloğu haftalık ızgarada yaşar: tarih, bulunduğu haftanın
        // pazartesine ve gün-ofsetine çevrilir; tarih yoksa bugün kullanılır.
        var targetDay = due ?? DateOnly.FromDateTime(DateTime.Now);
        var weekStart = PlannerService.StartOfWeek(targetDay);
        var dayOffset = targetDay.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)targetDay.DayOfWeek - 1;
        await _plans.AddBlockAsync(
            weekStart, dayOffset, title, "Diğer", null, minutes, string.Empty, cancellationToken);
        await RecordActivityAsync(
            activityKey, TutorAction.TypeAddPlanBlock, "ai_plan_block_added", title, cancellationToken);

        var suffix = due is { } d
            ? $" ({d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)})"
            : string.Empty;
        return Ok(TutorAction.TypeAddPlanBlock, $"✓ Plan bloğu eklendi: \"{Cut(title, 60)}\"{suffix}");
    }

    private async Task<TutorActionResult> AddMemoryNoteAsync(
        string title, string? topicKey, string? detail, string activityKey, CancellationToken cancellationToken)
    {
        // Not türü yalnızca beyaz listeden gelir; model "hack" gibi bir tür
        // yazarsa varsayılan "fact" kullanılır (uydurma tür girmez).
        var noteType = detail?.Trim().ToLowerInvariant();
        if (noteType is null || !MemoryNoteTypes.Contains(noteType, StringComparer.Ordinal))
        {
            noteType = "fact";
        }

        // Kaynak zorunlu: not, etkinlik olayına (ai-action anahtarı) bağlanır.
        await _memory.AddAsync(
            title, noteType, topicKey, StudentMemoryService.SourceActivity, activityKey);
        await RecordActivityAsync(
            activityKey, TutorAction.TypeAddMemoryNote, "ai_memory_note_added", title, cancellationToken);

        return Ok(TutorAction.TypeAddMemoryNote,
            $"✓ Hafıza notu eklendi: \"{Cut(title, 60)}\" [{noteType}]");
    }

    private async Task<TutorActionResult> AddWordAsync(
        string word, string? translation, string activityKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(translation))
        {
            return Fail(new TutorAction(TutorAction.TypeAddWord, word), "Türkçe karşılığı eksik");
        }

        var level = await ResolveEnglishLevelAsync();
        await _vocabulary.AddOrQueueWordAsync(word, translation.Trim(), level, null, cancellationToken);
        await RecordActivityAsync(activityKey, TutorAction.TypeAddWord, "ai_word_added", word, cancellationToken);

        return Ok(TutorAction.TypeAddWord,
            $"✓ Kelime eklendi: {Cut(word, 40)} → {Cut(translation, 40)}");
    }

    private async Task<string> ResolveEnglishLevelAsync()
    {
        var rows = await repository.QueryAsync(
            "SELECT english_level FROM student_profile WHERE id = 1;");
        var level = rows.Count > 0 ? rows[0].Text("english_level") : null;
        return string.IsNullOrWhiteSpace(level) ? "A1" : level.Trim();
    }

    private async Task RecordActivityAsync(
        string activityKey, string actionType, string activityType, string title,
        CancellationToken cancellationToken)
    {
        try
        {
            await _activities.RecordAsync(new LearningActivityRecord(
                activityKey, "ai", activityType, Detail: Cut(title, 120)), cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            // Etkinlik günlüğü kitaplamadır; işlem zaten başarılı oldu,
            // sohbet bu yüzden başarısız sayılmaz.
        }
    }

    private static TutorActionResult Ok(string type, string message) => new(type, true, message);

    private static TutorActionResult Fail(TutorAction action, string reason) =>
        new(action.Type, false, $"✗ {ActionLabel(action.Type)} eklenemedi: {reason}");

    private static string ActionLabel(string type) => type switch
    {
        TutorAction.TypeAddTask => "Görev",
        TutorAction.TypeAddPlanBlock => "Plan bloğu",
        TutorAction.TypeAddMemoryNote => "Hafıza notu",
        TutorAction.TypeAddWord => "Kelime",
        _ => "İşlem"
    };

    private static string Cut(string? value, int maxChars)
    {
        var text = (value ?? string.Empty).Trim();
        return text.Length <= maxChars ? text : text[..maxChars] + "…";
    }
}
