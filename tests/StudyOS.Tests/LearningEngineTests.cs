using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 1 + Faz 3 çekirdek motoru testleri: cevap değerlendirme (sayısal
/// tolerans, metin normalizasyonu), ders oturumu idempotensi, kanıt tabanlı
/// mastery durumları ve gerileme, öneri öncelik zinciri, günlük görevler.
/// Tümü gerçek TempDatabase üzerinde çalışır; sahte veri yoktur.
/// </summary>
public class LearningEngineTests
{
    // ------------------------------------------------------------------
    // AnswerEvaluationService
    // ------------------------------------------------------------------

    [Theory]
    [InlineData("numeric", "0,5", "0.5", AnswerVerdict.Correct)]
    [InlineData("numeric", "1/2", "0,5", AnswerVerdict.Correct)]
    [InlineData("numeric", "3,14", "3.14159", AnswerVerdict.Wrong)]
    [InlineData("auto", "0,5", "1/2", AnswerVerdict.Correct)]
    [InlineData("auto", " 42 ", "42.0", AnswerVerdict.Correct)]
    [InlineData("auto", "Kesir", "kesir", AnswerVerdict.Correct)]
    [InlineData("text", "Ankara", "  ankara  ", AnswerVerdict.Correct)]
    [InlineData("text", "bir iki", "bir   iki", AnswerVerdict.Correct)]
    [InlineData("choice", "B", "b", AnswerVerdict.Correct)]
    [InlineData("choice", "A", "B", AnswerVerdict.Wrong)]
    [InlineData("true_false", "true", "TRUE", AnswerVerdict.Correct)]
    public void Evaluate_NormalizesFormats_BeforeComparing(
        string type, string expected, string given, AnswerVerdict expectedVerdict)
    {
        Assert.Equal(expectedVerdict, AnswerEvaluationService.Evaluate(expected, given, type));
    }

    [Fact]
    public void Evaluate_NumericRespectsCustomTolerance()
    {
        Assert.Equal(
            AnswerVerdict.Correct,
            AnswerEvaluationService.Evaluate("3.14", "3.1416", "numeric", 0.01));
        Assert.Equal(
            AnswerVerdict.Wrong,
            AnswerEvaluationService.Evaluate("3.14", "3.1416", "numeric", 0.0001));
    }

    [Fact]
    public void Evaluate_EmptyExpectedAnswer_ThrowsInsteadOfGuessing()
    {
        // Kural 3.2: beklenen cevap tanımsızsa "yanlış" demek sahte kesinliktir.
        Assert.Throws<InvalidOperationException>(
            () => AnswerEvaluationService.Evaluate("", "42", "numeric"));
        Assert.Throws<InvalidOperationException>(
            () => AnswerEvaluationService.Evaluate("   ", "42", "text"));
    }

    // ------------------------------------------------------------------
    // LessonSessionService
    // ------------------------------------------------------------------

    [Fact]
    public async Task StartSession_IsIdempotent_PerTopic_AndCompletesCleanly()
    {
        using var temp = new TempDatabase();
        var repository = await CreateRepositoryAsync(temp);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new LessonSessionService(repository);

        var first = await service.StartSessionAsync("tyt-mat-01");
        var second = await service.StartSessionAsync("tyt-mat-01");
        Assert.Equal(first, second);

        // Farklı konu ayrı oturum açar.
        var other = await service.StartSessionAsync("tyt-mat-02");
        Assert.NotEqual(first, other);

        await service.AdvanceSessionAsync(first, 5);
        await service.CompleteSessionAsync(first);
        Assert.Null(await service.GetActiveSessionAsync("tyt-mat-01"));

        // Tamamlanan oturum tekrar başlatılabilir.
        var reopened = await service.StartSessionAsync("tyt-mat-01");
        Assert.NotEqual(first, reopened);
    }

    [Fact]
    public async Task AddEvidence_RejectsInvalidTypes_SourcesAndWeights()
    {
        using var temp = new TempDatabase();
        var repository = await CreateRepositoryAsync(temp);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new LessonSessionService(repository);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            service.AddEvidenceAsync("tyt-mat-01", "guess", "quiz"));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            service.AddEvidenceAsync("tyt-mat-01", "correct", "random"));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            service.AddEvidenceAsync("tyt-mat-01", "correct", "quiz", weight: 0));
    }

    [Theory]
    [InlineData(0, MasteryState.NotStarted)]
    [InlineData(1, MasteryState.Familiar)]
    [InlineData(2, MasteryState.Familiar)]
    [InlineData(3, MasteryState.Developing)]
    [InlineData(4, MasteryState.Developing)]
    [InlineData(5, MasteryState.Proficient)]
    [InlineData(6, MasteryState.Proficient)]
    [InlineData(7, MasteryState.Mastered)]
    [InlineData(9, MasteryState.Mastered)]
    public async Task ComputeMastery_MapsEvidenceScoreToState(int correctCount, MasteryState expected)
    {
        using var temp = new TempDatabase();
        var repository = await CreateRepositoryAsync(temp);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new LessonSessionService(repository);

        for (var i = 0; i < correctCount; i++)
        {
            await service.AddEvidenceAsync("tyt-mat-01", "correct", "quiz");
        }

        var result = await service.ComputeMasteryAsync("tyt-mat-01");
        Assert.Equal(expected, result.State);
        Assert.False(string.IsNullOrWhiteSpace(result.Reason));
    }

    [Fact]
    public async Task ComputeMastery_WrongDominantEvidence_IsNeedsReview()
    {
        using var temp = new TempDatabase();
        var repository = await CreateRepositoryAsync(temp);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new LessonSessionService(repository);

        await service.AddEvidenceAsync("tyt-mat-01", "correct", "quiz");
        await service.AddEvidenceAsync("tyt-mat-01", "wrong", "quiz");
        await service.AddEvidenceAsync("tyt-mat-01", "wrong", "exercise");
        await service.AddEvidenceAsync("tyt-mat-01", "wrong", "exercise");

        var result = await service.ComputeMasteryAsync("tyt-mat-01");
        Assert.Equal(MasteryState.NeedsReview, result.State);
    }

    [Fact]
    public async Task ComputeMastery_StaleEvidence_TriggersRegression_OnlyAboveDeveloping()
    {
        using var temp = new TempDatabase();
        var repository = await CreateRepositoryAsync(temp);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new LessonSessionService(repository);

        // 25 gün önce 3 doğru: puan Developing üstü ama kanıt bayat → gerileme.
        await InsertEvidenceAsync(repository, "tyt-mat-01", "correct", daysAgo: 25);
        await InsertEvidenceAsync(repository, "tyt-mat-01", "correct", daysAgo: 25);
        await InsertEvidenceAsync(repository, "tyt-mat-01", "correct", daysAgo: 25);

        var regressed = await service.ComputeMasteryAsync("tyt-mat-01");
        Assert.Equal(MasteryState.NeedsReview, regressed.State);
        Assert.Contains("gündür", regressed.Reason, StringComparison.Ordinal);

        // Puanı Developing altındaki bayat kanıt gerileme üretmez.
        await InsertEvidenceAsync(repository, "tyt-mat-02", "correct", daysAgo: 30);
        await InsertEvidenceAsync(repository, "tyt-mat-02", "wrong", daysAgo: 30);
        var lowScore = await service.ComputeMasteryAsync("tyt-mat-02");
        Assert.Equal(MasteryState.Attempted, lowScore.State);
    }

    [Fact]
    public async Task ComputeMastery_EvidenceOutsideWindow_IsIgnoredInScore()
    {
        using var temp = new TempDatabase();
        var repository = await CreateRepositoryAsync(temp);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new LessonSessionService(repository);

        // 20 gün önce 6 doğru (bayat ama 21 gün içinde → gerileme yok);
        // bugün 1 yanlış → pencere puanı -1 → NeedsReview.
        for (var i = 0; i < 6; i++)
        {
            await InsertEvidenceAsync(repository, "tyt-mat-01", "correct", daysAgo: 20);
        }
        await service.AddEvidenceAsync("tyt-mat-01", "wrong", "quiz");

        var result = await service.ComputeMasteryAsync("tyt-mat-01");
        Assert.Equal(MasteryState.NeedsReview, result.State);
    }

    [Fact]
    public async Task ComputeMastery_UnknownTopic_IsNotStarted()
    {
        using var temp = new TempDatabase();
        var repository = await CreateRepositoryAsync(temp);
        var service = new LessonSessionService(repository);

        var result = await service.ComputeMasteryAsync("hic-var-olmayan-konu");
        Assert.Equal(MasteryState.NotStarted, result.State);
    }

    // ------------------------------------------------------------------
    // RecommendationService
    // ------------------------------------------------------------------

    [Fact]
    public async Task Recommendation_FollowsPriorityChain()
    {
        using var temp = new TempDatabase();
        var repository = await CreateRepositoryAsync(temp);
        await new EducationContentSeedService(repository).SeedAsync();
        var recommendations = new RecommendationService(repository);

        // 4) Önce: hiç başlanmamış ilk konu.
        var fresh = await recommendations.GetRecommendationAsync();
        Assert.NotNull(fresh);
        Assert.Equal("standard", fresh.Style);
        Assert.Equal("Yeni konu; standart bir dersle başlamak uygun.", fresh.Reason);
        var freshTopicKey = fresh.TopicKey;

        // 3b) in_progress konusu öne geçer.
        await repository.ExecuteAsync(
            "INSERT INTO topic_progress (topic_key, status) VALUES ($t, 'in_progress');",
            ("$t", freshTopicKey));
        var inProgress = await recommendations.GetRecommendationAsync();
        Assert.NotNull(inProgress);
        Assert.Equal("Üzerinde çalıştığın konuyu tamamlayıp kanıt biriktirmek en iyi sonraki adım.", inProgress.Reason);

        // 3a) Açık ders oturumu daha da öne geçer.
        var sessions = new LessonSessionService(repository);
        var sessionId = await sessions.StartSessionAsync(freshTopicKey!);
        var withSession = await recommendations.GetRecommendationAsync();
        Assert.NotNull(withSession);
        Assert.Equal("standard", withSession.Style);
        Assert.Contains("Yarım kalmış dersin", withSession.Reason, StringComparison.Ordinal);

        // 2) needs_review konusu onu ezer.
        await repository.ExecuteAsync(
            "INSERT INTO topic_progress (topic_key, status) VALUES ($t, 'needs_review');",
            ("$t", "tyt-mat-01"));
        var needsReview = await recommendations.GetRecommendationAsync();
        Assert.NotNull(needsReview);
        Assert.Equal("Daha önce tekrar gerektiği işaretlenmiş; kısa bir hatırlama dersi uygun.", needsReview.Reason);

        // 1) Vadesi gelen tekrar en yüksek önceliktir.
        await repository.ExecuteAsync(
            """
            INSERT INTO learning_review_items
                (item_key, item_type, topic_key, prompt, error_reason, due_at, is_mastered)
            VALUES ('test-item-1', 'topic', $t, 'Kesir tekrarı', 'Hatırlanamadı',
                    '2024-01-01 00:00:00', 0);
            """,
            ("$t", "tyt-mat-02"));
        var due = await recommendations.GetRecommendationAsync();
        Assert.NotNull(due);
        Assert.Equal("quick", due.Style);
        Assert.Contains("vadesi gelen tekrarın var", due.Reason, StringComparison.Ordinal);

        await sessions.CompleteSessionAsync(sessionId);
    }

    // ------------------------------------------------------------------
    // MissionService
    // ------------------------------------------------------------------

    [Fact]
    public async Task Missions_AreIdempotentAndCompleteAtTarget()
    {
        using var temp = new TempDatabase();
        var repository = await CreateRepositoryAsync(temp);
        await new EducationContentSeedService(repository).SeedAsync();
        var missions = new MissionService(repository);

        await repository.ExecuteAsync(
            """
            INSERT INTO learning_review_items
                (item_key, item_type, topic_key, prompt, error_reason, due_at, is_mastered)
            VALUES ('due-1', 'topic', 'tyt-mat-01', 'Tekrar 1', 'Hatırlanamadı',
                    '2024-01-01 00:00:00', 0);
            """);
        await repository.ExecuteAsync(
            "INSERT INTO topic_progress (topic_key, status) VALUES ('tyt-mat-01', 'needs_review');");

        var firstRun = await missions.EnsureTodayMissionsAsync();
        var secondRun = await missions.EnsureTodayMissionsAsync();
        Assert.Equal(firstRun.Count, secondRun.Count);
        Assert.True(firstRun.Count >= 2, "Tekrar + zayıf konu görevleri üretilmelidir.");

        var reviewMission = firstRun.Single(m => m.MissionType == "review");
        Assert.Equal(1, reviewMission.Target);
        Assert.False(reviewMission.IsDone);

        // Hedefe ulaşınca otomatik 'done' (pozitif pekiştirme); fazlası birikmez.
        Assert.True(await missions.RecordProgressAsync(reviewMission.Id, 1));
        var after = await missions.LoadTodayAsync();
        var completed = after.Single(m => m.Id == reviewMission.Id);
        Assert.True(completed.IsDone);
        Assert.Equal(1, completed.Done);
        Assert.False(await missions.RecordProgressAsync(reviewMission.Id, 1));
    }

    // ------------------------------------------------------------------
    // Yardımcılar
    // ------------------------------------------------------------------

    private static async Task<EntityRepository> CreateRepositoryAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return new EntityRepository(temp.Context);
    }

    private static async Task InsertEvidenceAsync(
        EntityRepository repository, string topicKey, string eventType, int daysAgo)
    {
        var recordedAt = DateTime.UtcNow
            .AddDays(-daysAgo)
            .ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        await repository.ExecuteAsync(
            """
            INSERT INTO mastery_evidence (topic_key, event_type, weight, source, recorded_at)
            VALUES ($t, $e, 1, 'quiz', $r);
            """,
            ("$t", topicKey), ("$e", eventType), ("$r", recordedAt));
    }
}

