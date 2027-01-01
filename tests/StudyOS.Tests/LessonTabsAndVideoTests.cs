using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 33: ders ekranındaki sekmeler gerçek adım seçimine bağlıdır ve video
/// paneli yalnızca oynatılabilir gerçek kaynak varsa iddia eder.
/// </summary>
public sealed class LessonTabsAndVideoTests
{
    [Fact]
    public async Task SelectStepByKey_MovesCurrentStepToRequestedKey()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();

        var learning = new LearningHubViewModel(new EducationContentService(repository), repository);
        await learning.LoadAsync();
        await learning.SelectTopicCommand.ExecuteAsync(
            learning.Topics.Single(topic => topic.Key == "tyt-mat-01"));
        await WaitUntilAsync(() => learning.SessionSteps.Count > 0);

        learning.SelectStepByKeyCommand.Execute("quiz");
        Assert.Equal("quiz", learning.CurrentStepKey);

        learning.SelectStepByKeyCommand.Execute("status");
        Assert.Equal("status", learning.CurrentStepKey);

        // Geçersiz anahtar mevcut adımı bozmaz.
        learning.SelectStepByKeyCommand.Execute("olmayan-adim");
        Assert.Equal("status", learning.CurrentStepKey);

        learning.SelectStepByKeyCommand.Execute(null);
        Assert.Equal("status", learning.CurrentStepKey);
    }

    [Fact]
    public void LessonTabs_AreBoundToRealStepSelectionCommand()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        // Mockup'taki beş sekme gerçek komuta ve gerçek adım anahtarına bağlı.
        foreach (var (label, key) in new[]
                 {
                     ("Konu Anlatımı", "explanation"),
                     ("Örnekler", "example"),
                     ("Alıştırmalar", "practice"),
                     ("Mini Test", "quiz"),
                     ("Notlarım", "status")
                 })
        {
            Assert.Contains($"Content=\"{label}\"", xaml);
            Assert.Contains($"CommandParameter=\"{key}\"", xaml);
        }

        Assert.Equal(5, CountOccurrences(xaml, "Command=\"{Binding Learning.SelectStepByKeyCommand}\""));
        Assert.Contains("AutomationProperties.Name=\"Ders sekmeleri\"", xaml);
    }

    [Fact]
    public void LessonVideoPanel_IsHonest_WhenNoPlayableSourceExists()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        // Video oynatıcı gerçek kaynak durumuna bağlı; sahte/ididialı metin yok.
        Assert.Contains("<MediaElement x:Name=\"LessonVideo\" Source=\"{Binding VideoSource, Mode=OneWay}\"", xaml);
        Assert.Contains("Text=\"{Binding VideoStatus}\"", xaml);
        Assert.Contains("Command=\"{Binding Learning.OpenResourceCommand}\"", xaml);
        Assert.Contains("Bu konuya bağlı doğrudan oynatılabilir bir video yok", ReadViewModelSource());
    }

    [Fact]
    public async Task LessonViewModel_WithoutPlayableVideo_KeepsHonestStatus()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();

        var content = new EducationContentService(repository);
        var learning = new LearningHubViewModel(content, repository);
        await learning.LoadAsync();

        var viewModel = new LessonViewModel(
            learning, new AiTutorViewModel(repository, content));

        // Seed video kaynağı bir web sayfası bağlantısıdır; oynatılamaz.
        await learning.SelectTopicCommand.ExecuteAsync(
            learning.Topics.Single(topic => topic.Key == "tyt-mat-01"));
        await WaitUntilAsync(() => learning.Detail is not null);

        Assert.False(viewModel.HasVideoPlayer);
        Assert.Null(viewModel.VideoSource);
        Assert.Contains("oynatılabilir bir video yok", viewModel.VideoStatus);

        // Konu kalkınca durum dürüst başlangıca döner.
        await learning.SelectTopicCommand.ExecuteAsync(null!);
        await WaitUntilAsync(() => learning.Detail is null);
        Assert.False(viewModel.HasVideoPlayer);
        Assert.Equal("Bir konu seçtiğinde video burada oynatılır.", viewModel.VideoStatus);
    }

    [Fact]
    public async Task LessonViewModel_WithLocalVideoFile_DetectsPlayableSource()
    {
        var videoPath = Path.Combine(Path.GetTempPath(), "studyos-fake-video-" + Guid.NewGuid().ToString("N") + ".mp4");
        await File.WriteAllBytesAsync(videoPath, [0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70]);
        try
        {
            using var temp = new TempDatabase();
            await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
            var repository = new EntityRepository(temp.Context);
            await new EducationContentSeedService(repository).SeedAsync();

            var content = new EducationContentService(repository);
            var learning = new LearningHubViewModel(content, repository);
            await learning.LoadAsync();
            var viewModel = new LessonViewModel(
                learning, new AiTutorViewModel(repository, content));

            await learning.SelectTopicCommand.ExecuteAsync(
                learning.Topics.Single(topic => topic.Key == "tyt-mat-01"));
            await WaitUntilAsync(() => learning.Detail is not null);

            // Seed videosu oynatılamazken yerel medya dosyası oynatılabilir sayılır.
            Assert.False(viewModel.HasVideoPlayer);

            var withLocal = learning.Detail! with
            {
                Resources =
                [
                    learning.Detail.Resources[0] with
                    {
                        ResourceType = "Video",
                        Url = videoPath,
                        Title = "Yerel deneme videosu"
                    }
                ]
            };
            learning.Detail = withLocal;

            Assert.True(viewModel.HasVideoPlayer);
            Assert.NotNull(viewModel.VideoSource);
            Assert.Equal(new Uri(Path.GetFullPath(videoPath)), viewModel.VideoSource);
            Assert.Equal("Yerel deneme videosu", viewModel.VideoTitle);
        }
        finally
        {
            try { File.Delete(videoPath); } catch (IOException) { /* geçici dosya */ }
        }
    }

    [Fact]
    public async Task ShowNotesCommand_JumpsToNotesStep_LikeMockupNotEkle()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();

        var content = new EducationContentService(repository);
        var learning = new LearningHubViewModel(content, repository);
        await learning.LoadAsync();
        await learning.SelectTopicCommand.ExecuteAsync(
            learning.Topics.Single(topic => topic.Key == "tyt-mat-01"));
        await WaitUntilAsync(() => learning.SessionSteps.Count > 0);

        var viewModel = new LessonViewModel(learning, new AiTutorViewModel(repository, content));
        learning.SelectStepByKeyCommand.Execute("explanation");
        Assert.Equal("explanation", learning.CurrentStepKey);

        // Mockup'taki "Not Ekle": nota/ilerleme adımına gerçekten geçer.
        viewModel.ShowNotesCommand.Execute(null);
        Assert.Equal("status", learning.CurrentStepKey);
    }

    private static string ReadViewModelSource() =>
        File.ReadAllText(TestPaths.AppFile("ViewModels", "LessonViewModel.cs"));

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var attempt = 0; attempt < 400 && !condition(); attempt++)
        {
            await Task.Delay(25);
        }

        Assert.True(condition(), "Beklenen durum zaman içinde oluşmadı.");
    }

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = text.IndexOf(value, StringComparison.Ordinal);
        while (index >= 0)
        {
            count++;
            index = text.IndexOf(value, index + value.Length, StringComparison.Ordinal);
        }

        return count;
    }
}
