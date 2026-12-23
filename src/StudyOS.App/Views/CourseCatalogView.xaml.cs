using System.Windows;

namespace StudyOS.App.Views;

public partial class CourseCatalogView : System.Windows.Controls.UserControl
{
    public CourseCatalogView() => InitializeComponent();

    public static readonly DependencyProperty HeaderTitleProperty = DependencyProperty.Register(
        nameof(HeaderTitle), typeof(string), typeof(CourseCatalogView), new("Eğitimleri Keşfet"));
    public string HeaderTitle { get => (string)GetValue(HeaderTitleProperty); set => SetValue(HeaderTitleProperty, value); }

    public static readonly DependencyProperty HeaderDescriptionProperty = DependencyProperty.Register(
        nameof(HeaderDescription), typeof(string), typeof(CourseCatalogView), new("İlgi alanlarına ve hedeflerine uygun eğitimleri keşfet."));
    public string HeaderDescription { get => (string)GetValue(HeaderDescriptionProperty); set => SetValue(HeaderDescriptionProperty, value); }

    public static readonly DependencyProperty ShowYksActionsProperty = DependencyProperty.Register(
        nameof(ShowYksActions), typeof(bool), typeof(CourseCatalogView), new(false));
    public bool ShowYksActions { get => (bool)GetValue(ShowYksActionsProperty); set => SetValue(ShowYksActionsProperty, value); }
}
