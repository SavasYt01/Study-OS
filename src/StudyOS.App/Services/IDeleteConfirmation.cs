using System.Windows;

namespace StudyOS.App.Services;

/// <summary>Kalıcı silme öncesi kullanıcı onayı. Testlerde fake ile değiştirilebilir.</summary>
public interface IDeleteConfirmation
{
    bool Confirm(string title, string message);
}

/// <summary>Gerçek WPF onay penceresi.</summary>
public sealed class WpfDeleteConfirmation : IDeleteConfirmation
{
    public bool Confirm(string title, string message) =>
        MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
}
