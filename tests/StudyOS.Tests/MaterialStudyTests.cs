using System.IO;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public sealed class MaterialStudyTests
{
    private const string SampleText = """
        # Sayı Sistemleri
        Sayı sistemleri matematiksel işlemlerin temelini oluşturur. Ondalık sistem günlük hayatta kullanılan on tabanlı sistemdir.
        İkili sistem bilgisayarların kullandığı iki tabanlı sayı sistemidir. Bilgisayarlar yalnızca ikili sistemdeki bit değerleriyle çalışır.
        Onaltılı sistem özellikle bellek adreslemesinde kullanılır ve her basamak dört bitten oluşur.
        Bir sayının tabanını değiştirmek için bölme algoritması kullanılır. Bölme algoritması sayıyı tekrar tekrar hedef tabana böler.
        """;

    [Fact]
    public void GenerateFromText_ShortText_ThrowsWithClearMessage()
    {
        var service = new MaterialStudyService();
        var ex = Assert.Throws<InvalidOperationException>(() => service.GenerateFromText("çok kısa"));
        Assert.Contains("çok kısa", ex.Message);
    }

    [Fact]
    public void GenerateFromText_ProducesSummaryConceptsCardsAndTest()
    {
        var service = new MaterialStudyService();
        var result = service.GenerateFromText(SampleText, "Sayı Sistemleri");

        Assert.Equal("Sayı Sistemleri", result.Title);
        Assert.False(string.IsNullOrWhiteSpace(result.Summary));
        Assert.NotEmpty(result.Concepts);
        Assert.NotEmpty(result.Flashcards);
        Assert.NotEmpty(result.MiniTest);
        Assert.NotEmpty(result.ReviewQuestions);

        // Mini test: 4 şık + doğru indeks aralıkta + boşluk soru formatı.
        Assert.All(result.MiniTest, q =>
        {
            Assert.Equal(4, q.Options.Count);
            Assert.InRange(q.CorrectIndex, 0, 3);
            Assert.Contains("_____", q.Question);
        });

        // Her bilgi kartı kavramı içerir ve AI etiketi sabittir.
        Assert.All(result.Flashcards, c => Assert.False(string.IsNullOrWhiteSpace(c.Front)));
        Assert.Contains("kural tabanlı", MaterialStudyResult.AiGeneratedLabel);
        Assert.Contains("Yapıştırılan metin", result.SourceLabel);
    }

    [Fact]
    public async Task GenerateFromFileAsync_TxtFile_ProducesResult()
    {
        var path = Path.Combine(Path.GetTempPath(), $"StudyOS_Material_{Guid.NewGuid():N}.txt");
        try
        {
            await File.WriteAllTextAsync(path, SampleText);
            var service = new MaterialStudyService();
            var result = await service.GenerateFromFileAsync(path);
            Assert.Contains(Path.GetFileName(path), result.SourceLabel);
            Assert.NotEmpty(result.Concepts);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task GenerateFromFileAsync_PdfExtension_ThrowsUnsupported()
    {
        var path = Path.Combine(Path.GetTempPath(), $"StudyOS_Material_{Guid.NewGuid():N}.pdf");
        try
        {
            await File.WriteAllTextAsync(path, "sahte pdf");
            var service = new MaterialStudyService();
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.GenerateFromFileAsync(path));
            Assert.Contains("TXT ve MD", ex.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task GenerateFromFileAsync_MissingFile_ThrowsFileNotFound()
    {
        var service = new MaterialStudyService();
        var missing = Path.Combine(Path.GetTempPath(), "yok_boyle_dosya_" + Guid.NewGuid().ToString("N") + ".txt");
        await Assert.ThrowsAsync<FileNotFoundException>(() => service.GenerateFromFileAsync(missing));
    }

    [Fact]
    public void GenerateFromText_DeterministicOutput()
    {
        var service = new MaterialStudyService();
        var first = service.GenerateFromText(SampleText, "T");
        var second = service.GenerateFromText(SampleText, "T");
        Assert.Equal(first.Summary, second.Summary);
        Assert.Equal(first.Concepts, second.Concepts);
        Assert.Equal(first.MiniTest.Count, second.MiniTest.Count);
        Assert.All(first.MiniTest.Zip(second.MiniTest), pair =>
        {
            Assert.Equal(pair.First.Question, pair.Second.Question);
            Assert.Equal(pair.First.CorrectIndex, pair.Second.CorrectIndex);
        });
    }
}
