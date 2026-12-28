using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P24 — yerel kütüphane entegrasyonu: Internet Archive PDF/video indirmesi
/// (metadata → dosya seçimi → boyut sınırı → .part → library_items kaydı).
/// Kısmi dosyalar asla kayda girmez; aynı dosya iki kez indirilmez.
/// </summary>
public sealed class Phase24LibraryDownloadTests
{
    private const string MetadataJson =
        "{\"files\":[" +
        "{\"name\":\"ders.pdf\",\"format\":\"Text PDF\",\"size\":\"534349\"}," +
        "{\"name\":\"ders-gorsel.pdf\",\"format\":\"Image Container PDF\",\"size\":\"2244916\"}," +
        "{\"name\":\"ders.mp4\",\"format\":\"h.264\",\"size\":\"16678712\"}]}";

    private static readonly byte[] PdfBytes = "%PDF-1.4 test icerigi"u8.ToArray();

    [Fact]
    public async Task Metadata_PrefersTextPdf_AndH264Video()
    {
        var handler = new ArchiveHandler();
        var service = new ArchiveOrgMetadataService(new HttpClient(handler));

        var outcome = await service.GetFilesAsync("ornek-esya");

        Assert.True(outcome.Succeeded);
        Assert.Equal(3, outcome.Files.Count);
        var pdf = ArchiveOrgMetadataService.PickPdf(outcome.Files);
        Assert.Equal("ders.pdf", pdf!.Name); // Text PDF, image PDF değil
        var video = ArchiveOrgMetadataService.PickVideo(outcome.Files);
        Assert.Equal("ders.mp4", video!.Name);
    }

    [Fact]
    public async Task Metadata_HttpError_ReturnsErrorWithoutFiles()
    {
        var handler = new ArchiveHandler { FailMetadata = true };
        var service = new ArchiveOrgMetadataService(new HttpClient(handler));

        var outcome = await service.GetFilesAsync("ornek-esya");

        Assert.False(outcome.Succeeded);
        Assert.Empty(outcome.Files);
        Assert.Contains("500", outcome.ErrorMessage);
    }

