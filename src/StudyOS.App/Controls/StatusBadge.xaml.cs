using System.Windows;

namespace StudyOS.App.Controls;

public partial class StatusBadge : System.Windows.Controls.UserControl
{
    public StatusBadge() => InitializeComponent();
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), typeof(StatusBadge), new(""));
    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
}
