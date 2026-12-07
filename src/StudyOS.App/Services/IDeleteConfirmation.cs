using StudyOS.App.Controls;

namespace StudyOS.App.Services;

/// <summary>Kalıcı silme öncesi kullanıcı onayı. Testlerde fake ile değiştirilebilir.</summary>
public interface IDeleteConfirmation
{
    bool Confirm(string title, string message);
}

/// <summary>Gerçek WPF onay penceresi; uygulama temasındaki ortak bileşeni kullanır.</summary>
public sealed class WpfDeleteConfirmation : IDeleteConfirmation
{
    public bool Confirm(string title, string message) =>
        ConfirmDialog.Show(title, message, "Sil", "Vazgeç");
}
