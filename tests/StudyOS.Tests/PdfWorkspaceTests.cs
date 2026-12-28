using System.IO;
using System.Text;
using System.Windows.Media.Imaging;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class PdfWorkspaceTests : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "StudyOS_PdfWorkspace_" + Guid.NewGuid().ToString("N"));

    public PdfWorkspaceTests()
    {
        Directory.CreateDirectory(_root);
    }

    public void Dispose()
    {
        foreach (var temp in _tempDatabases) temp.Dispose();
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    private async Task<(EntityRepository Entities, WrongQuestionService WrongQuestions)> CreateServicesAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var storage = new AttachmentStorageService(Path.Combine(_root, "attachments"));
        var wrongQuestions = new WrongQuestionService(entities, storage);
        _tempDatabases.Add(temp);
        return (entities, wrongQuestions);
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var i = 0; i < 250; i++)
        {
            if (condition()) return;
            await Task.Delay(20);
        }
        Assert.True(condition(), "Beklenen PDF işlemi zamanında tamamlanmadı.");
    }

    private readonly List<TempDatabase> _tempDatabases = [];

    [Fact]
    public async Task RegisterPdf_IsIdempotentByPath_RejectsMissingAndNonPdf()
    {
        var (entities, wrongQuestions) = await CreateServicesAsync();
        var service = new PdfAnnotationService(entities, wrongQuestions);

        var pdfPath = PdfTestFiles.WriteMinimalPdf(Path.Combine(_root, "ders.pdf"));
        var id1 = await service.RegisterPdfAsync(pdfPath);
        Assert.True(id1 > 0);
        var id2 = await service.RegisterPdfAsync(pdfPath);
        Assert.Equal(id1, id2);

        // Başlık verilmezse dosya adından türetilir.
        var listed = await service.ListPdfDocumentsAsync();
        var doc = Assert.Single(listed, d => d.LibraryItemId == id1);
        Assert.Equal("ders", doc.Title);
        Assert.True(doc.FileExists);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegisterPdfAsync(Path.Combine(_root, "yok.pdf")));
        var notPdf = Path.Combine(_root, "not.txt");
        await File.WriteAllTextAsync(notPdf, "merhaba");
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterPdfAsync(notPdf));
    }

    [Fact]
    public async Task ListPdfDocuments_FlagsMissingFile_AndClampsStoredState()
    {
        var (entities, wrongQuestions) = await CreateServicesAsync();
        var service = new PdfAnnotationService(entities, wrongQuestions);

        var missingPath = Path.Combine(_root, "silinmis.pdf");
        await entities.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = "Kayıp PDF",
            ["kind"] = "pdf",
            ["path_or_url"] = missingPath,
            ["subject_category"] = "tyt"
        });
        // Geçersiz okuma durumu satırı: negatif sayfa, sıfır zoom.
        var itemId = (await entities.QueryAsync("SELECT id FROM library_items WHERE title='Kayıp PDF';"))[0].Id;
        await entities.ExecuteAsync(
            "INSERT INTO pdf_reading_state (library_item_id, last_page, zoom, updated_at) VALUES ($id, -4, 0, CURRENT_TIMESTAMP);",
            ("$id", itemId));

        var docs = await service.ListPdfDocumentsAsync();
        var doc = Assert.Single(docs);
        Assert.False(doc.FileExists);
        Assert.Contains("bulunamad", doc.StatusLine, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, doc.LastPage);
        Assert.Equal(1.0, doc.Zoom);
    }

    [Fact]
    public async Task ReadingState_PersistsAndClamps_PageAndZoom()
    {
        var (entities, wrongQuestions) = await CreateServicesAsync();
        var service = new PdfAnnotationService(entities, wrongQuestions);
        var pdfPath = PdfTestFiles.WriteMinimalPdf(Path.Combine(_root, "kitap.pdf"));
        var id = await service.RegisterPdfAsync(pdfPath);

        // Kayıt yokken varsayılan 1 / 1.0.
        var initial = await service.GetReadingStateAsync(id);
        Assert.Equal((1, 1.0), (initial.LastPage, initial.Zoom));

        await service.SaveReadingStateAsync(id, 5, 1.8);
        var saved = await service.GetReadingStateAsync(id);
        Assert.Equal((5, 1.8), (saved.LastPage, saved.Zoom));

        // Geçersiz değerler güvenli aralığa sıkıştırılır.
        await service.SaveReadingStateAsync(id, 0, 99);
        var clamped = await service.GetReadingStateAsync(id);
        Assert.Equal((1, 2.5), (clamped.LastPage, clamped.Zoom));
    }

    [Fact]
    public async Task Bookmarks_ToggleAddRemove_AndListSortedByPage()
    {
        var (entities, wrongQuestions) = await CreateServicesAsync();
        var service = new PdfAnnotationService(entities, wrongQuestions);
        var pdfPath = PdfTestFiles.WriteMinimalPdf(Path.Combine(_root, "yerimli.pdf"));
        var id = await service.RegisterPdfAsync(pdfPath);

        Assert.Empty(await service.ListBookmarksAsync(id));

        Assert.True(await service.ToggleBookmarkAsync(id, 7));
        Assert.True(await service.ToggleBookmarkAsync(id, 3));
        // Aynı sayfa ikinci kez eklenmez; toggle kaldırır.
        Assert.False(await service.ToggleBookmarkAsync(id, 7));

        var bookmarks = await service.ListBookmarksAsync(id);
        var bm = Assert.Single(bookmarks);
        Assert.Equal(3, bm.Page);
        Assert.Equal("Sayfa 3", bm.Label);

        // Etiketli ekleme.
        Assert.True(await service.ToggleBookmarkAsync(id, 9, "Formül sayfası"));
        var labeled = (await service.ListBookmarksAsync(id)).Single(b => b.Page == 9);
        Assert.Equal("Formül sayfası", labeled.Label);
        Assert.Contains("Sayfa 9", labeled.Display);
    }

    [Fact]
    public async Task Annotations_UndoRedo_DeleteAndRestore_PerDocument()
    {
        var (entities, wrongQuestions) = await CreateServicesAsync();
        var service = new PdfAnnotationService(entities, wrongQuestions);
        var pdfPath = PdfTestFiles.WriteMinimalPdf(Path.Combine(_root, "isaretli.pdf"));
        var docId = await service.RegisterPdfAsync(pdfPath);

        var added = await service.AddAnnotationAsync(
            docId, 2, PdfAnnotationTools.Highlight, "#66FBBF24",
            new PdfAnnotationGeometry(0.1, 0.1, 0.4, 0.2));
        Assert.True(service.CanUndo);
        Assert.False(service.CanRedo);
        Assert.Single(await service.ListAnnotationsAsync(docId, 2));

        // Undo eklemeyi siler.
        Assert.True(await service.UndoAsync(docId));
        Assert.Empty(await service.ListAnnotationsAsync(docId, 2));
        Assert.True(service.CanRedo);
        Assert.False(service.CanUndo);

        // Redo yeniden ekler.
        Assert.True(await service.RedoAsync(docId));
        var restored = Assert.Single(await service.ListAnnotationsAsync(docId, 2));
        Assert.Equal(PdfAnnotationTools.Highlight, restored.Kind);
        Assert.True(service.CanUndo);

        // Undo silmeyi geri alır: silinen annotation geri gelir.
        await service.DeleteAnnotationAsync(restored);
        Assert.Empty(await service.ListAnnotationsAsync(docId, 2));
        Assert.True(await service.UndoAsync(docId));
        Assert.Single(await service.ListAnnotationsAsync(docId, 2));

        // Farklı belgeye geçiş geçmişi sıfırlar.
        await service.UndoAsync(docId);
        service.ResetHistoryForDocument(docId + 999);
        Assert.False(service.CanUndo);
        Assert.False(service.CanRedo);
    }

    [Fact]
    public async Task SendPageImageToWrongBook_CreatesQuestionWithImageAndSource()
    {
        var (entities, wrongQuestions) = await CreateServicesAsync();
        var service = new PdfAnnotationService(entities, wrongQuestions);
        var subjectId = await entities.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Geometri",
            ["category"] = "tyt"
        });

        var pngPath = AttachmentStorageTests.WriteSamplePng(Path.Combine(_root, "sayfa.png"));
        var png = await File.ReadAllBytesAsync(pngPath);
        var id = await service.SendPageImageToWrongBookAsync(
            png, "TYT Geometri PDF", 3, subjectId, null, "Çemberde merkez açı", "Formülü hatırlayamadım");

        var question = await wrongQuestions.GetAsync(id);
        Assert.NotNull(question);
        Assert.True(question.HasQuestionImage);
        Assert.Null(question.SolutionImagePath);
        Assert.Contains("TYT Geometri PDF (s.3)", question.Source);
        Assert.Equal("Formülü hatırlayamadım", question.MistakeReason);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SendPageImageToWrongBookAsync([], "x", 1, null, null, "", ""));
    }

    [Fact]
    public async Task PdfDocumentService_RejectsMissingWrongExtensionAndEmptyPaths()
    {
        var renderer = new PdfDocumentService();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => renderer.RenderPageAsync("", 1));
        await Assert.ThrowsAsync<FileNotFoundException>(
            () => renderer.RenderPageAsync(Path.Combine(_root, "yok.pdf"), 1));

        var notPdf = Path.Combine(_root, "sahte.PDF.txt");
        await File.WriteAllTextAsync(notPdf, "gerçek pdf değil");
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => renderer.RenderPageAsync(notPdf, 1));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => renderer.GetPageCountAsync(notPdf));
    }

    [Fact]
    public async Task PdfDocumentService_RendersMinimalPdf_ClampsOutOfRangePage()
    {
        var renderer = new PdfDocumentService();
        var pdfPath = PdfTestFiles.WriteMinimalPdf(Path.Combine(_root, "gercek.pdf"));

        Assert.Equal(1, await renderer.GetPageCountAsync(pdfPath));

        // Aralık dışı sayfa numarası güvenli biçimde 1'e sıkıştırılır.
        var rendered = await renderer.RenderPageAsync(pdfPath, 42);
        Assert.Equal(1, rendered.PageNumber);
        Assert.Equal(1, rendered.TotalPages);
        Assert.True(rendered.PngBytes.Length > 0);

        using var input = new MemoryStream(rendered.PngBytes);
        var frame = new PngBitmapDecoder(input, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad).Frames[0];
        Assert.True(frame.PixelWidth > 0);
        Assert.True(frame.PixelHeight > 0);
        // Windows.Data.Pdf sayfa boyutunu DIP (1/96 inç) cinsinden verir: 612pt → 816 DIP.
        Assert.Equal(816, Math.Round(rendered.Width));
        Assert.Equal(1056, Math.Round(rendered.Height));
    }

    [Fact]
    public async Task SelectedDocument_WhileBusy_IsQueued_AndOpenedAfterCurrentLoad()
    {
        var (entities, wrongQuestions) = await CreateServicesAsync();
        var annotations = new PdfAnnotationService(entities, wrongQuestions);
        var firstPath = PdfTestFiles.WriteMinimalPdf(Path.Combine(_root, "first.pdf"));
        var secondPath = PdfTestFiles.WriteMinimalPdf(Path.Combine(_root, "second.pdf"));
        await annotations.RegisterPdfAsync(firstPath);
        var secondId = await annotations.RegisterPdfAsync(secondPath);
        var renderer = new ControlledRenderer();
        var viewModel = new PdfWorkspaceViewModel(
            renderer, annotations, wrongQuestions,
            new ModuleViewModel(ModuleCatalog.All["library"], entities));

        var loadTask = viewModel.LoadAsync();
        await WaitUntilAsync(() => renderer.RenderCount == 1);
        var second = (await annotations.ListPdfDocumentsAsync())
            .Single(document => document.LibraryItemId == secondId);
        viewModel.SelectedDocument = second;
        renderer.CompleteFirstRender();

        await WaitUntilAsync(() => renderer.RenderCount >= 2 && !viewModel.IsBusy);
        await loadTask;

        Assert.Equal(secondId, viewModel.SelectedDocument?.LibraryItemId);
        Assert.Equal(secondPath, renderer.LastFilePath);
        Assert.True(viewModel.IsPageLoaded);
    }

    [Fact]
    public async Task SelectTool_RequiresLoadedPageAndIdleState()
    {
        var (entities, wrongQuestions) = await CreateServicesAsync();
        var annotations = new PdfAnnotationService(entities, wrongQuestions);
        var viewModel = new PdfWorkspaceViewModel(
            new PdfDocumentService(), annotations, wrongQuestions,
            new ModuleViewModel(ModuleCatalog.All["library"], entities));

        Assert.False(viewModel.CanSelectTool);
        Assert.False(viewModel.SelectToolCommand.CanExecute(PdfAnnotationTools.Ink));
        viewModel.SelectToolCommand.Execute(PdfAnnotationTools.Ink);
        Assert.Equal(PdfAnnotationTools.Navigate, viewModel.ActiveTool);

        viewModel.IsPageLoaded = true;
        Assert.True(viewModel.CanSelectTool);
        viewModel.SelectToolCommand.Execute(PdfAnnotationTools.Ink);
        Assert.Equal(PdfAnnotationTools.Ink, viewModel.ActiveTool);

        viewModel.IsBusy = true;
        Assert.False(viewModel.CanSelectTool);
        viewModel.SelectToolCommand.Execute(PdfAnnotationTools.Highlight);
        Assert.Equal(PdfAnnotationTools.Ink, viewModel.ActiveTool);
    }

    [Fact]
    public void CropPngRegion_ReturnsSmallerImage_AndPreservesFullPage()
    {
        // 100x60 gerçek boyutlu bir PNG üret.
        var bigPath = Path.Combine(_root, "buyuk_gercek.png");
        var bitmap = BitmapSource.Create(
            100, 60, 96, 96, System.Windows.Media.PixelFormats.Bgra32, null,
            new byte[100 * 60 * 4], 400);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using (var stream = new FileStream(bigPath, FileMode.Create, FileAccess.Write))
        {
            encoder.Save(stream);
        }
        var source = File.ReadAllBytes(bigPath);

        var cropped = PdfDocumentService.CropPngRegion(source, 0.25, 0.5, 0.5, 0.25);
        using (var input = new MemoryStream(cropped))
        {
            var frame = new PngBitmapDecoder(input, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad).Frames[0];
            Assert.Equal(50, frame.PixelWidth);
            Assert.Equal(15, frame.PixelHeight);
        }

        // Tam sayfa seçimi aynı boyutu korur.
        var full = PdfDocumentService.CropPngRegion(source, 0, 0, 1, 1);
        using (var input = new MemoryStream(full))
        {
            var frame = new PngBitmapDecoder(input, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad).Frames[0];
            Assert.Equal(100, frame.PixelWidth);
            Assert.Equal(60, frame.PixelHeight);
        }

        // Aşırı küçük seçim orijinal görseli döndürür.
        Assert.Equal(source, PdfDocumentService.CropPngRegion(source, 0.5, 0.5, 0.01, 0.01));
        Assert.Throws<InvalidOperationException>(() => PdfDocumentService.CropPngRegion([], 0, 0, 1, 1));
    }

    private sealed class ControlledRenderer : IPdfDocumentRenderer
    {
        private readonly PdfDocumentService _inner = new();
        private readonly TaskCompletionSource<bool> _firstRender = new(
            TaskCreationOptions.RunContinuationsAsynchronously);
        private int _renderCount;

        public int RenderCount => _renderCount;
        public string? LastFilePath { get; private set; }

        public Task<int> GetPageCountAsync(string filePath, CancellationToken cancellationToken = default) =>
            _inner.GetPageCountAsync(filePath, cancellationToken);

        public async Task<PdfRenderedPage> RenderPageAsync(
            string filePath, int pageOneBased, double zoom = 1.0,
            CancellationToken cancellationToken = default)
        {
            LastFilePath = filePath;
            var current = Interlocked.Increment(ref _renderCount);
            if (current == 1) await _firstRender.Task;
            return await _inner.RenderPageAsync(filePath, pageOneBased, zoom, cancellationToken);
        }

        public void CompleteFirstRender() => _firstRender.TrySetResult(true);
    }
}

