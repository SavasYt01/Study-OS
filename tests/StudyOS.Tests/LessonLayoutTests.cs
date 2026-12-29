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
