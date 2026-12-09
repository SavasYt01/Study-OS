using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using StudyOS.App.Models;
using StudyOS.App.ViewModels;

namespace StudyOS.App.Views;

public partial class PdfWorkspaceView : UserControl
{
    private PdfWorkspaceViewModel? _attached;
    private readonly List<PdfNormPoint> _inkPoints = [];
    private Polyline? _activePolyline;
    private Rectangle? _activeRect;
    private Point _dragStart;
    private bool _isDragging;

    public PdfWorkspaceView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => Attach();
        Loaded += (_, _) => Attach();
        Unloaded += (_, _) => Detach();
    }

    private void Attach()
    {
        if (ReferenceEquals(_attached, DataContext)) return;
        Detach();
        if (DataContext is PdfWorkspaceViewModel vm)
        {
            _attached = vm;
            _attached.RequestPdfFile += PickPdfFile;
            _attached.AnnotationsChanged += RedrawAnnotations;
            RedrawAnnotations();
        }
    }

    private void Detach()
    {
        if (_attached is null) return;
        _attached.RequestPdfFile -= PickPdfFile;
        _attached.AnnotationsChanged -= RedrawAnnotations;
        _attached = null;
    }

    private static string? PickPdfFile()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "PDF belgesi seç",
            Filter = "PDF Dosyaları (*.pdf)|*.pdf",
            CheckFileExists = true
        };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    private void RedrawAnnotations()
    {
        AnnotationCanvas.Children.Clear();
        if (_attached is null) return;

        var width = Math.Max(1, _attached.PageRenderWidth);
        var height = Math.Max(1, _attached.PageRenderHeight);

        foreach (var ann in _attached.PageAnnotations)
        {
            var geom = ann.ParseGeometry();
            if (ann.Kind == PdfAnnotationTools.Ink && geom.Points is { Count: >= 2 })
            {
                var line = new Polyline
                {
                    Stroke = TryBrush(ann.Color, Brushes.MediumPurple),
                    StrokeThickness = 2.5,
                    StrokeLineJoin = PenLineJoin.Round
                };
                foreach (var p in geom.Points)
                {
                    line.Points.Add(new Point(p.X * width, p.Y * height));
                }
                AnnotationCanvas.Children.Add(line);
            }
            else if (ann.Kind == PdfAnnotationTools.Highlight)
            {
                var rect = new Rectangle
                {
                    Width = Math.Max(4, geom.Width * width),
                    Height = Math.Max(4, geom.Height * height),
                    Fill = new SolidColorBrush(Color.FromArgb(95, 251, 191, 36)),
                    RadiusX = 3,
                    RadiusY = 3
                };
                Canvas.SetLeft(rect, geom.X * width);
                Canvas.SetTop(rect, geom.Y * height);
                AnnotationCanvas.Children.Add(rect);
            }
            else if (ann.Kind == PdfAnnotationTools.TextNote)
            {
                var badge = new Border
                {
                    Background = TryBrush(ann.Color, Brushes.Cyan),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(7, 4, 7, 4),
                    Child = new TextBlock
                    {
                        Text = ann.Text ?? "Not",
                        Foreground = Brushes.Black,
                        FontWeight = FontWeights.SemiBold,
                        MaxWidth = 180,
                        TextWrapping = TextWrapping.Wrap
                    }
                };
                Canvas.SetLeft(badge, geom.X * width);
                Canvas.SetTop(badge, geom.Y * height);
                AnnotationCanvas.Children.Add(badge);
            }
        }
    }

    private async void OnCanvasMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (_attached is null || !_attached.IsPageLoaded) return;
        var pos = e.GetPosition(AnnotationCanvas);
        var width = Math.Max(1, AnnotationCanvas.ActualWidth);
        var height = Math.Max(1, AnnotationCanvas.ActualHeight);
        var normX = Math.Clamp(pos.X / width, 0, 1);
        var normY = Math.Clamp(pos.Y / height, 0, 1);

        if (_attached.ActiveTool == PdfAnnotationTools.TextNote)
        {
            try { await _attached.AddTextNoteAsync(normX, normY, _attached.TextNoteDraft); }
            catch (Exception ex) { ShowCanvasError(ex); }
            return;
        }
        if (_attached.ActiveTool == PdfAnnotationTools.Eraser)
        {
            try { await _attached.EraseNearAsync(normX, normY); }
            catch (Exception ex) { ShowCanvasError(ex); }
            return;
        }
        if (_attached.ActiveTool is not (PdfAnnotationTools.Ink or PdfAnnotationTools.Highlight or PdfAnnotationTools.CropQuestion))
        {
            return;
        }

        _isDragging = true;
        _dragStart = pos;
        AnnotationCanvas.CaptureMouse();

        if (_attached.ActiveTool == PdfAnnotationTools.Ink)
        {
            _inkPoints.Clear();
            _inkPoints.Add(new PdfNormPoint(normX, normY));
            _activePolyline = new Polyline
            {
                Stroke = Brushes.MediumPurple,
                StrokeThickness = 2.5
            };
            _activePolyline.Points.Add(pos);
            AnnotationCanvas.Children.Add(_activePolyline);
        }
        else
        {
            _activeRect = new Rectangle
            {
                Stroke = _attached.ActiveTool == PdfAnnotationTools.CropQuestion
                    ? Brushes.Cyan
                    : Brushes.Gold,
                StrokeThickness = 2,
                StrokeDashArray = _attached.ActiveTool == PdfAnnotationTools.CropQuestion
                    ? [4, 2]
                    : null,
                Fill = _attached.ActiveTool == PdfAnnotationTools.Highlight
                    ? new SolidColorBrush(Color.FromArgb(75, 251, 191, 36))
                    : new SolidColorBrush(Color.FromArgb(40, 34, 211, 238))
            };
            Canvas.SetLeft(_activeRect, pos.X);
            Canvas.SetTop(_activeRect, pos.Y);
            AnnotationCanvas.Children.Add(_activeRect);
        }
    }

    private void OnCanvasMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging || _attached is null) return;
        var pos = e.GetPosition(AnnotationCanvas);
        var width = Math.Max(1, AnnotationCanvas.ActualWidth);
        var height = Math.Max(1, AnnotationCanvas.ActualHeight);

        if (_activePolyline is not null)
        {
            _activePolyline.Points.Add(pos);
            _inkPoints.Add(new PdfNormPoint(Math.Clamp(pos.X / width, 0, 1), Math.Clamp(pos.Y / height, 0, 1)));
        }
        else if (_activeRect is not null)
        {
            var x = Math.Min(_dragStart.X, pos.X);
            var y = Math.Min(_dragStart.Y, pos.Y);
            var w = Math.Abs(pos.X - _dragStart.X);
            var h = Math.Abs(pos.Y - _dragStart.Y);
            Canvas.SetLeft(_activeRect, x);
            Canvas.SetTop(_activeRect, y);
            _activeRect.Width = w;
            _activeRect.Height = h;
        }
    }

    private async void OnCanvasMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDragging || _attached is null) return;
        _isDragging = false;
        AnnotationCanvas.ReleaseMouseCapture();

        var pos = e.GetPosition(AnnotationCanvas);
        var width = Math.Max(1, AnnotationCanvas.ActualWidth);
        var height = Math.Max(1, AnnotationCanvas.ActualHeight);

        if (_activePolyline is not null)
        {
            var points = _inkPoints.ToArray();
            _inkPoints.Clear();
            _activePolyline = null;
            try { await _attached.AddInkStrokeAsync(points); }
            catch (Exception ex) { ShowCanvasError(ex); }
            return;
        }

        if (_activeRect is not null)
        {
            AnnotationCanvas.Children.Remove(_activeRect);
            _activeRect = null;
            var x = Math.Clamp(Math.Min(_dragStart.X, pos.X) / width, 0, 1);
            var y = Math.Clamp(Math.Min(_dragStart.Y, pos.Y) / height, 0, 1);
            var w = Math.Clamp(Math.Abs(pos.X - _dragStart.X) / width, 0, 1 - x);
            var h = Math.Clamp(Math.Abs(pos.Y - _dragStart.Y) / height, 0, 1 - y);

            if (_attached.ActiveTool == PdfAnnotationTools.Highlight)
            {
                await _attached.AddHighlightAsync(x, y, w, h);
            }
            else if (_attached.ActiveTool == PdfAnnotationTools.CropQuestion)
            {
                await _attached.SendRegionToWrongBookAsync(x, y, w, h);
            }
        }
    }

    private static Brush TryBrush(string hex, Brush fallback)
    {
        try
        {
            if (ColorConverter.ConvertFromString(hex) is Color color)
            {
                return new SolidColorBrush(color);
            }
        }
        catch
        {
        }
        return fallback;
    }

    /// <summary>async void fare handler'larında istisna yutulmasın; VM'e yazılır.</summary>
    private void ShowCanvasError(Exception exception)
    {
        if (DataContext is PdfWorkspaceViewModel vm)
            vm.ErrorMessage = "Not/kalem işlemi başarısız: " + exception.Message;
    }
}
