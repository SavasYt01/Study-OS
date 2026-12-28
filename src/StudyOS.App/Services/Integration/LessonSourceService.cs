using System.Text;

namespace StudyOS.App.Services.Integration;

/// <summary>Birleşik ders kaynağı türü; kartta etiket olarak gösterilir.</summary>
public enum LessonSourceKind
{
    Video,
    Pdf,
    Kitap,
    Makale,
}

/// <summary>
/// Konu araması için birleşik internet kaynağı sonucu. Her öğe yalnızca üst veri
/// ve bağlantı taşır; içerik indirilmez veya yeniden yayımlanmaz.
/// </summary>
public sealed record LessonSourceItem(
    LessonSourceKind Kind,
    string Title,
    string Subtitle,
    string Url,
    string Provider,
    string LicenseLabel,
    string? SourceId = null)
{
    public string KindLabel => Kind switch
    {
        LessonSourceKind.Video => "Video",
        LessonSourceKind.Pdf => "PDF",
        LessonSourceKind.Kitap => "Kitap",
        LessonSourceKind.Makale => "Makale",
        _ => "Kaynak",
    };

    /// <summary>
    /// İndirme yalnızca Internet Archive PDF/video sonuçlarında sunulur;
    /// diğer sağlayıcılar yalnızca bağlantı (lisans) sağlar.
    /// </summary>
    public bool CanDownload => SourceId is not null &&
        (Kind == LessonSourceKind.Pdf || Kind == LessonSourceKind.Video);
}

/// <summary>Birleşik arama sonucu: en az bir sağlayıcı başarılıysa Succeeded=true.</summary>
public sealed record LessonSourceSearchOutcome(
    bool Succeeded, string StatusMessage, IReadOnlyList<LessonSourceItem> Items);

/// <summary>
/// Bir konu başlığını birden çok anahtarsız/ücretsiz kaynağa aynı anda sorar:
/// Internet Archive (PDF + video), Open Library (kitap), Wikipedia (makale),
/// arXiv (bilimsel makale) ve — yalnızca kullanıcı anahtarı varsa — YouTube (video).
/// Sağlayıcılar birbirinden yalıtılmıştır: biri hata verirse diğerleri sonuç
/// dönmeye devam eder; asla sahte veri üretilmez.
/// </summary>
public sealed class LessonSourceService
{
    public const string ArchiveLicense =
        "Internet Archive — açık erişim; telif durumu esere göre değişir.";
    public const string OpenLibraryLicense =
        "Open Library — kitap kaydı ve bağlantısı; içerik lisansı esere göre değişir.";

    private readonly OpenLibraryService _openLibrary;
    private readonly WikimediaService _wikimedia;
    private readonly ArchiveOrgService _archiveOrg;
    private readonly YouTubeService _youTube;
    private readonly ArxivService _arxiv;

    public LessonSourceService(
        OpenLibraryService? openLibrary = null,
        WikimediaService? wikimedia = null,
        ArchiveOrgService? archiveOrg = null,
        YouTubeService? youTube = null,
        ArxivService? arxiv = null)
    {
        _openLibrary = openLibrary ?? new OpenLibraryService();
        _wikimedia = wikimedia ?? new WikimediaService();
        _archiveOrg = archiveOrg ?? new ArchiveOrgService();
        _youTube = youTube ?? new YouTubeService();
        _arxiv = arxiv ?? new ArxivService();
    }

