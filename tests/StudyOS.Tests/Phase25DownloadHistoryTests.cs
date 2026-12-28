using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using StudyOS.App.Views;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P25 — İndirme Geçmişi: kütüphaneye inen PDF/video dosyalarının gerçek
/// library_items kayıtları ve gerçek dosya durumuyla listelenmesi; açma/silme
/// akışları; menü girişi ve gezinme. Sahte veri yoktur (geçici dosyalar).
/// </summary>
public sealed class Phase25DownloadHistoryTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly string _filesDir;

    public Phase25DownloadHistoryTests()
    {
        _filesDir = Path.Combine(Path.GetTempPath(), "studyos-dl-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_filesDir);
    }

    public void Dispose()
    {
        _temp.Dispose();
        try
        {
            if (Directory.Exists(_filesDir)) Directory.Delete(_filesDir, recursive: true);
        }
        catch (IOException)
        {
            // Geçici dosya temizliği test sonucunu etkilemez.
        }
    }

    private async Task<EntityRepository> CreateRepositoryAsync()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        return new EntityRepository(_temp.Context);
    }

    private string WriteFile(string name, string content)
    {
        var path = Path.Combine(_filesDir, name);
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public async Task GetDownloads_ReturnsOnlyPdfAndVideo_WithRealFileState()
    {
        var repository = await CreateRepositoryAsync();
        var existingPdf = WriteFile("ders.pdf", "%PDF-1.4 örnek içerik");
        var missingVideo = Path.Combine(_filesDir, "silinmis.mp4");

        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Matematik PDF",
            ["kind"] = "pdf",
            ["path_or_url"] = existingPdf,
            ["subject_category"] = "internet-archive",
        });
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Silinmiş Video",
            ["kind"] = "video",
            ["path_or_url"] = missingVideo,
            ["subject_category"] = "internet-archive",
        });
        // Bağlantı kaydı indirme değildir; listeye girmez.
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Web Bağlantısı",
            ["kind"] = "link",
            ["path_or_url"] = "https://example.org/page",
        });

        var service = new DownloadHistoryService(repository);
        var downloads = await service.GetDownloadsAsync();

        Assert.Equal(2, downloads.Count);
        var pdf = Assert.Single(downloads, d => d.Kind == "pdf");
        Assert.Equal("Matematik PDF", pdf.Title);
        Assert.True(pdf.FileExists);
        Assert.Equal(new FileInfo(existingPdf).Length, pdf.SizeBytes);
        Assert.Equal("Hazır", pdf.StatusLabel);
        Assert.Equal("PDF", pdf.KindLabel);
        Assert.Equal("internet-archive", pdf.SourceLabel);

        var video = Assert.Single(downloads, d => d.Kind == "video");
        Assert.False(video.FileExists);
        Assert.Equal(0, video.SizeBytes);
        Assert.Equal("Dosya eksik", video.StatusLabel);
        Assert.Equal("—", video.SizeLabel);
    }

    [Fact]
    public async Task Delete_WithFile_RemovesRecordAndFile()
    {
        var repository = await CreateRepositoryAsync();
        var path = WriteFile("silinecek.pdf", "%PDF-1.4");
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Silinecek",
            ["kind"] = "pdf",
            ["path_or_url"] = path,
        });

        var service = new DownloadHistoryService(repository);
        var item = Assert.Single(await service.GetDownloadsAsync());

        var message = await service.DeleteAsync(item, deleteFile: true);

        Assert.Contains("silindi", message);
        Assert.False(File.Exists(path));
        Assert.Empty(await service.GetDownloadsAsync());
        var remaining = await repository.QueryAsync("SELECT id FROM library_items;");
        Assert.Empty(remaining);
    }

    [Fact]
    public async Task Delete_WithoutFile_KeepsLocalFile()
    {
        var repository = await CreateRepositoryAsync();
        var path = WriteFile("korunan.pdf", "%PDF-1.4");
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Korunan",
            ["kind"] = "pdf",
            ["path_or_url"] = path,
        });

        var service = new DownloadHistoryService(repository);
        var item = Assert.Single(await service.GetDownloadsAsync());

        var message = await service.DeleteAsync(item, deleteFile: false);

        Assert.Contains("korundu", message);
        Assert.True(File.Exists(path));
        Assert.Empty(await service.GetDownloadsAsync());
    }

    [Fact]
    public async Task Delete_MissingFile_StillRemovesRecord()
    {
        var repository = await CreateRepositoryAsync();
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Kayıp",
            ["kind"] = "pdf",
            ["path_or_url"] = Path.Combine(_filesDir, "hic-yok.pdf"),
        });

        var service = new DownloadHistoryService(repository);
        var item = Assert.Single(await service.GetDownloadsAsync());

        var message = await service.DeleteAsync(item, deleteFile: true);

        Assert.Contains("zaten yoktu", message);
        Assert.Empty(await service.GetDownloadsAsync());
    }

    [Fact]
    public async Task DownloadsViewModel_Load_PopulatesItemsAndSummary()
    {
        var repository = await CreateRepositoryAsync();
        var existing = WriteFile("kitap.pdf", new string('x', 2048));
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Kitap",
            ["kind"] = "pdf",
            ["path_or_url"] = existing,
        });
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Kayıp Video",
            ["kind"] = "video",
            ["path_or_url"] = Path.Combine(_filesDir, "yok.mp4"),
        });

        var viewModel = new DownloadsViewModel(new DownloadHistoryService(repository));
        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.False(viewModel.IsBusy);
        Assert.True(viewModel.HasItems);
        Assert.Equal(2, viewModel.TotalCount);
        Assert.Equal(1, viewModel.MissingCount);
        Assert.Equal("2 KB", viewModel.TotalSizeLabel);
        Assert.Null(viewModel.ErrorMessage);
        Assert.Contains("eksik", viewModel.StatusMessage);
        Assert.Equal(2, viewModel.Items.Count);
    }

    [Fact]
    public async Task DownloadsViewModel_Delete_Cancelled_KeepsRecord()
    {
        var repository = await CreateRepositoryAsync();
        var path = WriteFile("onaysiz.pdf", "%PDF-1.4");
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Onaysız",
            ["kind"] = "pdf",
            ["path_or_url"] = path,
        });

        var confirmation = new FakeConfirmation(allow: false);
        var viewModel = new DownloadsViewModel(new DownloadHistoryService(repository), confirmation);
        await viewModel.LoadCommand.ExecuteAsync(null);

        await viewModel.DeleteCommand.ExecuteAsync(viewModel.Items.Single());

        Assert.Equal(1, viewModel.TotalCount);
        Assert.True(File.Exists(path));
        Assert.True(confirmation.WasAsked);
        Assert.Null(viewModel.ErrorMessage);
    }

    [Fact]
    public async Task DownloadsViewModel_Delete_Confirmed_RemovesRecordAndFile()
    {
        var repository = await CreateRepositoryAsync();
        var path = WriteFile("onayli.pdf", "%PDF-1.4");
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Onaylı",
            ["kind"] = "pdf",
            ["path_or_url"] = path,
        });

        var confirmation = new FakeConfirmation(allow: true);
        var viewModel = new DownloadsViewModel(new DownloadHistoryService(repository), confirmation);
        await viewModel.LoadCommand.ExecuteAsync(null);

        await viewModel.DeleteCommand.ExecuteAsync(viewModel.Items.Single());

        Assert.Equal(0, viewModel.TotalCount);
        Assert.False(viewModel.HasItems);
        Assert.False(File.Exists(path));
        Assert.Contains("silindi", viewModel.StatusMessage);
        Assert.False(viewModel.IsBusy);
    }

    [Fact]
    public async Task DownloadsViewModel_Open_MissingFile_ShowsErrorNotCrash()
    {
        var repository = await CreateRepositoryAsync();
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Kayıp",
            ["kind"] = "pdf",
            ["path_or_url"] = Path.Combine(_filesDir, "olmayan.pdf"),
        });

        var viewModel = new DownloadsViewModel(new DownloadHistoryService(repository));
        await viewModel.LoadCommand.ExecuteAsync(null);

        viewModel.OpenCommand.Execute(viewModel.Items.Single());

        Assert.NotNull(viewModel.ErrorMessage);
        Assert.Contains("bulunamadı", viewModel.ErrorMessage);
    }

    [Fact]
    public async Task DownloadsViewModel_Reveal_MissingFile_ShowsError()
    {
        var repository = await CreateRepositoryAsync();
        await repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Kayıp",
            ["kind"] = "pdf",
            ["path_or_url"] = Path.Combine(_filesDir, "olmayan.pdf"),
        });

        var viewModel = new DownloadsViewModel(new DownloadHistoryService(repository));
        await viewModel.LoadCommand.ExecuteAsync(null);

        viewModel.RevealCommand.Execute(viewModel.Items.Single());

        Assert.NotNull(viewModel.ErrorMessage);
        Assert.Contains("bulunamadı", viewModel.ErrorMessage);
    }

    [Fact]
    public async Task DownloadsViewModel_EmptyHistory_ShowsGuidanceWithoutError()
    {
        var repository = await CreateRepositoryAsync();
        var viewModel = new DownloadsViewModel(new DownloadHistoryService(repository));

        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.False(viewModel.HasItems);
        Assert.Equal(0, viewModel.TotalCount);
        Assert.Null(viewModel.ErrorMessage);
        Assert.Contains("Henüz indirilmiş dosya yok", viewModel.StatusMessage);
    }

    [Fact]
    public async Task MainViewModel_DownloadsNav_ExistsAndNavigates()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new StudentProfileRepository(temp.Context);
        var viewModel = new MainViewModel(
            repository, temp.Context, new BackupService(temp.Context));
        await viewModel.InitializeAsync();

        var allKeys = viewModel.OtherNavItems.Select(i => i.Key)
            .Concat(viewModel.WorkspaceNavItems.Select(i => i.Key))
            .Concat(viewModel.ContentNavItems.Select(i => i.Key))
            .Concat(viewModel.GrowthNavItems.Select(i => i.Key))
            .Concat(viewModel.PrimaryNavItems.Select(i => i.Key))
            .ToList();
        Assert.Contains("downloads", allKeys);

        // Gerçek gezinme STA iş parçacığında çalışır: WPF görünümü yalnızca
        // STA'da oluşturulabilir. Zaman aşımı testi asılı bırakmaz.
        WpfTestRuntime.Run(() =>
        {
            var navigation = viewModel.NavigateCommand.ExecuteAsync("downloads");
            Assert.True(navigation.Wait(TimeSpan.FromSeconds(20)),
                "İndirme Geçmişi gezinmesi zaman aşımına uğradı.");
        });

        Assert.Equal("downloads", viewModel.CurrentPageKey);
        Assert.Equal("İndirme Geçmişi", viewModel.CurrentPageTitle);
        Assert.IsType<DownloadsView>(viewModel.CurrentPage);
    }

    private sealed class FakeConfirmation(bool allow) : IDeleteConfirmation
    {
        public bool WasAsked { get; private set; }

        public bool Confirm(string title, string message)
        {
            WasAsked = true;
            return allow;
        }
    }
}
