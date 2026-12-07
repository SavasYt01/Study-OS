using System.Windows;
using System.Windows.Controls;
using StudyOS.App.ViewModels;

namespace StudyOS.App.Views;

public partial class WrongBookView : UserControl
{
    private WrongBookViewModel? _attached;

    public WrongBookView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => AttachHandlers();
        Loaded += (_, _) => AttachHandlers();
        Unloaded += (_, _) => DetachHandlers();
    }

    private void AttachHandlers()
    {
        if (ReferenceEquals(_attached, DataContext)) return;
        DetachHandlers();
        if (DataContext is WrongBookViewModel viewModel)
        {
            _attached = viewModel;
            _attached.RequestQuestionImage += PickImageFile;
            _attached.RequestSolutionImage += PickImageFile;
        }
    }

    private void DetachHandlers()
    {
        if (_attached is null) return;
        _attached.RequestQuestionImage -= PickImageFile;
        _attached.RequestSolutionImage -= PickImageFile;
        _attached = null;
    }

    private static string? PickImageFile()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Soru veya çözüm görseli seç",
            Filter = "Görseller (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
            CheckFileExists = true
        };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    private void OnAttachmentImageFailed(object? sender, ExceptionRoutedEventArgs e)
    {
        if (sender is Image image)
        {
            image.Visibility = Visibility.Collapsed;
        }
        if (DataContext is WrongBookViewModel viewModel &&
            string.IsNullOrWhiteSpace(viewModel.ErrorMessage))
        {
            viewModel.StatusMessage = "Görsel dosyası okunamadı veya taşınmış; soru metni korunuyor.";
        }
    }
}
