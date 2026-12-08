using System.ComponentModel;
using System.Windows;
using System.Windows.Media.Animation;
using StudyOS.App.Services;

namespace StudyOS.App;

public partial class MainWindow : Window
{
    public MainWindow(WindowPreferences? preferences = null)
    {
        InitializeComponent();
        if (preferences is not null)
        {
            Width = preferences.Width;
            Height = preferences.Height;
            WindowState = preferences.Maximized ? WindowState.Maximized : WindowState.Normal;
        }

        Loaded += (_, _) => LayoutState.Current.Update(ActualWidth);
        SizeChanged += (_, e) => LayoutState.Current.Update(e.NewSize.Width);
        DataContextChanged += (_, e) => HookPageTransition(e.NewValue as INotifyPropertyChanged);
    }

    /// <summary>
    /// Sayfa değişiminde 150ms'lik hafif fade; ağır görsel efekt kullanılmaz,
    /// düşük seviye bilgisayarlarda maliyet ihmal edilebilir düzeydedir.
    /// </summary>
    private void HookPageTransition(INotifyPropertyChanged? viewModel)
    {
        if (viewModel is null) return;
        viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ViewModels.MainViewModel.CurrentPage)) return;

        var animation = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150))
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };
        PageHost.BeginAnimation(OpacityProperty, animation);
    }
}
