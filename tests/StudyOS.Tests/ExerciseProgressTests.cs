using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>v7: alıştırma ve kaynak ilerlemesinin birbirinden bağımsız, kalıcı kimliklerle tutulduğunu doğrular.</summary>
public class ExerciseProgressTests
{
    [Fact]
    public async Task FreshDatabase_HasVersionSevenTables_AndStableExerciseKeys()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await SeedAsync(temp);
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));

        foreach (var table in DatabaseSchema.Version7Tables)
        {
            Assert.Single(await repository.QueryAsync(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name = $name;", ("$name", table)));
        }

        Assert.Equal(EducationContentCatalog.Topics.Sum(t => t.Exercises.Count), await CountAsync(repository, "SELECT COUNT(*) AS n FROM lesson_exercise_keys;"));
        Assert.Equal(EducationContentCatalog.Topics.Sum(t => t.Exercises.Count), await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM lesson_exercises e JOIN lesson_exercise_keys k ON k.exercise_id = e.id;"));
        Assert.Equal(0, await CountAsync(repository, "SELECT COUNT(*) AS n FROM lesson_exercise_progress;"));
        Assert.Equal(0, await CountAsync(repository, "SELECT COUNT(*) AS n FROM resource_watch_progress;"));

        var detail = await service.GetTopicAsync("tyt-mat-01");
        Assert.NotNull(detail);
        Assert.All(detail.Exercises, exercise => Assert.False(string.IsNullOrWhiteSpace(exercise.ExerciseKey)));
        Assert.Equal(2, detail.Progress.TotalExerciseCount);
        Assert.Equal(1, detail.Progress.TotalVideoCount);
    }

    [Fact]
    public async Task ExerciseSolved_IsPerExercise_AndNeverCompletesWholeTopic()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await SeedAsync(temp);
        const string topicKey = "tyt-mat-01";

        var first = (await service.GetTopicAsync(topicKey))!.Exercises[0];
        await service.SetExerciseSolvedAsync(first.ExerciseKey, true);

        var detail = await service.GetTopicAsync(topicKey);
        Assert.NotNull(detail);
        Assert.True(detail.Exercises[0].IsSolved);
        Assert.False(detail.Exercises[1].IsSolved);
        Assert.Equal(1, detail.Progress.SolvedExerciseCount);
        Assert.Equal(2, detail.Progress.TotalExerciseCount);

        var legacy = await repository.QueryAsync(
            "SELECT status, exercise_solved FROM topic_progress WHERE topic_key = $key;", ("$key", topicKey));
        Assert.Equal("in_progress", legacy[0].Text("status"));
        Assert.Equal(0, legacy[0].Number("exercise_solved"));

        // Yeniden seed kimliği ve kullanıcı işaretini korumalı.
        await new EducationContentSeedService(repository).SeedAsync();
        var afterReseed = await service.GetTopicAsync(topicKey);
        Assert.True(afterReseed!.Exercises[0].IsSolved);
        Assert.False(afterReseed.Exercises[1].IsSolved);

        await service.SetExerciseSolvedAsync(first.ExerciseKey, false);
        var cleared = await service.GetTopicAsync(topicKey);
        Assert.Equal(0, cleared!.Progress.SolvedExerciseCount);
        Assert.False(cleared.Exercises[0].IsSolved);
    }

    [Fact]
    public async Task ResourceWatch_IsPerResource_AndSharedAcrossLinkedTopics()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await SeedAsync(temp);
        const string topicKey = "tyt-mat-01";

        var initial = (await service.GetTopicAsync(topicKey))!;
        var video = Assert.Single(initial.Resources, r => r.IsVideo);
        var other = initial.Resources.First(r => !r.IsVideo);
        Assert.False(video.IsWatched);

        await service.SetResourceWatchedAsync(video.Id, true, topicKey);

        var detail = await service.GetTopicAsync(topicKey);
        Assert.NotNull(detail);
        Assert.True(detail.Resources.Single(r => r.Id == video.Id).IsWatched);
        Assert.False(detail.Resources.Single(r => r.Id == other.Id).IsWatched);
        Assert.Equal("Bu kaynağı izledim", initial.Resources.Single(r => r.Id == video.Id).WatchButtonLabel);
        Assert.Equal("İzlemeyi kaldır", detail.Resources.Single(r => r.Id == video.Id).WatchButtonLabel);
        Assert.Equal(1, detail.Progress.WatchedVideoCount);
        Assert.Equal(1, detail.Progress.TotalVideoCount);

        // Aynı kaynak farklı konuya da bağlıysa izleme durumu kaynağa ait olduğu için görünür.
        var linkedTopic = (await service.GetTopicAsync("tyt-mat-02"))!;
        Assert.True(linkedTopic.Resources.Single(r => r.Id == video.Id).IsWatched);

        var legacy = await repository.QueryAsync(
            "SELECT video_watched FROM topic_progress WHERE topic_key = $key;", ("$key", topicKey));
        Assert.Equal(0, legacy[0].Number("video_watched"));

        await service.SetResourceWatchedAsync(video.Id, false, topicKey);
        Assert.False((await service.GetTopicAsync(topicKey))!.Resources.Single(r => r.Id == video.Id).IsWatched);
        Assert.Equal(0, await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM resource_watch_progress WHERE is_watched = 1;"));
    }

    [Fact]
    public async Task LegacyTopicFlags_BackfilledOnce_WithoutLoweringLegacyData()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await SeedAsync(temp);
        const string topicKey = "tyt-mat-01";
        await repository.ExecuteAsync(
            """
            INSERT INTO topic_progress (topic_key, exercise_solved, video_watched)
            VALUES ('tyt-mat-01', 1, 1)
            ON CONFLICT(topic_key) DO UPDATE SET exercise_solved = 1, video_watched = 1;
            """);

        await new EducationContentSeedService(repository).SeedAsync();

        var migrated = (await service.GetTopicAsync(topicKey))!;
        Assert.All(migrated.Exercises, exercise => Assert.True(exercise.IsSolved));
        Assert.All(migrated.Resources.Where(r => r.IsVideo), resource => Assert.True(resource.IsWatched));
        var legacy = await repository.QueryAsync(
            "SELECT exercise_solved, video_watched FROM topic_progress WHERE topic_key = $key;", ("$key", topicKey));
        Assert.Equal(1, legacy[0].Number("exercise_solved"));
        Assert.Equal(1, legacy[0].Number("video_watched"));
        Assert.Equal(1, await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM app_settings WHERE key = 'v7_legacy_progress_backfill';"));

        // Kullanıcı sonradan bir işareti kaldırdıysa sonraki açılışta geri getirilmez.
        await service.SetExerciseSolvedAsync(migrated.Exercises[0].ExerciseKey, false);
        await new EducationContentSeedService(repository).SeedAsync();
        var afterReseed = (await service.GetTopicAsync(topicKey))!;
        Assert.False(afterReseed.Exercises[0].IsSolved);
        Assert.True(afterReseed.Exercises[1].IsSolved);
    }

    private static async Task<(EducationContentService Service, EntityRepository Repository)> SeedAsync(
        TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        return (new EducationContentService(repository), repository);
    }

    private static async Task<int> CountAsync(EntityRepository repository, string sql)
    {
        var rows = await repository.QueryAsync(sql);
        return Convert.ToInt32(rows[0].Number("n"));
    }
}
