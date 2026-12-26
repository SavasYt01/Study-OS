using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace StudyOS.App.Services;

/// <summary>
/// freeCodeCamp Curriculum GraphQL API'sinden yalnızca katalog metaverisi alır
/// (müfredat süper blokları ve bölüm başlıkları). API alfa aşamasındadır;
/// şema veya endpoint değiştiğinde sağlayıcı hata raporlar, sahte veri üretmez.
/// Ders metni, alıştırma içeriği indirilmez ve yeniden yayımlanmaz.
/// </summary>
public sealed class FreeCodeCampCurriculumProvider : IEducationSourceProvider
{
    public const string DefaultEndpoint = "https://curriculum-db.freecodecamp.org/";
    private const string LicenseType = "CC BY-NC-SA 4.0 (yalnızca metadata/bağlantı)";
    private const string LicenseUrl = "https://creativecommons.org/licenses/by-nc-sa/4.0/";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;
    private readonly string _endpoint;

    /// <summary>Testler için HttpClient enjekte edilebilir; üretimde varsayılan endpoint kullanılır.</summary>
    public FreeCodeCampCurriculumProvider(HttpClient? httpClient = null, string endpoint = DefaultEndpoint)
    {
        _http = httpClient ?? new HttpClient();
        _endpoint = string.IsNullOrWhiteSpace(endpoint) ? DefaultEndpoint : endpoint;
    }

    public string ProviderId => "freecodecamp-curriculum";
    public string DisplayName => "freeCodeCamp Curriculum (GraphQL metadata)";
    public SourceCapabilities Capabilities => SourceCapabilities.MetadataOnly | SourceCapabilities.LinkOnly;

    public async Task<SourceSearchResult> SearchAsync(
        SourceSearchRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        try
        {
            var superblocks = await QuerySuperblocksAsync(cancellationToken);
            var query = request.Query.Trim();
            var take = Math.Clamp(request.Take, 1, 100);
            var items = superblocks
                .Where(sb => query.Length == 0 ||
                    sb.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    sb.DashedName.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Take(take)
                .Select(ToItem)
                .ToList();
            return new SourceSearchResult(ProviderId, items);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or InvalidOperationException
            or TaskCanceledException)
        {
            return new SourceSearchResult(ProviderId, [],
                Error: "freeCodeCamp metaverisi alınamadı: " + ex.Message);
        }
    }

    public async Task<SourceDetailResult> GetDetailsAsync(
        string sourceId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sourceId))
        {
            throw new ArgumentException("Kaynak kimliği boş olamaz.", nameof(sourceId));
        }