/// <summary>
/// Faz 2: öğretme geri bildirimi. Deterministik; yanlış cevap açıklamaları
/// kaynak metinleri karşılaştırır, gerekçe uydurmaz (kural 3.2).
/// </summary>
public class TeachingFeedbackTests
{
    [Fact]
    public void ExerciseWrongFeedback_EscalatesWithAttemptCount()
    {
        var first = StudyOS.App.Services.Learning.TeachingFeedbackService
            .BuildExerciseWrongFeedback("17", "15", 1);
        var second = StudyOS.App.Services.Learning.TeachingFeedbackService
            .BuildExerciseWrongFeedback("17", "15", 2);
        var third = StudyOS.App.Services.Learning.TeachingFeedbackService
            .BuildExerciseWrongFeedback("17", "15", 3);

        Assert.Contains("İşlem", first, StringComparison.Ordinal); // sayısal yanlış → işlem yönlendirmesi
        Assert.Contains("İpucuna bakmadan", first, StringComparison.Ordinal);
        Assert.Contains("İpucunu aç", second, StringComparison.Ordinal);
        Assert.Contains("çözümü incelemek", third, StringComparison.Ordinal);
    }

    [Fact]
    public void ExerciseWrongFeedback_NumericAndTextPaths_Differ()
    {
        var numeric = StudyOS.App.Services.Learning.TeachingFeedbackService
            .BuildExerciseWrongFeedback("0,5", "0,25", 1);
        var text = StudyOS.App.Services.Learning.TeachingFeedbackService
            .BuildExerciseWrongFeedback("kesir", "çarpan", 1);

        Assert.Contains("Sayısal", numeric, StringComparison.Ordinal);
        Assert.Contains("kavramla eşleşmedi", text, StringComparison.Ordinal);
    }

