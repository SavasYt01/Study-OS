using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StudyOS.App.Views;

public partial class LessonView : UserControl
{
    // MediaElement "çalıyor mu" durumu tutmaz; arayüz olayında izlenir.
    private bool _videoPlaying;

    public LessonView() => InitializeComponent();

    /// <summary>Video oynat/duraklat: MediaElement arayüz olayıdır, MVVM dışı kalır.</summary>
    private void OnToggleVideoPlayback(object sender, RoutedEventArgs e)
    {
        if (LessonVideo.Source is null) return;

        if (_videoPlaying)
        {
            LessonVideo.Pause();
            _videoPlaying = false;
            SetButtonLabel(sender, "Oynat");
            return;
        }

        // Süre sonuna geldiyse başa sar.
        if (LessonVideo.NaturalDuration.HasTimeSpan &&
            LessonVideo.Position >= LessonVideo.NaturalDuration.TimeSpan)
        {
            LessonVideo.Position = System.TimeSpan.Zero;
        }

        LessonVideo.Play();
        _videoPlaying = true;
        SetButtonLabel(sender, "Duraklat");
    }

    // Yeni video kaynağı yüklendiğinde oynatma durumu sıfırlanır.
    private void OnVideoMediaOpened(object sender, RoutedEventArgs e) => _videoPlaying = false;

    /// <summary>Sesi kapat/aç: kullanıcı denetimi, durum arayüzde tutulur.</summary>
    private void OnToggleVideoMute(object sender, RoutedEventArgs e)
    {
        LessonVideo.IsMuted = !LessonVideo.IsMuted;
        SetButtonLabel(sender, LessonVideo.IsMuted ? "Sesi aç" : "Sesi kapat");
    }

    // Tam ekran: video kartı pencereyi kaplayan katmana taşınır; ESC veya
    // çift tıkla geri dönülür. Kaynak değişmediği için oynatma sürer.
    private bool _videoFullscreen;
    private Panel? _videoHomeParent;
    private int _videoHomeIndex;
    private TimeSpan _videoFullscreenPosition;
    private bool _videoFullscreenWasPlaying;
    private bool _fullscreenEscapeHooked;

    /// <summary>Video tam ekran: MediaElement WPF'te IsFullWindow desteklemez, kart reparent edilir.</summary>
    private void OnToggleVideoFullscreen(object sender, RoutedEventArgs e)
    {
        if (!_videoFullscreen)
        {
            if (VideoCardBorder.Parent is not Panel home) return;
            _videoHomeParent = home;
            _videoHomeIndex = home.Children.IndexOf(VideoCardBorder);
            _videoFullscreenPosition = LessonVideo.Position;
            _videoFullscreenWasPlaying = _videoPlaying;

            home.Children.Remove(VideoCardBorder);
            VideoFullscreenHost.Children.Add(VideoCardBorder);
            VideoFullscreenOverlay.Visibility = Visibility.Visible;
            _videoFullscreen = true;
            SetButtonLabel(sender, "Tam ekrandan çık");

            if (!_fullscreenEscapeHooked)
            {
                if (Window.GetWindow(this) is { } window)
                {
                    window.AddHandler(UIElement.KeyDownEvent, OnFullscreenEscape, handledEventsToo: true);
                    _fullscreenEscapeHooked = true;
                }
            }

            return;
        }

        ExitVideoFullscreen();
        SetButtonLabel(sender, "Tam ekran");
    }

    private void ExitVideoFullscreen()
    {
        if (!_videoFullscreen) return;

        VideoFullscreenHost.Children.Remove(VideoCardBorder);
        if (_videoHomeParent is { } home)
        {
            home.Children.Insert(Math.Clamp(_videoHomeIndex, 0, home.Children.Count), VideoCardBorder);
        }

        VideoFullscreenOverlay.Visibility = Visibility.Collapsed;
        _videoFullscreen = false;
        SetButtonLabel(FindFullscreenButton(VideoCardBorder), "Tam ekran");

        if (_videoFullscreenPosition > TimeSpan.Zero) LessonVideo.Position = _videoFullscreenPosition;
        if (_videoFullscreenWasPlaying)
        {
            LessonVideo.Play();
            _videoPlaying = true;
        }
    }

    private void OnFullscreenEscape(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape || !_videoFullscreen) return;
        ExitVideoFullscreen();
    }

    private void OnOverlayMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount != 2 || !_videoFullscreen) return;
        ExitVideoFullscreen();
    }

    private static Button? FindFullscreenButton(DependencyObject root)
    {
        if (root is Button button && Equals(button.Content, "Tam ekrandan çık")) return button;
        var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var found = FindFullscreenButton(System.Windows.Media.VisualTreeHelper.GetChild(root, i));
            if (found is not null) return found;
        }

        return null;
    }

    /// <summary>Mockup'taki "Kaynaklar": gerçek internet kaynağı bölümüne kaydırır.</summary>
    private void OnScrollToResources(object sender, RoutedEventArgs e) => InternetSourcesHeader?.BringIntoView();

    private static void SetButtonLabel(object sender, string label)
    {
        if (sender is Button button) button.Content = label;
    }
}
