using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public class EnglishAcademyTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;

    public EnglishAcademyTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    // ------------------------------------------------------------- katalog

    [Fact]
    public void Catalog_ContainsEighteenA1Topics()
    {
        var a1 = EducationContentCatalog.Topics.Where(t => t.TrackKey == "ingilizce-a1").ToList();
        Assert.Equal(18, a1.Count);
        Assert.Equal(Enumerable.Range(1, 18), a1.Select(t => t.SortOrder).OrderBy(x => x));
        // Her konu en az 3 soru ve 2 alıştırma ile gelir.
        Assert.All(a1, t =>
        {
            Assert.True(t.Questions.Count >= 3, t.Key);
            Assert.True(t.Exercises.Count >= 2, t.Key);
        });
    }

    // ------------------------------------------------------------- yazma kontrolü

    [Fact]
    public void WritingFeedback_EmptyText_ReportsExplicitly()
    {
        var report = WritingFeedbackService.Analyze("   ");
        Assert.True(report.HasIssues);
        Assert.Contains(report.Findings, f => f.Rule == "empty");
    }

    [Fact]
    public void WritingFeedback_CorrectSentence_Passes()
    {
        var report = WritingFeedbackService.Analyze("I am ready.");
        Assert.False(report.HasIssues);
        Assert.Empty(report.Suggestions);
        Assert.Equal("Kural tabanlı kontrol (offline); anlam değerlendirmesi yapmaz.", report.MethodLabel);
    }

    [Fact]
    public void WritingFeedback_LowercaseI_IsFound()
    {
        var report = WritingFeedbackService.Analyze("i am ready");
        Assert.Contains(report.Findings, f => f.Rule == "capital_i");
        Assert.Contains(report.Findings, f => f.Rule == "capital_start");
        Assert.Contains(report.Findings, f => f.Rule == "sentence_end");
        Assert.Contains(report.Suggestions, s => s.Contains("I am ready", System.StringComparison.Ordinal));
    }

    [Fact]
    public void WritingFeedback_ToBeAgreementErrors_AreFound()
    {
        Assert.Contains(WritingFeedbackService.Analyze("I is ready.").Findings,
            f => f.Rule == "tobe_agreement");
        Assert.Contains(WritingFeedbackService.Analyze("He are ready.").Findings,
            f => f.Rule == "tobe_agreement");
        Assert.Contains(WritingFeedbackService.Analyze("They is ready.").Findings,
            f => f.Rule == "tobe_agreement");
        // doğru cümlede bulgu yok
        Assert.DoesNotContain(WritingFeedbackService.Analyze("They are ready.").Findings,
            f => f.Rule == "tobe_agreement");
    }

    [Fact]
    public void WritingFeedback_CanTo_And_MissingS_AreFound()
    {
        Assert.Contains(WritingFeedbackService.Analyze("I can to swim.").Findings,
            f => f.Rule == "can_to");
        Assert.Contains(WritingFeedbackService.Analyze("She like tea.").Findings,
            f => f.Rule == "third_person_s");
    }

    // ------------------------------------------------------------- konuşma öğretmeni

    [Fact]
    public void Conversation_HasEightSteps_AndEvaluatesExpectedAnswer()
    {
        var service = new EnglishConversationService();
        Assert.Equal(8, service.Steps.Count);

        var result = service.Evaluate(1, "My name is Barış.");
        Assert.True(result.IsAcceptable);
        Assert.Null(result.SuggestedCorrection);
    }

    [Fact]
    public void Conversation_EmptyAnswer_IsGuidedNotMarkedWrong()
    {
        var service = new EnglishConversationService();
        var result = service.Evaluate(1, "");
        Assert.False(result.IsAcceptable);
        Assert.Contains("denemek serbest", result.Feedback, System.StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Conversation_WrongPattern_SuggestsExpectedPattern()
    {
        var service = new EnglishConversationService();
        var result = service.Evaluate(1, "Barış.");
        Assert.False(result.IsAcceptable);
        Assert.Contains("My name is", result.Feedback, System.StringComparison.Ordinal);
    }

    [Fact]
    public void Conversation_CorrectsLowercaseI_AndMissingPeriod()
    {
        var service = new EnglishConversationService();
        var result = service.Evaluate(2, "i am fine");
        Assert.NotNull(result.SuggestedCorrection);
        Assert.Contains("I am fine", result.SuggestedCorrection!, System.StringComparison.Ordinal);
        Assert.Contains("'i' değil 'I'", result.SuggestedCorrection!, System.StringComparison.Ordinal);
        Assert.Contains("nokta", result.SuggestedCorrection!, System.StringComparison.Ordinal);
    }

    // ------------------------------------------------------------- beceri olayları

    [Fact]
    public async Task SkillService_LogsAndSummarizes()
    {
        var service = new EnglishSkillService(_repository);
        await service.LogAsync(EnglishSkills.Writing, "writing_check", "bulgu=2");
        await service.LogAsync(EnglishSkills.Speaking, "conversation_step", "adım 1; kabul=True");
        await service.LogAsync(EnglishSkills.Speaking, "conversation_step", "adım 2; kabul=False");

        var raw = await _repository.QueryAsync("SELECT skill, COUNT(*) AS n FROM english_skill_events GROUP BY skill ORDER BY skill;");
        var summaries = await service.GetSummariesAsync();
        Assert.Equal(2, summaries.Count);
        var speaking = summaries.Single(s => s.Skill == EnglishSkills.Speaking);
        Assert.Equal(2, speaking.TotalEvents);
        var writing = summaries.Single(s => s.Skill == EnglishSkills.Writing);
        Assert.Equal(1, writing.TotalEvents);
        Assert.Equal(1, writing.Last7Days);
    }

    [Fact]
    public async Task SkillService_UnknownSkill_Throws()
    {
        var service = new EnglishSkillService(_repository);
        await Assert.ThrowsAsync<ArgumentException>(() => service.LogAsync("telepati", "x"));
    }

    [Fact]
    public async Task Hub_SubmitConversationAnswer_RecordsSkillEvent()
    {
        var service = new VocabularyService(_repository);
        var skills = new EnglishSkillService(_repository);
        var vm = new EnglishHubViewModel(service, skills: skills);

        vm.StartConversationCommand.Execute(null);
        vm.ConversationAnswer = "My name is Ali.";
        await vm.SubmitConversationAnswerCommand.ExecuteAsync(null);
        Assert.Null(vm.ErrorMessage);
        Assert.True(vm.IsConversationAccepted);

        var rows = await _repository.QueryAsync("SELECT skill FROM english_skill_events;");
        Assert.Contains(rows, r => r.Text("skill") == EnglishSkills.Speaking);
    }

    [Fact]
    public async Task Hub_CheckWriting_RecordsSkillEvent()
    {
        var service = new VocabularyService(_repository);
        var skills = new EnglishSkillService(_repository);
        var vm = new EnglishHubViewModel(service, skills: skills);

        vm.WritingInput = "i are student";
        await vm.CheckWritingCommand.ExecuteAsync(null);
        Assert.Null(vm.ErrorMessage);
        Assert.True(vm.HasWritingReport);
        Assert.NotEmpty(vm.WritingFindings);

        var rows = await _repository.QueryAsync("SELECT skill FROM english_skill_events;");
        Assert.Contains(rows, r => r.Text("skill") == EnglishSkills.Writing);
    }
}
