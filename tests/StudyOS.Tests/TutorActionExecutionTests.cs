using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 34 — AI görünürlüğü ve doğrudan işlem yetkisi:
/// • StudentSnapshotService: ilerleme/sınav/etkinlik/kütüphane bölümleri
///   gerçek DB'den üretilir (boş DB → sıfır değerler, uydurma yok).
/// • TutorActionExecutor: beyaz liste eylemleri doğrulanır ve dürüstçe
///   raporlanır; red durumunda DB'ye hiç dokunulmaz.
/// • AskAsync: LLM sağlayıcıda eylem yürütülür + rapor yanıta girer;
///   çevrimdışı (offline) sağlayıcıda asla işlem yapılmaz.
/// Gerçek ağ çağrısı yok; testler izole TempDatabase üzerindedir.
/// </summary>
public sealed class TutorActionExecutionTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;

    public TutorActionExecutionTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    private static StudentContext SampleContext() =>
        new(PendingReviews: 3, OpenTasks: 2, UnmasteredCards: 7, ContentTopics: 12,
            WeakTopics: ["Kesirler (tekrar gerekli)"], MistakeReasons: ["İşlem hatası (2)"]);

    /// <summary>Scripted yanıt üreten, sistem prompt'unu yakalayan sahte LLM.</summary>
    private sealed class FakeChatProvider(string response, string kind = ExternalTutorProvider.KindName)
        : ITutorChatProvider
    {
        public string? LastSystemPrompt { get; private set; }
        public string Kind => kind;

        public Task<(bool Available, string Message)> CheckAvailabilityAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult((true, "Sahte sağlayıcı hazır."));

        public Task<string> AnswerAsync(
            string question, StudentContext context, CancellationToken cancellationToken = default) =>
            Task.FromResult(response);

        public Task<(string Text, string Model)> ChatAsync(
            string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            LastSystemPrompt = systemPrompt;
            return Task.FromResult((response, "fake-model-1"));
        }
    }

    private TutorOrchestrator CreateOrchestrator(AiProviderManager providers) =>
        new(_repository, providers, new StudentContextService(_repository),
            new EducationContentService(_repository), new TeachingSessionService(_repository));

    private static AiProviderManager ManagerFor(IAiTutorProvider provider) =>
        new(_ => Task.FromResult(provider));

    // ============================================ 1. Bağlam snapshot'ı

    [Fact]
    public async Task Snapshot_EmptyDatabase_ReportsZeroProgressOnly()
    {
        var text = await new StudentSnapshotService(_repository).BuildContextTextAsync();

        Assert.Contains("ÖĞRENCİ İLERLEME", text, StringComparison.Ordinal);
        Assert.Contains("XP 0", text, StringComparison.Ordinal);
        // Boş DB'de bölümler uydurulmaz: yalnız ilerleme satırları vardır.
        Assert.DoesNotContain("SINAV / QUIZ GEÇMİŞİ", text, StringComparison.Ordinal);
        Assert.DoesNotContain("SON ETKİNLİKLER", text, StringComparison.Ordinal);
        Assert.DoesNotContain("YAKLAŞAN GÖREVLER", text, StringComparison.Ordinal);
        Assert.DoesNotContain("KÜTÜPHANE VE NOTLAR", text, StringComparison.Ordinal);
        Assert.True(text.Length <= StudentSnapshotService.MaxChars,
            $"Snapshot bütçesi aşıldı: {text.Length} > {StudentSnapshotService.MaxChars}");
    }

    [Fact]
    public async Task Snapshot_WithRealRows_IncludesEverySection()
    {
        await _repository.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "Matematik tekrarı",
            ["planned_start"] = "2026-12-31",
            ["planned_minutes"] = 45,
            ["status"] = "planned",
            ["created_at"] = DateTime.UtcNow.ToString("o")
        });
        await _repository.InsertAsync("exam_results", new Dictionary<string, object?>
        {
            ["exam_name"] = "TYT Deneme-1",
            ["exam_type"] = "TYT",
            ["exam_date"] = "2026-12-20",
            ["net_score"] = 78.5
        });
        await _repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Fizik Formülleri",
            ["kind"] = "pdf",
            ["path_or_url"] = "C:\\kutuphane\\fizik.pdf"
        });
        await _repository.InsertAsync("notes", new Dictionary<string, object?>
        {
            ["title"] = "Deneme analizi",
            ["body"] = "Yanlışlar: kesirler",
            ["tags"] = ""
        });
        var questionId = await _repository.InsertAsync("questions", new Dictionary<string, object?>
        {
            ["prompt"] = "2 + 2 kaçtır?",
            ["option_a"] = "3",
            ["option_b"] = "4",
            ["option_c"] = "5",
            ["option_d"] = "6",
            ["correct_option"] = "B"
        });
        await _repository.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId,
            ["chosen_option"] = "B",
            ["is_correct"] = 1
        });
        await new LearningActivityService(_repository).RecordAsync(
            new LearningActivityRecord("act-snapshot-1", "ai", "ai_answer", Detail: "test yanıtı"));

        var text = await new StudentSnapshotService(_repository).BuildContextTextAsync();

        Assert.Contains("SINAV / QUIZ GEÇMİŞİ", text, StringComparison.Ordinal);
        Assert.Contains("TYT Deneme-1", text, StringComparison.Ordinal);
        Assert.Contains("Soru denemesi: 1 doğru / 1", text, StringComparison.Ordinal);
        Assert.Contains("SON ETKİNLİKLER", text, StringComparison.Ordinal);
        Assert.Contains("ai_answer", text, StringComparison.Ordinal);
        Assert.Contains("YAKLAŞAN GÖREVLER", text, StringComparison.Ordinal);
        Assert.Contains("Matematik tekrarı", text, StringComparison.Ordinal);
        Assert.Contains("KÜTÜPHANE VE NOTLAR", text, StringComparison.Ordinal);
        Assert.Contains("Fizik Formülleri", text, StringComparison.Ordinal);
        Assert.Contains("Deneme analizi", text, StringComparison.Ordinal);
        Assert.True(text.Length <= StudentSnapshotService.MaxChars,
            $"Snapshot bütçesi aşıldı: {text.Length} > {StudentSnapshotService.MaxChars}");
    }

    [Fact]
    public async Task ContextBuilder_IncludesSnapshotAndScreenSections()
    {
        var context = TutorContextBuilder.Build(new TutorContextInput(
            TutorRequest.ModeChat, SampleContext(),
            StudentSnapshotText: "ÖĞRENCİ İLERLEME (gerçek kayıt)\n• XP 120",
            ScreenLabel: "İngilizce Hub"));

        Assert.Contains("EKRAN BAĞLAMI", context, StringComparison.Ordinal);
        Assert.Contains("İngilizce Hub", context, StringComparison.Ordinal);
        Assert.Contains("ÖĞRENCİ İLERLEME", context, StringComparison.Ordinal);
        Assert.Contains("ÖĞRENCİ DURUMU", context, StringComparison.Ordinal);
        Assert.True(context.Length <= TutorContextBuilder.MaxContextChars);
    }

    // ============================================ 2. Eylem yürütme

    [Fact]
    public async Task Executor_AddTask_WritesRowActivityAndHonestReport()
    {
        var executor = new TutorActionExecutor(_repository);

        var results = await executor.ExecuteAsync(
            [new TutorAction(TutorAction.TypeAddTask, "Fizik tekrarı", "2026-12-31", 45)],
            topicKey: null, activityKeyPrefix: "ai-action:1:0", today: new DateOnly(2026, 12, 30));

        var result = Assert.Single(results);
        Assert.True(result.Success);
        Assert.Contains("✓ Görev eklendi", result.Message, StringComparison.Ordinal);

        var rows = await _repository.QueryAsync(
            "SELECT title, planned_start, planned_minutes, status FROM study_tasks WHERE title = $t;",
            ("$t", "Fizik tekrarı"));
        var row = Assert.Single(rows);
        Assert.Equal("2026-12-31", row.Text("planned_start"));
        Assert.Equal(45d, row.Number("planned_minutes"));
        Assert.Equal("planned", row.Text("status"));

        var activities = await _repository.QueryAsync(
            "SELECT source, activity_type FROM learning_activities WHERE activity_key = $k;",
            ("$k", "ai-action:1:0:0"));
        var activity = Assert.Single(activities);
        Assert.Equal("ai", activity.Text("source"));
        Assert.Equal("ai_task_added", activity.Text("activity_type"));

        var report = TutorActionExecutor.BuildReport(results);
        Assert.Contains("✓ Görev eklendi", report, StringComparison.Ordinal);
        Assert.DoesNotContain("✗", report, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Executor_AddPlanBlock_WritesWeeklyBlockWithDayOffset()
    {
        var executor = new TutorActionExecutor(_repository);

        // 2026-12-31 perşembe → hafta pazartesi 2026-12-28, gün ofseti 3.
        var results = await executor.ExecuteAsync(
            [new TutorAction(TutorAction.TypeAddPlanBlock, "Deneme çöz", "2026-12-31", 90)],
            topicKey: null, activityKeyPrefix: "ai-action:2:0", today: new DateOnly(2026, 12, 30));

        Assert.True(Assert.Single(results).Success);
        var rows = await _repository.QueryAsync(
            """
            SELECT week_start, day_offset, title, category, duration_minutes
            FROM weekly_plan_blocks WHERE title = $t;
            """,
            ("$t", "Deneme çöz"));
        var row = Assert.Single(rows);
        Assert.Equal("2026-12-28", row.Text("week_start"));
        Assert.Equal(3d, row.Number("day_offset"));
        Assert.Equal("Diğer", row.Text("category"));
        Assert.Equal(90d, row.Number("duration_minutes"));
    }

    [Fact]
    public async Task Executor_MemoryNote_WhitelistsTypeAndTiesSourceToActivity()
    {
        var executor = new TutorActionExecutor(_repository);

        var results = await executor.ExecuteAsync(
            [
                new TutorAction(TutorAction.TypeAddMemoryNote, "Negatif sayılarda zorlanıyor",
                    Detail: "mistake"),
                new TutorAction(TutorAction.TypeAddMemoryNote, "Hızlı çözüyor ama kontrol etmiyor",
                    Detail: "hack")
            ],
            topicKey: "tyt-mat-01", activityKeyPrefix: "ai-action:3:0",
            today: new DateOnly(2026, 12, 30));

        Assert.Equal(2, results.Count);
        Assert.All(results, r => Assert.True(r.Success));

        var rows = await _repository.QueryAsync(
            """
            SELECT note_type, topic_key, source_type, source_ref FROM student_memory_notes
            ORDER BY id;
            """);
        Assert.Equal(2, rows.Count);
        Assert.Equal("mistake", rows[0].Text("note_type"));
        Assert.Equal("tyt-mat-01", rows[0].Text("topic_key"));
        Assert.Equal("activity", rows[0].Text("source_type"));
        Assert.Equal("ai-action:3:0:0", rows[0].Text("source_ref"));
        // Bilinmeyen tür uydurulmaz: beyaz liste dışındaki tür "fact" olur.
        Assert.Equal("fact", rows[1].Text("note_type"));
    }

    [Fact]
    public async Task Executor_AddWord_RequiresTranslation_AndWritesFlashcard()
    {
        var executor = new TutorActionExecutor(_repository);

        var results = await executor.ExecuteAsync(
            [
                new TutorAction(TutorAction.TypeAddWord, "journey", Translation: "yolculuk"),
                new TutorAction(TutorAction.TypeAddWord, "solo")
            ],
            topicKey: null, activityKeyPrefix: "ai-action:4:0", today: new DateOnly(2026, 12, 30));

        Assert.True(results[0].Success);
        Assert.Contains("✓ Kelime eklendi", results[0].Message, StringComparison.Ordinal);
        Assert.False(results[1].Success);
        Assert.Contains("Türkçe karşılığı", results[1].Message, StringComparison.Ordinal);

        var rows = await _repository.QueryAsync(
            "SELECT front, back FROM flashcards WHERE front = $w;", ("$w", "journey"));
        var row = Assert.Single(rows);
        Assert.Equal("journey", row.Text("front"));
        Assert.Equal("yolculuk", row.Text("back"));

        // Karşılığı olmayan kelime eklenmez (tohum kartlara dokunulmaz).
        var missing = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM flashcards WHERE front = $w;", ("$w", "solo"));
        Assert.Equal(0d, missing[0].Number("n"));
    }

    [Fact]
    public async Task Executor_RejectsInvalidFields_WithoutTouchingDatabase()
    {
        var executor = new TutorActionExecutor(_repository);
        var today = new DateOnly(2026, 12, 30);

        // Yürütmeci katı üst sınırı (3) korur; reddedilecek 7 eylem
        // üçerli gruplar halinde denenir.
        var actions = new[]
        {
            new TutorAction(TutorAction.TypeAddTask, new string('x', 201)),
            new TutorAction(TutorAction.TypeAddTask, "süre dışı", Minutes: 3),
            new TutorAction(TutorAction.TypeAddTask, "geçmiş tarih", DueDate: "2026-12-29"),
            new TutorAction(TutorAction.TypeAddTask, "bozuk tarih", DueDate: "31.12.2026"),
            new TutorAction(TutorAction.TypeAddTask, "uzak tarih", DueDate: "2027-08-01"),
            new TutorAction(TutorAction.TypeAddPlanBlock, "geçmiş blok", DueDate: "2026-01-01"),
            new TutorAction("delete_everything", "hepsini sil")
        };

        var results = new List<TutorActionResult>();
        var before = await CountRowsAsync();
        foreach (var group in actions.Chunk(3))
        {
            results.AddRange(await executor.ExecuteAsync(
                group, topicKey: null, activityKeyPrefix: "ai-action:5:0", today: today));
        }

        Assert.Equal(7, results.Count);
        Assert.All(results, r => Assert.False(r.Success));
        Assert.All(results, r => Assert.StartsWith("✗", r.Message, StringComparison.Ordinal));

        // Hiçbir red işlemi DB'ye dokunmaz (tohum satırlar dahil sayılar aynı).
        var after = await CountRowsAsync();
        Assert.Equal(before, after);

        async Task<(int Tasks, int Blocks, int Notes, int Words, int Activities)> CountRowsAsync()
        {
            var tasks = await _repository.QueryAsync("SELECT COUNT(*) AS n FROM study_tasks;");
            var blocks = await _repository.QueryAsync("SELECT COUNT(*) AS n FROM weekly_plan_blocks;");
            var notes = await _repository.QueryAsync("SELECT COUNT(*) AS n FROM student_memory_notes;");
            var words = await _repository.QueryAsync("SELECT COUNT(*) AS n FROM flashcards;");
            var activities = await _repository.QueryAsync("SELECT COUNT(*) AS n FROM learning_activities;");
            return (
                Convert.ToInt32(tasks[0].Number("n")),
                Convert.ToInt32(blocks[0].Number("n")),
                Convert.ToInt32(notes[0].Number("n")),
                Convert.ToInt32(words[0].Number("n")),
                Convert.ToInt32(activities[0].Number("n")));
        }
    }

    // ============================================ 3. Uçtan uca AskAsync

    [Fact]
    public async Task AskAsync_ExecutesWhitelistedAction_AndReportsHonestly()
    {
        var due = DateOnly.FromDateTime(DateTime.Today).AddDays(2);
        var fake = new FakeChatProvider(
            $$"""
            {"answer":"Tamam, görevi ekledim.","actions":[
                {"type":"add_task","title":"Kimya tekrarı","due":"{{due:yyyy-MM-dd}}","minutes":30}]}
            """);
        var orchestrator = CreateOrchestrator(ManagerFor(fake));

        var response = await orchestrator.AskAsync(new TutorRequest(
            "Yarın için bir görev ekle", TutorRequest.ModeChat,
            ExternalTutorProvider.KindName, SampleContext(),
            Screen: TutorRequest.ScreenEnglish));

        // Yanıt dürüst: modelin cevabı + sistemin işlem raporu.
        Assert.Contains("Tamam, görevi ekledim.", response.Text, StringComparison.Ordinal);
        Assert.Contains("YAPILAN İŞLEMLER", response.Text, StringComparison.Ordinal);
        Assert.Contains("✓ Görev eklendi", response.Text, StringComparison.Ordinal);
        Assert.NotNull(response.AppliedActions);
        Assert.Single(response.AppliedActions!);

        // Gerçek DB satırı oluştu.
        var tasks = await _repository.QueryAsync(
            "SELECT title, planned_start FROM study_tasks WHERE title = $t;",
            ("$t", "Kimya tekrarı"));
        var task = Assert.Single(tasks);
        Assert.Equal(due.ToString("yyyy-MM-dd"), task.Text("planned_start"));

        // Konuşma geçmişine rapor birlikte yazıldı (Billy ne yaptığını hatırlar).
        var interactions = await _repository.QueryAsync(
            "SELECT response FROM ai_interactions ORDER BY id DESC LIMIT 1;");
        Assert.Contains("YAPILAN İŞLEMLER", interactions[0].Text("response") ?? "",
            StringComparison.Ordinal);

        // Sistem prompt'u: ekran bağlamı + işlem şeması + gerçek snapshot.
        Assert.NotNull(fake.LastSystemPrompt);
        Assert.Contains("İngilizce Hub", fake.LastSystemPrompt, StringComparison.Ordinal);
        Assert.Contains("UYGULAMA İŞLEMLERİ", fake.LastSystemPrompt, StringComparison.Ordinal);
        Assert.Contains("ÖĞRENCİ İLERLEME", fake.LastSystemPrompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AskAsync_OfflineProviderKind_NeverExecutesActions()
    {
        // Fabrika "external" istense de sahte sağlayıcı Kind=offline döner;
        // orkestratör yanıtı çevrimdışı etiketler ve eylemleri asla yürütmez.
        var fake = new FakeChatProvider(
            """{"answer":"Çevrimdışı öğretmen yanıtı.","actions":[{"type":"add_task","title":"Gizli görev"}]}""",
            kind: OfflineTutorProvider.KindName);
        var orchestrator = CreateOrchestrator(ManagerFor(fake));

        var response = await orchestrator.AskAsync(new TutorRequest(
            "görev ekle", TutorRequest.ModeChat, ExternalTutorProvider.KindName, SampleContext()));

        Assert.Equal(OfflineTutorProvider.KindName, response.ProviderKind);
        Assert.DoesNotContain("YAPILAN İŞLEMLER", response.Text, StringComparison.Ordinal);
        Assert.Null(response.AppliedActions);

        var tasks = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM study_tasks WHERE title = $t;", ("$t", "Gizli görev"));
        Assert.Equal(0d, tasks[0].Number("n"));
    }
}
