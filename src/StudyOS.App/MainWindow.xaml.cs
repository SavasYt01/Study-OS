using System.Windows;
using StudyOS.App.Services;

namespace StudyOS.App;

public partial class MainWindow : Window
{
    public MainWindow(WindowPreferences? preferences = null)
    {
        InitializeComponent();
        if (preferences is null) return;
        Width = preferences.Width;
        Height = preferences.Height;
        WindowState = preferences.Maximized ? WindowState.Maximized : WindowState.Normal;
    }
}
