using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using UglyToad.PdfPig;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Ders notları PDF üretimi: gerçek A4 dosyası, Türkçe karakterler, bölüm
/// seçimi, çözüm anahtarı ve kütüphane kaydı doğrulanır.
/// </summary>
public sealed class LessonPdfExportTests : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "studyos-lesson-pdf-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
        }
        catch (IOException) { /* geçici klasör temizliği */ }
        catch (UnauthorizedAccessException) { /* aynı */ }
    }

    [Fact]
    public async Task ExportAsync_WritesValidA4TurkishPdf_AndRegistersLibraryItem()
    {
        using var temp = new TempDatabase();
        var (repository, detail) = await CreateTopicAsync(temp);
        var service = new LessonPdfExportService(repository, _root);

        var outcome = await service.ExportAsync(Request(detail, includeAnswerKey: false));

        Assert.True(outcome.Succeeded, outcome.Message);
        Assert.True(outcome.PageCount >= 1, "En az bir sayfa bekleniyor.");
        Assert.NotNull(outcome.FilePath);
        Assert.True(File.Exists(outcome.FilePath), "PDF dosyası diskte olmalı.");
        Assert.NotNull(outcome.LibraryItemId);

        // Gerçek PDF imzası ve kısmi dosya artığı yok.
        var bytes = await File.ReadAllBytesAsync(outcome.FilePath);
        Assert.True(bytes.Length > 128);
        Assert.Equal('%', (char)bytes[0]);
        Assert.Equal('P', (char)bytes[1]);
        Assert.Equal('D', (char)bytes[2]);
        Assert.Equal('F', (char)bytes[3]);
        Assert.Empty(Directory.GetFiles(_root, "*.part"));

        var allText = ReadAllText(outcome.FilePath!);
        Assert.Contains("Sayılar ve İşlemler", allText);
        Assert.Contains("Konu Anlatımı", allText);
        // Türkçe karakterler gerçek yazı tipiyle gömülü ve çıkarılabilir.
        Assert.Contains("ş", allText);
        Assert.Contains("ğ", allText);
        Assert.Contains("ı", allText);
        Assert.Contains("İ", allText);

        using (var document = PdfDocument.Open(outcome.FilePath))
        {
            var firstPage = document.GetPages().First();
            Assert.InRange(firstPage.Width, 590, 600);
            Assert.InRange(firstPage.Height, 835, 850);
            Assert.Equal(outcome.PageCount, document.NumberOfPages);
        }

        var rows = await repository.QueryAsync(
            "SELECT kind, subject_category, path_or_url FROM library_items WHERE id = $id;",
            ("$id", outcome.LibraryItemId!.Value));
        var row = Assert.Single(rows);
        Assert.Equal("pdf", row.Text("kind"));
        Assert.Equal(LessonPdfExportService.LibraryCategory, row.Text("subject_category"));
        Assert.Equal(Path.GetFullPath(outcome.FilePath!), Path.GetFullPath(row.Text("path_or_url") ?? ""));
    }

    [Fact]
    public async Task ExportAsync_AnswerKeyToggle_ControlsSolutionContent()
    {
        using var temp = new TempDatabase();
        var (repository, detail) = await CreateTopicAsync(temp);
        var service = new LessonPdfExportService(repository, _root);

        var withoutKey = await service.ExportAsync(Request(detail, includeAnswerKey: false));
        var withKey = await service.ExportAsync(Request(detail, includeAnswerKey: true));

        Assert.True(withoutKey.Succeeded, withoutKey.Message);
        Assert.True(withKey.Succeeded, withKey.Message);

        var plainText = ReadAllText(withoutKey.FilePath!);
        var fullText = ReadAllText(withKey.FilePath!);

        // Cevapsız sürüm çözüm anahtarını içermez.
        Assert.DoesNotContain("Doğru cevap:", plainText);
        Assert.DoesNotContain("Çözüm:", plainText);
        // Cevap anahtarı sürümü gerçek cevap ve açıklamayı taşır.
        Assert.Contains("Doğru cevap:", fullText);
        Assert.Contains("Açıklama:", fullText);
        Assert.Contains("Çözüm:", fullText);
    }

    [Fact]
    public async Task ExportAsync_SectionSelection_ExcludesDeselectedSections()
    {
        using var temp = new TempDatabase();
        var (repository, detail) = await CreateTopicAsync(temp);
        var service = new LessonPdfExportService(repository, _root);

        var outcome = await service.ExportAsync(new LessonPdfExportRequest(
            "tyt-mat-01", detail.Title, "TYT Matematik", detail,
            ["konu"], IncludeAnswerKey: false));

        Assert.True(outcome.Succeeded, outcome.Message);
        var text = ReadAllText(outcome.FilePath!);

        Assert.Contains("Konu Anlatımı", text);
        Assert.DoesNotContain("Formüller ve Kurallar", text);
        Assert.DoesNotContain("Örnekler", text);
        Assert.DoesNotContain("Alıştırmalar", text);
        Assert.DoesNotContain("Mini Test", text);
        Assert.DoesNotContain("Sık Yapılan Hatalar", text);
        Assert.DoesNotContain("Notlarım", text);
    }

    [Fact]
    public async Task ExportAsync_WithNoMatchingContent_FailsWithoutWritingAnything()
    {
        using var temp = new TempDatabase();
        var (repository, detail) = await CreateTopicAsync(temp);
        var empty = detail with
        {
            Summary = string.Empty,
            Objectives = string.Empty,
            Prerequisites = string.Empty,
            Explanation = string.Empty,
            Examples = string.Empty,
            Rules = string.Empty,
            CommonMistakes = string.Empty,
            Exercise = string.Empty,
            Note = string.Empty,
            Questions = [],
            Exercises = [],
            StepContents = []
        };

        var service = new LessonPdfExportService(repository, _root);
        var outcome = await service.ExportAsync(new LessonPdfExportRequest(
            "tyt-mat-01", empty.Title, "TYT Matematik", empty,
            ["konu", "ornek", "formul"], IncludeAnswerKey: true));

        Assert.False(outcome.Succeeded);
        Assert.Null(outcome.FilePath);
        Assert.Null(outcome.LibraryItemId);
        Assert.Contains("içerik bulunamadı", outcome.Message);
        Assert.False(Directory.Exists(_root) && Directory.EnumerateFiles(_root).Any(),
            "Başarısız üretimde diske hiçbir dosya yazılmamalı.");
    }

    [Fact]
    public async Task ListAsync_ReturnsOnlyMatchingTopicFiles()
    {
        using var temp = new TempDatabase();
        var (repository, detail) = await CreateTopicAsync(temp);
        var service = new LessonPdfExportService(repository, _root);

        var outcome = await service.ExportAsync(Request(detail, includeAnswerKey: false));
        Assert.True(outcome.Succeeded, outcome.Message);

        var mine = await service.ListAsync("tyt-mat-01");
        var file = Assert.Single(mine);
        Assert.Equal(outcome.LibraryItemId, file.LibraryItemId);
        Assert.True(file.FileExists);

        Assert.Empty(await service.ListAsync("tyt-mat-02"));
        Assert.Empty(await service.ListAsync(null));
        Assert.Empty(await service.ListAsync(""));
    }

    [Fact]
    public async Task LessonViewModel_CreatesPdf_ListsIt_AndRendersPreview()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();

        var content = new EducationContentService(repository);
        var learning = new LearningHubViewModel(content, repository);
        await learning.LoadAsync();

        var viewModel = new LessonViewModel(
            learning,
            new AiTutorViewModel(repository, content),
            pdf: new LessonPdfExportService(repository, _root),
            pdfRenderer: new PdfDocumentService());

        await learning.SelectTopicCommand.ExecuteAsync(
            learning.Topics.Single(topic => topic.Key == "tyt-mat-01"));
        await WaitUntilAsync(() => learning.Detail is not null);

        // Henüz üretilmedi: dürüst boş durum.
        Assert.False(viewModel.HasLessonPdfs);
        Assert.NotNull(viewModel.PdfSections);
        Assert.Equal(7, viewModel.PdfSections.Count);
        Assert.All(viewModel.PdfSections, section => Assert.True(section.IsSelected));

        await viewModel.CreateLessonPdfCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasLessonPdfs);
        var item = Assert.Single(viewModel.LessonPdfs);
        Assert.True(item.FileExists);
        Assert.Contains("kütüphaneye eklendi", viewModel.PdfStatus);

        // Önizleme gerçek PNG olarak üretilir.
        Assert.NotNull(viewModel.PdfPreviewPng);
        var png = viewModel.PdfPreviewPng!;
        Assert.True(png.Length > 8);
        Assert.Equal((byte)0x89, png[0]);
        Assert.Equal((byte)'P', png[1]);
        Assert.Equal((byte)'N', png[2]);
        Assert.Equal((byte)'G', png[3]);
        Assert.NotNull(viewModel.PdfPreviewImage);

        // Dosyası olmayan kayıt açılamaz ve dürüst hata üretir.
        viewModel.OpenLessonPdfCommand.Execute(
            new LessonPdfItemViewModel(0, "Kayıp dosya", Path.Combine(_root, "yok.pdf"), "", false));
        Assert.Contains("bulunamadı", viewModel.PdfStatus);
    }

    private static LessonPdfExportRequest Request(TopicDetail detail, bool includeAnswerKey) =>
        new("tyt-mat-01", detail.Title, "TYT Matematik", detail,
            LessonPdfExportService.CreateSections().Select(section => section.Key).ToList(),
            includeAnswerKey);

    private static async Task<(EntityRepository Repository, TopicDetail Detail)> CreateTopicAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var detail = await new EducationContentService(repository).GetTopicAsync("tyt-mat-01");
        Assert.NotNull(detail);
        return (repository, detail);
    }

    private static string ReadAllText(string path)
    {
        using var document = PdfDocument.Open(path);
        return string.Join("\n", document.GetPages().Select(page => page.Text));
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var attempt = 0; attempt < 400 && !condition(); attempt++)
        {
            await Task.Delay(25);
        }

        Assert.True(condition(), "Beklenen durum zaman içinde oluşmadı.");
    }
}
