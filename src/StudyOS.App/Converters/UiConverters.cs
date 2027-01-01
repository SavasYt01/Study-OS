using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StudyOS.App.Converters;

public sealed class BoolToGridLengthConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var collapsed = value is bool flag && flag;
        return collapsed ? new GridLength(64) : new GridLength(248);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

public sealed class BoolToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is bool flag && flag ? "Genişlet" : "Daralt";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

/// <summary>Faz 1: odak modu düğme etiketi — açıkken kapatma, kapalıyken açma.</summary>
public sealed class BoolToFocusLabelConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is bool flag && flag ? "Odak modundan çık" : "Odak modu";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

/// <summary>Boş metin taşıyan bileşen parçalarını (alt başlık, hata vb.) gizler.</summary>
public sealed class StringToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        string.IsNullOrWhiteSpace(value as string) ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

/// <summary>Geçerli adım anahtarını ConverterParameter ile karşılaştırır.</summary>
public sealed class StringEqualsToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        string.Equals(value as string, parameter as string, StringComparison.Ordinal)
            ? Visibility.Visible
            : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

/// <summary>Geçerli adım anahtarını pipe ayrılmış izin listesine göre karşılaştırır.</summary>
public sealed class StepVisibilityConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 0) return Visibility.Collapsed;
        var current = values[0] as string;
        var allowed = parameter as string ?? string.Empty;
        var visible = !string.IsNullOrWhiteSpace(current)
            && allowed.Split('|', StringSplitOptions.RemoveEmptyEntries)
                .Contains(current, StringComparer.Ordinal);
        return visible ? Visibility.Visible : Visibility.Collapsed;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        [Binding.DoNothing];
}

public sealed class ActiveNavConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2) return "Inactive";
        var current = (values[0] as string)?.Trim();
        var key = (values[1] as string)?.Trim();
        if (string.IsNullOrEmpty(current) || string.IsNullOrEmpty(key)) return "Inactive";
        return string.Equals(current, key, StringComparison.OrdinalIgnoreCase) ? "Active" : "Inactive";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        [Binding.DoNothing, Binding.DoNothing];
}

/// <summary>
/// Boş durum mesajlarını yalnızca veri gerçekten boşsa ve yükleme bitmişse gösterir.
/// İlk değer bool, int (öğe sayısı) veya bir koleksiyon olabilir; ikinci değer IsBusy.
/// </summary>
public sealed class EmptyStateVisibilityConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2) return Visibility.Collapsed;
        var hasItems = values[0] switch
        {
            bool flag => flag,
            int count => count > 0,
            long count => count > 0,
            System.Collections.IEnumerable items => items.Cast<object>().Any(),
            _ => false
        };
        var isBusy = values[1] is true;
        return !hasItems && !isBusy ? Visibility.Visible : Visibility.Collapsed;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        [Binding.DoNothing, Binding.DoNothing];
}

/// <summary>
/// Liste sırasını 1 tabanlı, "1." biçiminde numaraya çevirir (mockup'taki
/// Konu Başlıkları listesi). AlternationIndex -1 ise (kapsayıcı olmayan)
/// boş döner.
/// </summary>
public sealed class AlternationIndexNumberConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is int index && index >= 0 ? (index + 1) + "." : string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
