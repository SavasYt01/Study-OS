using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace StudyOS.App.Models;

/// <summary>Generic modül formunda bir alan.</summary>
public sealed partial class FormField : ObservableObject
{
    public FormField(string key, string label, string placeholder = "", string defaultValue = "")
    {
        Key = key;
        Label = label;
        Placeholder = placeholder;
        Value = defaultValue;
    }

    public string Key { get; }
    public string Label { get; }
    public string Placeholder { get; }

    private string value = string.Empty;

    /// <summary>
    /// WPF ComboBox SelectedValue bağlaması liste yenilenirken null yazabilir.
    /// Form alanı her zaman boş string döndürerek TryBuildValues çökmesini önler.
    /// </summary>
    public string Value
    {
        get => value;
        set
        {
            if (SetProperty(ref this.value, value ?? string.Empty))
            {
                OnPropertyChanged(nameof(DateValue));
            }
        }
    }

    /// <summary>Bu alan serbest metin yerine seçim kutusuyla mı doldurulacak?</summary>
    [ObservableProperty] private bool isLookup;

    /// <summary>Bu alan DatePicker ile mi düzenlenecek?</summary>
    [ObservableProperty] private bool isDate;

    /// <summary>DatePicker dışında kalan alanlar metin kutusu kullanır.</summary>
    [ObservableProperty] private bool isTextInput = true;

    /// <summary>Sonraki tekrar alanlarında UTC saati korunur.</summary>
    [ObservableProperty] private bool preserveUtcTime;

    /// <summary>
    /// DatePicker bağlaması için tarih görünümü. Saat içeren eski değerlerde
    /// saat ve UTC biçimi korunarak yeni tarihe taşınır.
    /// </summary>
    public DateTime? DateValue
    {
        get => DateText.TryParse(Value, out var date) ? date : null;
        set => Value = value is null
            ? string.Empty
            : DateText.FormatForStorage(value.Value, Value, PreserveUtcTime);
    }

    /// <summary>Seçilebilir değerler. Value veritabanına yazılacak, Display görünür metindir.</summary>
    public ObservableCollection<LookupItem> LookupItems { get; } = [];
}

/// <summary>Listede gösterilen satır. Değerler formu doldurmak için tutulur.</summary>
public sealed class ModuleItem
{
    public long Id { get; init; }
    public string DisplayText { get; init; } = string.Empty;
    public string DetailText { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, string> Values { get; init; } = new Dictionary<string, string>();
}

/// <summary>Sabit seçenek (ör. kategori, durum). Değer DB'ye yazılır.</summary>
public sealed record FieldChoice(string Value, string Display);

/// <summary>Form alanı için kabul edilebilir sayısal aralık.</summary>
public sealed record ValueRange(double Min, double Max);

/// <summary>
/// Veritabanından gelen gerçek seçenekler. SQL yalnızca kod içindeki sabitlerden oluşur;
/// "value" ve "display" adlı iki kolon döndürmelidir. Bağımlı alanlar seçilen üst
/// alana göre süzülür; mevcut arşivli değer yalnızca düzenlenen kayıt için eklenir.
/// </summary>
public sealed record FieldLookup(
    string SelectSql,
    string DependsOnField = "",
    string FilteredSql = "",
    string IncludeCurrentSql = "");

/// <summary>Generic modül formundaki alan tanımı.</summary>
public sealed record ModuleField(
    string Key,
    string Label,
    string Placeholder = "",
    string DefaultValue = "",
    IReadOnlyList<FieldChoice>? Choices = null,
    FieldLookup? Lookup = null);

/// <summary>
/// Form tarihlerini okur ve yazar. Tarih alanları DB'de yyyy-MM-dd; saat gerektiren
/// tekrar alanlarında SQLite CURRENT_TIMESTAMP (UTC) veya ISO 8601 UTC biçimi korunur.
/// </summary>
internal static class DateText
{
    private const string DateFormat = "yyyy-MM-dd";
    private const string SqliteUtcFormat = "yyyy-MM-dd HH:mm:ss";

    private static readonly string[] DateFormats = [DateFormat, "dd.MM.yyyy", "yyyy/MM/dd"];
    private static readonly string[] SqliteUtcFormats = [SqliteUtcFormat, "yyyy-MM-dd HH:mm"];

    private enum DateShape
    {
        DateOnly,
        SqliteUtc,
        Iso8601Utc
    }

    public static bool TryParse(string raw, out DateTime date) =>
        TryParse(raw, out date, out _);

    private static bool TryParse(string raw, out DateTime date, out DateShape shape)
    {
        var text = raw?.Trim() ?? string.Empty;
        if (DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date))
        {
            shape = DateShape.DateOnly;
            return true;
        }

        if (DateTime.TryParseExact(text, SqliteUtcFormats, CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out date))
        {
            shape = DateShape.SqliteUtc;
            return true;
        }

        if (text.IndexOf('T') >= 0 &&
            DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var offset))
        {
            date = offset.UtcDateTime;
            shape = DateShape.Iso8601Utc;
            return true;
        }

        date = default;
        shape = DateShape.DateOnly;
        return false;
    }

    public static string FormatForStorage(DateTime selectedDate, string original, bool preserveUtcTime)
    {
        if (!preserveUtcTime || !TryParse(original, out var parsed, out var shape) || shape == DateShape.DateOnly)
        {
            return selectedDate.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        var combined = selectedDate.Date.Add(parsed.TimeOfDay);
        return shape switch
        {
            DateShape.SqliteUtc => combined.ToString(SqliteUtcFormat, CultureInfo.InvariantCulture),
            DateShape.Iso8601Utc => combined.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
            _ => combined.ToString(DateFormat, CultureInfo.InvariantCulture)
        };
    }
}
