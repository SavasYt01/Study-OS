using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 18 — Gerçek AI öğretmen: bağlam kurma, çok turlu sohbet, oturum
/// kalıcılığı, hibrit değerlendirme, öğrenci hafızası, fallback dürüstlüğü
/// ve v30→v33 eklemeli migration.
///
/// Kurallar: gerçek ağ çağrısı yok (sahte sağlayıcı + sahte HTTP), testler
/// izole TempDatabase üzerindedir, kesin doğruluk/mastery kararları LLM'e
/// devredilmez (quiz deterministik kalır).
/// </summary>
public class Phase18AiTutorTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;

    public Phase18AiTutorTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    private static StudentContext SampleContext() =>
        new(PendingReviews: 3, OpenTasks: 2, UnmasteredCards: 7, ContentTopics: 12,
            WeakTopics: ["Kesirler (tekrar gerekli)"], MistakeReasons: ["İşlem hatası (2)"]);

    /// <summary>Komut dosyası (scripted) yanıt üreten sahte LLM sağlayıcısı.</summary>
    private sealed class FakeChatProvider(string response) : ITutorChatProvider
    {
        public int ChatCalls { get; private set; }
        public string Kind => ExternalTutorProvider.KindName;

        public Task<(bool Available, string Message)> CheckAvailabilityAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult((true, "Sahte yerel model hazır."));

        public Task<string> AnswerAsync(string question, StudentContext context, CancellationToken cancellationToken = default) =>
            Task.FromResult(response);

        public Task<(string Text, string Model)> ChatAsync(
            string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ChatCalls++;
            return Task.FromResult((response, "fake-model-1"));
        }
    }

    /// <summary>Her zaman hata fırlatan sahte sağlayıcı (kopma/timeout senaryosu).</summary>
    private sealed class BrokenChatProvider : ITutorChatProvider
    {
        public string Kind => ExternalTutorProvider.KindName;

        public Task<(bool Available, string Message)> CheckAvailabilityAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult((true, "Yerel model görünüyor ama yanıt yok."));

        public Task<string> AnswerAsync(string question, StudentContext context, CancellationToken cancellationToken = default) =>
            throw new HttpRequestException("bağlantı koptu");

        public Task<(string Text, string Model)> ChatAsync(
            string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
            CancellationToken cancellationToken = default) =>
            throw new HttpRequestException("bağlantı koptu");
    }

    private TutorOrchestrator CreateOrchestrator(AiProviderManager providers) =>
        new(_repository, providers, new StudentContextService(_repository),
            new EducationContentService(_repository), new TeachingSessionService(_repository));

    // ==================================================== 18-B bağlam kurma

    [Fact]
    public void ContextBuilder_KeepsTopicStepAndRecentTurnsWithinBudget()
    {
        var input = new TutorContextInput(
            TutorRequest.ModeChat,
            SampleContext(),
            TopicTitle: "Üslü İfadeler",
            TopicContextText: "Taban ve üs kavramı; tekrarlı çarpım.",
            ActiveStepText: "Alıştırma: 2^3 kaçtır?",
            RecentTurns:
            [
                ChatTurn.User("2^3 nedir?"),
                ChatTurn.Assistant("2'nin üçüncü kuvveti 8'dir.")
            ]);

        var context = TutorContextBuilder.Build(input);

        Assert.Contains("Üslü İfadeler", context);
        Assert.Contains("2^3", context);
        Assert.Contains("Öğrenci: 2^3 nedir?", context);
        Assert.Contains("ÖĞRENCİ DURUMU", context);
        Assert.Contains("Bekleyen tekrar: 3", context);
        Assert.True(context.Length <= TutorContextBuilder.MaxContextChars,
            $"Bağlam bütçesi aşıldı: {context.Length} > {TutorContextBuilder.MaxContextChars}");
    }

    [Fact]
    public void ContextBuilder_TruncatesDeterministically_WhenBudgetExceeded()
    {
        var hugeTopic = string.Join(" ", Enumerable.Repeat("dolgu-metin", 4000));
        var first = TutorContextBuilder.Build(new TutorContextInput(
            TutorRequest.ModeChat, SampleContext(), TopicTitle: hugeTopic));
        var second = TutorContextBuilder.Build(new TutorContextInput(
            TutorRequest.ModeChat, SampleContext(), TopicTitle: hugeTopic));

        Assert.True(first.Length <= TutorContextBuilder.MaxContextChars);
        // Deterministik kırpma: aynı girdi aynı çıktıyı verir.
        Assert.Equal(first, second);
        // Üst öncelikli bölüm (aktif konu) korunur.
        Assert.StartsWith("AKTİF KONU", first);
    }

    [Fact]
    public void ContextBuilder_DoesNotLeakHiddenFields()
    {
        var context = TutorContextBuilder.Build(new TutorContextInput(
            TutorRequest.ModeGuided, SampleContext(),
            TopicTitle: "am/is/are",
            TopicContextText: "Sunum öznesine göre fiil seçimi.",
            StudentGoalNote: "Hedef: A1 seviyesi"));

        // Beyaz alan dışına çıkan hiçbir veri bağlama girmez.
        Assert.DoesNotContain("api", context, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Exception", context);
        Assert.DoesNotContain("stack", context, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Hedef: A1 seviyesi", context);
    }

    [Fact]
    public void PromptBuilder_CarriesTurkishTeacherRulesAndContext()
    {
        var system = TutorPromptBuilder.BuildSystemPrompt("BAĞLAM METNİ", TutorRequest.ModeChat);

        Assert.Contains("öğretmen", system, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("uydurma", system);
        Assert.Contains("deterministik", system);
        Assert.Contains("BAĞLAM METNİ", system);
        Assert.Contains("serbest öğretmen sohbeti", system);
    }

    // ==================================================== 18-A ayrıştırma

    [Theory]
    [InlineData("""{"answer":"Kesirleri eşitle.","followUp":"Şimdi 3/4 + 1/8 yaz.","nextAction":"continue","confidence":"high"}""",
        "Kesirleri eşitle.", "high")]
    [InlineData("""{"explanation":"Önce ortak payda bulunur.","nextAction":"hint","confidence":"LOW"}""",
        "Önce ortak payda bulunur.", "low")]
    public void Parser_ReadsStructuredFields_AndNormalizesConfidence(
        string raw, string expectedAnswer, string expectedConfidence)
    {
        var parsed = TutorResponseParser.TryParse(raw);

        Assert.NotNull(parsed);
        Assert.Equal(expectedAnswer, parsed!.Answer);
        Assert.Equal(expectedConfidence, parsed.ConfidenceLabel);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Sadece düz metin, json değil")]
    [InlineData("{\"answer\":")]  // yarım JSON
    [InlineData("[1,2,3]")]
    public void Parser_ReturnsNull_SoCallerFallsBackToPlainText(string? raw)
    {
        Assert.Null(TutorResponseParser.TryParse(raw));
    }

    // ==================================================== 18-D fallback

    [Fact]
    public async Task AskChatAsync_UsesPreferredOfflineDirectly_WithoutCallingFactory()
    {
        var manager = new AiProviderManager(_ =>
            throw new InvalidOperationException("fabrika çağrılmamalı"));

        var answer = await manager.AskChatAsync(
            OfflineTutorProvider.KindName, "sistem", [ChatTurn.User("tekrar")], SampleContext());

        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.Null(answer.FallbackReason);
    }

    [Fact]
    public async Task AskChatAsync_FallsBackToRuleBased_WithHonestReason_WhenProviderBreaks()
    {
        var fake = new BrokenChatProvider();
        var manager = new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake));

        var answer = await manager.AskChatAsync(
            ExternalTutorProvider.KindName, "sistem", [ChatTurn.User("soru")], SampleContext());

        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.NotNull(answer.FallbackReason);
        Assert.Contains("koptu", answer.FallbackReason);
        // Kural tabanlı yanıt gerçek öğrenciden gelir (uydurma sayı yok).
        Assert.Contains("3 tekrar bekliyor", answer.Answer);
    }

    [Fact]
    public async Task AskChatAsync_PropagatesUserCancellation()
    {
        var fake = new FakeChatProvider("""{"answer":"yanıt"}""");
        var manager = new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake));
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            manager.AskChatAsync(ExternalTutorProvider.KindName, "sistem",
                [ChatTurn.User("soru")], SampleContext(), cts.Token));
    }

    [Fact]
    public async Task AskChatAsync_ReportsModel_AndFallbackReason_OnRetrySuccess()
    {
        var fake = new FakeChatProvider("""{"answer":"İkinci deneme başarılı."}""");
        var manager = new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake));

        var answer = await manager.AskChatAsync(
            ExternalTutorProvider.KindName, "sistem", [ChatTurn.User("soru")], SampleContext());

        Assert.Equal(ExternalTutorProvider.KindName, answer.ProviderKind);
        Assert.Equal("fake-model-1", answer.Model);
        Assert.Null(answer.FallbackReason);
        Assert.Equal(1, fake.ChatCalls);
    }

    // ==================================================== 18-A/G oturum + kayıt

    [Fact]
    public async Task AskAsync_PersistsSessionTurnAndActivity()
    {
        var fake = new FakeChatProvider(
            """{"answer":"Üslü ifadelerde taban üsün kendisidir.","followUp":"5^2 kaç?","nextAction":"continue","confidence":"medium"}""");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));

        var response = await orchestrator.AskAsync(new TutorRequest(
            "üs nedir", TutorRequest.ModeChat, ExternalTutorProvider.KindName, SampleContext()));

        Assert.Equal("Üslü ifadelerde taban üsün kendisidir.", response.Text);
        Assert.Equal("5^2 kaç?", response.FollowUp);
        Assert.Equal(ExternalTutorProvider.KindName, response.ProviderKind);
        Assert.False(response.IsRuleBased);
        Assert.True(response.SessionId > 0);
        Assert.False(string.IsNullOrWhiteSpace(response.ContextSummary));
        Assert.Contains("önceki tur", response.ContextSummary);

        var sessions = await _repository.QueryAsync("SELECT * FROM ai_chat_sessions;");
        Assert.Single(sessions);
        Assert.Equal("active", sessions[0].Text("status"));

        var interactions = await _repository.QueryAsync(
            "SELECT * FROM ai_interactions ORDER BY id;");
        var interaction = Assert.Single(interactions);
        Assert.Equal("üs nedir", interaction.Text("prompt"));
        Assert.Equal(response.ProviderKind, interaction.Text("context_key"));
        Assert.Equal("fake-model-1", interaction.Text("model"));
        Assert.Equal(0, Convert.ToInt32(interaction.Number("turn_index")));
        Assert.Equal(sessions[0].Number("id"), interaction.Number("session_id"));

        var activities = await _repository.QueryAsync(
            "SELECT activity_type, detail FROM learning_activities WHERE source = 'ai';");
        Assert.Contains(activities, a => a.Text("activity_type") == "ai_answer");
    }

    [Fact]
    public async Task AskAsync_KeepsConversationMemory_AcrossTurns_InOrder()
    {
        var fake = new FakeChatProvider("""{"answer":"Anladım, devam edelim."}""");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));

        var first = await orchestrator.AskAsync(new TutorRequest(
            "birinci soru", TutorRequest.ModeChat, ExternalTutorProvider.KindName, SampleContext()));
        var second = await orchestrator.AskAsync(new TutorRequest(
            "ikinci soru", TutorRequest.ModeChat, ExternalTutorProvider.KindName,
            SampleContext(), SessionId: first.SessionId));

        Assert.Equal(first.SessionId, second.SessionId);

        var turns = await orchestrator.GetRecentTurnsAsync(first.SessionId, take: 10);
        Assert.Equal(4, turns.Count);
        Assert.Equal(("user", "birinci soru"), (turns[0].Role, turns[0].Content));
        Assert.Equal(("assistant", "Anladım, devam edelim."), (turns[1].Role, turns[1].Content));
        Assert.Equal(("user", "ikinci soru"), (turns[2].Role, turns[2].Content));

        var indices = await _repository.QueryAsync(
            "SELECT turn_index FROM ai_interactions ORDER BY id;");
        Assert.Equal([0, 1], indices.Select(r => Convert.ToInt32(r.Number("turn_index"))).ToArray());
    }

    [Fact]
    public async Task NewSession_IsCreated_AfterEndingPrevious_One()
    {
        var fake = new FakeChatProvider("""{"answer":"merhaba"}""");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));

        var first = await orchestrator.AskAsync(new TutorRequest(
            "merhaba", TutorRequest.ModeChat, OfflineTutorProvider.KindName, SampleContext()));
        await orchestrator.EndSessionAsync(first.SessionId);
        var second = await orchestrator.AskAsync(new TutorRequest(
            "yeni sohbet", TutorRequest.ModeChat, OfflineTutorProvider.KindName, SampleContext()));

        Assert.NotEqual(first.SessionId, second.SessionId);

        var sessions = await _repository.QueryAsync(
            "SELECT status FROM ai_chat_sessions ORDER BY id;");
        Assert.Equal(2, sessions.Count);
        Assert.Equal("ended", sessions[0].Text("status"));
        Assert.Equal("active", sessions[1].Text("status"));
    }

    [Fact]
    public async Task OfflineAnswer_IsHonestlyLabeled_AsRuleBased()
    {
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => throw new InvalidOperationException("LLM kullanılmamalı")));

        var response = await orchestrator.AskAsync(new TutorRequest(
            "tekrar ne yapmalıyım", TutorRequest.ModeChat, OfflineTutorProvider.KindName, SampleContext()));

        Assert.Equal(OfflineTutorProvider.KindName, response.ProviderKind);
        Assert.True(response.IsRuleBased);
        Assert.Contains("Çevrimdışı kural tabanlı", response.ProviderLabel);
        Assert.Contains("3 açık kayıt", response.Text);
        // Üretim etiketi açıkça LLM olmadığını söyler.
        Assert.DoesNotContain("[Yerel AI]", response.ProviderLabel);
        Assert.DoesNotContain("[Harici AI]", response.ProviderLabel);
    }

    // ==================================================== 18-E hibrit ders

    [Fact]
    public async Task EnrichStepAsync_RewritesConceptStep_WithLlmAndLabel()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var fake = new FakeChatProvider("Taban, kendisiyle tekrar tekrar çarpılan sayıdır.");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));
        var step = new TeachingStep(0, TeachingContextBuilder.KindConcept,
            TeachingContextBuilder.Label(TeachingContextBuilder.KindConcept),
            "Taban: tekrarlı çarpımdaki sayı.", "Anladın mı?", null, null, [], null);

        var enrichment = await orchestrator.EnrichStepAsync(topicKey, step, ExternalTutorProvider.KindName);

        Assert.NotNull(enrichment);
        Assert.Equal("Taban, kendisiyle tekrar tekrar çarpılan sayıdır.", enrichment!.Text);
        Assert.Equal(ExternalTutorProvider.KindName, enrichment.ProviderKind);
        Assert.Equal("fake-model-1", enrichment.Model);
        Assert.Equal(1, fake.ChatCalls);
    }

    [Fact]
    public async Task EnrichStepAsync_NeverRuns_OnQuizStep_OrInOfflineMode()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var fake = new FakeChatProvider("yanıt");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));
        var quizStep = new TeachingStep(3, TeachingContextBuilder.KindQuiz,
            TeachingContextBuilder.Label(TeachingContextBuilder.KindQuiz),
            "Test sorusu", "Şık seç", "A", null, ["A", "B", "C", "D"], 1);
        var conceptStep = new TeachingStep(0, TeachingContextBuilder.KindConcept,
            TeachingContextBuilder.Label(TeachingContextBuilder.KindConcept),
            "içerik", "devam", null, null, [], null);

        Assert.Null(await orchestrator.EnrichStepAsync(topicKey, quizStep, ExternalTutorProvider.KindName));
        Assert.Null(await orchestrator.EnrichStepAsync(topicKey, conceptStep, OfflineTutorProvider.KindName));
        Assert.Equal(0, fake.ChatCalls);
    }

    [Fact]
    public async Task ReviewAnswerAsync_QuizStep_NeverCallsLlm_DeterministicDecisionStands()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var fake = new FakeChatProvider("""{"explanation":"olmaz"}""");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));
        var quizStep = new TeachingStep(3, TeachingContextBuilder.KindQuiz,
            TeachingContextBuilder.Label(TeachingContextBuilder.KindQuiz),
            "Test sorusu", "Şık seç", "A", null, ["A", "B", "C", "D"], 1);

        var review = await orchestrator.ReviewAnswerAsync(
            topicKey, quizStep, "B", new TeachingEvaluation(false, 0, "Yanlış.", "şık hatası"),
            ExternalTutorProvider.KindName);

        Assert.Null(review);
        Assert.Equal(0, fake.ChatCalls);
    }

    [Fact]
    public async Task ReviewAnswerAsync_ExerciseStep_AddsCoaching_WithoutTouchingVerdict()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var fake = new FakeChatProvider(
            """{"explanation":"Ortak payda bulunmadan toplanamaz; 4 ve 8'in ortak katı 8'dir.","followUp":"8 paydalı hâlini yaz.","nextAction":"retry","confidence":"medium"}""");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));
        var exercise = new TeachingStep(2, TeachingContextBuilder.KindExercise,
            TeachingContextBuilder.Label(TeachingContextBuilder.KindExercise),
            "Topla", "1/4 + 1/8", "3/8", null, [], null);
        var deterministic = new TeachingEvaluation(false, 0, "Yanlış.", "payda hatası");

        var review = await orchestrator.ReviewAnswerAsync(
            topicKey, exercise, "1/2", deterministic, ExternalTutorProvider.KindName);

        Assert.NotNull(review);
        Assert.Contains("ortak kat", review!.Explanation);
        Assert.Equal("retry", review.NextAction);
        Assert.Equal("medium", review.ConfidenceLabel);
        Assert.Equal("8 paydalı hâlini yaz.", review.FollowUp);
        // Karar deterministik kayıtta aynen kalır: LLM koçluğu mastery kanıtı yazmaz.
        var evidence = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM mastery_evidence;");
        Assert.Equal(0, Convert.ToInt32(evidence[0].Number("n")));
    }

    [Fact]
    public async Task ReviewAnswerAsync_WhenModelIsUncertain_ReturnsLowConfidenceCoaching()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var fake = new FakeChatProvider(
            """{"explanation":"Cevabı tam anlayamadım; ifadeni adım adım yazar mısın?","nextAction":"hint","confidence":"low"}""");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));
        var exercise = new TeachingStep(2, TeachingContextBuilder.KindExercise,
            TeachingContextBuilder.Label(TeachingContextBuilder.KindExercise),
            "Topla", "1/4 + 1/8", "3/8", null, [], null);

        var review = await orchestrator.ReviewAnswerAsync(
            topicKey, exercise, "bilmiyorum",
            new TeachingEvaluation(null, null, "Cevap verilmedi.", "Cevap verilmedi"),
            ExternalTutorProvider.KindName);

        Assert.NotNull(review);
        Assert.Equal("low", review!.ConfidenceLabel);
        Assert.Equal("hint", review.NextAction);
    }

    [Fact]
    public async Task ReviewAnswerAsync_WhenModelEmitsGarbage_KeepsDeterministicFeedback()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var fake = new FakeChatProvider("bu bir json değil, sadece düz metin");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));
        var exercise = new TeachingStep(2, TeachingContextBuilder.KindExercise,
            TeachingContextBuilder.Label(TeachingContextBuilder.KindExercise),
            "Topla", "1/4 + 1/8", "3/8", null, [], null);

        var review = await orchestrator.ReviewAnswerAsync(
            topicKey, exercise, "1/2", new TeachingEvaluation(false, 0, "Yanlış.", "hata"),
            ExternalTutorProvider.KindName);

        // Bozuk JSON: koçluk yok, deterministik geri bildirim korunur.
        Assert.Null(review);
    }

    [Fact]
    public async Task GuidedTeaching_EvaluationRows_CarryDeterministicSourceAndActions()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var service = new TeachingSessionService(_repository);
        var (state, step) = await service.StartAsync(topicKey);

        var guard = 0;
        while (step is { ExpectsAnswer: false } && guard++ < 20)
        {
            var advanced = await service.AdvanceAsync(state.Id);
            state = advanced.State;
            step = advanced.NextStep;
        }

        Assert.NotNull(step);
        var result = await service.SubmitAnswerAsync(state.Id, step!.Expected!);
        Assert.True(result.IsCorrect);

        var evaluation = Assert.Single(await _repository.QueryAsync(
            """
            SELECT e.answer_text, e.expected_text, e.evaluation_source, e.next_action, e.confidence_label
            FROM teaching_evaluations e
            JOIN teaching_turns t ON t.id = e.turn_id
            WHERE t.session_id = $id;
            """,
            ("$id", state.Id)));

        Assert.Equal(step.Expected, evaluation.Text("expected_text"));
        Assert.Equal(step.Expected, evaluation.Text("answer_text"));
        Assert.StartsWith("rule", evaluation.Text("evaluation_source"));
        Assert.Equal("advance", evaluation.Text("next_action"));
        Assert.Equal("high", evaluation.Text("confidence_label"));
    }

    // ==================================================== 18-C hafıza

    [Fact]
    public async Task MemoryNote_RequiresSource_ForEventBasedNotes()
    {
        var memory = new StudentMemoryService(_repository);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            memory.AddAsync("kaynaksız not", "mistake", "tyt-mat-01", StudentMemoryService.SourceEvaluation));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            memory.AddAsync("geçersiz tür", "uydurma", null, StudentMemoryService.SourceUser));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            memory.AddAsync("  ", "fact", null, StudentMemoryService.SourceUser));

        Assert.Empty(await memory.GetAsync());
    }

    [Fact]
    public async Task MemoryNote_UserNote_CanBeAddedFilteredAndDeleted()
    {
        var memory = new StudentMemoryService(_repository);

        var first = await memory.AddAsync(
            "C# sınıfında takılıyorum", "fact", "sw-oop-01", StudentMemoryService.SourceUser);
        await memory.AddAsync(
            "am/is/are karıştırıyorum", "mistake", "en-a1-01", StudentMemoryService.SourceUser);

        var all = await memory.GetAsync();
        Assert.Equal(2, all.Count);

        var filtered = await memory.GetAsync(topicKey: "sw-oop-01");
        var note = Assert.Single(filtered);
        Assert.Equal(first, note.Id);
        Assert.Equal("C# sınıfında takılıyorum", note.Text);
        Assert.Equal(StudentMemoryService.SourceUser, note.SourceType);

        Assert.True(await memory.DeleteAsync(first));
        Assert.False(await memory.DeleteAsync(first));
        Assert.Single(await memory.GetAsync());
    }

    [Fact]
    public async Task MemoryNote_EventSource_StoresReference_AndAppearsInContext()
    {
        var memory = new StudentMemoryService(_repository);

        var noteId = await memory.AddAsync(
            "Yanılgı: payda hatası", "mistake", "tyt-mat-01",
            StudentMemoryService.SourceEvaluation, sourceRef: "evaluation:42");

        var notes = await memory.GetAsync(topicKey: "tyt-mat-01");
        var note = Assert.Single(notes);
        Assert.Equal(noteId, note.Id);
        Assert.Equal("evaluation:42", note.SourceRef);

        // Hafıza notu bağlam builder'a girer (konu-bazlı hafıza görünür).
        var context = TutorContextBuilder.Build(new TutorContextInput(
            TutorRequest.ModeChat, SampleContext(),
            StudentGoalNote: note.Text));
        Assert.Contains("payda hatası", context);
    }

    // ==================================================== 18-F migration

    [Fact]
    public async Task Version30Database_UpgradesToCurrent_AdditiveWithoutDataLoss()
    {
        using var temp = new TempDatabase();
        await CreateVersion30DatabaseAsync(temp.DatabasePath);
        await SeedVersion30DataAsync(temp.DatabasePath);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion,
            await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        var repo = new EntityRepository(temp.Context);

        // Yeni tablolar.
        foreach (var table in DatabaseSchema.Version31Tables.Concat(DatabaseSchema.Version32Tables))
        {
            var rows = await repo.QueryAsync(
                "SELECT COUNT(*) AS n FROM sqlite_master WHERE type='table' AND name = $t;",
                ("$t", table));
            Assert.Equal(1, Convert.ToInt32(rows[0].Number("n")));
        }

        // Eski sohbet verisi korunur ve yeni kolonlar varsayılanlı gelir.
        var legacy = Assert.Single(await repo.QueryAsync(
            "SELECT prompt, response, session_id, turn_index, model FROM ai_interactions;"));
        Assert.Equal("eski soru", legacy.Text("prompt"));
        Assert.Equal("eski yanıt", legacy.Text("response"));
        Assert.Null(legacy.Text("session_id"));
        Assert.Null(legacy.Text("model"));

        // Eski değerlendirme satırı korunur; yeni kolonlar nullable.
        var evaluation = Assert.Single(await repo.QueryAsync(
            "SELECT feedback, answer_text, evaluation_source FROM teaching_evaluations;"));
        Assert.Equal("eski geri bildirim", evaluation.Text("feedback"));
        Assert.Null(evaluation.Text("answer_text"));
        Assert.Null(evaluation.Text("evaluation_source"));

        // Eski konu satırı korunur; öğretmen kolonları boş varsayılanla gelir.
        var topic = Assert.Single(await repo.QueryAsync(
            "SELECT title, teacher_intro, mastery_goal FROM content_topics WHERE stable_key = 'v30-konu';"));
        Assert.Equal("Eski Konu", topic.Text("title"));
        Assert.Equal(string.Empty, topic.Text("teacher_intro"));
        Assert.Equal(string.Empty, topic.Text("mastery_goal"));

        // Yeni indeksler.
        foreach (var index in new[] { "ix_ai_chat_sessions_status", "ix_ai_interactions_session", "ix_student_memory_notes_topic" })
        {
            var rows = await repo.QueryAsync(
                "SELECT COUNT(*) AS n FROM sqlite_master WHERE type='index' AND name = $i;",
                ("$i", index));
            Assert.Equal(1, Convert.ToInt32(rows[0].Number("n")));
        }
    }

    // ==================================================== golden senaryolar

    [Fact]
    public async Task Golden_ProviderCutOff_FallsBackHonestly_AndChatSurvives()
    {
        var fake = new BrokenChatProvider();
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));

        var response = await orchestrator.AskAsync(new TutorRequest(
            "planımı gözden geçir", TutorRequest.ModeChat, ExternalTutorProvider.KindName, SampleContext()));

        Assert.Equal(OfflineTutorProvider.KindName, response.ProviderKind);
        Assert.NotNull(response.FallbackReason);
        Assert.False(string.IsNullOrWhiteSpace(response.Text));
        // Oturum ve kayıt bozulmadan devam eder.
        Assert.True(response.SessionId > 0);
        var interactions = await _repository.QueryAsync("SELECT COUNT(*) AS n FROM ai_interactions;");
        Assert.Equal(1, Convert.ToInt32(interactions[0].Number("n")));
    }

    [Fact]
    public async Task Golden_HistoryGrowth_KeepsLatestTurns_AndRespectsBudget()
    {
        var fake = new FakeChatProvider("""{"answer":"tamam"}""");
        var orchestrator = CreateOrchestrator(
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));
        var first = await orchestrator.AskAsync(new TutorRequest(
            "ilk mesaj", TutorRequest.ModeChat, OfflineTutorProvider.KindName, SampleContext()));

        // 100+ tur üret.
        for (var i = 0; i < 110; i++)
        {
            await orchestrator.AskAsync(new TutorRequest(
                $"mesaj {i}", TutorRequest.ModeChat, OfflineTutorProvider.KindName,
                SampleContext(), SessionId: first.SessionId));
        }

        var turns = await orchestrator.GetRecentTurnsAsync(first.SessionId, take: 100);
        Assert.True(turns.Count <= TutorContextBuilder.MaxRecentTurns * 2);
        Assert.Equal("mesaj 109", turns[^2].Content);

        var context = TutorContextBuilder.Build(new TutorContextInput(
            TutorRequest.ModeChat, SampleContext(), RecentTurns: turns));
        Assert.True(context.Length <= TutorContextBuilder.MaxContextChars);
        Assert.Contains("mesaj 109", context);
    }

    // ==================================================== yardımcılar

    private async Task<(string TopicKey, TopicDetail Detail)> FindTopicWithPracticeAsync()
    {
        await new EducationContentSeedService(_repository).SeedAsync();
        var content = new EducationContentService(_repository);
        var topics = await new TeachingSessionService(_repository).GetTopicsAsync();
        foreach (var topic in topics)
        {
            var detail = await content.GetTopicAsync(topic.Key);
            if (detail is { Exercises.Count: > 0 })
            {
                return (topic.Key, detail);
            }
        }

        throw new InvalidOperationException("Alıştırması olan konu bulunamadı.");
    }

    /// <summary>Faz 30 şemasını (v1→v30) sırayla çalıştırarak eski DB kurar.</summary>
    private static async Task CreateVersion30DatabaseAsync(string path)
    {
        var context = new DatabaseContext(path);
        await using var connection = await context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = string.Join("\n", ScriptsUpTo(DatabaseSchema.Version30));
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// DatabaseSchema içindeki VersionNScript sabitlerini numarik sırayla toplar
    /// (Version6BackfillScript ilgili sürümün hemen ardına eklenir).
    /// </summary>
    private static IEnumerable<string> ScriptsUpTo(int maxVersion)
    {
        yield return DatabaseSchema.Version1Script;
        yield return DatabaseSchema.SchemaVersionTableScript;

        var scriptFields = typeof(DatabaseSchema)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(f => f.FieldType == typeof(string) &&
                        f.Name.StartsWith("Version", StringComparison.Ordinal) &&
                        f.Name.EndsWith("Script", StringComparison.Ordinal))
            .Select(f =>
            {
                var digits = new string(f.Name.SkipWhile(c => !char.IsDigit(c))
                    .TakeWhile(char.IsDigit).ToArray());
                return (Version: int.Parse(digits, System.Globalization.CultureInfo.InvariantCulture),
                    Name: f.Name, Value: (string)f.GetValue(null)!);
            })
            .Where(f => f.Version >= 2 && f.Version <= maxVersion)
            .OrderBy(f => f.Version)
            .ThenBy(f => f.Name == $"Version{f.Version}Script" ? 0 : 1);

        foreach (var script in scriptFields)
        {
            yield return script.Value;
        }
    }

    private static async Task SeedVersion30DataAsync(string path)
    {
        var context = new DatabaseContext(path);
        await using var connection = await context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO schema_version (version) VALUES (30);
            INSERT INTO content_tracks (stable_key, title) VALUES ('v30-track', 'V30 Dersi');
            INSERT INTO content_topics (stable_key, track_key, title) VALUES ('v30-konu', 'v30-track', 'Eski Konu');
            INSERT INTO ai_interactions (prompt, response, context_key) VALUES ('eski soru', 'eski yanıt', 'offline');
            INSERT INTO teaching_sessions (session_key, topic_key, mode, difficulty, status, step, total_steps, report)
            VALUES ('v30-session', 'v30-konu', 'guided', 'standard', 'completed', 3, 3, 'Ders raporu');
            INSERT INTO teaching_turns (session_id, turn_index, role, content, step_kind)
            VALUES (1, 0, 'student', 'eski cevap', 'exercise');
            INSERT INTO teaching_evaluations (turn_id, is_correct, score, feedback, misconception, created_at)
            VALUES (1, 1, 1, 'eski geri bildirim', NULL, '2025-01-01 00:00:00');
            """;
        await command.ExecuteNonQueryAsync();
    }
}
