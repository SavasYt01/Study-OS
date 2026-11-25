using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Analiz ve AI Öğretmen aynı bekleyen-tekrar sayımını kullanır; bağlı eski
/// yanlış defteri kaydı SRS kaydıyla çift sayılmaz.
/// </summary>
public class PendingReviewConsistencyTests
{
    [Fact]
    public async Task AnalyticsAndAiTutor_UseTheSamePendingReviewCount()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var content = new EducationContentService(repository);

        await repository.ExecuteAsync(
            "INSERT INTO question_errors (id, question_text) VALUES (1, 'Bağlı eski soru'), (2, 'Bağlantısız eski soru');");
        await repository.ExecuteAsync(
            "INSERT INTO question_error_review_links (question_error_id, review_item_key) VALUES (1, 'quiz:999');");
        await repository.ExecuteAsync(
            "INSERT INTO flashcards (front, back) VALUES ('word', 'kelime');");

        var sources = await content.GetPendingReviewSourcesAsync();
        Assert.Equal(0, sources.SrsOpen);
        Assert.Equal(1, sources.LegacyWrongBookOpen);
        Assert.Equal(1, sources.LegacyFlashcardsOpen);
        Assert.Equal(2, await content.GetPendingReviewCountAsync());

        var analytics = new AnalyticsViewModel(repository, content);
        await analytics.LoadAsync();
        Assert.Null(analytics.ErrorMessage);
        var pendingMetric = Assert.Single(analytics.Metrics, m => m.Label == "Bekleyen tekrar");
        Assert.Equal("2", pendingMetric.Value);

        var tutor = new AiTutorViewModel(repository, content) { Prompt = "tekrar sorularım" };
        await tutor.AskCommand.ExecuteAsync(null);
        Assert.Null(tutor.ErrorMessage);
        Assert.Contains("2 açık kayıt", tutor.Response, StringComparison.Ordinal);
    }
}
