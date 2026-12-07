using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudyOS.App.Controls;

/// <summary>Satır içi hata/uyarı bloğu; metin boşken kendiliğinden gizlenir.</summary>
public partial class InlineError : UserControl
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(InlineError), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(
        nameof(Glyph), typeof(string), typeof(InlineError), new PropertyMetadata(null));

    public static readonly DependencyProperty PanelBackgroundProperty = DependencyProperty.Register(
        nameof(PanelBackground), typeof(Brush), typeof(InlineError), new PropertyMetadata(null));

    public static readonly DependencyProperty PanelBorderBrushProperty = DependencyProperty.Register(
        nameof(PanelBorderBrush), typeof(Brush), typeof(InlineError), new PropertyMetadata(null));

    public static readonly DependencyProperty PanelForegroundProperty = DependencyProperty.Register(
        nameof(PanelForeground), typeof(Brush), typeof(InlineError), new PropertyMetadata(null));

    static InlineError()
    {
        PaddingProperty.OverrideMetadata(
            typeof(InlineError),
            new FrameworkPropertyMetadata(new Thickness(14, 11, 14, 11)));
    }

    public InlineError()
    {
        InitializeComponent();
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string? Glyph
    {
        get => (string?)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public Brush? PanelBackground
    {
        get => (Brush?)GetValue(PanelBackgroundProperty);
        set => SetValue(PanelBackgroundProperty, value);
    }

    public Brush? PanelBorderBrush
    {
        get => (Brush?)GetValue(PanelBorderBrushProperty);
        set => SetValue(PanelBorderBrushProperty, value);
    }

    public Brush? PanelForeground
    {
        get => (Brush?)GetValue(PanelForegroundProperty);
        set => SetValue(PanelForegroundProperty, value);
    }
}
