using System.ComponentModel;

namespace StudyOS.App.Services;

/// <summary>
/// Pencere genişliğine göre yerleşim kırılımı.
/// </summary>
public enum LayoutBreakpoint
{
    Compact,
    Regular,
    Wide
}

/// <summary>
/// Yerleşim kırılımlarını tek kaynaktan yayınlar. XAML tarafı
/// <c>{x:Static services:LayoutState.Current}</c> üzerinden dinler; böylece her
/// görünüm kendi kod-behind'inde pencere boyutu izlemek zorunda kalmaz.
/// </summary>
public sealed class LayoutState : INotifyPropertyChanged
{
    /// <summary>Bu genişliğin altında yerleşim dar (compact) kabul edilir.</summary>
    public const double CompactThreshold = 1180;

    /// <summary>Bu genişlikten itibaren yerleşim geniş (wide) kabul edilir.</summary>
    public const double WideThreshold = 1500;

    /// <summary>Tercih kaydı yoksa kullanılan varsayılan pencere genişliği.</summary>
    public const double DefaultWidth = 1480;

    public static LayoutState Current { get; } = new();

    private double _width = DefaultWidth;
    private LayoutBreakpoint _breakpoint = LayoutBreakpoint.Regular;

    public double Width => _width;
    public LayoutBreakpoint Breakpoint => _breakpoint;
    public bool IsCompact => _breakpoint == LayoutBreakpoint.Compact;
    public bool IsWide => _breakpoint == LayoutBreakpoint.Wide;
    public bool IsRegularOrWide => _breakpoint != LayoutBreakpoint.Compact;

    public event PropertyChangedEventHandler? PropertyChanged;

    public static LayoutBreakpoint Classify(double width) => width switch
    {
        < CompactThreshold => LayoutBreakpoint.Compact,
        >= WideThreshold => LayoutBreakpoint.Wide,
        _ => LayoutBreakpoint.Regular
    };

    /// <summary>
    /// Geçerli pencere genişliğini işler. Aynı bantta kalan tekrarlar olay
    /// üretmez; böylece gereksiz layout turu tetiklenmez.
    /// </summary>
    public void Update(double width)
    {
        if (double.IsNaN(width) || double.IsInfinity(width) || width <= 0) return;

        var next = Classify(width);
        _width = width;
        if (next == _breakpoint) return;

        _breakpoint = next;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Breakpoint)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCompact)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsWide)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsRegularOrWide)));
    }
}
