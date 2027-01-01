using System.Globalization;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using StudyOS.App.Data;
using StudyOS.App.Models;
using UglyToad.PdfPig;

namespace StudyOS.App.Services;

/// <summary>Ders PDF'inde seçilebilir bölüm tanımı (başlık + kısa açıklama).</summary>
public sealed record LessonPdfSection(string Key, string Title, string Description);

/// <summary>Billy ders sohbetinden PDF'e taşınan tek bir soru/yanıt çifti.</summary>
public sealed record LessonPdfChatEntry(string Question, string Answer);

/// <summary>
/// Ders notlarının A4 PDF'ine dönüşüm isteği. Tüm içerik gerçek konu
/// kayıtlarından (<see cref="TopicDetail"/>) ve bu konuya ait öğretmen
/// sohbetinden (<see cref="ChatEntries"/>) üretilir; isteğe bağlı bölümler
/// <see cref="SectionKeys"/> ile seçilir, çözüm anahtarı bilinçli olarak ayrı
/// bir anahtardır.
/// </summary>
public sealed record LessonPdfExportRequest(
    string TopicKey,
    string TopicTitle,
    string TrackTitle,
    TopicDetail Detail,
    IReadOnlyList<string> SectionKeys,
    bool IncludeAnswerKey,
    IReadOnlyList<LessonPdfChatEntry>? ChatEntries = null,
    bool IncludeRuledLines = false);

/// <summary>
/// Üretim sonucu. <see cref="PageCount"/> doğrulanmış sayfa sayısıdır; dosya
/// geçersizse sonuç başarısızdır ve hiçbir kayıt yazılmaz.
/// </summary>
public sealed record LessonPdfExportOutcome(
    bool Succeeded,
    string Message,
    long? LibraryItemId,
    string? FilePath,
    int PageCount);

/// <summary>
/// Ders notlarını yazdırılabilir A4 PDF'ine dönüştürür, doğrular ve yerel
/// kütüphaneye (<c>library_items</c>) kaydeder.
/// Kopyalama sınırları: yalnızca konu kaydındaki metin kullanılır, üçüncü
/// taraf ders içeriği kopyalanmaz. Yazı tipi kaydı oturumda bir kez yapılır;
/// eksik font ailesi üretimi durdurmaz.
/// </summary>
public sealed class LessonPdfExportService
{
    /// <summary><c>library_items.subject_category</c> değeri (ders notları PDF'i).</summary>
    public const string LibraryCategory = "lesson-notes";

    private const string BodyFont = "Segoe UI";
    private const string SymbolFont = "Segoe UI Symbol";
    private const string MonoFont = "Consolas";
    private const string SectionHeadingColor = "#111827";
    private const string MutedColor = "#4B5563";
    private const string BulletColor = "#2563EB";
    private const string ExampleBackground = "#F3F4F6";

    private static int _fontsReady;

    private readonly EntityRepository _repository;
    private readonly string _rootDirectory;

    public LessonPdfExportService(EntityRepository repository, string? rootDirectory = null)
    {
        _repository = repository;
        _rootDirectory = rootDirectory ?? BuildDefaultRoot();
        EnsurePdfFoundation();
    }

    /// <summary>Üretilebilecek bölümler; arayüzde bunlar işaretlenir.</summary>
    public static IReadOnlyList<LessonPdfSection> CreateSections() =>
    [
        new("konu", "Konu Anlatımı", "Giriş, temel kavramlar ve anlatım"),
        new("formul", "Formüller ve Kurallar", "Kural ve formül listesi"),
        new("ornek", "Örnekler", "Çözümlü örnekler"),
        new("alistirma", "Alıştırmalar", "Sorular ve ipuçları"),
        new("test", "Mini Test", "Çoktan seçmeli sorular"),
        new("hata", "Sık Yapılan Hatalar", "Yaygın hatalar ve doğrusu"),
        new("billy", "Billy Açıklamaları", "Öğretmenle ders sohbetinden açıklamalar"),
        new("not", "Notlarım", "Kişisel not ve ilerleme özeti"),
    ];

    /// <summary>
    /// Belirli bir konunun ders sohbetindeki son soru/yanıt çiftlerini
    /// konuya göre (<c>ai_chat_sessions.topic_key</c>) çeker. Eski, oturumsuz
    /// kayıtlar konuyla ilişkilendirilemediği için dahil edilmez.
    /// </summary>
    public async Task<IReadOnlyList<LessonPdfChatEntry>> ListChatAsync(
        string? topicKey, int take = 12, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(topicKey)) return [];

