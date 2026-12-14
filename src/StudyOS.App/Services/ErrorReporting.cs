using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Uygulama genelinde hataların tek noktadan raporlanması için arayüz.
/// Amaç sessiz <c>catch</c> bloklarını kaldırmak: bir işlem başarısız olduğunda
/// hata en azından <c>app_errors</c> tablosuna yazılır ve çağıran taraf bilgilendirilir.
/// Raporlama asla çağıran işlemi yeniden fırlatmaz; kullanıcı akışı bozulmaz.
/// </summary>
public interface IErrorReporter
{
    /// <summary>Hatayı kaydeder; kullanıcıya gösterilecek kısa mesajı döndürür.</summary>
    Task<string> ReportAsync(Exception exception, string source, string? userMessage = null);

    /// <summary>Metin tabanlı hatayı kaydeder; kullanıcıya gösterilecek kısa mesajı döndürür.</summary>
    Task<string> ReportAsync(string message, string source, string? userMessage = null);
}

/// <summary>
/// <see cref="EntityRepository.LogErrorAsync"/> üzerine ince bir katman. Testlerde
/// sahte bir uygulama ile değiştirilebilir; üretimde hata <c>app_errors</c>'a yazılır.
/// </summary>
public sealed class AppErrorReporter(EntityRepository repository) : IErrorReporter
{
    private const string DefaultUserMessage = "İşlem tamamlanamadı. Ayrıntı kayıt defterine yazıldı.";

    public async Task<string> ReportAsync(Exception exception, string source, string? userMessage = null)
    {
        var detail = $"{source}: {exception.GetType().Name}: {exception.Message}\n{exception.StackTrace}";
        return await ReportAsync(detail, source, userMessage);
    }

    public async Task<string> ReportAsync(string message, string source, string? userMessage = null)
    {
        try
        {
            await repository.LogErrorAsync(message, source);
        }
        catch
        {
            // Hata kaydı yazılamazsa bile çağıran akış durdurulmaz; bu, raporlamanın
            // kendisinin uygulamayı kilitlememesi için bilinçli bir son savunma hattıdır.
        }

        return userMessage ?? DefaultUserMessage;
    }
}

/// <summary>Testlerde ve UI dışı senaryolarda kullanılan, hiçbir yere yazmayan raporlayıcı.</summary>
public sealed class NullErrorReporter : IErrorReporter
{
    public Task<string> ReportAsync(Exception exception, string source, string? userMessage = null) =>
        Task.FromResult(userMessage ?? "İşlem tamamlanamadı.");

    public Task<string> ReportAsync(string message, string source, string? userMessage = null) =>
        Task.FromResult(userMessage ?? "İşlem tamamlanamadı.");
}
