using System;
using System.IO;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Ders ekranındaki yerleşim yapılandırması için regresyon kontrolleri.</summary>
public sealed class LessonLayoutTests
{
    [Fact]
    public void BillyPanel_BottomActionsUseBoundedScrolling()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Controls", "BillyPanel.xaml"));

        Assert.Contains("Grid.Row=\"3\" MaxHeight=\"240\"", xaml);
        Assert.Contains("VerticalScrollBarVisibility=\"Auto\"", xaml);
        Assert.Contains("AutomationProperties.Name=\"Billy'ye sor\"", xaml);
    }

    [Fact]
    public void LessonStepperAndNavigationAreOutsideContentScrollViewer()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));
        var stepperIndex = xaml.IndexOf("ItemsSource=\"{Binding Learning.SessionSteps}\"", StringComparison.Ordinal);
        var contentScrollIndex = xaml.IndexOf("<ScrollViewer Grid.Row=\"1\" VerticalScrollBarVisibility=\"Auto\" HorizontalScrollBarVisibility=\"Disabled\">", StringComparison.Ordinal);

        Assert.True(stepperIndex >= 0);
        Assert.True(contentScrollIndex > stepperIndex);
        Assert.Contains("Content=\"Önceki adım\"", xaml);
        Assert.Contains("Content=\"Sonraki adım\"", xaml);
    }

    [Fact]
    public void LessonLeftPanel_SeparatesTracksAndTopicsWithBoundedScrolling()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        Assert.Contains("MaxHeight=\"180\"", xaml);
        Assert.Contains("Grid.Row=\"3\" ItemsSource=\"{Binding Learning.Topics}\"", xaml);
        Assert.Contains("ScrollViewer.VerticalScrollBarVisibility=\"Auto\"", xaml);
        Assert.DoesNotContain("Margin=\"0,28,0,0\"", xaml);
    }

    [Fact]
    public void LessonRightColumn_GivesBillyMoreRoomAndKeepsPdfPreviewSmall()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        // Yapay zeka paneli genişletildi (eski sabit 300px kaldırıldı).
        Assert.Contains("<Setter Property=\"Width\" Value=\"400\" />", xaml);
        Assert.DoesNotContain("<Setter Property=\"Width\" Value=\"300\" />", xaml);

        // PDF önizleme, Billy'nin altında küçük bir kart olarak yer alır.
        Assert.Contains("<controls:BillyPanel Grid.Row=\"0\"", xaml);
        Assert.Contains("PDF Önizleme", xaml);
        Assert.Contains("Grid.Row=\"1\" Style=\"{StaticResource BlackCardStyle}\"", xaml);
    }

    [Fact]
    public void BillyPanel_QuickActions_MatchLessonScreenActions()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Controls", "BillyPanel.xaml"));

        // Görseldeki beş hızlı aksiyonun hepsi gerçek komut bağlıdır.
        foreach (var label in new[]
                 {
                     "Konuyu basitleştir", "3 örnek göster", "Alıştırma oluştur",
                     "Mini sınav hazırla", "Yanlışımı açıkla"
                 })
        {
            Assert.Contains($"Content=\"{label}\"", xaml);
        }

        Assert.Equal(5, CountOccurrences(xaml, "Command=\"{Binding QuickAskCommand}\""));
        Assert.DoesNotContain("Content=\"Konuyu anlat\"", xaml);
    }

    [Fact]
    public void LessonPdfPanel_IsWiredToRealCommands_AndKeepsHonestEmptyState()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        // Üretim, önizleme ve açma komutlara bağlı; ölü/"hazır" iddiası yok.
        Assert.Contains("Content=\"Ders Notlarımı PDF Yap\"", xaml);
        Assert.Contains("Command=\"{Binding CreateLessonPdfCommand}\"", xaml);
        Assert.Contains("PreviewLessonPdfCommand", xaml);
        Assert.Contains("OpenLessonPdfCommand", xaml);
        Assert.Contains("ItemsSource=\"{Binding PdfSections}\"", xaml);
        Assert.Contains("ItemsSource=\"{Binding LessonPdfs}\"", xaml);

        // Dürüst boş durum: dosya yokken "hazır" iddiası ve sahte düğme olmamalı.
        Assert.Contains("Henüz ders PDF'i oluşturulmadı.", xaml);
        Assert.DoesNotContain("PDF düzenleyici hazır", xaml);
        Assert.DoesNotContain("PDF Ayarlarını Aç", xaml);

        // El yazısı satırları ve cevap anahtarı gerçek özellik anahtarlarına bağlı.
        Assert.Contains("IsChecked=\"{Binding IncludeAnswerKey}\"", xaml);
        Assert.Contains("IsChecked=\"{Binding IncludeRuledLines}\"", xaml);
        Assert.Contains("El yazısı için boş satırlar ekle", xaml);
    }

    [Fact]
    public void LessonLeftPanel_MockupLayout_UsesRealTrackAndTopicData()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        // Mockup breadcrumb: gerçek seçili rota + konu başlığı.
        Assert.Contains("Text=\"{Binding Learning.SelectedTrack.Title}\"", xaml);
        Assert.Contains("Text=\"{Binding Learning.SelectedTopic.Title}\"", xaml);

        // Rota kartı: gerçek ilerleme yüzdesi ve açıklama alanı.
        Assert.Contains("Learning.SelectedTrack.ProgressPercent", xaml);
        Assert.Contains("Learning.SelectedTrack.Description", xaml);

        // Numaralı Konu Başlıkları listesi + İlerleme Durumu kartı.
        Assert.Contains("Text=\"Konu Başlıkları\"", xaml);
        Assert.Contains("Text=\"İlerleme Durumu\"", xaml);
        Assert.Contains("Converter={StaticResource AlternationIndexNumber}", xaml);
        Assert.Contains("Learning.TrackTotalCount", xaml);
        Assert.Contains("Learning.TrackLearnedPercent", xaml);
        Assert.Contains("AutomationProperties.Name=\"Rota öğrenme ilerlemesi\"", xaml);
    }

    [Fact]
    public void LessonHeader_MockupActions_AreWiredToRealBehavior()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        // Alt başlık gerçek konu özetidir.
        Assert.Contains("Text=\"{Binding Learning.SelectedTopic.Summary}\"", xaml);

        // "Kaynaklar" gerçek kaynak bölümüne kaydırır, "Not Ekle" nota götürür.
        Assert.Contains("Content=\"Kaynaklar\" Click=\"OnScrollToResources\"", xaml);
        Assert.Contains("x:Name=\"InternetSourcesHeader\"", xaml);
        Assert.Contains("Content=\"Not Ekle\" Command=\"{Binding ShowNotesCommand}\"", xaml);

        var vm = File.ReadAllText(TestPaths.AppFile("ViewModels", "LessonViewModel.cs"));
        Assert.Contains("ShowNotes()", vm);
        Assert.Contains("Learning.SelectStepByKeyCommand.Execute(\"status\")", vm);
    }

    [Fact]
    public void LessonTabs_ActiveHighlightFollowsCurrentStepKey()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        // Her sekme, kendi adım anahtarına bağlı aktif DataTrigger taşır.
        Assert.Equal(5, CountOccurrences(xaml, "Binding=\"{Binding Learning.CurrentStepKey}\""));
        foreach (var key in new[] { "explanation", "example", "practice", "quiz", "status" })
        {
            Assert.Contains($"<DataTrigger Binding=\"{{Binding Learning.CurrentStepKey}}\" Value=\"{key}\">", xaml);
            Assert.Contains("<Setter Property=\"Background\" Value=\"{StaticResource BlackAccentBrush}\" />", xaml);
        }
    }

    [Fact]
    public void LessonVideoFullscreen_ReparentsCard_AndKeepsHonestExit()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        // Tam ekran katmanı ve video kartı gerçek adlandırılmış elemanlardır.
        Assert.Contains("x:Name=\"VideoCardBorder\"", xaml);
        Assert.Contains("x:Name=\"VideoFullscreenOverlay\"", xaml);
        Assert.Contains("x:Name=\"VideoFullscreenHost\"", xaml);
        Assert.Contains("MouseLeftButtonDown=\"OnOverlayMouseDown\"", xaml);
        Assert.Contains("Click=\"OnToggleVideoFullscreen\"", xaml);

        var codeBehind = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml.cs"));
        // WPF video oynatıcısı yerel tam ekran modu sunmaz; kart taşınır, konum geri yüklenir.
        Assert.DoesNotContain("LessonVideo.IsFullWindow", codeBehind);
        Assert.Contains("VideoFullscreenHost.Children.Add(VideoCardBorder)", codeBehind);
        Assert.Contains("LessonVideo.Position = _videoFullscreenPosition", codeBehind);
        Assert.Contains("e.Key != Key.Escape", codeBehind);
    }

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = text.IndexOf(value, StringComparison.Ordinal);
        while (index >= 0)
        {
            count++;
            index = text.IndexOf(value, index + value.Length, StringComparison.Ordinal);
        }

        return count;
    }
}
