using System.Windows;
using StudyOS.App.ViewModels;

namespace StudyOS.App.Views;

public partial class OnboardingWindow : Window
{
    public OnboardingWindow()
    {
        InitializeComponent();
        Closing += (_, _) =>
        {
            if (DataContext is OnboardingViewModel viewModel)
            {
                viewModel.MarkCancelled();
            }
        };
    }
}
