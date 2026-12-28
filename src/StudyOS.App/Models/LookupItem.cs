namespace StudyOS.App.Models;

public sealed record LookupItem(string Value, string Label)
{
    /// <summary>ComboBox seçim kutusu ham record metni yerine okunur etiket gösterir.</summary>
    public override string ToString() => Label;
}
