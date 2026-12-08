using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using StudyOS.App.ViewModels;

namespace StudyOS.App.Views;

public partial class NotesView : UserControl
{
    public NotesView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is NotesViewModel old) old.PropertyChanged -= OnViewModelPropertyChanged;
        if (e.NewValue is NotesViewModel current) current.PropertyChanged += OnViewModelPropertyChanged;
        RenderPreview();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Önizleme moduna geçişte ve seçili not değişince belge yeniden kurulur.
        if (e.PropertyName is nameof(NotesViewModel.IsPreview) or nameof(NotesViewModel.SelectedItem))
            RenderPreview();
    }

    private void RenderPreview()
    {
        if (DataContext is not NotesViewModel vm) return;
        PreviewBox.Document = vm.IsPreview ? BuildDocument(vm.SelectedItem?.Body ?? string.Empty, vm) : new FlowDocument();
    }

    private static FlowDocument BuildDocument(string body, NotesViewModel vm)
    {
        var document = new FlowDocument
        {
            PagePadding = new Thickness(0),
            Foreground = (Brush)Application.Current.Resources["TextPrimaryBrush"]
        };
        var paragraph = new Paragraph
        {
            LineHeight = double.NaN,
            Margin = new Thickness(0)
        };

        foreach (var segment in NotesViewModel.ParseSegments(body))
        {
            if (segment.IsLink)
            {
                var target = segment.LinkTarget;
                var link = new Hyperlink(new Run(target))
                {
                    Foreground = (Brush)Application.Current.Resources["AccentSecondaryBrush"],
                    TextDecorations = TextDecorations.Underline,
                    ToolTip = $"{target} notuna git"
                };
                link.Click += (_, _) => vm.TryOpenLink(target);
                paragraph.Inlines.Add(link);
            }
            else
            {
                paragraph.Inlines.Add(new Run(segment.Text));
            }
        }

        document.Blocks.Add(paragraph);
        return document;
    }
}
