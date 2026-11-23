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

    [ObservableProperty] private string value = string.Empty;
}

/// <summary>Listede gösterilen satır. Değerler formu doldurmak için tutulur.</summary>
public sealed class ModuleItem
{
    public long Id { get; init; }
    public string DisplayText { get; init; } = string.Empty;
    public string DetailText { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, string> Values { get; init; } = new Dictionary<string, string>();
}

public sealed record ModuleField(string Key, string Label, string Placeholder = "", string DefaultValue = "");
