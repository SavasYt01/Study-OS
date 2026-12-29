using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class LocalRuleTeacherTests
{
    [Fact]
    public async Task ExplainAndExample_UseApprovedTopicContent()
    {
        var (temp, _, teacher, _) = await CreateAsync();
        using (temp)
        {
            var explanation = await teacher.RespondAsync(
                "Konuyu anlat", Context("tyt-mat-01", LocalTeacherIntent.ExplainTopic), Student());
            Assert.Contains("İşlem önceliği", explanation);
            Assert.DoesNotContain("Yerel öğretmen hazır", explanation);

            var example = await teacher.RespondAsync(
                "Örnek göster", Context("tyt-mat-01", LocalTeacherIntent.ShowExample), Student());
            Assert.Contains("Örnek 1", example);
            Assert.Contains("11/12", example);
        }
    }

    [Fact]
    public async Task MiniQuiz_StartsQuizSession_AndEvaluatesCorrectAndWrongAnswers()
    {
        var (temp, _, teacher, teaching) = await CreateAsync();
        using (temp)
        {
            var response = await teacher.RespondAsync(
                "Mini sınav", Context("tyt-mat-01", LocalTeacherIntent.CreateMiniQuiz), Student());
            Assert.Contains("Mini sınav oturumu", response);

            var state = await teaching.GetActiveSessionAsync("tyt-mat-01");
            Assert.NotNull(state);
            var step = await teaching.GetCurrentStepAsync(state);
            Assert.Equal(TeachingContextBuilder.KindQuiz, step?.Kind);

            var correct = await teacher.RespondAsync(
                "B", Context("tyt-mat-01", LocalTeacherIntent.EvaluateAnswer, sessionId: state.Id), Student());
            Assert.Contains("Doğru", correct);

            var wrong = await teacher.RespondAsync(
                "A", Context("tyt-mat-01", LocalTeacherIntent.EvaluateAnswer, sessionId: state.Id), Student());
            Assert.Contains("Yanlış", wrong);
            Assert.Contains("C", wrong);
        }
    }

    [Fact]
    public async Task EvaluationWithoutSession_AndMissingTopic_AreHonest()
    {
        var (temp, _, teacher, _) = await CreateAsync();
        using (temp)
        {
            var evaluation = await teacher.RespondAsync(
                "42", Context("tyt-mat-01", LocalTeacherIntent.EvaluateAnswer), Student());
            Assert.Contains("aktif oturum", evaluation);

            var missing = await teacher.RespondAsync(
                "Konuyu anlat", Context("missing-topic", LocalTeacherIntent.ExplainTopic), Student());
            Assert.Contains("bulunamadı", missing);

            var noTopic = await teacher.RespondAsync(
                "Konuyu anlat", Context(null, LocalTeacherIntent.ExplainTopic), Student());
            Assert.Contains("Önce bir konu seç", noTopic);
        }
    }

    [Fact]
    public async Task QuickAsk_MiniQuiz_ActivatesTeachingSession_AndSubmitsAnswer()
    {
        var (temp, repository, _, _) = await CreateAsync();
        using (temp)
        {
            var content = new EducationContentService(repository);
            var viewModel = new AiTutorViewModel(repository, content);
            await viewModel.LoadHistoryAsync();
            viewModel.SelectedTeachingTopic = viewModel.TeachingTopics.Single(topic => topic.Key == "tyt-mat-01");

            await viewModel.QuickAskAsync("Bu konu için bana mini sınav hazırla.");

            Assert.True(viewModel.IsTeachingActive);
            Assert.True(viewModel.TeachingExpectsAnswer);
            Assert.Contains("Mini sınav", viewModel.Response);

            viewModel.Prompt = "B";
            await viewModel.SubmitTeachingAnswerCommand.ExecuteAsync(null);
            Assert.Contains("Doğru", viewModel.TeachingFeedback);
        }
    }

    [Fact]
    public async Task QuickAsk_ExplainsLessonContextWithoutManualTopicSelection()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var viewModel = new AiTutorViewModel(repository, new EducationContentService(repository));

        await viewModel.SetTopicContextAsync("tyt-mat-01", "Sayılar ve İşlemler");
        await viewModel.QuickAskAsync("Bu konuyu bana adım adım anlat.");

        Assert.Contains("İşlem önceliği", viewModel.Response);
        Assert.DoesNotContain("Yerel öğretmen hazır", viewModel.Response);
    }

    [Fact]
    public async Task SimplifyTopic_KeepsTopicRecords_AndLabelsOfflineOrigin()
    {
        var (temp, _, teacher, _) = await CreateAsync();
        using (temp)
        {
            var simplified = await teacher.RespondAsync(
                "Basitleştir", Context("tyt-mat-01", LocalTeacherIntent.SimplifyTopic), Student());

            Assert.Contains("Basitleştirilmiş anlatım", simplified);
            Assert.Contains("çevrimdışı kural tabanlı", simplified);
            // Yanıt konu kaydından gelir; uydurma metin yoktur.
            Assert.Contains("Sayı kümelerini ayırt edersin", simplified);
            // Kısaltma gerçek: tam anlatımın devam cümlesi yanıta dahil edilmez.
            Assert.Contains("Tam anlatım ders ekranındaki", simplified);
            Assert.DoesNotContain("Bir kesrin paydası sıfır olamaz", simplified);
            Assert.DoesNotContain("Yerel öğretmen hazır", simplified);
        }
    }

    [Fact]
    public async Task CreateExercise_ReturnsStoredExercises_OrHonestEmptyState()
    {
        var (temp, _, teacher, _) = await CreateAsync();
        using (temp)
        {
            var exercises = await teacher.RespondAsync(
                "Alıştırma oluştur", Context("tyt-mat-01", LocalTeacherIntent.CreateExercise), Student());
            Assert.Contains("Alıştırmalar (konu kaydından)", exercises);
            Assert.Contains("(2/3) ÷ (4/9)", exercises);
            Assert.Contains("İpucu: Bölmeyi çarpmaya çevirin.", exercises);

            var missing = await teacher.RespondAsync(
                "Alıştırma oluştur", Context("missing-topic", LocalTeacherIntent.CreateExercise), Student());
            Assert.Contains("bulunamadı", missing);

            var noTopic = await teacher.RespondAsync(
                "Alıştırma oluştur", Context(null, LocalTeacherIntent.CreateExercise), Student());
            Assert.Contains("Önce bir konu seç", noTopic);
        }
    }

    [Fact]
    public async Task QuickAsk_SimplifyAndExercise_ReachMatchingTeacherResponses()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var viewModel = new AiTutorViewModel(repository, new EducationContentService(repository));

        await viewModel.SetTopicContextAsync("tyt-mat-01", "Sayılar ve İşlemler");

        // "basitleştirerek anlat" ibaresi "anlat" içerdiği için ExplainTopic'e
        // düşmemeli; hızlı aksiyon doğru niyeti seçmek zorunda.
        await viewModel.QuickAskAsync("Bu konuyu basitleştirerek anlat.");
        Assert.Contains("Basitleştirilmiş anlatım", viewModel.Response);
        Assert.DoesNotContain("Bir kesrin paydası sıfır olamaz", viewModel.Response);

        await viewModel.QuickAskAsync("Bu konu için alıştırma oluştur.");
        Assert.Contains("Alıştırmalar (konu kaydından)", viewModel.Response);
    }

    private static async Task<(TempDatabase Temp, EntityRepository Repository, LocalRuleTeacher Teacher, TeachingSessionService Teaching)> CreateAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var content = new EducationContentService(repository);
        var teaching = new TeachingSessionService(repository);
        return (temp, repository, new LocalRuleTeacher(repository, content, teaching), teaching);
    }

    private static LocalTeacherContext Context(
        string? topicKey, LocalTeacherIntent intent, string message = "test", long? sessionId = null) =>
        new(message, topicKey, null, sessionId, intent);

    private static StudentContext Student() => new(0, 0, 0, 0, [], []);
}