        try
        {
            const string query =
                "query($name: String!) { superblock(dashedName: $name) { name dashedName blocks blockObjects { name dashedName } } }";
            using var doc = await PostGraphQLAsync(query, new { name = sourceId }, cancellationToken);
            if (!doc.RootElement.TryGetProperty("data", out var data) ||
                !data.TryGetProperty("superblock", out var superblock) ||
                superblock.ValueKind != JsonValueKind.Object)
            {
                throw new KeyNotFoundException($"'{sourceId}' süper bloğu freeCodeCamp müfredatında bulunamadı.");
            }

            var title = superblock.TryGetProperty("name", out var nameElement)
                ? nameElement.GetString() ?? sourceId : sourceId;
            var blockCount = 0;
            var firstBlocks = new List<string>();
            // 2026-12 şeması: blocks artık string dizisi (dashedName'ler);
            // okunur başlıklar blockObjects üzerinden alınır.
            if (superblock.TryGetProperty("blocks", out var blocks) && blocks.ValueKind == JsonValueKind.Array)
            {
                blockCount = blocks.GetArrayLength();
            }
            if (superblock.TryGetProperty("blockObjects", out var blockObjects) &&
                blockObjects.ValueKind == JsonValueKind.Array)
            {
                foreach (var block in blockObjects.EnumerateArray().Take(5))
                {
                    if (block.TryGetProperty("name", out var blockName) &&
                        !string.IsNullOrWhiteSpace(blockName.GetString()))
                    {
                        firstBlocks.Add(blockName.GetString()!);
                    }
                }
            }

            var description = $"{title} — {blockCount} bölüm.";
            if (firstBlocks.Count > 0)
            {
                description += " İlk bölümler: " + string.Join(" · ", firstBlocks);
            }
            description += " Yalnızca metadata ve resmî bağlantı; ders içeriği indirilmez.";

            return new SourceDetailResult(
                sourceId, title, UrlFor(sourceId), Capabilities, description,
                ProviderId, Subject: "Yazılım", Topic: "Programlama", ResourceType: "Curriculum",
                LicenseType: LicenseType, LicenseUrl: LicenseUrl, Attribution: "freeCodeCamp",
                IsOfficial: true, Language: "en", ProviderName: DisplayName,
                ExamType: "Yazılım", AccessType: "Free");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or InvalidOperationException
            or TaskCanceledException)
        {
            return new SourceDetailResult(
                sourceId, sourceId, UrlFor(sourceId), Capabilities,
                ProviderId: ProviderId, Error: "freeCodeCamp detayı alınamadı: " + ex.Message,
                LicenseType: LicenseType, LicenseUrl: LicenseUrl, Attribution: "freeCodeCamp",
                IsOfficial: true, Language: "en", ProviderName: DisplayName);
        }
    }

    public Task<SourceImportResult> ImportAsync(
        SourceImportRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new SourceImportResult(
            false, request.SourceId,
            Error: "Bu sağlayıcı yalnızca GraphQL metaverisi ve resmî bağlantı sunar; içerik indirme yeteneği yok.",
            Message: "freeCodeCamp ders içeriği CC BY-NC-SA lisansı nedeniyle Study OS içinde yeniden yayımlanmaz."));
    }

    private async Task<IReadOnlyList<SuperblockRef>> QuerySuperblocksAsync(CancellationToken cancellationToken)
    {
        // 2026-12 şeması: curriculum { superblocks { dashedName title } } kaldırıldı;
        // üst düzey superblocks alanı { name, dashedName } nesneleri döndürür.
        const string query = "query { superblocks { name dashedName } }";
        using var doc = await PostGraphQLAsync(query, variables: null, cancellationToken);
        if (!doc.RootElement.TryGetProperty("data", out var data) ||
            !data.TryGetProperty("superblocks", out var blocks) ||
            blocks.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException(
                "GraphQL yanıtı şeması beklenenden farklı (superblocks listesi yok).");
        }

        var result = new List<SuperblockRef>();
        foreach (var block in blocks.EnumerateArray())
        {
            var dashedName = block.TryGetProperty("dashedName", out var dashed) ? dashed.GetString() : null;
            var title = block.TryGetProperty("name", out var titleElement) ? titleElement.GetString() : null;
            if (string.IsNullOrWhiteSpace(dashedName) || string.IsNullOrWhiteSpace(title))
            {
                continue;
            }
            result.Add(new SuperblockRef(dashedName, title));
        }
        return result;
    }

    private async Task<JsonDocument> PostGraphQLAsync(
        string query, object? variables, CancellationToken cancellationToken)
    {
        using var response = await PostOnceAsync(query, variables, cancellationToken, _endpoint);
        if (response.StatusCode == HttpStatusCode.NotFound &&
            !_endpoint.Contains("graphql", StringComparison.OrdinalIgnoreCase))
        {
            // Bazı dağıtımlarda GraphQL uç noktası /graphql alt yolundadır.
            using var alternate = await PostOnceAsync(
                query, variables, cancellationToken, _endpoint.TrimEnd('/') + "/graphql");
            return await ReadGraphQLResponseAsync(alternate, cancellationToken);
        }
        return await ReadGraphQLResponseAsync(response, cancellationToken);
    }

    private async Task<HttpResponseMessage> PostOnceAsync(
        string query, object? variables, CancellationToken cancellationToken, string endpoint)
    {
        object payload = variables is null ? new { query } : new { query, variables };
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        using var content = new StringContent(json, Encoding.UTF8);
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        return await _http.PostAsync(endpoint, content, cancellationToken);
    }

    private static async Task<JsonDocument> ReadGraphQLResponseAsync(
        HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"GraphQL endpoint HTTP {(int)response.StatusCode} döndü.");
        }

        var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        if (document.RootElement.TryGetProperty("errors", out var errors) &&
            errors.ValueKind == JsonValueKind.Array && errors.GetArrayLength() > 0)
        {
            var message = errors[0].TryGetProperty("message", out var messageElement)
                ? messageElement.GetString() : "bilinmeyen GraphQL hatası";
            document.Dispose();
            throw new InvalidOperationException("GraphQL hatası: " + message);
        }
        return document;
    }

    private SourceSearchItem ToItem(SuperblockRef superblock) => new(
        superblock.DashedName, superblock.Title, UrlFor(superblock.DashedName),
        Description: $"freeCodeCamp müfredat süper bloğu. Yalnızca metadata ve resmî bağlantı; ders içeriği indirilmez.",
        ProviderId: ProviderId, ProviderName: DisplayName,
        Subject: "Yazılım", Topic: "Programlama",
        Capabilities: Capabilities, ResourceType: "Curriculum",
        LicenseType: LicenseType, LicenseUrl: LicenseUrl, Attribution: "freeCodeCamp",
        IsOfficial: true, Language: "en", ExamType: "Yazılım", AccessType: "Free");

    private static string UrlFor(string dashedName) =>
        $"https://www.freecodecamp.org/learn/{dashedName}/";

    private sealed record SuperblockRef(string DashedName, string Title);
}
