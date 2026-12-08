using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using StudyOS.App.ViewModels;

namespace StudyOS.App.Views;

public partial class ReadingView : UserControl
{
    public ReadingView()
    {
        InitializeComponent();
    }

    private void OnBookCardClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: BookItem book } &&
            DataContext is ReadingViewModel vm)
        {
            vm.SelectedBook = vm.Books.FirstOrDefault(b => b.Id == book.Id) ?? book;
            e.Handled = true;
        }
    }
}
