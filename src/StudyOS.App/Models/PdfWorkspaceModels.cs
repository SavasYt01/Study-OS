using System.Text.Json;

namespace StudyOS.App.Models;

public sealed record PdfLibraryDocument(
    long LibraryItemId,
    string Title,
    string FilePath,
    string SubjectCategory,
    bool FileExists,
    int LastPage,
    double Zoom)
{
    public string StatusLine => FileExists
        ? $"Sayfa {LastPage} · %{(int)Math.Round(Zoom * 100)}"
        : "Dosya bulunamadı (taşınmış veya silinmiş)";
}

public sealed record PdfReadingState(
    long LibraryItemId,
    int LastPage,
    double Zoom);

public sealed record PdfBookmark(
    long Id,
    long LibraryItemId,
    int Page,
    string Label,
    string CreatedAt)
{
    public string Display => string.IsNullOrWhiteSpace(Label)
        ? $"Sayfa {Page}"
        : $"Sayfa {Page} · {Label}";
}

public sealed record PdfNormPoint(double X, double Y);

public sealed record PdfAnnotationGeometry(
    double X = 0,
    double Y = 0,
    double Width = 0,
    double Height = 0,
    IReadOnlyList<PdfNormPoint>? Points = null)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    public static PdfAnnotationGeometry FromJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new PdfAnnotationGeometry();
        try
        {
            return JsonSerializer.Deserialize<PdfAnnotationGeometry>(json, JsonOptions)
                   ?? new PdfAnnotationGeometry();
        }
        catch (JsonException)
        {
            return new PdfAnnotationGeometry();
        }
    }
}

public sealed record PdfAnnotation(
    long Id,
    long LibraryItemId,
    int Page,
    string Kind,
    string Color,
    string GeometryJson,
    string? Text,
    string CreatedAt)
{
    public PdfAnnotationGeometry ParseGeometry() => PdfAnnotationGeometry.FromJson(GeometryJson);
}

public static class PdfAnnotationTools
{
    public const string Navigate = "navigate";
    public const string Ink = "ink";
    public const string Highlight = "highlight";
    public const string TextNote = "text";
    public const string Eraser = "eraser";
    public const string CropQuestion = "crop";
}

public sealed record PdfRenderedPage(
    int PageNumber,
    int TotalPages,
    byte[] PngBytes,
    double Width,
    double Height);
