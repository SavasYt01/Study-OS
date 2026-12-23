using StudyOS.App.Data;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class HistoryDeepLinkTests
{
    [Fact]
    public async Task HistoryActivityId_LoadsRealActivity_AndMissingIdShowsError()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var activityId = await repository.InsertAsync("learning_activities", new Dictionary<string, object?>
        {
            ["activity_key"] = "history-deep-link-test",
            ["source"] = "manual",
            ["activity_type"] = "lesson_completed",
            ["detail"] = "C# dersi tamamlandı",
            ["duration_seconds"] = 1800,
            ["occurred_at"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        });

        var history = new LearningHistoryService(repository);
        var activity = await history.GetActivityAsync(activityId);
        Assert.NotNull(activity);
        Assert.Equal("C# dersi tamamlandı", activity.Title);
        Assert.Equal("30 dk", activity.DurationLabel);

        var analytics = new AnalyticsViewModel(repository)
        {
            HistoryActivityId = activityId
        };
        await analytics.SwitchTabCommand.ExecuteAsync("history");

        Assert.Null(analytics.ErrorMessage);
        Assert.True(analytics.HasSelectedHistoryActivity);
        Assert.Equal(activityId, analytics.SelectedHistoryActivity!.Id);

        analytics.HistoryActivityId = activityId + 999;
        await analytics.SwitchTabCommand.ExecuteAsync("history");

        Assert.False(analytics.HasSelectedHistoryActivity);
        Assert.Contains("bulunamadı", analytics.ErrorMessage);
    }
}