    [Fact]
    public void QuizWrongFeedback_ComparesChosenAndCorrectTexts()
    {
        var feedback = StudyOS.App.Services.Learning.TeachingFeedbackService
            .BuildQuizWrongFeedback("B", "Paydaları eşitlemeden topla", "A",
                "Önce ortak payda bul", "Toplamada paydalar eşitlenmelidir.");

        Assert.Contains("(B)", feedback, StringComparison.Ordinal);
        Assert.Contains("Paydaları eşitlemeden topla", feedback, StringComparison.Ordinal);
        Assert.Contains("(A)", feedback, StringComparison.Ordinal);
        Assert.Contains("Önce ortak payda bul", feedback, StringComparison.Ordinal);
        Assert.Contains("Toplamada paydalar eşitlenmelidir.", feedback, StringComparison.Ordinal);
    }

    [Fact]
    public void QuizWrongFeedback_PrefersSpecificChosenOptionExplanation()
    {
        var feedback = StudyOS.App.Services.Learning.TeachingFeedbackService
            .BuildQuizWrongFeedback("B", "Yanlış şık", "A", "Doğru şık",
                "Genel açıklama", "Seçtiğin şıkta ortak payda hatası var.");

        Assert.Contains("Seçtiğin şıkta ortak payda hatası var.", feedback, StringComparison.Ordinal);
        Assert.DoesNotContain("Genel açıklama", feedback, StringComparison.Ordinal);
    }

    [Fact]
    public void QuizWrongFeedback_WithoutSpecificExplanation_KeepsGeneralFallback()
    {
        var feedback = StudyOS.App.Services.Learning.TeachingFeedbackService
            .BuildQuizWrongFeedback("B", "Yanlış şık", "A", "Doğru şık",
                "Genel açıklama", null);

        Assert.Contains("Genel açıklama", feedback, StringComparison.Ordinal);
    }

    [Fact]
    public void QuizWrongFeedback_WithSameText_KeepsSingleComparison()
    {
        var feedback = StudyOS.App.Services.Learning.TeachingFeedbackService
            .BuildQuizWrongFeedback("A", "Aynı metin", "A", "Aynı metin", null);

        Assert.Contains("(A) Aynı metin", feedback, StringComparison.Ordinal);
        Assert.DoesNotContain("doğru cevap", feedback, StringComparison.Ordinal);
        Assert.DoesNotContain("null", feedback, StringComparison.Ordinal);
    }
}