using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudyOS.App.Controls;

/// <summary>Kısa durum/etiket rozeti; isteğe bağlı ikon taşır.</summary>
public partial class Pill : UserControl
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(Pill), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(
        nameof(Glyph), typeof(string), typeof(Pill), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty GlyphForegroundProperty = DependencyProperty.Register(
        nameof(GlyphForeground), typeof(Brush), typeof(Pill), new PropertyMetadata(null));

    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
        nameof(CornerRadius), typeof(CornerRadius), typeof(Pill), new PropertyMetadata(new CornerRadius(999)));

    static Pill()
    {
        PaddingProperty.OverrideMetadata(
            typeof(Pill),
            new FrameworkPropertyMetadata(new Thickness(10, 4, 10, 4)));
    }

    public Pill()
    {
        InitializeComponent();
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string Glyph
    {
        get => (string)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public Brush? GlyphForeground
    {
        get => (Brush?)GetValue(GlyphForegroundProperty);
        set => SetValue(GlyphForegroundProperty, value);
    }

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }
}
