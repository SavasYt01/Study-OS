using System.IO;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Seçilen yanlış soruları yazdırılabilir bir FlowDocument kitapçığına çevirir.
/// Görseller yalnızca gerçekten var olan dosyalardan okunur; eksik dosya
/// yazdırmayı durdurmaz, soru metniyle devam eder.
/// </summary>
public static class WrongBookletDocumentBuilder
{
    private const double A4Width = 793.7;
    private const double A4Height = 1122.5;

    public static FlowDocument Build(
        IReadOnlyList<WrongQuestionItem> items, string title = "Yanlış Defterim")
    {
        var document = new FlowDocument
        {
            PageWidth = A4Width,
            PageHeight = A4Height,
            PagePadding = new Thickness(46),
            ColumnWidth = double.PositiveInfinity,
            FontFamily = new FontFamily("Segoe UI"),
            FontSize = 13,
            Foreground = Brushes.Black
        };

        document.Blocks.Add(new Paragraph(new Run(title))
        {
            FontSize = 26,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 4)
        });
        document.Blocks.Add(new Paragraph(new Run(
            $"{items.Count} soru · {DateTime.Now:dd.MM.yyyy HH:mm} · Study OS"))
        {
            FontSize = 11,
            Foreground = Brushes.DimGray,
            Margin = new Thickness(0, 0, 0, 18)
        });

        if (items.Count == 0)
        {
            document.Blocks.Add(new Paragraph(new Run("Yazdırılacak soru seçilmedi."))
            {
                Foreground = Brushes.DimGray,
                FontStyle = FontStyles.Italic
            });
            return document;
        }

        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];
            var section = new Section { BreakPageBefore = index > 0 };
            section.Blocks.Add(new Paragraph(new Run($"{index + 1}. {item.QuestionText}"))
            {
                FontSize = 17,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 8)
            });
            section.Blocks.Add(new Paragraph(new Run(
                $"{SubjectAndTopic(item)} · {item.DifficultyLabel} · {Reason(item)}" +
                (string.IsNullOrWhiteSpace(item.Source) ? "" : $" · Kaynak: {item.Source}")))
            {
                FontSize = 11,
                Foreground = Brushes.DimGray,
                Margin = new Thickness(0, 0, 0, 12)
            });

            AddImage(section, item.QuestionImageAbsolutePath, 620, 360, "Soru görseli bulunamadı.");

            section.Blocks.Add(new Paragraph(new Run("Çözüm / not"))
            {
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 16, 0, 4)
            });
            section.Blocks.Add(new Paragraph(new Run(
                string.IsNullOrWhiteSpace(item.SolutionNote)
                    ? "Çözüm notu eklenmemiş."
                    : item.SolutionNote))
            {
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 10)
            });
            AddImage(section, item.SolutionImageAbsolutePath, 560, 320, "Çözüm görseli yok.");

            section.Blocks.Add(new Paragraph(new Run(
                $"Tekrar: {item.ReviewCount} kez · {item.MasteryLabel} · Sonraki: " +
                WrongQuestionMetadata.FormatTimestamp(item.NextReviewAt)))
            {
                FontSize = 10,
                Foreground = Brushes.DimGray,
                Margin = new Thickness(0, 18, 0, 0)
            });
            document.Blocks.Add(section);
        }
        return document;
    }

    /// <summary>Yazdırma iletişim kutusunu açar; iptal edilirse false döner.</summary>
    public static bool TryPrint(FlowDocument document, out string message)
    {
        var dialog = new System.Windows.Controls.PrintDialog();
        if (dialog.ShowDialog() != true)
        {
            message = "Yazdırma iptal edildi.";
            return false;
        }

        document.PageWidth = dialog.PrintableAreaWidth;
        document.PageHeight = dialog.PrintableAreaHeight;
        document.PagePadding = new Thickness(38);
        document.ColumnWidth = dialog.PrintableAreaWidth;
        dialog.PrintDocument(
            ((IDocumentPaginatorSource)document).DocumentPaginator,
            "Study OS - Yanlış Defterim");
        message = "Yazdırma gönderildi.";
        return true;
    }

    private static string SubjectAndTopic(WrongQuestionItem item)
    {
        var subject = string.IsNullOrWhiteSpace(item.SubjectName) ? "Ders yok" : item.SubjectName;
        var topic = string.IsNullOrWhiteSpace(item.TopicName) ? "Konu yok" : item.TopicName;
        return $"{subject} / {topic}";
    }

    private static string Reason(WrongQuestionItem item) =>
        string.IsNullOrWhiteSpace(item.MistakeReason) ? "Neden belirtilmedi" : item.MistakeReason;

    private static void AddImage(
        Section section, string? path, double maxWidth, double maxHeight, string missingText)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            section.Blocks.Add(new Paragraph(new Run(missingText))
            {
                FontSize = 10,
                Foreground = Brushes.DimGray,
                FontStyle = FontStyles.Italic,
                Margin = new Thickness(0, 4, 0, 4)
            });
            return;
        }

        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.EndInit();
            bitmap.Freeze();

            var scale = Math.Min(1d, Math.Min(maxWidth / bitmap.PixelWidth, maxHeight / bitmap.PixelHeight));
            var image = new System.Windows.Controls.Image
            {
                Source = bitmap,
                Width = bitmap.PixelWidth * scale,
                Height = bitmap.PixelHeight * scale,
                Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            section.Blocks.Add(new BlockUIContainer(image)
            {
                Margin = new Thickness(0, 6, 0, 10)
            });
        }
        catch (Exception)
        {
            section.Blocks.Add(new Paragraph(new Run("Görsel okunamadı; soru metniyle devam ediliyor."))
            {
                FontSize = 10,
                Foreground = Brushes.DimGray,
                FontStyle = FontStyles.Italic
            });
        }
    }
}
