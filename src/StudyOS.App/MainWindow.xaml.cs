using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;

namespace StudyOS.App;

public partial class MainWindow : Window
{
    /// <summary>
    /// Faz 27: hatırlatma kontrolü dakikada bir çalışır. Yeni vade duyurulursa
    /// pencere görev çubuğunda yanıp söner (OS düzeyinde tek güvenilir uyarı;
    /// paketlenmemiş uygulamada toast bildirimi AppUserModelID gerektirir).
    /// </summary>
    private readonly DispatcherTimer _reminderTimer;

    public MainWindow(WindowPreferences? preferences = null)
    {
        InitializeComponent();
        if (preferences is not null)
        {
            Width = preferences.Width;
            Height = preferences.Height;
            WindowState = preferences.Maximized ? WindowState.Maximized : WindowState.Normal;
        }

        FitToWorkArea();

        Loaded += (_, _) => LayoutState.Current.Update(ActualWidth);
        Loaded += async (_, _) => await CheckDueRemindersAsync();
        SizeChanged += (_, e) => LayoutState.Current.Update(e.NewSize.Width);
        PreviewKeyDown += OnMainWindowPreviewKeyDown;
        _reminderTimer = new DispatcherTimer(TimeSpan.FromMinutes(1), DispatcherPriority.Background,
            OnReminderTimerTick, Dispatcher);
        _reminderTimer.Start();
        DataContextChanged += (_, e) =>
        {
            if (e.OldValue is INotifyPropertyChanged oldVm)
                oldVm.PropertyChanged -= OnViewModelPropertyChanged;
            HookPageTransition(e.NewValue as INotifyPropertyChanged);
        };
    }

    /// <summary>Başlık çubuğunun ekran dışında kalmaması için pencereyi çalışma alanına sınırlar.</summary>
    private void FitToWorkArea()
    {
        var workArea = SystemParameters.WorkArea;
        if (workArea.Width <= 0 || workArea.Height <= 0) return;

        MinWidth = Math.Min(MinWidth, workArea.Width);
        MinHeight = Math.Min(MinHeight, workArea.Height);

        Width = double.IsNaN(Width) || double.IsInfinity(Width)
            ? workArea.Width
            : Math.Min(Width, workArea.Width);
        Height = double.IsNaN(Height) || double.IsInfinity(Height)
            ? workArea.Height
            : Math.Min(Height, workArea.Height);

        Width = Math.Max(Width, MinWidth);
        Height = Math.Max(Height, MinHeight);
    }

    private async void OnReminderTimerTick(object? sender, EventArgs e) => await CheckDueRemindersAsync();

    /// <summary>Vadesi gelen hatırlatmayı şeride taşır; yeni vade varsa pencereyi yanıp söndürür.</summary>
    private async Task CheckDueRemindersAsync()
    {
        if (DataContext is not MainViewModel viewModel) return;
        var notified = await viewModel.CheckDueRemindersAsync();
        if (notified > 0)
        {
            WindowFlasher.Flash(this);
        }
    }

    /// <summary>
    /// Klavye kısayolları: Ctrl+N Haftalık Plan sayfasında bugüne yeni blok
    /// açar. Metin kutularında yazı yazarken tetiklenmez (Ctrl+N metin
    /// kutularında yaygın olarak başka anlama gelmediği için sadece sayfa
    /// kontrolü yeterli; ek olarak odaklı öğe TextBox ise yok sayılır).
    /// </summary>
    private void OnMainWindowPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.N || Keyboard.Modifiers != ModifierKeys.Control) return;
        if (DataContext is not MainViewModel { CurrentPageKey: "plan" } main) return;
        if (Keyboard.FocusedElement is System.Windows.Controls.TextBox) return;

        main.Plan.StartNewBlockToday();
        e.Handled = true;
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
