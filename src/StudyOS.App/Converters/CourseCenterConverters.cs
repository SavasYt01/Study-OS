using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StudyOS.App.Converters;

/// <summary>Ünite/konu satırında ünite rozeti: üst düzey konu ise "Ünite" gösterir.</summary>
public sealed class UnitBadgeConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? "Ünite" : "";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Kaynak türünü ikon glifiyle eşler (Segoe MDL2 Assets).</summary>
public sealed class ResourceKindIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            "video" => "\uE714",      // Video
            "playlist" => "\uEA37",   // List
            "pdf" => "\uE8A5",        // Document
            "note" => "\uE70B",       // QuickNote
            _ => "\uE71B"             // Link
        };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Değer null ise Collapsed döndürür (seçim gerektiren paneller için).</summary>
public sealed class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is null ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Sayı 0 ise Visible (boş durum metni), değilse Collapsed döndürür.</summary>
public sealed class ZeroCountToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is int count && count > 0 ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
