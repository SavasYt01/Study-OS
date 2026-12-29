using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using StudyOS.App.Views;
using Xunit;

namespace StudyOS.Tests;

[Collection("WPF")]
public sealed class Stage5RegressionTests
{
    [Fact]
    public async Task PlanDayHeader_SeparatesDayContentFromAddButton()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var viewModel = new PlanViewModel(new EntityRepository(temp.Context));
        await viewModel.LoadAsync();

        WpfTestRuntime.Run(() =>
        {
            LayoutState.Current.Update(1000);
            var window = new Window
            {
                Width = 1000,
                Height = 700,
                WindowStyle = WindowStyle.None,
                ShowInTaskbar = false,
                Content = new PlanView { DataContext = viewModel }
            };
            try
            {
                window.Show();
                var view = (PlanView)window.Content;
                view.UpdateLayout();

                var addButton = Descendants(view).OfType<Button>()
                    .First(button => Equals(button.Content, "+"));
                var header = VisualTreeHelper.GetParent(addButton) as Grid;

                Assert.NotNull(header);
                Assert.Equal(2, header.ColumnDefinitions.Count);
                Assert.Equal(1, Grid.GetColumn(addButton));
            }
            finally
            {
                window.Close();
                LayoutState.Current.Update(LayoutState.DefaultWidth);
            }
        });
    }

    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            yield return child;
            foreach (var descendant in Descendants(child)) yield return descendant;
        }
    }
}