    [Fact]
    public async Task DownloadPdf_SavesFile_AndInsertsLibraryRow()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new ArchiveHandler();
        var root = CreateTempRoot();
        try
        {
            var service = CreateService(repository, handler, root);

            var outcome = await service.DownloadArchiveItemAsync(
                "ornek-esya", "Matematik Notları", isVideo: false);

            Assert.True(outcome.Succeeded, outcome.Message);
            Assert.NotNull(outcome.LibraryItemId);
            Assert.True(File.Exists(outcome.LocalPath));
            Assert.Equal(PdfBytes, await File.ReadAllBytesAsync(outcome.LocalPath!));

            var rows = await repository.QueryAsync(
                "SELECT title, kind, path_or_url, subject_category FROM library_items WHERE id = $id;",
                ("$id", outcome.LibraryItemId!.Value));
            var row = Assert.Single(rows);
            Assert.Equal("Matematik Notları", row.Text("title"));
            Assert.Equal("pdf", row.Text("kind"));
            Assert.Equal(outcome.LocalPath, row.Text("path_or_url"));
            Assert.Equal("internet-archive", row.Text("subject_category"));
            Assert.Equal(1, handler.DownloadCalls);
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task Download_TooLarge_RejectsBeforeAnyHttpDownload()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new ArchiveHandler
        {
            MetadataJson =
                "{\"files\":[{\"name\":\"dev.pdf\",\"format\":\"Text PDF\",\"size\":\"999999999999\"}]}",
        };
        var root = CreateTempRoot();
        try
        {
            var service = CreateService(repository, handler, root);

            var outcome = await service.DownloadArchiveItemAsync(
                "dev-esya", "Çok Büyük PDF", isVideo: false);

            Assert.False(outcome.Succeeded);
            Assert.Contains("çok büyük", outcome.Message, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(0, handler.DownloadCalls);
            Assert.False(Directory.Exists(root) && Directory.EnumerateFiles(root).Any());

            var rows = await repository.QueryAsync("SELECT id FROM library_items;");
            Assert.Empty(rows);
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task Download_ResponseLengthOverLimit_StopsAndDeletesPartialFile()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var content = new ByteArrayContent(PdfBytes);
        content.Headers.ContentLength = LibraryDownloadService.MaxPdfBytes + 1;
        var handler = new ArchiveHandler { DownloadContent = content };
        var root = CreateTempRoot();
        try
        {
            var service = CreateService(repository, handler, root);

            var outcome = await service.DownloadArchiveItemAsync(
                "ornek-esya", "Çok Büyük PDF", isVideo: false);

            Assert.False(outcome.Succeeded);
            Assert.Contains("çok büyük", outcome.Message, StringComparison.OrdinalIgnoreCase);
            Assert.False(Directory.Exists(root) && Directory.EnumerateFiles(root).Any());
            Assert.Empty(await repository.QueryAsync("SELECT id FROM library_items;"));
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task Download_StreamOverLimit_StopsAndDeletesPartialFile()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new ArchiveHandler
        {
            MetadataJson =
                "{\"files\":[{\"name\":\"dev.pdf\",\"format\":\"Text PDF\",\"size\":\"1\"}]}",
            DownloadContent = new StreamContent(
                new GeneratedStream(LibraryDownloadService.MaxPdfBytes + 1)),
        };
        var root = CreateTempRoot();
        try
        {
            var service = CreateService(repository, handler, root);

            var outcome = await service.DownloadArchiveItemAsync(
                "dev-esya", "Akış Sınırı Aşan PDF", isVideo: false);

            Assert.False(outcome.Succeeded);
            Assert.Contains("çok büyük", outcome.Message, StringComparison.OrdinalIgnoreCase);
            Assert.False(Directory.Exists(root) && Directory.EnumerateFiles(root).Any());
            Assert.Empty(await repository.QueryAsync("SELECT id FROM library_items;"));
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task Download_HttpError_LeavesNoPartialFileAndNoRow()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new ArchiveHandler { FailDownload = true };
        var root = CreateTempRoot();
        try
        {
            var service = CreateService(repository, handler, root);

            var outcome = await service.DownloadArchiveItemAsync(
                "ornek-esya", "Matematik Notları", isVideo: false);

            Assert.False(outcome.Succeeded);
            Assert.Null(outcome.LibraryItemId);
            Assert.False(Directory.Exists(root) && Directory.EnumerateFiles(root).Any());

            var rows = await repository.QueryAsync("SELECT id FROM library_items;");
            Assert.Empty(rows);
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task Download_EmptyResponse_LeavesNoPartialFileAndNoRow()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new ArchiveHandler
        {
            DownloadContent = new ByteArrayContent(Array.Empty<byte>()),
        };
        var root = CreateTempRoot();
        try
        {
            var service = CreateService(repository, handler, root);

            var outcome = await service.DownloadArchiveItemAsync(
                "ornek-esya", "Boş PDF", isVideo: false);

            Assert.False(outcome.Succeeded);
            Assert.Contains("boş", outcome.Message, StringComparison.OrdinalIgnoreCase);
            Assert.False(Directory.Exists(root) && Directory.EnumerateFiles(root).Any());
            Assert.Empty(await repository.QueryAsync("SELECT id FROM library_items;"));
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task Download_InterruptedStream_DeletesPartialFileAndNoRow()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var content = new ByteArrayContent(PdfBytes);
        content.Headers.ContentLength = PdfBytes.Length + 100;
        var handler = new ArchiveHandler { DownloadContent = content };
        var root = CreateTempRoot();
        try
        {
            var service = CreateService(repository, handler, root);

            var outcome = await service.DownloadArchiveItemAsync(
                "ornek-esya", "Eksik Akış", isVideo: false);

            Assert.False(outcome.Succeeded);
            Assert.Contains("kesildi", outcome.Message, StringComparison.OrdinalIgnoreCase);
            Assert.False(Directory.Exists(root) && Directory.EnumerateFiles(root).Any());
            Assert.Empty(await repository.QueryAsync("SELECT id FROM library_items;"));
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task Download_NetworkException_UsesNetworkErrorMessage()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new ArchiveHandler
        {
            DownloadException = new HttpRequestException("simulated network failure"),
        };
        var root = CreateTempRoot();
        try
        {
            var service = CreateService(repository, handler, root);

            var outcome = await service.DownloadArchiveItemAsync(
                "ornek-esya", "Ağ Hatası", isVideo: false);

            Assert.False(outcome.Succeeded);
            Assert.Contains("Ağ hatası", outcome.Message, StringComparison.OrdinalIgnoreCase);
            Assert.False(Directory.Exists(root) && Directory.EnumerateFiles(root).Any());
            Assert.Empty(await repository.QueryAsync("SELECT id FROM library_items;"));
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task Download_DiskFailure_UsesDiskErrorMessage()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new ArchiveHandler();
        var root = Path.Combine(Path.GetTempPath(), "studyos-disk-" + Guid.NewGuid().ToString("N"));
        File.WriteAllText(root, "not a directory");
        try
        {
            var service = CreateService(repository, handler, root);

            var outcome = await service.DownloadArchiveItemAsync(
                "ornek-esya", "Disk Hatası", isVideo: false);

            Assert.False(outcome.Succeeded);
            Assert.Contains("Disk", outcome.Message, StringComparison.OrdinalIgnoreCase);
            Assert.Empty(await repository.QueryAsync("SELECT id FROM library_items;"));
        }
        finally
        {
            if (File.Exists(root)) File.Delete(root);
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public async Task Download_SameFileTwice_ReusesRowWithoutSecondDownload()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new ArchiveHandler();
        var root = CreateTempRoot();
        try
        {
            var service = CreateService(repository, handler, root);

            var first = await service.DownloadArchiveItemAsync(
                "ornek-esya", "Matematik Notları", isVideo: false);
            var second = await service.DownloadArchiveItemAsync(
                "ornek-esya", "Matematik Notları", isVideo: false);

            Assert.True(first.Succeeded);
            Assert.True(second.Succeeded, second.Message);
            Assert.Equal(first.LibraryItemId, second.LibraryItemId);
            Assert.Contains("zaten", second.Message);
            Assert.Equal(1, handler.DownloadCalls); // ikinci çağrı indirmez

            var rows = await repository.QueryAsync("SELECT id FROM library_items;");
            Assert.Single(rows);
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public void LessonSourceItem_CanDownload_OnlyArchivePdfAndVideo()
    {
        var archivePdf = new LessonSourceItem(
            LessonSourceKind.Pdf, "Başlık", "", "https://archive.org/details/x",
            "Internet Archive", "lisans", SourceId: "x");
        var archiveVideo = new LessonSourceItem(
            LessonSourceKind.Video, "Başlık", "", "https://archive.org/details/y",
            "Internet Archive", "lisans", SourceId: "y");
        var book = new LessonSourceItem(
            LessonSourceKind.Kitap, "Başlık", "", "https://openlibrary.org/works/1",
            "Open Library", "lisans", SourceId: "x");
        var linkOnly = new LessonSourceItem(
            LessonSourceKind.Pdf, "Başlık", "", "https://archive.org/details/z",
            "Internet Archive", "lisans");

        Assert.True(archivePdf.CanDownload);
        Assert.True(archiveVideo.CanDownload);
        Assert.False(book.CanDownload); // sağlayıcı indirmeye izin vermiyor
        Assert.False(linkOnly.CanDownload); // kimlik yoksa indirilemez
    }

    [Fact]
    public async Task LessonViewModel_DownloadInternetSource_ReportsOutcome()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new ArchiveHandler();
        var root = CreateTempRoot();
        try
        {
            var downloads = CreateService(repository, handler, root);
            var learning = new LearningHubViewModel(new EducationContentService(repository), repository);
            var viewModel = new LessonViewModel(
                learning, new AiTutorViewModel(repository),
                youTubeKeyProvider: null, sources: null, downloads: downloads);

            var item = new LessonSourceItem(
                LessonSourceKind.Pdf, "Matematik Notları", "PDF",
                "https://archive.org/details/ornek-esya",
                "Internet Archive", "lisans", SourceId: "ornek-esya");

            await viewModel.DownloadInternetSourceCommand.ExecuteAsync(item);

            Assert.False(viewModel.IsDownloadBusy);
            Assert.Contains("kütüphaneye eklendi", viewModel.DownloadStatus);
            var rows = await repository.QueryAsync("SELECT kind FROM library_items;");
            var row = Assert.Single(rows);
            Assert.Equal("pdf", row.Text("kind"));
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    private static LibraryDownloadService CreateService(
        EntityRepository repository, ArchiveHandler handler, string root)
    {
        var client = new HttpClient(handler);
        return new LibraryDownloadService(
            repository, client, new ArchiveOrgMetadataService(client), root);
    }

    private static string CreateTempRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "studyos-dl-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static void DeleteTempRoot(string root)
    {
        try
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
        catch (IOException) { /* geçici dizin temizliği testi etkilemez */ }
        catch (UnauthorizedAccessException) { /* aynı */ }
    }

    private sealed class GeneratedStream(long byteCount) : Stream
    {
        private long _remaining = byteCount;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) =>
            ReadCore(buffer.AsMemory(offset, count));
        public override ValueTask<int> ReadAsync(
            Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return new ValueTask<int>(ReadCore(buffer));
        }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        private int ReadCore(Memory<byte> buffer)
        {
            if (_remaining == 0) return 0;
            var count = (int)Math.Min(buffer.Length, _remaining);
            buffer.Span.Fill(0);
            _remaining -= count;
            return count;
        }
    }

    private sealed class ArchiveHandler : HttpMessageHandler
    {
        public string MetadataJson { get; set; } = Phase24LibraryDownloadTests.MetadataJson;
        public bool FailMetadata { get; set; }
        public bool FailDownload { get; set; }
        public HttpContent? DownloadContent { get; set; }
        public Exception? DownloadException { get; set; }
        public int MetadataCalls { get; private set; }
        public int DownloadCalls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var url = request.RequestUri!.ToString();
            if (url.Contains("/metadata/", StringComparison.Ordinal))
            {
                MetadataCalls++;
                var status = FailMetadata ? HttpStatusCode.InternalServerError : HttpStatusCode.OK;
                return Task.FromResult(new HttpResponseMessage(status)
                {
                    Content = new StringContent(MetadataJson, Encoding.UTF8, "application/json"),
                });
            }

            DownloadCalls++;
            if (DownloadException is not null)
            {
                throw DownloadException;
            }
            if (FailDownload)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
            }
            var content = DownloadContent ?? new ByteArrayContent(PdfBytes);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = content,
            };
            if (DownloadContent is null)
            {
                response.Content.Headers.ContentLength = PdfBytes.Length;
            }
            return Task.FromResult(response);
        }
    }
}
