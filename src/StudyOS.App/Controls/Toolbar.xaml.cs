using System.Windows;
using System.Windows.Controls;

namespace StudyOS.App.Controls;

/// <summary>Yatay eylem çubuğu; içeriği görünümden alır ve klavye sırasını korur.</summary>
public partial class Toolbar : UserControl
{
    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label), typeof(string), typeof(Toolbar), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty InnerContentProperty = DependencyProperty.Register(
        nameof(InnerContent), typeof(object), typeof(Toolbar), new PropertyMetadata(null));

    public Toolbar()
    {
        InitializeComponent();
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public object? InnerContent
    {
        get => GetValue(InnerContentProperty);
        set => SetValue(InnerContentProperty, value);
    }
}
