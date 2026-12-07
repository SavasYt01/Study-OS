using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudyOS.App.Controls;

/// <summary>Tek bir ölçümü gösteren kart: ikon, değer, etiket ve isteğe bağlı ilerleme.</summary>
public partial class StatCard : UserControl
{
    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label), typeof(string), typeof(StatCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(string), typeof(StatCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty SuffixProperty = DependencyProperty.Register(
        nameof(Suffix), typeof(string), typeof(StatCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(
        nameof(Glyph), typeof(string), typeof(StatCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty ToneProperty = DependencyProperty.Register(
        nameof(Tone), typeof(int), typeof(StatCard), new PropertyMetadata(0));

    public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
        nameof(Progress), typeof(double), typeof(StatCard), new PropertyMetadata(0d));

    public static readonly DependencyProperty ShowProgressProperty = DependencyProperty.Register(
        nameof(ShowProgress), typeof(bool), typeof(StatCard), new PropertyMetadata(false));

    public static readonly DependencyProperty ValueIsTextProperty = DependencyProperty.Register(
        nameof(ValueIsText), typeof(bool), typeof(StatCard), new PropertyMetadata(false));

    static StatCard()
    {
        PaddingProperty.OverrideMetadata(
            typeof(StatCard),
            new FrameworkPropertyMetadata(new Thickness(20)));
    }

    public StatCard()
    {
        InitializeComponent();
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string Suffix
    {
        get => (string)GetValue(SuffixProperty);
        set => SetValue(SuffixProperty, value);
    }

    public string Glyph
    {
        get => (string)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public int Tone
    {
        get => (int)GetValue(ToneProperty);
        set => SetValue(ToneProperty, value);
    }

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public bool ShowProgress
    {
        get => (bool)GetValue(ShowProgressProperty);
        set => SetValue(ShowProgressProperty, value);
    }

    public bool ValueIsText
    {
        get => (bool)GetValue(ValueIsTextProperty);
        set => SetValue(ValueIsTextProperty, value);
    }
}
