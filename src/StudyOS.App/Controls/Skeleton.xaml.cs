using System.Windows;
using System.Windows.Controls;

namespace StudyOS.App.Controls;

/// <summary>Yükleme sırasında içerik sıçramasını azaltan iskelet kart.</summary>
public partial class Skeleton : UserControl
{
    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label), typeof(string), typeof(Skeleton), new PropertyMetadata(string.Empty));

    static Skeleton()
    {
        PaddingProperty.OverrideMetadata(
            typeof(Skeleton),
            new FrameworkPropertyMetadata(new Thickness(16)));
    }

    public Skeleton()
    {
        InitializeComponent();
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }
}
