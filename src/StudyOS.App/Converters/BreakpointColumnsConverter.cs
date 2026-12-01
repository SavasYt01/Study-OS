using System.Globalization;
using System.Windows.Data;
using StudyOS.App.Services;

namespace StudyOS.App.Converters;

/// <summary>
/// Kırılım başına sütun sayısı seçer. <c>ConverterParameter</c> biçimi
/// "geniş,normal,dar" şeklindedir; örneğin <c>'4,4,2'</c>.
/// Eksik değerler son geçerli değere düşer, geçersiz değer 1 sütun üretir.
/// </summary>
public sealed class BreakpointColumnsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var spec = (parameter as string ?? string.Empty)
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (spec.Length == 0) return 1;

        var index = value switch
        {
            LayoutBreakpoint.Wide => 0,
            LayoutBreakpoint.Compact => 2,
            _ => 1
        };
        var token = spec[Math.Min(index, spec.Length - 1)];
        return int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out var columns) && columns > 0
            ? columns
            : 1;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
