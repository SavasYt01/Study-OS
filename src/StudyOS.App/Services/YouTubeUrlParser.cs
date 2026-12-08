namespace StudyOS.App.Services;

/// <summary>
/// YouTube bağlantı biçimlerini ayrıştırır. Ağ isteği yapmaz; yalnızca
/// URL sözdiziminden video/playlist kimliğini çıkarır. Offline-first ilkeye
/// uygun olarak API anahtarı gerektirmez.
/// </summary>
public static class YouTubeUrlParser
{
    /// <summary>Video kimliği: 11 karakter, [A-Za-z0-9_-].</summary>
    private static readonly System.Text.RegularExpressions.Regex VideoIdPattern =
        new("^[A-Za-z0-9_-]{11}$", System.Text.RegularExpressions.RegexOptions.Compiled);

    /// <summary>Playlist kimliği: PL…, OLAK5uy…, UU…, RD… vb.; harf-rakam ve _-.</summary>
    private static readonly System.Text.RegularExpressions.Regex PlaylistIdPattern =
        new("^[A-Za-z0-9_-]{12,64}$", System.Text.RegularExpressions.RegexOptions.Compiled);

    public sealed record ParsedUrl(string? VideoId, string? PlaylistId)
    {
        public bool HasAny => VideoId is not null || PlaylistId is not null;
    }

    /// <summary>
    /// Bilinen YouTube URL biçimlerini tanır:
    /// youtube.com/watch?v=ID, youtu.be/ID, /shorts/ID, /embed/ID, /live/ID,
    /// music.youtube.com/watch?v=ID ve her türlü &amp;list=PID ekini ayrıştırır.
    /// youtube.com/playlist?list=PID biçimi yalnızca playlist döndürür.
    /// </summary>
    public static ParsedUrl Parse(string? input)
    {
        var url = input?.Trim();
        if (string.IsNullOrEmpty(url)) return new(null, null);

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            uri.Host.Length == 0)
        {
            return new(null, null);
        }

        var host = uri.Host.ToLowerInvariant();
        var isYouTube = host is "youtube.com" or "www.youtube.com" or "m.youtube.com"
            or "music.youtube.com" or "youtu.be" or "www.youtu.be";
        if (!isYouTube) return new(null, null);

        string? videoId = null;
        string? playlistId = null;

        if (host.EndsWith("youtu.be", StringComparison.OrdinalIgnoreCase))
        {
            var segment = uri.AbsolutePath.Trim('/');
            if (VideoIdPattern.IsMatch(segment)) videoId = segment;
        }
        else
        {
            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length == 1 && segments[0] == "playlist")
            {
                // yalnızca playlist sayfası
            }
            else if (segments.Length >= 2 &&
                     segments[0] is "shorts" or "embed" or "live" or "v")
            {
                if (VideoIdPattern.IsMatch(segments[1])) videoId = segments[1];
            }
            else if (uri.Query.Length > 0)
            {
                var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                var v = query.Get("v");
                if (v is not null && VideoIdPattern.IsMatch(v)) videoId = v;
            }
        }

        if (uri.Query.Length > 0)
        {
            var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
            var list = query.Get("list");
            if (list is not null && PlaylistIdPattern.IsMatch(list)) playlistId = list;
        }

        return new(videoId, playlistId);
    }

    /// <summary>Video kimliğinden standart izleme bağlantısı üretir.</summary>
    public static string BuildWatchUrl(string videoId) =>
        $"https://www.youtube.com/watch?v={Uri.EscapeDataString(videoId)}";

    /// <summary>Playlist kimliğinden standart oynatma listesi bağlantısı üretir.</summary>
    public static string BuildPlaylistUrl(string playlistId) =>
        $"https://www.youtube.com/playlist?list={Uri.EscapeDataString(playlistId)}";

    /// <summary>Video + playlist birlikte verilirse videoyu playlist bağlamında açar.</summary>
    public static string BuildWatchUrlInPlaylist(string videoId, string playlistId) =>
        $"https://www.youtube.com/watch?v={Uri.EscapeDataString(videoId)}&list={Uri.EscapeDataString(playlistId)}";

    /// <summary>Kullanıcıya gösterilecek kısa tanım.</summary>
    public static string Describe(ParsedUrl parsed) => (parsed.VideoId, parsed.PlaylistId) switch
    {
        (not null, not null) => "Video + oynatma listesi",
        (not null, null) => "Tek video",
        (null, not null) => "Oynatma listesi",
        _ => "Tanınmayan bağlantı"
    };
}
