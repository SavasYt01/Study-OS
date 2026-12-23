using System.IO;
using System.Threading;
using System.Windows.Documents;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class WrongQuestionTests : IDisposable
{
    private readonly string _attachmentsRoot = Path.Combine(
        Path.GetTempPath(), "StudyOS_WrongBookAttach_" + Guid.NewGuid().ToString("N"));
    private readonly string _sourcesDir = Path.Combine(
        Path.GetTempPath(), "StudyOS_WrongBookSrc_" + Guid.NewGuid().ToString("N"));

    public WrongQuestionTests()
    {
        Directory.CreateDirectory(_attachmentsRoot);
        Directory.CreateDirectory(_sourcesDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_attachmentsRoot)) Directory.Delete(_attachmentsRoot, recursive: true);
        if (Directory.Exists(_sourcesDir)) Directory.Delete(_sourcesDir, recursive: true);
    }

    [Fact]
    public async Task CreateUpdateDelete_ManagesImagesSafely_AndToleratesMissingAttachment()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var subjectId = await entities.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Matematik",
            ["category"] = "tyt"
        });
        var topicId = await entities.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId,
            ["name"] = "Üslü İfadeler"
        });

        var storage = new AttachmentStorageService(_attachmentsRoot);
        var service = new WrongQuestionService(entities, storage);
        var qImg = AttachmentStorageTests.WriteSamplePng(Path.Combine(_sourcesDir, "soru.png"));
        var sImg = AttachmentStorageTests.WriteSampleJpeg(Path.Combine(_sourcesDir, "cozum.jpg"));

        var id = await service.CreateAsync(new WrongQuestionDraft(
            "2^x = 8 ise x?", subjectId, topicId, "Formül unutma", "2^3 = 8",
            WrongQuestionMetadata.Hard, "TYT Deneme 1",
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 1, false),
            qImg, sImg);

        var loaded = await service.GetAsync(id);
        Assert.NotNull(loaded);
        Assert.NotNull(loaded.ImagePath);
        Assert.NotNull(loaded.SolutionImagePath);
        Assert.True(loaded.HasQuestionImage);
        Assert.True(loaded.HasSolutionImage);
        Assert.Equal("hard", loaded.Difficulty);
        Assert.Equal("TYT Deneme 1", loaded.Source);

        // Görsel dosyası diskten silinse bile okuma çökmez, yol null çözülür.
        File.Delete(loaded.QuestionImageAbsolutePath!);
        var withMissingFile = await service.GetAsync(id);
        Assert.NotNull(withMissingFile);
        Assert.False(withMissingFile.HasQuestionImage);
        Assert.True(withMissingFile.HasSolutionImage);

        // Güncellemede çözüm görseli kaldırılabilir.
        await service.UpdateAsync(
            id,
            new WrongQuestionDraft(
                "2^x = 16 ise x?", subjectId, topicId, "İşlem hatası", "x=4",
                WrongQuestionMetadata.Easy, "Güncel kaynak",
                DateTime.Now.AddDays(3).ToString("yyyy-MM-dd HH:mm:ss"), 3, false),
            removeSolutionImage: true);

        var updated = await service.GetAsync(id);
        Assert.NotNull(updated);
        Assert.Equal("2^x = 16 ise x?", updated.QuestionText);
        Assert.Equal("easy", updated.Difficulty);
        Assert.Null(updated.SolutionImagePath);
        Assert.False(updated.HasSolutionImage);

        await service.DeleteAsync(id);
        Assert.Null(await service.GetAsync(id));
        Assert.Empty(storage.ListRelativeFiles());
    }

    [Fact]
    public async Task AddReviewAsync_AppliesSrsOutcomes_AndWritesHistory()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var service = new WrongQuestionService(entities, new AttachmentStorageService(_attachmentsRoot));

        var id = await service.CreateAsync(new WrongQuestionDraft(
            "Fonksiyon grafiği sorusu", null, null, "Bilgi eksikliği", "",
            WrongQuestionMetadata.Normal, null,
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 1, false));

        var partial = await service.AddReviewAsync(id, "Kısmi", "İkinci adımda takıldım");
        Assert.Equal(WrongQuestionMetadata.Partial, partial.Result);
        Assert.Equal(1, partial.Quality);
        Assert.Equal(3, partial.IntervalDays);
        var afterPartial = await service.GetAsync(id);
        Assert.NotNull(afterPartial);
        Assert.False(afterPartial.IsMastered);
        Assert.Equal(3, afterPartial.ReviewIntervalDays);

        var success = await service.AddReviewAsync(id, "Başarılı", "Tam çözdüm");
        Assert.Equal(WrongQuestionMetadata.Success, success.Result);
        Assert.Equal(ReviewSchedulingService.CorrectAnswerQuality, success.Quality);
        Assert.True(success.IntervalDays >= 7);
        var afterSuccess = await service.GetAsync(id);
        Assert.NotNull(afterSuccess);
        Assert.True(afterSuccess.IsMastered);
        Assert.Equal(2, afterSuccess.ReviewCount);

        var fail = await service.AddReviewAsync(id, "Başarısız", "Unutmuşum");
        Assert.Equal(WrongQuestionMetadata.Fail, fail.Result);
        Assert.Equal(1, fail.IntervalDays);
        var afterFail = await service.GetAsync(id);
        Assert.NotNull(afterFail);
        Assert.False(afterFail.IsMastered);

        var history = await service.GetReviewsAsync(id);
        Assert.Equal(3, history.Count);
        Assert.Equal(WrongQuestionMetadata.Fail, history[0].Result);
    }

    [Fact]
    public async Task FilterAndTopicGroups_FilterCorrectly()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var mathId = await entities.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Matematik",
            ["category"] = "tyt"
        });
        var topicId = await entities.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = mathId,
            ["name"] = "Problemler"
        });

        var service = new WrongQuestionService(entities, new AttachmentStorageService(_attachmentsRoot));
        await service.CreateAsync(new WrongQuestionDraft(
            "Yaş problemi sorusu", mathId, topicId, "Dikkat hatası", "Denklem kur",
            WrongQuestionMetadata.Hard, "345 TYT",
            DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss"), 1, false));
        await service.CreateAsync(new WrongQuestionDraft(
            "Geometri üçgen açısı", mathId, null, "Formül unutma", "",
            WrongQuestionMetadata.Easy, "Apotemi",
            DateTime.Now.AddDays(5).ToString("yyyy-MM-dd HH:mm:ss"), 7, true));

        var hardOnly = await service.ListAsync(new WrongQuestionFilter(Difficulty: "Zor"));
        Assert.Single(hardOnly);
        Assert.Contains("Yaş problemi", hardOnly[0].QuestionText, StringComparison.Ordinal);

        var dueToday = await service.ListAsync(new WrongQuestionFilter(Mastery: "Bugün tekrar"));
        Assert.Single(dueToday);

        var bySource = await service.ListAsync(new WrongQuestionFilter(SearchText: "Apotemi"));
        Assert.Single(bySource);

        var groups = await service.GetTopicGroupsAsync();
        Assert.Equal(2, groups.Count);
        Assert.Contains(groups, g => g.TopicName == "Problemler" && g.Count == 1);
    }

    [Fact]
    public async Task ViewModel_AndBookletBuilder_WorkEndToEnd()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var storage = new AttachmentStorageService(_attachmentsRoot);
        var service = new WrongQuestionService(entities, storage);
        var qImg = AttachmentStorageTests.WriteSamplePng(Path.Combine(_sourcesDir, "booklet.png"));

        var viewModel = new WrongBookViewModel(service, new AcceptingDeleteConfirmation());
        await viewModel.LoadAsync();
        Assert.Null(viewModel.ErrorMessage);
        Assert.True(viewModel.IsEmpty);

        // Boş soru metni doğrulaması
        viewModel.QuestionText = "   ";
        await viewModel.SaveCommand.ExecuteAsync(null);
        Assert.NotNull(viewModel.ErrorMessage);

        viewModel.QuestionText = "Karekök sadeleştirme";
        viewModel.MistakeReason = "Çözüm yöntemini bulamadım";
        viewModel.Difficulty = "Zor";
        viewModel.Source = "Deneme 2";
        viewModel.RequestQuestionImage += () => qImg;
        viewModel.PickQuestionImageCommand.Execute(null);
        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.Null(viewModel.ErrorMessage);
        Assert.Single(viewModel.Items);
        Assert.True(viewModel.HasQuestionImagePreview);

        viewModel.ReviewResult = "Kısmi";
        viewModel.ReviewNotes = "Formülü çıkardım";
        await viewModel.AddReviewCommand.ExecuteAsync(null);
        Assert.Single(viewModel.Reviews);

        // Kitapçık üretimi STA thread üzerinde FlowDocument oluşturur (eksik görselde de çökmez).
        Exception? failure = null;
        var itemsSnapshot = viewModel.Items.ToList();
        var missingSnapshot = new WrongQuestionItem
        {
            Id = 999,
            QuestionText = "Eksik görselli soru",
            QuestionImageAbsolutePath = Path.Combine(_attachmentsRoot, "nonexistent.png"),
            SolutionNote = "Metin çözümü",
            NextReviewAt = "2026-12-08 10:00:00"
        };
        itemsSnapshot.Add(missingSnapshot);

        var thread = new Thread(() =>
        {
            try
            {
                var doc = WrongBookletDocumentBuilder.Build(itemsSnapshot, "Test Kitapçığı");
                Assert.True(doc.Blocks.Count >= 4);
                var emptyDoc = WrongBookletDocumentBuilder.Build([], "Boş");
                Assert.True(emptyDoc.Blocks.Count >= 3);
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) throw failure;

        await viewModel.DeleteCommand.ExecuteAsync(null);
        Assert.Empty(viewModel.Items);
    }

    [Fact]
    public async Task ViewModel_PreservesPrintSelection_AndKeepsSuccessMessagesAfterReload()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var service = new WrongQuestionService(entities, new AttachmentStorageService(_attachmentsRoot));
        var viewModel = new WrongBookViewModel(service, new AcceptingDeleteConfirmation());
        await viewModel.LoadAsync();

        viewModel.QuestionText = "Seçim korunan soru";
        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.Equal("Yeni soru eklendi.", viewModel.StatusMessage);
        var item = Assert.Single(viewModel.Items);
        item.IsSelectedForPrint = true;
        Assert.Equal(1, viewModel.SelectedForPrintCount);

        await viewModel.LoadAsync();

        var reloaded = Assert.Single(viewModel.Items);
        Assert.True(reloaded.IsSelectedForPrint);
        Assert.Equal(1, viewModel.SelectedForPrintCount);

        viewModel.QuestionText = "Güncellenen soru";
        await viewModel.SaveCommand.ExecuteAsync(null);
        Assert.Equal("Soru güncellendi.", viewModel.StatusMessage);
        Assert.True(Assert.Single(viewModel.Items).IsSelectedForPrint);

        viewModel.ReviewResult = "Kısmi";
        await viewModel.AddReviewCommand.ExecuteAsync(null);
        Assert.Contains("Tekrar kaydedildi", viewModel.StatusMessage);
        Assert.True(Assert.Single(viewModel.Items).IsSelectedForPrint);
    }

    private sealed class AcceptingDeleteConfirmation : IDeleteConfirmation
    {
        public bool Confirm(string title, string message) => true;
    }
}
