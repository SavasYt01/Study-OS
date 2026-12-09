using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using StudyOS.App.ViewModels;

namespace StudyOS.App.Views;

public partial class MindGymView : UserControl
{
    private readonly DispatcherTimer _nBackTimer;

    public MindGymView()
    {
        InitializeComponent();
        _nBackTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2200) };
        _nBackTimer.Tick += (_, _) => (DataContext as MindGymViewModel)?.NBack.Tick();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is MindGymViewModel old)
        {
            old.NBack.PropertyChanged -= OnNBackPropertyChanged;
            _nBackTimer.Stop();
        }
        if (e.NewValue is MindGymViewModel current)
        {
            current.NBack.PropertyChanged += OnNBackPropertyChanged;
            // VM kalıcı olduğu için sayfaya geri dönüldüğünde N-Back oturumu
            // aktif olabilir; başlangıç durumunu da kontrol et.
            if (current.NBack.IsActive && !_nBackTimer.IsEnabled)
                _nBackTimer.Start();
        }
    }

    // N-Back oturumu aktifken uyaran akışını sürdüren tek zamanlayıcı; pasifken durur.
    private void OnNBackPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(DualNBackViewModel.IsActive)) return;
        if (sender is not DualNBackViewModel nBack) return;

        if (nBack.IsActive && !_nBackTimer.IsEnabled)
            _nBackTimer.Start();
        else if (!nBack.IsActive && _nBackTimer.IsEnabled)
            _nBackTimer.Stop();
    }
}
