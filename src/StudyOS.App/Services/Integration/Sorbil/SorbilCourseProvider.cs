namespace StudyOS.App.Services.Integration.Sorbil;

/// <summary>
/// P22 provider registry'sine manuel Sorbil kurslarını LinkOnly metadata olarak kaydeder.
/// İçerik indirme/import yoktur; "Sorbil'de Aç" yalnızca resmî bağlantıyı açar.
/// </summary>
public sealed class SorbilCourseProvider(SorbilIntegrationService sorbil) : IEducationSourceProvider
{
    public string ProviderId => "sorbil-courses";
    public string DisplayName => "Sorbil Kursları (manuel katalog)";
    public SourceCapabilities Capabilities => SourceCapabilities.LinkOnly | SourceCapabilities.MetadataOnly;

    public async Task<SourceSearchResult> SearchAsync(
        SourceSearchRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        try
        {
            var courses = await sorbil.ListCoursesAsync(cancellationToken: cancellationToken);
            var query = request.Query.Trim();
            var items = courses
                .Where(c => query.Length == 0 ||
                    c.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    c.Category.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Take(Math.Clamp(request.Take, 1, 100))
                .Select(c =>
                {
                    // Boş URL manuel kayıttır; resmî bağlantı kanıtı sayılmaz.
                    var isOfficial = SorbilIntegrationService.IsSorbilUrl(c.Url);
                    var connectionLabel = string.IsNullOrWhiteSpace(c.Url)
                        ? "Manuel kayıt; resmî URL yok, açılırsa Sorbil ana sayfası."
                        : isOfficial
                            ? "Resmî Sorbil bağlantısı."
                            : "DİKKAT: kayıtlı bağlantı harici alan adına işaret ediyor; açılırsa Sorbil ana sayfası açılır.";
                    return new SourceSearchItem(
                        c.CourseKey, c.Title, sorbil.ResolveOpenUrl(c.Url),
                        Description: $"Sorbil · {c.Category}. Manuel kayıtlı kurs; içerik kopyalanmaz. {connectionLabel}",
                        ProviderId: ProviderId, ProviderName: DisplayName,
                        Subject: c.Category, Topic: c.Level ?? "",
                        Capabilities: Capabilities, ResourceType: "Course",
                        LicenseType: "Sorbil kullanım koşulları", Attribution: "Sorbil",
                        IsOfficial: isOfficial, Language: "tr", AccessType: "Premium");
                })
                .ToList();
            return new SourceSearchResult(ProviderId, items);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return new SourceSearchResult(ProviderId, [], Error: "Sorbil kurs kataloğu okunamadı: " + ex.Message);
        }
    }

    public async Task<SourceDetailResult> GetDetailsAsync(
        string sourceId, CancellationToken cancellationToken = default)
    {
        var course = (await sorbil.ListCoursesAsync(cancellationToken: cancellationToken))
            .FirstOrDefault(c => string.Equals(c.CourseKey, sourceId, StringComparison.OrdinalIgnoreCase))
            ?? throw new KeyNotFoundException($"'{sourceId}' Sorbil kursu bulunamadı.");
        var isOfficial = SorbilIntegrationService.IsSorbilUrl(course.Url);
        var connectionLabel = string.IsNullOrWhiteSpace(course.Url)
            ? "Manuel kayıt; resmî URL yok, açılırsa Sorbil ana sayfası."
            : isOfficial
                ? "Resmî Sorbil bağlantısı."
                : "DİKKAT: harici alan adı; resmî sayılmaz.";
        return new SourceDetailResult(
            course.CourseKey, course.Title, sorbil.ResolveOpenUrl(course.Url), Capabilities,
            Description: $"Sorbil · {course.Category} · Manuel kayıtlı çalışma: {course.TotalMinutes} dk. {connectionLabel}",
            ProviderId: ProviderId, Subject: course.Category, ResourceType: "Course",
            LicenseType: "Sorbil kullanım koşulları", Attribution: "Sorbil",
            IsOfficial: isOfficial, Language: "tr", AccessType: "Premium");
    }

    public Task<SourceImportResult> ImportAsync(
        SourceImportRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new SourceImportResult(
            false, request.SourceId,
            Error: "Sorbil sağlayıcısı yalnızca manuel kurs metadata'sı ve resmî bağlantı sunar; içerik indirme yeteneği yok.",
            Message: "Sorbil'de Aç bağlantısı kullanılabilir; otomatik senkronizasyon yoktur."));
    }
}
