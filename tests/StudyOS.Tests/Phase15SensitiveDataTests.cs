using System;
using System.IO;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 15 — hassas veri temizliği: hata kayıtlarına anahtar/token/parola
/// asla yazılmaz; maskeleme kural tabanlıdır ve dürüstçe bildirilir.
/// </summary>
public class Phase15SensitiveDataTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;

    public Phase15SensitiveDataTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public void Redact_MasksOpenAiStyleKeys()
    {
        var text = "İstek başarısız: anahtar sk-abc123DEF456ghi789 ile denendi.";
        var redacted = SensitiveDataRedactor.Redact(text);
        Assert.DoesNotContain("sk-abc123DEF456ghi789", redacted, StringComparison.Ordinal);
        Assert.Contains("sk-****", redacted, StringComparison.Ordinal);
        Assert.False(SensitiveDataRedactor.ContainsSecret(redacted));
    }

    [Fact]
    public void Redact_MasksBearerTokens()
    {
        var text = "Authorization: Bearer eyJhbGciOiJIUzI1NiJ9.payload";
        var redacted = SensitiveDataRedactor.Redact(text);
        Assert.DoesNotContain("eyJhbGciOiJIUzI1NiJ9", redacted, StringComparison.Ordinal);
        Assert.Contains("Bearer ****", redacted, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("api_key=supersecret123")]
    [InlineData("password: GucluParola1")]
    [InlineData("token=abcdef123456")]
    [InlineData("secret: bunuKimseBilmez")]
    public void Redact_MasksKeyValuePairs(string pair)
    {
        var redacted = SensitiveDataRedactor.Redact("Bağlantı hatası: " + pair);
        Assert.False(SensitiveDataRedactor.ContainsSecret(redacted), redacted);
        Assert.DoesNotContain(pair.Split(['=', ':'])[1].Trim(), redacted, StringComparison.Ordinal);
    }

    [Fact]
    public void Redact_MasksConnectionStringPasswords()
    {
        var text = "Data Source=localhost;User Id=admin;Password=hedefParola123;Initial Catalog=db";
        var redacted = SensitiveDataRedactor.Redact(text);
        Assert.DoesNotContain("hedefParola123", redacted, StringComparison.Ordinal);
        Assert.Contains("bağlantı metni maskelendi", redacted, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Redact_KeepsOrdinaryMessagesIntact()
    {
        var text = "Dosya bulunamadı: C:\\dersler\\matematik.pdf (sayfa 12)";
        Assert.Equal(text, SensitiveDataRedactor.Redact(text));
        Assert.False(SensitiveDataRedactor.ContainsSecret(text));
    }

    [Fact]
    public void Redact_NullOrEmpty_IsSafe()
    {
        Assert.Equal(string.Empty, SensitiveDataRedactor.Redact(null));
        Assert.Equal(string.Empty, SensitiveDataRedactor.Redact(string.Empty));
    }

    [Fact]
    public async Task LogErrorAsync_NeverStoresSecrets()
    {
        await _repository.LogErrorAsync(
            "Bağlantı hatası: api_key=supersecret123 ve sk-abc123DEF456ghi denendi",
            "tests.phase15");

        var rows = await _repository.QueryAsync(
            "SELECT message FROM app_errors WHERE source = $s;", ("$s", "tests.phase15"));
        Assert.Single(rows);
        var message = rows[0].Text("message") ?? "";
        Assert.DoesNotContain("supersecret123", message, StringComparison.Ordinal);
        Assert.DoesNotContain("sk-abc123DEF456ghi", message, StringComparison.Ordinal);
        Assert.False(SensitiveDataRedactor.ContainsSecret(message), message);
    }
}
