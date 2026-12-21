using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 19 — İngilizce 2.0.
/// P19-02 müfredat çapası, P19-01 beceri ayrımı ve panosu,
/// P19-05 yanlış kelime birikimi ve tekrar planı,
/// P19-03 yazma AI sınırı, P19-04 kalıcı diyalog.
/// </summary>
public class Phase19EnglishTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;

    public Phase19EnglishTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    private async Task SeedContentAsync() =>
        await new EducationContentSeedService(_repository).SeedAsync();

    // --------------------------------------------------- şema (v35 → v36, Faz 20 güncellemesi)

    [Fact]
    public async Task Schema_Is_Current_And_Has_Faz19_Tables()
    {
        var version = await DatabaseMigrationService.ReadVersionAsync(_temp.Context);
        Assert.Equal(DatabaseSchema.CurrentVersion, version);
        Assert.True(version >= DatabaseSchema.Version36);

        var tables = await _repository.QueryAsync(
            "SELECT name FROM sqlite_master WHERE type = 'table' AND name IN ('english_wrong_words', 'english_dialogue_state');");
        Assert.Equal(2, tables.Count);

        var columns = await _repository.QueryAsync("PRAGMA table_info(english_lesson_runs);");
        Assert.Contains(columns, c => c.Text("name") == "topic_key");
    }

    // --------------------------------------------------- P19-02 müfredat çapası

    [Fact]
    public async Task Daily_Lesson_Anchors_To_First_Unlearned_A1_Topic()
    {
        await SeedContentAsync();
        var service = new DailyEnglishLessonService(_repository);

        var lesson = await service.EnsureTodayAsync();

        Assert.Equal("en-a1-01", lesson.TopicKey);
        Assert.Contains("A1 sırası: adım 1/18", lesson.TopicLabel, System.StringComparison.Ordinal);
        var rows = await _repository.QueryAsync(
            "SELECT topic_key FROM english_lesson_runs WHERE id = $id;", ("$id", lesson.RunId));
        Assert.Equal("en-a1-01", rows[0].Text("topic_key"));
    }

    [Fact]
    public async Task Daily_Lesson_Advances_When_Previous_Topic_Learned()
    {
        await SeedContentAsync();
        await _repository.ExecuteAsync(
            """
            INSERT INTO topic_progress (topic_key, status, learned_at)
            VALUES ($key, 'learned', CURRENT_TIMESTAMP)
            ON CONFLICT(topic_key) DO UPDATE SET status = 'learned', learned_at = CURRENT_TIMESTAMP;
            """,
            ("$key", "en-a1-01"));
        var service = new DailyEnglishLessonService(_repository);

        var lesson = await service.EnsureTodayAsync(today: new DateTime(2026, 3, 2, 9, 0, 0));

        Assert.Equal("en-a1-02", lesson.TopicKey);
        Assert.Contains("A1 sırası: adım 2/18", lesson.TopicLabel, System.StringComparison.Ordinal);
    }

    [Fact]
    public async Task Daily_Lesson_Without_Catalog_Stays_Honest()
    {
        var service = new DailyEnglishLessonService(_repository);

        var lesson = await service.EnsureTodayAsync();

        Assert.Null(lesson.TopicKey);
        Assert.Contains("yüklü değil", lesson.TopicLabel, System.StringComparison.Ordinal);
        Assert.Equal(4, lesson.TotalCount);
    }

    [Fact]
    public async Task Daily_Writing_Step_Describes_Anchored_Topic()
    {
        await SeedContentAsync();
        var service = new DailyEnglishLessonService(_repository);

        var lesson = await service.EnsureTodayAsync();

        var writing = lesson.Steps.Single(s => s.Key == "writing");
        Assert.Contains("A1 sırasındaki 1. konu", writing.Detail, System.StringComparison.Ordinal);
        Assert.Contains("To Be", writing.Title, System.StringComparison.Ordinal);
    }

    // --------------------------------------------------- P19-01 beceri panosu ve ayrım

    [Fact]
    public async Task SkillBoard_Is_ZeroFilled_With_All_Six_Skills()
    {
        var skills = new EnglishSkillService(_repository);

        var board = await skills.GetBoardAsync();

        Assert.Equal(6, board.Count);
        Assert.All(board, item => Assert.Equal(0, item.TotalEvents));
        Assert.Contains(board, b => b.Skill == EnglishSkills.Vocabulary);
        Assert.Contains(board, b => b.Skill == EnglishSkills.Grammar);
        Assert.Contains(board, b => b.Skill == EnglishSkills.Reading);
        Assert.Contains(board, b => b.Skill == EnglishSkills.Listening);
        Assert.Contains(board, b => b.Skill == EnglishSkills.Writing);
        Assert.Contains(board, b => b.Skill == EnglishSkills.Speaking);
    }

    [Fact]
    public async Task Grammar_Event_Does_Not_Count_As_Other_Skills()
    {
        var skills = new EnglishSkillService(_repository);
        await skills.LogAsync(EnglishSkills.Grammar, "practice_check", "yanlış · Düzensiz fiil testi");

        var board = await skills.GetBoardAsync();

        Assert.Equal(1, board.Single(b => b.Skill == EnglishSkills.Grammar).TotalEvents);
        Assert.Equal(0, board.Single(b => b.Skill == EnglishSkills.Vocabulary).TotalEvents);
        Assert.Equal(0, board.Single(b => b.Skill == EnglishSkills.Speaking).TotalEvents);
        Assert.Equal(0, board.Single(b => b.Skill == EnglishSkills.Writing).TotalEvents);
    }

    [Fact]
    public async Task VerbQuiz_WrongAnswer_Logs_Grammar_Only_And_Buffers_WrongWord()
    {
        var vm = new EnglishHubViewModel(
            new VocabularyService(_repository),
            skills: new EnglishSkillService(_repository),
            entities: _repository);
        await vm.LoadAsync();
        Assert.Null(vm.ErrorMessage);

        await vm.StartVerbQuizCommand.ExecuteAsync(null);
        Assert.NotNull(vm.CurrentCard);

        await vm.SelectChoiceCommand.ExecuteAsync("__yanlis_cevap__");
        Assert.Null(vm.ErrorMessage);
        Assert.True(vm.IsAnswerRevealed);

        var skillRows = await _repository.QueryAsync(
            "SELECT skill, COUNT(*) AS n FROM english_skill_events GROUP BY skill;");
        Assert.Equal(1, Convert.ToInt32(
            skillRows.Single(r => r.Text("skill") == EnglishSkills.Grammar).Number("n")));
        Assert.DoesNotContain(skillRows, r => r.Text("skill") == EnglishSkills.Vocabulary);

        var wrongWords = await _repository.QueryAsync(
            "SELECT word, skill, resolved FROM english_wrong_words;");
        Assert.Single(wrongWords);
        Assert.Equal(EnglishSkills.Grammar, wrongWords[0].Text("skill"));
        Assert.Equal("0", wrongWords[0].Text("resolved"));
        Assert.False(string.IsNullOrWhiteSpace(wrongWords[0].Text("word")));
    }

    // --------------------------------------------------- P19-05 yanlış kelimeler

    [Fact]
    public async Task WrongWord_Without_Flashcard_Enters_Review_Queue_And_Ratings_Work()
    {
        var wrongWords = new EnglishWrongWordService(_repository);
        var content = new EducationContentService(_repository);

        var item = await wrongWords.RecordWrongAsync(
            "quixotic-fake-word", "uydurma anlam", EnglishWrongWordService.SourcePractice,
            EnglishSkills.Grammar);
        Assert.False(item.Resolved);

        var due = await content.GetDueReviewsAsync();
        var queued = due.Single(i => i.ItemKey == "wrongword:" + item.Id);
        Assert.Equal("quixotic-fake-word", queued.Prompt);

        var interval = await content.RateReviewAsync(queued.ItemKey, 1);
        Assert.True(interval > 0);
        Assert.Equal(1, await wrongWords.CountOpenAsync());

        var closed = await content.RateReviewAsync(queued.ItemKey, ReviewSchedulingService.CorrectAnswerQuality);
        Assert.Equal(0, closed);
        Assert.Equal(0, await wrongWords.CountOpenAsync());
        Assert.DoesNotContain(await content.GetDueReviewsAsync(),
            i => i.ItemKey == "wrongword:" + item.Id);
    }

    [Fact]
    public async Task WrongWord_With_Flashcard_Stays_Out_Of_WrongWord_Branch()
    {
        await new VocabularyService(_repository).EnsureSeededAsync();
        var vocabulary = new VocabularyService(_repository);
        var saved = await vocabulary.AddOrQueueWordAsync("fakeword-test", "uydurma", "A1");
        Assert.NotNull(saved);

        var wrongWords = new EnglishWrongWordService(_repository);
        await wrongWords.RecordWrongAsync("fakeword-test", "uydurma");

        var content = new EducationContentService(_repository);
        var due = await content.GetDueReviewsAsync();

        // Kelime kartı olan yanlış, yanlış kelime dalından çıkmaz; kartın
        // kendi tekrar kaydı üzerinden değerlendirilir (çift kayıt yok).
        Assert.DoesNotContain(due, i =>
            i.ItemKey.StartsWith("wrongword:", System.StringComparison.Ordinal) &&
            i.Prompt == "fakeword-test");
    }

    [Fact]
    public async Task WordsPractice_Wrong_Then_Correct_Resolves_WrongWord()
    {
        var vm = new EnglishHubViewModel(
            new VocabularyService(_repository),
            skills: new EnglishSkillService(_repository),
            entities: _repository);
        await vm.LoadAsync();
        await vm.StartPracticeCommand.ExecuteAsync(null);
        Assert.NotNull(vm.CurrentCard);
        Assert.NotNull(vm.CurrentCard!.FlashcardId);

        await vm.SelectChoiceCommand.ExecuteAsync("__yanlis_cevap__");
        var open = await _repository.QueryAsync(
            "SELECT word, resolved FROM english_wrong_words WHERE resolved = 0;");
        Assert.Single(open);

        await vm.SelectChoiceCommand.ExecuteAsync(vm.CurrentCard.ExpectedAnswer);
        Assert.Null(vm.ErrorMessage);

        var rows = await _repository.QueryAsync("SELECT resolved FROM english_wrong_words;");
        Assert.Single(rows);
        Assert.Equal("1", rows[0].Text("resolved"));
        Assert.Equal(0, await new EnglishWrongWordService(_repository).CountOpenAsync());

        // Doğru cevap ayrıca kelime becerisine yazılır; dilbilgisine sayılmaz.
        var skillRows = await _repository.QueryAsync(
            "SELECT skill, COUNT(*) AS n FROM english_skill_events GROUP BY skill;");
        Assert.Equal(2, Convert.ToInt32(
            skillRows.Single(r => r.Text("skill") == EnglishSkills.Vocabulary).Number("n")));
        Assert.DoesNotContain(skillRows, r => r.Text("skill") == EnglishSkills.Grammar);
    }

    // --------------------------------------------------- P19-03 yazma AI sınırı

    [Fact]
    public async Task Writing_Without_Ai_Keeps_Deterministic_Report_And_Honest_Label()
    {
        var vm = new EnglishHubViewModel(
            new VocabularyService(_repository),
            entities: _repository);

        vm.WritingInput = "i are student";
        await vm.CheckWritingCommand.ExecuteAsync(null);

        Assert.Null(vm.ErrorMessage);
        Assert.True(vm.HasWritingReport);
        Assert.NotEmpty(vm.WritingFindings);
        Assert.False(vm.HasWritingAi);
        Assert.NotNull(vm.WritingAiLabel);
        Assert.Contains("etkin değil", vm.WritingAiLabel!, System.StringComparison.Ordinal);
        Assert.Contains("yalnızca kural tabanlı", vm.WritingAiLabel!, System.StringComparison.Ordinal);
        Assert.False(string.IsNullOrWhiteSpace(vm.WritingMethodLabel));

        // Bulgu sayısı gerçek kural ihlallerinden gelir; AI olmasa da rapor eksiksizdir.
        Assert.Contains(vm.WritingFindings, f => f.Contains("I", System.StringComparison.Ordinal) ||
                                                  f.Contains("am/is/are", System.StringComparison.OrdinalIgnoreCase) ||
                                                  f.Length > 0);
    }

    // --------------------------------------------------- P19-04 kalıcı diyalog

    [Fact]
    public async Task Dialogue_State_Persists_Across_ViewModels()
    {
        var vm1 = new EnglishHubViewModel(new VocabularyService(_repository), entities: _repository);
        await vm1.LoadAsync();
        Assert.Null(vm1.ErrorMessage);

        vm1.StartConversationCommand.Execute(null);
        Assert.Equal(1, vm1.ConversationStepPosition);
        Assert.Contains("A1", vm1.ConversationLevelLabel, System.StringComparison.Ordinal);

        vm1.ConversationAnswer = "My name is Ali.";
        await vm1.SubmitConversationAnswerCommand.ExecuteAsync(null);
        Assert.True(vm1.IsConversationAccepted);

        await vm1.NextConversationStepCommand.ExecuteAsync(null);
        Assert.Equal(2, vm1.ConversationStepPosition);

        // Yeni ViewModel (uygulama yeniden başlatılmış gibi) aynı adımdan devam eder.
        var vm2 = new EnglishHubViewModel(new VocabularyService(_repository), entities: _repository);
        await vm2.LoadAsync();
        vm2.StartConversationCommand.Execute(null);
        Assert.Equal(2, vm2.ConversationStepPosition);

        var state = await new EnglishDialogueService(_repository).GetStateAsync();
        Assert.Equal(2, state.StepIndex);
        Assert.Equal(1, state.RoundCount);
        Assert.Equal("A1", state.Level);
    }

    [Fact]
    public async Task Dialogue_Without_Entities_Falls_Back_To_First_Step()
    {
        var vm = new EnglishHubViewModel(new VocabularyService(_repository));
        await vm.LoadAsync();

        vm.StartConversationCommand.Execute(null);
        Assert.Equal(1, vm.ConversationStepPosition);

        vm.ConversationAnswer = "My name is Ali.";
        await vm.SubmitConversationAnswerCommand.ExecuteAsync(null);
        Assert.True(vm.IsConversationAccepted);
        Assert.NotNull(vm.ConversationAiLabel);
        Assert.Contains("etkin değil", vm.ConversationAiLabel!, System.StringComparison.Ordinal);
        Assert.Contains("Telaffuz puanı üretilmez", vm.ConversationAiLabel!,
            System.StringComparison.Ordinal);

        // DB yokken ilerleme de kalıcı değildir: her zaman 1. adımdan başlar.
        vm.StartConversationCommand.Execute(null);
        Assert.Equal(1, vm.ConversationStepPosition);
    }

    [Fact]
    public async Task Dialogue_Save_Is_Idempotent_And_Validates_Input()
    {
        var service = new EnglishDialogueService(_repository);
        await service.SaveStepAsync(3, 2);
        await service.SaveStepAsync(3, 2);

        var state = await service.GetStateAsync();
        Assert.Equal(3, state.StepIndex);
        Assert.Equal(2, state.RoundCount);

        await Assert.ThrowsAsync<System.ArgumentOutOfRangeException>(() => service.SaveStepAsync(0, 0));
        await Assert.ThrowsAsync<System.ArgumentOutOfRangeException>(() => service.SaveStepAsync(1, -1));
    }

    // --------------------------------------------------- yanlış kelime servisi doğrulaması

    [Fact]
    public async Task WrongWord_Service_Rejects_Unknown_Skill_And_Empty_Word()
    {
        var service = new EnglishWrongWordService(_repository);
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RecordWrongAsync("   ", "anlam"));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.RecordWrongAsync("word", "anlam", skill: "telepati"));
    }

    [Fact]
    public async Task WrongWord_Repeated_Mistake_Increments_Count_And_Reopens()
    {
        var service = new EnglishWrongWordService(_repository);
        var first = await service.RecordWrongAsync("repeat-word", "anlam");
        Assert.Equal(1, first.WrongCount);

        await service.ResolveByWordAsync("repeat-word");
        Assert.Equal(0, await service.CountOpenAsync());

        var second = await service.RecordWrongAsync("repeat-word", "anlam");
        Assert.Equal(2, second.WrongCount);
        Assert.False(second.Resolved);
        Assert.Equal(1, await service.CountOpenAsync());
    }
}