/// <summary>Testler için geçerli, tek sayfalık minimal bir PDF dosyası üretir.</summary>
internal static class PdfTestFiles
{
    public static string WriteMinimalPdf(string path)
    {
        byte[] ObjBytes(string body) => Encoding.ASCII.GetBytes(body);

        var streamBody = Encoding.ASCII.GetBytes("0.5 w\n50 50 200 200 re S\n");
        var content = Encoding.ASCII.GetBytes($"<< /Length {streamBody.Length} >>\nstream\n")
            .Concat(streamBody)
            .Concat(Encoding.ASCII.GetBytes("endstream"))
            .ToArray();

        var objects = new[]
        {
            ObjBytes("<< /Type /Catalog /Pages 2 0 R >>"),
            ObjBytes("<< /Type /Pages /Kids [3 0 R] /Count 1 >>"),
            ObjBytes("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << >> /Contents 4 0 R >>"),
            content
        };

        using var ms = new MemoryStream();
        void Write(string text) => ms.Write(Encoding.ASCII.GetBytes(text));
        void WriteBytes(byte[] bytes) => ms.Write(bytes);

        Write("%PDF-1.4\n");
        var offsets = new int[objects.Length + 1];
        for (var i = 0; i < objects.Length; i++)
        {
            offsets[i + 1] = (int)ms.Position;
            Write($"{i + 1} 0 obj\n");
            WriteBytes(objects[i]);
            Write("\nendobj\n");
        }

        var xrefOffset = (int)ms.Position;
        Write($"xref\n0 {objects.Length + 1}\n");
        Write("0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1))
        {
            Write($"{offset:D10} 00000 n \n");
        }

        Write($"trailer\n<< /Size {objects.Length + 1} /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF\n");
        File.WriteAllBytes(path, ms.ToArray());
        return path;
    }

    /// <summary>Testler için metin içeren, tek sayfalık minimal bir PDF dosyası üretir.</summary>
    public static string WriteTextPdf(string path, string text)
    {
        byte[] ObjBytes(string body) => Encoding.ASCII.GetBytes(body);
        var escaped = text.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        var streamBody = Encoding.ASCII.GetBytes($"BT /F1 12 Tf 50 700 Td ({escaped}) Tj ET");
        var content = Encoding.ASCII.GetBytes($"<< /Length {streamBody.Length} >>\nstream\n")
            .Concat(streamBody)
            .Concat(Encoding.ASCII.GetBytes("\nendstream"))
            .ToArray();

        var objects = new[]
        {
            ObjBytes("<< /Type /Catalog /Pages 2 0 R >>"),
            ObjBytes("<< /Type /Pages /Kids [3 0 R] /Count 1 >>"),
            ObjBytes("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 5 0 R >> >> /Contents 4 0 R >>"),
            content,
            ObjBytes("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>")
        };

        using var ms = new MemoryStream();
        void Write(string value) => ms.Write(Encoding.ASCII.GetBytes(value));
        void WriteBytes(byte[] bytes) => ms.Write(bytes);

        Write("%PDF-1.4\n");
        var offsets = new int[objects.Length + 1];
        for (var i = 0; i < objects.Length; i++)
        {
            offsets[i + 1] = (int)ms.Position;
            Write($"{i + 1} 0 obj\n");
            WriteBytes(objects[i]);
            Write("\nendobj\n");
        }

        var xrefOffset = (int)ms.Position;
        Write($"xref\n0 {objects.Length + 1}\n");
        Write("0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1))
        {
            Write($"{offset:D10} 00000 n \n");
        }

        Write($"trailer\n<< /Size {objects.Length + 1} /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF\n");
        File.WriteAllBytes(path, ms.ToArray());
        return path;
    }
}
