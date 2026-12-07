using System.Windows.Controls;
using StudyOS.App.ViewModels;

namespace StudyOS.App.Views;

public partial class SoftwareLearningView : UserControl
{
    public SoftwareLearningView()
    {
        InitializeComponent();
        Unloaded += (_, _) =>
        {
            if (DataContext is SoftwareLabViewModel vm)
            {
                vm.StopPlayback();
            }
        };
    }
}
