using System.Windows;
using System.Windows.Controls;

namespace StudyOS.App.Controls;

/// <summary>Veri yokken gösterilen ortak boş durum satırı.</summary>
public partial class EmptyState : UserControl
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(EmptyState), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(
        nameof(Glyph), typeof(string), typeof(EmptyState), new PropertyMetadata(string.Empty));

    static EmptyState()
    {
        PaddingProperty.OverrideMetadata(
            typeof(EmptyState),
            new FrameworkPropertyMetadata(new Thickness(16)));
    }

    public EmptyState()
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
}
