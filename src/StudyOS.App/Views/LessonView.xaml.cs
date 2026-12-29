using System.Windows;
using System.Windows.Controls;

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

    private static void SetButtonLabel(object sender, string label)
    {
        if (sender is Button button) button.Content = label;
    }
}
