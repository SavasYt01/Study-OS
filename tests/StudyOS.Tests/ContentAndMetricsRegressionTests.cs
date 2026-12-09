using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// AI öğretmeni, Analiz ve tarih varsayılanı için içerik merkezli regresyonlar.
/// </summary>
public class ContentAndMetricsRegressionTests
{
    [Fact]
    public async Task OfflineTutor_UsesContentTopics_AndSpecificIntentsBeforeGenericPlan()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await SeedContentTopicsAsync(repository);
        await repository.ExecuteAsync("""
            INSERT INTO flashcards (front, back, is_mastered) VALUES ('cat', 'kedi', 0);
            INSERT INTO study_tasks (title, planned_start, status)
                VALUES ('Görev', date('now', 'localtime'), 'planned');
            """);

        var tutor = new AiTutorViewModel(repository);

        tutor.Prompt = "matematik çalışma planı";
        await tutor.AskCommand.ExecuteAsync(null);
        Assert.Contains("2 içerik konun var", tutor.Response, StringComparison.Ordinal);

        tutor.Prompt = "İngilizce kelime tekrarı";
        await tutor.AskCommand.ExecuteAsync(null);
        Assert.Contains("Ustalaşılmamış 1 kelime kartın var", tutor.Response, StringComparison.Ordinal);
        Assert.DoesNotContain("Tekrar kuyruğunda", tutor.Response, StringComparison.Ordinal);

        tutor.Prompt = "çalışma planı";
        await tutor.AskCommand.ExecuteAsync(null);
        Assert.Contains("1 açık görevin var", tutor.Response, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Analytics_UsesContentTopics_AndDoesNotDoubleCountMappings()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await SeedContentTopicsAsync(repository);
        var subjectId = await repository.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Matematik", ["category"] = "TYT", ["sort_order"] = 1
        });
        var topicId = await repository.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["name"] = "Kullanıcı konusu", ["subject_id"] = subjectId, ["mastery_percent"] = 90
        });
        await repository.ExecuteAsync(
            """
            INSERT INTO topic_content_links (topic_id, content_topic_key, sort_order)
            VALUES ($topic, 'topic-1', 1), ($topic, 'topic-2', 2);
            UPDATE topic_progress SET quiz_solved = 1, video_watched = 1
             WHERE topic_key = 'topic-1';
            """, ("$topic", topicId));

        var analytics = new AnalyticsViewModel(repository);
        await analytics.LoadAsync();

        var topicMetric = Assert.Single(analytics.Metrics, metric => metric.Label == "Konu");
        Assert.Equal("1/2", topicMetric.Value);
        Assert.Equal(50d, topicMetric.Percent);
        Assert.True(topicMetric.ShowBar);
        Assert.Contains(analytics.Metrics, metric => metric.Label == "Ustalık (katalog geneli)");
    }

    [Fact]
    public async Task Exams_DefaultDate_UsesLocalCalendarDay()
    {
        var expected = DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var field = Assert.Single(ModuleCatalog.All["exams"].Fields, item => item.Key == "exam_date");
        Assert.Equal(expected, field.DefaultValue);
    }

    private static async Task SeedContentTopicsAsync(EntityRepository repository)
    {
        await repository.ExecuteAsync("""
            INSERT INTO content_tracks (stable_key, title) VALUES ('track-1', 'Matematik');
            INSERT INTO content_topics (stable_key, track_key, title)
                VALUES ('topic-1', 'track-1', 'Birinci'), ('topic-2', 'track-1', 'İkinci');
            INSERT INTO topic_progress (topic_key, status) VALUES ('topic-1', 'learned');
            """);
    }
}