    public async Task<LessonSourceSearchOutcome> SearchAsync(
        string query, string? youTubeApiKey = null, CancellationToken cancellationToken = default)
    {
        var trimmed = (query ?? "").Trim();
        if (trimmed.Length < 3)
        {
            return new LessonSourceSearchOutcome(
                false, "Arama için en az üç karakter yaz.", []);
        }

        // Tüm sağlayıcılar paralel ve yalıtılmış çalışır; birinin hatası
        // diğerlerini etkilemez (hata fırlatılmaz, sonuç boş döner).
        var archiveTask = _archiveOrg.SearchAsync(trimmed, cancellationToken);
        var openLibraryTask = _openLibrary.SearchAsync(trimmed, cancellationToken);
        var wikimediaTask = _wikimedia.SearchAsync(trimmed, cancellationToken);
        var arxivTask = _arxiv.SearchAsync(trimmed, cancellationToken);
        var youTubeTask = !string.IsNullOrWhiteSpace(youTubeApiKey)
            ? _youTube.SearchAsync(trimmed, youTubeApiKey, cancellationToken)
            : Task.FromResult<YouTubeSearchOutcome?>(null);

        var archive = await archiveTask;
        var openLibrary = await openLibraryTask;
        var wikimedia = await wikimediaTask;
        var arxiv = await arxivTask;
        var youTube = await youTubeTask;

        var items = new List<LessonSourceItem>();
        var succeededProviders = new List<string>();
        var failedProviders = new List<string>();

        if (archive.Succeeded)
        {
            succeededProviders.Add("Internet Archive");
            // Video ve PDF karışık gelir; video önce — kullanıcı video/PDF ister.
            foreach (var item in archive.Items.Where(i => i.IsVideo).Take(3))
            {
                items.Add(new LessonSourceItem(
                    LessonSourceKind.Video, item.Title,
                    $"{item.Creator} · Internet Archive video",
                    item.DetailUrl, "Internet Archive", ArchiveLicense,
                    SourceId: item.Identifier));
            }
            foreach (var item in archive.Items.Where(i => !i.IsVideo).Take(3))
            {
                var year = string.IsNullOrWhiteSpace(item.Year) ? "" : $" · {item.Year}";
                items.Add(new LessonSourceItem(
                    LessonSourceKind.Pdf, item.Title,
                    $"{item.Creator}{year} · PDF/metin",
                    item.DetailUrl, "Internet Archive", ArchiveLicense,
                    SourceId: item.Identifier));
            }
        }
        else
        {
            failedProviders.Add("Internet Archive");
        }

        if (youTube is { Succeeded: true })
        {
            succeededProviders.Add("YouTube");
            foreach (var video in youTube.Videos.Take(3))
            {
                var published = string.IsNullOrWhiteSpace(video.PublishedLabel)
                    ? "" : $" · {video.PublishedLabel}";
                items.Add(new LessonSourceItem(
                    LessonSourceKind.Video, video.Title,
                    $"{video.Channel}{published} · YouTube",
                    $"https://www.youtube.com/watch?v={Uri.EscapeDataString(video.VideoId)}",
                    "YouTube", "YouTube — video bağlantısı; içerik YouTube'da açılır."));
            }
        }
        else if (youTube is not null)
        {
            // Anahtar yoksa hata sayılır ama sessizce geçilir (zorunlu değil).
            failedProviders.Add("YouTube");
        }

        if (openLibrary.Succeeded)
        {
            succeededProviders.Add("Open Library");
            foreach (var book in openLibrary.Books.Take(3))
            {
                var year = book.FirstYear is null ? "" : $" · {book.FirstYear}";
                items.Add(new LessonSourceItem(
                    LessonSourceKind.Kitap, book.Title,
                    $"{book.Authors}{year}",
                    book.DetailUrl, "Open Library", OpenLibraryLicense));
            }
        }
        else
        {
            failedProviders.Add("Open Library");
        }

        if (wikimedia.Succeeded)
        {
            succeededProviders.Add("Wikipedia");
            foreach (var page in wikimedia.Results.Take(3))
            {
                items.Add(new LessonSourceItem(
                    LessonSourceKind.Makale, page.Title,
                    Truncate(page.Snippet, 220),
                    page.PageUrl, "Wikipedia (Türkçe)", WikimediaService.LicenseLabel));
            }
        }
        else
        {
            failedProviders.Add("Wikipedia");
        }

        if (arxiv.Succeeded)
        {
            succeededProviders.Add("arXiv");
            foreach (var paper in arxiv.Papers.Take(3))
            {
                var year = paper.PublishedLabel.Length >= 4
                    ? $" · {paper.PublishedLabel[..4]}"
                    : "";
                var authorLabel = string.IsNullOrWhiteSpace(paper.Authors)
                    ? "Bilimsel makale"
                    : paper.Authors;
                items.Add(new LessonSourceItem(
                    LessonSourceKind.Makale, paper.Title,
                    $"{authorLabel}{year} · arXiv",
                    paper.DetailUrl, "arXiv", ArxivService.LicenseLabel));
            }
        }
        else
        {
            failedProviders.Add("arXiv");
        }

        if (succeededProviders.Count == 0)
        {
            var reason = failedProviders.Count > 0
                ? string.Join("; ", new[]
                    { archive.ErrorMessage, openLibrary.ErrorMessage, wikimedia.ErrorMessage, arxiv.ErrorMessage }
                    .Where(m => !string.IsNullOrWhiteSpace(m)))
                : "Bilinmeyen hata.";
            return new LessonSourceSearchOutcome(
                false,
                string.IsNullOrWhiteSpace(reason)
                    ? "İnternet kaynaklarına şu an ulaşılamadı; çevrimdışı olabilirsin."
                    : reason,
                []);
        }

        var status = $"{items.Count} kaynak bulundu — {string.Join(", ", succeededProviders)}.";
        if (failedProviders.Count > 0)
        {
            status += $" ({string.Join(", ", failedProviders)} şu an ulaşılamadı.)";
        }
        return new LessonSourceSearchOutcome(true, status, items);
    }

    private static string Truncate(string? text, int maxLength)
    {
        var value = (text ?? "").Trim();
        if (value.Length <= maxLength) return value;
        return value[..maxLength].TrimEnd() + "…";
    }
}
