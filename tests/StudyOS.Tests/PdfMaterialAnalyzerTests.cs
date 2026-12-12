using System.IO;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

public class PdfMaterialAnalyzerTests
{
    private static PdfTextExtraction Extraction(params (int Page, string Text)[] pages) =>
        new(pages.Length, pages.Select(p => new PdfExtractedPage(p.Page, p.Text)).ToList());

    [Fact]
    public void Analyze_WithTextPages_ProducesHeadingsFormulasAndMaterial()
    {
        var extraction = Extraction(
            (1, "1. Kesirler\nKesirler bütünü eş parçalara bölme fikridir. Bir kesrin üst kısmına pay, alt kısmına payda denir.\n" +
                 "1/2 + 1/3 = 5/6\n" +
                 "Pay ve paydayı aynı sayıyla çarparsak kesrin değeri değişmez."),
            (2, "2. Ondalık Sayılar\nOndalık sayılar kesirlerin ondalık gösterimidir ve sıralamada kullanılır.\n" +
                 "0,5 × 10 = 5"));

        var analyzer = new PdfMaterialAnalyzer();
        var analysis = analyzer.Analyze("TYT Matematik Notu", extraction);

        Assert.Equal("TYT Matematik Notu", analysis.SourceTitle);
        Assert.Equal(2, analysis.TotalPages);
        Assert.Equal(2, analysis.TextPages);
        Assert.False(analysis.IsScanned);
        Assert.Contains(analysis.Headings, h => h.Contains("Kesirler", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(analysis.FormulaCandidates, f => f.Contains('='));
        Assert.Equal(analysis.SourceTitle, analysis.Material.SourceTitle);
        Assert.NotEmpty(analysis.Material.Summary);
        Assert.Equal(GeneratedStudyMaterial.DisclaimerLabel, GeneratedStudyMaterial.DisclaimerLabel);
    }

    [Fact]
    public void Analyze_ScannedPdf_ReportsEmptyTextInsteadOfFabricatingContent()
    {
        var extraction = Extraction((1, ""), (2, "   "));

        var analysis = new PdfMaterialAnalyzer().Analyze("Taranmış Deneme", extraction);

        Assert.True(analysis.IsScanned);
        Assert.Equal(2, analysis.TotalPages);
        Assert.Empty(analysis.Headings);
        Assert.Empty(analysis.FormulaCandidates);
        Assert.Contains("metin çıkarılamadı", analysis.Material.Summary);
    }

    [Fact]
    public void Extract_MissingFile_ThrowsFileNotFoundException()
    {
        var service = new PdfTextExtractionService();
        Assert.Throws<FileNotFoundException>(
            () => service.Extract(Path.Combine(Path.GetTempPath(), "studyos-olmayan-dosya.pdf")));
    }

    [Fact]
    public void ExtractHeadings_OnlyReturnsLinesFromSourceText()
    {
        var extraction = Extraction(
            (1, "ÜNİTE 3\nFizikte Kuvvet\nKuvvet cisimlerin ivme kazanmasını sağlayan etkidir ve Newton'un ikinci yasasıyla tanımlanır.\n" +
                 "F = m × a\nKuvvet birimi newton'dur."));

        var headings = PdfMaterialAnalyzer.ExtractHeadings(extraction.Pages);

        Assert.Contains(headings, h => h.Contains("ÜNİTE 3", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(headings, h => h.Contains("uydurma", StringComparison.OrdinalIgnoreCase));
        // Uzun cümle satırları başlık sayılmaz.
        Assert.DoesNotContain(headings, h => h.Length > 120);
    }

    [Fact]
    public void ExtractFormulas_CollectsEquationLines()
    {
        var formulas = PdfMaterialAnalyzer.ExtractFormulas(
            "F = m × a\nBu bir açıklama cümlesidir ve formül değildir.\nE = mc²\nv = 20 m/s");

        Assert.Contains(formulas, f => f.StartsWith("F = m"));
        Assert.Contains(formulas, f => f.StartsWith("E ="));
        Assert.DoesNotContain(formulas, f => f.Contains("açıklama cümlesidir"));
    }
}
