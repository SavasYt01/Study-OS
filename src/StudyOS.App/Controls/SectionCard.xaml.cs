using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudyOS.App.Controls;

/// <summary>Başlık, isteğe bağlı ikon/eylem ve içerik taşıyan ortak kart kabuğu.</summary>
public partial class SectionCard : UserControl
{
    public static readonly DependencyProperty OverlineProperty = DependencyProperty.Register(
        nameof(Overline), typeof(string), typeof(SectionCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header), typeof(string), typeof(SectionCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(
        nameof(Glyph), typeof(string), typeof(SectionCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IconBackgroundProperty = DependencyProperty.Register(
        nameof(IconBackground), typeof(Brush), typeof(SectionCard), new PropertyMetadata(null));

    public static readonly DependencyProperty IconForegroundProperty = DependencyProperty.Register(
        nameof(IconForeground), typeof(Brush), typeof(SectionCard), new PropertyMetadata(null));

    public static readonly DependencyProperty HeaderActionsProperty = DependencyProperty.Register(
        nameof(HeaderActions), typeof(object), typeof(SectionCard), new PropertyMetadata(null));

    public static readonly DependencyProperty InnerContentProperty = DependencyProperty.Register(
        nameof(InnerContent), typeof(object), typeof(SectionCard), new PropertyMetadata(null));

    static SectionCard()
    {
        PaddingProperty.OverrideMetadata(
            typeof(SectionCard),
            new FrameworkPropertyMetadata(new Thickness(20)));
    }

    public SectionCard()
    {
        InitializeComponent();
    }

    public string Overline
    {
        get => (string)GetValue(OverlineProperty);
        set => SetValue(OverlineProperty, value);
    }

    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public string Glyph
    {
        get => (string)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public Brush? IconBackground
    {
        get => (Brush?)GetValue(IconBackgroundProperty);
        set => SetValue(IconBackgroundProperty, value);
    }

    public Brush? IconForeground
    {
        get => (Brush?)GetValue(IconForegroundProperty);
        set => SetValue(IconForegroundProperty, value);
    }

    public object? HeaderActions
    {
        get => GetValue(HeaderActionsProperty);
        set => SetValue(HeaderActionsProperty, value);
    }

    public object? InnerContent
    {
        get => GetValue(InnerContentProperty);
        set => SetValue(InnerContentProperty, value);
    }
}
