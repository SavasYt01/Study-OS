using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P1-01 — PDF hash/metin çıkarımı/analizinin asenkron ve iptal edilebilir olması:
/// iptal bozuk PDF hatasına dönüştürülmez, yarım taslak kaydedilmez,
/// sayfa bazlı ilerleme bildirimi çalışır.
/// </summary>
public sealed class PdfAsyncAnalysisTests
{
    private static string WritePdf(string directory) =>
        PdfTestFiles.WriteTextPdf(Path.Combine(directory, "async.pdf"),
            "Kesirler butununu es parcalara bolme fikridir. Pay ust kisma payda alt kisma denir.");

    [Fact]
    public async Task Extract_CanceledToken_ThrowsOperationCanceled_NotInvalidData()
    {
        using var temp = new TempDatabase();
        var path = WritePdf(temp.DirectoryPath);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Task.Run(() =>
            new PdfTextExtractionService().Extract(path, null, cts.Token)));
    }

    [Fact]
    public void Extract_PageProgress_ReportsEveryAnalyzedPage()
    {
        using var temp = new TempDatabase();
        var path = WritePdf(temp.DirectoryPath);
        var progress = new System.Collections.Generic.List<int>();

        var extraction = new PdfTextExtractionService().Extract(path, progress.Add, CancellationToken.None);

        Assert.Equal(extraction.Pages.Count, progress.Count);
        Assert.Equal(extraction.Pages.Count, progress.Last());
        Assert.True(extraction.Pages.Count > 0);
    }

    [Fact]
    public async Task CreatePdfDraftAsync_Canceled_Throws_AndNoDraftIsSaved()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var path = WritePdf(temp.DirectoryPath);
        var service = new SourceMaterialDraftService(repository);
        var request = new SourceDraftRequest("Kesirler", "PDF: async.pdf");
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.CreatePdfDraftAsync(path, request, cts.Token));

        var drafts = await repository.QueryAsync("SELECT id FROM material_drafts;");
        Assert.Empty(drafts);
    }

    [Fact]
    public async Task CreatePdfDraftAsync_NormalPath_StillProducesAnalysis()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var path = WritePdf(temp.DirectoryPath);
        var service = new SourceMaterialDraftService(repository);

        var package = await service.CreatePdfDraftAsync(path, new SourceDraftRequest("Kesirler", "PDF: async.pdf"));

        Assert.NotNull(package.Analysis);
        Assert.True(package.Analysis!.TextPages > 0);
        Assert.Contains("Kesirler", package.Body);
    }
}