        var rows = await _repository.QueryAsync(
            """
            SELECT i.prompt, i.response
            FROM ai_interactions i
            INNER JOIN ai_chat_sessions s ON s.id = i.session_id
            WHERE s.topic_key = $topic AND i.prompt IS NOT NULL AND i.response IS NOT NULL
            ORDER BY i.id DESC
            LIMIT $take;
            """,
            ("$topic", topicKey), ("$take", Math.Clamp(take, 1, 40)));

        var entries = new List<LessonPdfChatEntry>(rows.Count);
        for (var index = rows.Count - 1; index >= 0; index--)
        {
            var question = rows[index].Text("prompt")?.Trim();
            var answer = rows[index].Text("response")?.Trim();
            if (string.IsNullOrWhiteSpace(question) || string.IsNullOrWhiteSpace(answer)) continue;
            entries.Add(new LessonPdfChatEntry(question, answer));
        }

        return entries;
    }

    /// <summary>
    /// PDF'i üretir, <c>.part</c> üzerinden doğrular (geçerli PDF + sayfa
    /// sayısı) ve yalnızca doğrulandıktan sonra kütüphaneye kaydeder.
    /// </summary>
    public async Task<LessonPdfExportOutcome> ExportAsync(
        LessonPdfExportRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Detail is null)
        {
            return Fail("Konu detayı yüklenmedi; PDF üretilemedi.");
        }

        var sections = BuildSections(request);
        if (sections.Count == 0)
        {
            return Fail("Seçili bölümlerde yazılacak içerik bulunamadı.");
        }

        byte[] bytes;
        try
        {
            bytes = Render(request, sections);
        }
        catch (Exception ex)
        {
            return Fail("PDF oluşturulamadı: " + ex.Message);
        }

        if (bytes.Length < 128 || bytes[0] != (byte)'%' || bytes[1] != (byte)'P')
        {
            return Fail("Üretilen dosya geçerli bir PDF değil; kaydedilmedi.");
        }

        var partPath = string.Empty;
        try
        {
            Directory.CreateDirectory(_rootDirectory);
            var fileName = Sanitize(
                $"{request.TopicKey}__ders-notlari-{DateTime.Now.ToString("yyyyMMdd-HHmmssfff", CultureInfo.InvariantCulture)}.pdf");
            var finalPath = Path.Combine(_rootDirectory, fileName);
            partPath = finalPath + ".part";

            // Kısmi dosya doğrulanmadan gerçek adına taşınmaz ve kayda girmez.
            await File.WriteAllBytesAsync(partPath, bytes, cancellationToken);

            int pageCount;
            using (var document = PdfDocument.Open(partPath))
            {
                pageCount = document.NumberOfPages;
            }

            if (pageCount <= 0)
            {
                TryDelete(partPath);
                return Fail("Üretilen PDF doğrulanamadı (sayfa bulunamadı); kaydedilmedi.");
            }

            if (File.Exists(finalPath)) File.Delete(finalPath);
            File.Move(partPath, finalPath);

            var itemId = await _repository.InsertAsync("library_items", new Dictionary<string, object?>
            {
                ["title"] = BuildLibraryTitle(request),
                ["kind"] = "pdf",
                ["path_or_url"] = finalPath,
                ["subject_category"] = LibraryCategory,
            });

            return new LessonPdfExportOutcome(
                true,
                $"Ders notları PDF olarak kaydedildi ({pageCount} sayfa) ve kütüphaneye eklendi.",
                itemId,
                finalPath,
                pageCount);
        }
        catch (OperationCanceledException)
        {
            TryDelete(partPath);
            return Fail("PDF oluşturma iptal edildi.");
        }
        catch (Exception ex)
        {
            TryDelete(partPath);
            return Fail("PDF kaydedilemedi: " + ex.Message);
        }
    }

    /// <summary>
    /// Ders ekranındaki konuya ait daha önce üretilmiş PDF'leri en yeniden
    /// eskiye listeler. Dosyası silinmiş kayıtlar da görünür (açılma hatası
    /// kullanıcıya açıkça bildirilir).
    /// </summary>
    public async Task<IReadOnlyList<LessonPdfFile>> ListAsync(
        string? topicKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(topicKey)) return [];

        var rows = await _repository.QueryAsync(
            "SELECT id, title, path_or_url, created_at FROM library_items " +
            "WHERE lower(kind) = 'pdf' AND subject_category = $category AND path_or_url LIKE $prefix " +
            "ORDER BY id DESC LIMIT 20;",
            ("$category", LibraryCategory),
            // path_or_url tam yoldur; desen yolun herhangi bir yerinde geçmeli.
            ("$prefix", "%" + Sanitize(topicKey) + "__%"));

        var files = new List<LessonPdfFile>(rows.Count);
        foreach (var row in rows)
        {
            var path = row.Text("path_or_url") ?? string.Empty;
            files.Add(new LessonPdfFile(
                row.Id,
                row.Text("title") ?? Path.GetFileNameWithoutExtension(path),
                path,
                row.Text("created_at") ?? string.Empty,
                path.Length > 0 && File.Exists(path),
                TopicKeyFromPath(path)));
        }

        return files;
    }

    /// <summary>
    /// Dosya adındaki konu anahtarını ayrıştırır (<c>{topicKey}__ders-…</c>).
    /// Ayrıştırılamazsa boş döner; PDF'in konu bağlamı yitirilmez.
    /// </summary>
    public static string TopicKeyFromPath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return string.Empty;
        var name = Path.GetFileNameWithoutExtension(path);
        var separator = name.IndexOf("__", StringComparison.Ordinal);
        return separator > 0 ? name[..separator] : string.Empty;
    }

    // --- İçerik derleme ---

    private sealed record PdfSection(string Title, IReadOnlyList<LessonContentBlock> Blocks);

    private static IReadOnlyList<PdfSection> BuildSections(LessonPdfExportRequest request)
    {
        var detail = request.Detail;
        var wanted = new HashSet<string>(request.SectionKeys ?? [], StringComparer.Ordinal);
        var sections = new List<PdfSection>();

        if (wanted.Contains("konu"))
        {
            var text = Join(
                StepOrFallback(detail, "concept", detail.Summary, detail.Objectives, detail.Prerequisites),
                StepOrFallback(detail, "explanation", detail.Explanation));
            AddTextSection(sections, "Konu Anlatımı", text);
        }

        if (wanted.Contains("formul"))
        {
            AddTextSection(sections, "Formüller ve Kurallar", detail.Rules);
        }

        if (wanted.Contains("ornek"))
        {
            AddTextSection(sections, "Örnekler", StepOrFallback(detail, "example", detail.Examples));
        }

        if (wanted.Contains("hata"))
        {
            AddTextSection(sections, "Sık Yapılan Hatalar", StepOrFallback(detail, "mistakes", detail.CommonMistakes));
        }

        if (wanted.Contains("alistirma") && detail.Exercises.Count > 0)
        {
            sections.Add(new PdfSection("Alıştırmalar", BuildExerciseBlocks(detail.Exercises, request.IncludeAnswerKey)));
        }

        if (wanted.Contains("test") && detail.Questions.Count > 0)
        {
            sections.Add(new PdfSection("Mini Test", BuildQuestionBlocks(detail.Questions, request.IncludeAnswerKey)));
        }

        if (wanted.Contains("billy"))
        {
            var chat = request.ChatEntries ?? [];
            if (chat.Count > 0)
            {
                var blocks = new List<LessonContentBlock>();
                foreach (var entry in chat)
                {
                    blocks.Add(new LessonContentBlock(LessonContentBlock.Paragraph,
                    [
                        "Soru: " + entry.Question,
                        "Öğretmen: " + entry.Answer
                    ]));
                }

                sections.Add(new PdfSection("Billy Açıklamaları", blocks));
            }
        }

        if (wanted.Contains("not"))
        {
            AddTextSection(sections, "Notlarım", BuildNoteText(detail));
        }

        return sections;
    }

    private static void AddTextSection(List<PdfSection> sections, string title, string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        sections.Add(new PdfSection(title, LessonContentBlock.Parse(text)));
    }

    /// <summary>Kayıtlı adım metni varsa onu, yoksa konu alanlarından türetilmiş yedeği verir.</summary>
    private static string? StepOrFallback(TopicDetail detail, string stepKey, params string?[] fallback)
    {
        var stored = detail.StepContents
            .FirstOrDefault(step => step.StepKey == stepKey && !string.IsNullOrWhiteSpace(step.Content))?.Content;
        return string.IsNullOrWhiteSpace(stored) ? Join(fallback) : stored;
    }

    private static IReadOnlyList<LessonContentBlock> BuildExerciseBlocks(
        IReadOnlyList<LessonExerciseItem> exercises, bool includeAnswerKey)
    {
        var blocks = new List<LessonContentBlock>();
        for (var index = 0; index < exercises.Count; index++)
        {
            var exercise = exercises[index];
            var lines = new List<string> { $"{index + 1}. {exercise.Prompt}" };
            if (!string.IsNullOrWhiteSpace(exercise.Hint)) lines.Add("İpucu: " + exercise.Hint.Trim());
            if (includeAnswerKey)
            {
                if (!string.IsNullOrWhiteSpace(exercise.Answer)) lines.Add("Cevap: " + exercise.Answer.Trim());
                if (!string.IsNullOrWhiteSpace(exercise.Solution)) lines.Add("Çözüm: " + exercise.Solution.Trim());
            }

            blocks.Add(new LessonContentBlock(LessonContentBlock.Paragraph, lines));
        }

        return blocks;
    }

    private static IReadOnlyList<LessonContentBlock> BuildQuestionBlocks(
        IReadOnlyList<QuizQuestionItem> questions, bool includeAnswerKey)
    {
        var blocks = new List<LessonContentBlock>();
        for (var index = 0; index < questions.Count; index++)
        {
            var question = questions[index];
            var lines = new List<string> { $"{index + 1}. {question.Prompt}" };
            foreach (var letter in new[] { "A", "B", "C", "D" })
            {
                var option = question.GetOptionText(letter);
                if (string.IsNullOrWhiteSpace(option)) continue;
                lines.Add($"{letter}) {option}");
            }

            if (includeAnswerKey)
            {
                lines.Add("Doğru cevap: " + question.CorrectOption);
                if (!string.IsNullOrWhiteSpace(question.Explanation))
                {
                    lines.Add("Açıklama: " + question.Explanation.Trim());
                }
            }

            blocks.Add(new LessonContentBlock(LessonContentBlock.Paragraph, lines));
        }

        return blocks;
    }

    private static string? BuildNoteText(TopicDetail detail)
    {
        var progress = detail.Progress;
        var lines = new List<string>();
        if (!string.IsNullOrWhiteSpace(detail.Note)) lines.Add("Notum:\n" + detail.Note.Trim());
        lines.Add($"Durum: {progress.StatusLabel}");
        lines.Add($"Alıştırmalar: {progress.SolvedExerciseCount}/{progress.TotalExerciseCount} çözüldü");
        lines.Add($"Mini test: {progress.CorrectQuizAttempts}/{progress.TotalQuizAttempts} doğru");
        lines.Add(progress.NextReviewLabel);
        return Join(lines.ToArray());
    }

    private static string Join(params string?[] parts) =>
        string.Join(Environment.NewLine + Environment.NewLine,
            parts.Where(part => !string.IsNullOrWhiteSpace(part)));

    // --- Belge çizimi ---

    private static byte[] Render(LessonPdfExportRequest request, IReadOnlyList<PdfSection> sections)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(42);
                // Matematik sembolleri (⊂, √ vb.) Segoe UI Symbol'den gelir.
                page.DefaultTextStyle(text => text.FontFamily(BodyFont, SymbolFont).FontSize(10.5f));

                page.Header().Column(header =>
                {
                    header.Item().Text(request.TopicTitle).FontSize(18).Bold().FontColor(SectionHeadingColor);
                    var subtitle = string.IsNullOrWhiteSpace(request.TrackTitle)
                        ? "Ders notları"
                        : $"{request.TrackTitle} · Ders notları";
                    header.Item().Text(subtitle).FontSize(9.5f).FontColor(MutedColor);
                });

                page.Content().PaddingTop(12).Column(column =>
                {
                    void RenderBlock(LessonContentBlock block)
                    {
                        if (block.IsList)
                        {
                            column.Item().PaddingTop(3).Column(lines =>
                            {
                                foreach (var line in block.Lines)
                                {
                                    lines.Item().Row(row =>
                                    {
                                        row.ConstantItem(14).Text("•").FontColor(BulletColor);
                                        row.RelativeItem().PaddingLeft(2).Text(line);
                                    });
                                }
                            });
                            return;
                        }

                        if (block.IsExample)
                        {
                            column.Item().PaddingTop(4).Background(ExampleBackground).Padding(8)
                                .Text(string.Join(Environment.NewLine, block.Lines))
                                .FontFamily(MonoFont, BodyFont, SymbolFont).FontSize(9.5f);
                            return;
                        }

                        column.Item().PaddingTop(3).Text(block.Text);
                    }

                    foreach (var section in sections)
                    {
                        column.Item().PaddingTop(12)
                            .Text(section.Title)
                            .FontSize(13.5f).Bold().FontColor(SectionHeadingColor);

                        foreach (var block in section.Blocks)
                        {
                            RenderBlock(block);
                        }
                    }

                    // El yazısı için boş çalışma satırları (isteğe bağlı).
                    if (request.IncludeRuledLines)
                    {
                        column.Item().PaddingTop(14)
                            .Text("El yazısı not alanı")
                            .FontSize(13.5f).Bold().FontColor(SectionHeadingColor);

                        for (var line = 0; line < 14; line++)
                        {
                            column.Item().PaddingTop(15)
                                .LineHorizontal(0.5f)
                                .LineColor("#9CA3AF");
                        }
                    }
                });

                page.Footer().AlignCenter().Text(footer =>
                {
                    footer.Span("Sayfa ");
                    footer.CurrentPageNumber();
                    footer.Span(" / ");
                    footer.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    // --- Altyapı ---

    /// <summary>
    /// QuestPDF temelini bir kez hazırlar: lisans, eksik font denetimi ve
    /// yazı tipi kaydı. Sistem fontları kaydedilir; böylece tek dosya pakette
    /// QuestPDF'in ayrı yayınlanan font arşivi gerekmez.
    /// </summary>
    private static void EnsurePdfFoundation()
    {
        if (Interlocked.Exchange(ref _fontsReady, 1) == 1) return;

        QuestPDF.Settings.License = LicenseType.Community;
        // Tek dosya pakette font arşivi yan dosya olabilir; eksik aile üretimi
        // durdurmasın, kayıtlı aile kullanılsın.
        QuestPDF.Settings.ThrowOnMissingFontFamilies = false;

        var fontsDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        foreach (var fileName in new[]
                 {
                     "segoeui.ttf", "segoeuib.ttf", "segoeuii.ttf", "segoeuiz.ttf",
                     "seguisym.ttf", "seguisymb.ttf",
                     "consola.ttf", "consolab.ttf"
                 })
        {
            var path = Path.Combine(fontsDirectory, fileName);
            if (!File.Exists(path)) continue;
            try
            {
                QuestPDF.Drawing.FontManager.RegisterFontFromFile(path);
            }
            catch (Exception)
            {
                // Kayıt başarısızsa varsayılan aileyle devam edilir; üretim çökmez.
            }
        }
    }

    private static string BuildLibraryTitle(LessonPdfExportRequest request)
    {
        var topic = string.IsNullOrWhiteSpace(request.TopicTitle) ? request.TopicKey : request.TopicTitle.Trim();
        return topic + " — Ders Notları";
    }

    private static string BuildDefaultRoot()
    {
        var overridePath = Environment.GetEnvironmentVariable("STUDYOS_LIBRARY_PATH");
        if (!string.IsNullOrWhiteSpace(overridePath))
        {
            return Path.GetFullPath(overridePath);
        }

        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StudyOS", "library");
    }

    private static string Sanitize(string value)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(value.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
        return cleaned.Length == 0 ? "ders-notlari" : cleaned;
    }

    private static void TryDelete(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch (IOException) { /* yarım dosya temizliği başarısız olsa da kayda girmez */ }
        catch (UnauthorizedAccessException) { /* aynı */ }
    }

    private static LessonPdfExportOutcome Fail(string message) =>
        new(false, message, null, null, 0);
}

/// <summary>Kütüphaneye kayıtlı bir ders notları PDF'i.</summary>
public sealed record LessonPdfFile(
    long LibraryItemId,
    string Title,
    string FilePath,
    string CreatedAt,
    bool FileExists,
    string TopicKey = "");
