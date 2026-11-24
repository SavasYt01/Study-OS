using System.Collections.ObjectModel;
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
        set => SetProperty(ref this.value, value ?? string.Empty);
    }

    /// <summary>Bu alan serbest metin yerine seçim kutusuyla mı doldurulacak?</summary>
    [ObservableProperty] private bool isLookup;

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
