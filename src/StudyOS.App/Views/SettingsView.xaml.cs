using System.Windows.Controls;
using StudyOS.App.ViewModels;

namespace StudyOS.App.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            if (DataContext is SettingsViewModel viewModel)
            {
                viewModel.RequestRestoreFile += PickRestoreFile;
            }
        };
        Unloaded += (_, _) =>
        {
            if (DataContext is SettingsViewModel viewModel)
            {
                viewModel.RequestRestoreFile -= PickRestoreFile;
            }
        };
    }

    private static string? PickRestoreFile()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Geri yüklenecek yedeği seç",
            Filter = "Study OS yedek dosyası (*.zip;*.db)|*.zip;*.db|Tam yedek (*.zip)|*.zip|Veritabanı yedeği (*.db)|*.db",
            CheckFileExists = true
        };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
