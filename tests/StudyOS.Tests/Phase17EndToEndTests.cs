using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Planning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 17 — uçtan uca senaryolar (A–E). Her senaryo gerçek servisleri
/// geçici veritabanı üzerinde uçtan uca çalıştırır; sahte veri kullanılmaz.
///
///  A) İçerik akışı: konu → quiz → ilerleme + tekrar kaydı
///  B) İngilizce günlük dersi: ders oluşur, adım ilerler, kayıt DB'ye düşer
///  C) Materyal onay akışı: üret → taslak → onay → müfredata bağlama
///  D) Planlayıcı: öneri → uygulanabilirlik → uygulama → haftalık değerlendirme
///  E) Yedek: yedek al → veriyi değiştir → geri yükle → veri geri gelir
/// </summary>
public class Phase17EndToEndTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;

    public Phase17EndToEndTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    // ---------------------------------------------------------- Senaryo A
    [Fact]
    public async Task ScenarioA_ContentLearningFlow_QuizProgressAndReview()
    {
        var content = new EducationContentService(_repository);
        await new EducationContentSeedService(_repository).SeedAsync();
        var topic = await content.GetTopicAsync("tyt-mat-01");
        Assert.NotNull(topic);
        Assert.NotEmpty(topic!.Questions);

        // Doğru cevabı bilerek cevapla; ilerleme ve tekrar kaydı oluşmalı.
        var question = topic.Questions[0];
        var wrongOption = question.CorrectOption switch
        {
            "A" => "B", _ => "A"
        };

        // 1) Önce yanlış cevap: tekrar kuyruğuna ve yanlış defterine düşer.
        var wrongResult = await content.AnswerQuizAsync(question.Id, wrongOption);
        Assert.False(wrongResult.IsCorrect);
        Assert.Equal(question.CorrectOption, wrongResult.CorrectOption);

        var reviews = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM learning_review_items WHERE topic_key = $t;", ("$t", "tyt-mat-01"));
        Assert.True(Convert.ToInt32(reviews[0].Number("n")) > 0,
            "Yanlış cevaptan sonra tekrar kuyruğuna kayıt düşmeli");

        // 2) Sonra doğru cevap: quiz tamamlanmış sayılır.
        var result = await content.AnswerQuizAsync(question.Id, question.CorrectOption);
        Assert.True(result.IsCorrect);
        Assert.Equal(question.CorrectOption, result.CorrectOption);

        var detail = await content.GetTopicAsync("tyt-mat-01");
        Assert.True(detail!.Progress.QuizSolved, "Doğru cevaptan sonra quiz tamamlanmış sayılmalı");

        // Birleşik öğrenme kaydı: quiz etkinliği learning_activities'te.
        var activities = await _repository.QueryAsync(
            "SELECT activity_type FROM learning_activities WHERE topic_key = $t;",
            ("$t", "tyt-mat-01"));
        Assert.NotEmpty(activities);
        Assert.Contains(activities, r => r.Text("activity_type")!.Contains("quiz", StringComparison.OrdinalIgnoreCase));
    }

    // ---------------------------------------------------------- Senaryo B
    [Fact]
    public async Task ScenarioB_DailyEnglishLesson_PersistsAcrossCalls()
    {
        var lesson = new DailyEnglishLessonService(_repository);

        var first = await lesson.EnsureTodayAsync();
        Assert.NotNull(first);
        Assert.NotEmpty(first.Steps);

        // Aynı gün ikinci çağrı yeni ders değil aynı dersi döndürmeli.
        var second = await lesson.EnsureTodayAsync();
        Assert.Equal(first.RunId, second.RunId);

        // Adım tamamlanır ve kalıcı olur.
        var stepKey = first.Steps[0].Key;
        var completed = await lesson.CompleteStepAsync(first, stepKey, score: 1);
        Assert.Contains(completed.Steps, s => s.Key == stepKey && s.IsDone);

        var reloaded = await lesson.GetTodayAsync();
        Assert.NotNull(reloaded);
        Assert.Contains(reloaded!.Steps, s => s.Key == stepKey && s.IsDone);
    }

    // ---------------------------------------------------------- Senaryo C
    [Fact]
    public async Task ScenarioC_MaterialApproval_OnlyApprovedContentReachesCurriculum()
    {
        await _repository.ExecuteAsync(
            "INSERT INTO content_tracks (stable_key, title) VALUES ('track-e2e', 'E2E Dersi');" +
            "INSERT INTO content_topics (stable_key, track_key, title) VALUES ('e2e-konu', 'track-e2e', 'E2E Konusu');");
        var content = new EducationContentService(_repository);
        var review = new MaterialReviewService(_repository);

        // 1) Üretilen içerik doğrudan müfredata düşmez: taslak pending'dir.
        var draftId = await review.SaveDraftAsync("text", "E2E özeti", "TXT: e2e.txt", "Onaylanacak gövde");
        var noteBefore = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM content_topic_notes WHERE topic_key = 'e2e-konu';");
        Assert.Equal(0, Convert.ToInt32(noteBefore[0].Number("n")));

        // 2) Onay bekleyen taslak listelenir.
        var pending = await review.ListDraftsAsync();
        Assert.Contains(pending, d => d.Id == draftId && d.IsPending);

        // 3) Onay: içerik konu notuna işlenir ve iz bırakır.
        var approved = await review.ApproveAsync(draftId, "e2e-konu");
        Assert.Equal("approved", approved.Draft.Status);

        var noteAfter = await _repository.QueryAsync(
            "SELECT content FROM content_topic_notes WHERE topic_key = 'e2e-konu';");
        Assert.Single(noteAfter);
        Assert.Contains("Onaylanacak gövde", noteAfter[0].Text("content"));

        var activities = await _repository.QueryAsync(
            "SELECT activity_type FROM learning_activities WHERE activity_key = $k;",
            ("$k", "material-approved:" + draftId));
        Assert.Single(activities);
    }

    // ---------------------------------------------------------- Senaryo D
    [Fact]
    public async Task ScenarioD_PlanFlow_SuggestionFeasibilityApplyAndWeeklyReview()
    {
        var plans = new StudyPlanService(_repository);
        var content = new EducationContentService(_repository);
        var smart = new SmartPlanService(_repository, content, plans);

        // Gerçek veri ekle: bekleyen tekrar.
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        await _repository.ExecuteAsync(
            "INSERT INTO content_tracks (stable_key, title) VALUES ('track-tyt', 'TYT');" +
            "INSERT INTO content_topics (stable_key, track_key, title) VALUES ('e2e-tyt', 'track-tyt', 'Kesirler');" +
            "INSERT INTO topic_progress (topic_key, status, updated_at) VALUES ('e2e-tyt', 'needs_review', $t);" +
            "INSERT INTO learning_review_items (item_key, item_type, topic_key, prompt, due_at, is_mastered) " +
            "VALUES ('e2e-srs', 'topic', 'e2e-tyt', 'Kesirler', $t, 0);",
            ("$t", today));

        // 1) Öneri gerçek veriden üretilir ve uygulanabilirlik raporu taşır.
        var day = DateOnly.FromDateTime(DateTime.Today);
        var suggestion = await smart.BuildDailySuggestionAsync(day);
        Assert.True(suggestion.HasData);
        Assert.NotEmpty(suggestion.Blocks);
        Assert.NotNull(suggestion.Feasibility);
        Assert.Contains("gerçek kayıtlarından", suggestion.ReasonSummary, StringComparison.OrdinalIgnoreCase);

        // 2) Uygulanabilirlik: kapasite kuralı çalışır.
        var report = await smart.EvaluateFeasibilityAsync(day, suggestion.Blocks);
        Assert.Equal(180, report.LimitMinutes);

        // 3) Uygula: bloklar plana düşer (engellenenler düşmez).
        var added = await smart.ApplySuggestionAsync(day, suggestion.Blocks);
        Assert.True(added > 0);
        var weekStart = PlannerService.StartOfWeek(day);
        var week = await plans.LoadWeekAsync(weekStart);
        Assert.Contains(week, b => b.Category == "AI önerisi");

        // 4) Haftalık değerlendirme gerçek kayıtlardan üretilir.
        var review = await smart.BuildWeeklyReviewAsync(weekStart);
        Assert.True(review.PlannedBlocks > 0);
        Assert.False(string.IsNullOrWhiteSpace(review.CompletionLabel));
    }

    // ---------------------------------------------------------- Senaryo E
    [Fact]
    public async Task ScenarioE_BackupRestore_RoundTripRecoversData()
    {
        var entities = _repository;
        await entities.ExecuteAsync(
            "INSERT INTO subjects (id, name, category) VALUES (301, 'Önceki veri', 'school');");

        var backupService = new BackupService(_temp.Context);
        var backupPath = await backupService.CreateBackupAsync();
        Assert.True(File.Exists(backupPath));

        // Veriyi değiştir (sil).
        await entities.ExecuteAsync("DELETE FROM subjects WHERE id = 301;");
        Assert.Empty(await entities.QueryAsync("SELECT id FROM subjects WHERE id = 301;"));

        // Geri yükle: veri geri gelir.
        await backupService.RestoreAsync(backupPath);
        var restored = await entities.QueryAsync(
            "SELECT name FROM subjects WHERE id = 301;");
        Assert.Single(restored);
        Assert.Equal("Önceki veri", restored[0].Text("name"));
        Assert.Equal(DatabaseSchema.CurrentVersion,
            await DatabaseMigrationService.ReadVersionAsync(_temp.Context));
    }
}
