using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudyOS.App.Controls;

/// <summary>Uygulama temasıyla uyumlu, klavyeyle kullanılabilen onay penceresi.</summary>
public partial class ConfirmDialog : UserControl
{
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(ConfirmDialog), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message), typeof(string), typeof(ConfirmDialog), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty ConfirmLabelProperty = DependencyProperty.Register(
        nameof(ConfirmLabel), typeof(string), typeof(ConfirmDialog), new PropertyMetadata("Onayla"));

    public static readonly DependencyProperty CancelLabelProperty = DependencyProperty.Register(
        nameof(CancelLabel), typeof(string), typeof(ConfirmDialog), new PropertyMetadata("Vazgeç"));

    public ConfirmDialog()
    {
        InitializeComponent();
    }

    public event EventHandler? Confirmed;
    public event EventHandler? Cancelled;

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public string ConfirmLabel
    {
        get => (string)GetValue(ConfirmLabelProperty);
        set => SetValue(ConfirmLabelProperty, value);
    }

    public string CancelLabel
    {
        get => (string)GetValue(CancelLabelProperty);
        set => SetValue(CancelLabelProperty, value);
    }

    public static bool Show(
        string title,
        string message,
        string confirmLabel = "Onayla",
        string cancelLabel = "Vazgeç",
        Window? owner = null)
    {
        var content = new ConfirmDialog
        {
            Title = title,
            Message = message,
            ConfirmLabel = confirmLabel,
            CancelLabel = cancelLabel
        };

        owner ??= Application.Current?.MainWindow is { IsVisible: true } main ? main : null;

        var window = new Window
        {
            Title = title,
            Content = content,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = owner is null
                ? WindowStartupLocation.CenterScreen
                : WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false,
            Background = Application.Current?.TryFindResource("AppBackgroundBrush") as Brush ?? Brushes.Black,
            Foreground = Application.Current?.TryFindResource("TextPrimaryBrush") as Brush ?? Brushes.White
        };

        if (owner is not null)
        {
            window.Owner = owner;
        }

        var confirmed = false;
        content.Confirmed += (_, _) =>
        {
            confirmed = true;
            window.DialogResult = true;
        };
        content.Cancelled += (_, _) => window.DialogResult = false;

        window.ShowDialog();
        return confirmed;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e) => Confirmed?.Invoke(this, EventArgs.Empty);

    private void Cancel_Click(object sender, RoutedEventArgs e) => Cancelled?.Invoke(this, EventArgs.Empty);
}
