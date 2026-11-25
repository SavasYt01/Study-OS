using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>ShowBar yalnızca gerçek bir oran/ortalama varsa çubuk çizilmesini sağlar.</summary>
public sealed record MetricRow(string Label, string Value, double Percent, bool ShowBar = true);

public sealed partial class AnalyticsViewModel : ObservableObject
{
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;

    public AnalyticsViewModel(EntityRepository repository, EducationContentService? content = null)
    {
        _repository = repository;
        _content = content ?? new EducationContentService(repository);
    }

    public ObservableCollection<MetricRow> Metrics { get; } = [];
    public ObservableCollection<string> Notes { get; } = [];

    [ObservableProperty] private bool isSparse = true;
    [ObservableProperty] private string? errorMessage;

    [RelayCommand]
    public async Task LoadAsync()
    {
        ErrorMessage = null;
        try
        {
            var subjects = await CountAsync("SELECT COUNT(*) AS n FROM subjects");
            var authoredTopics = await CountAsync("SELECT COUNT(*) AS n FROM topics");
            var contentTopics = await CountAsync("SELECT COUNT(*) AS n FROM content_topics");
            var learnedContentTopics = await CountAsync("""
                SELECT COUNT(*) AS n FROM topic_progress p
                JOIN content_topics c ON c.stable_key = p.topic_key
                WHERE p.status = 'learned';
                """);
            var tasks = await CountAsync("SELECT COUNT(*) AS n FROM study_tasks");
            var doneTasks = await CountAsync("SELECT COUNT(*) AS n FROM study_tasks WHERE status = 'done'");
            var exams = await CountAsync("SELECT COUNT(*) AS n FROM exam_results");
            var attempts = await CountAsync("SELECT COUNT(*) AS n FROM question_attempts");
            var correct = await CountAsync("SELECT COUNT(*) AS n FROM question_attempts WHERE is_correct = 1");
            var pendingReviews = await _content.GetPendingReviewCountAsync();

            // İçerik merkezi birincil kaynak; kullanıcı konuları yalnızca içerik
            // konusu yoksa geri dönüş olarak gösterilir. Eşleştirme tablosundan
            // geçilmediği için aynı içerik konusu iki kez sayılmaz.
            var contentMastery = (await _repository.QueryAsync("""
                SELECT AVG((
                    CASE WHEN COALESCE(p.resource_opened, 0) <> 0 THEN 1 ELSE 0 END +
                    CASE WHEN COALESCE(p.video_watched, 0) <> 0 THEN 1 ELSE 0 END +
                    CASE WHEN COALESCE(p.quiz_solved, 0) <> 0 THEN 1 ELSE 0 END +
                    CASE WHEN COALESCE(p.exercise_solved, 0) <> 0 THEN 1 ELSE 0 END
                ) / 4.0) AS v
                FROM content_topics c
                LEFT JOIN topic_progress p ON p.topic_key = c.stable_key;
                """)).FirstOrDefault();
            var authoredMastery = (await _repository.QueryAsync(
                "SELECT AVG(mastery_percent) AS v FROM topics")).FirstOrDefault();

            Metrics.Clear();
            // Ham sayılar için uydurma yüzde üretilmez; yalnızca gerçek oranlar çubukla gösterilir.
            Metrics.Add(new MetricRow("Ders", subjects.ToString(), 0, ShowBar: false));
            if (contentTopics > 0)
            {
                Metrics.Add(new MetricRow("Konu", $"{learnedContentTopics}/{contentTopics}",
                    learnedContentTopics * 100d / contentTopics));
            }
            else
            {
                Metrics.Add(new MetricRow("Konu", authoredTopics == 0 ? "—" : authoredTopics.ToString(),
                    0, ShowBar: false));
            }
            Metrics.Add(new MetricRow("Görev tamamlama", tasks == 0 ? "—" : $"{doneTasks}/{tasks}",
                tasks == 0 ? 0 : doneTasks * 100d / tasks));
            Metrics.Add(new MetricRow("Soru doğruluğu", attempts == 0 ? "—" : $"{correct}/{attempts}",
                attempts == 0 ? 0 : correct * 100d / attempts));
            Metrics.Add(new MetricRow("Deneme", exams.ToString(), 0, ShowBar: false));
            Metrics.Add(new MetricRow("Bekleyen tekrar", pendingReviews.ToString(), 0, ShowBar: false));
            var mastery = contentTopics > 0 ? contentMastery : authoredMastery;
            var hasMasterySource = contentTopics > 0 || authoredTopics > 0;
            if (mastery is not null && hasMasterySource)
            {
                Metrics.Add(new MetricRow("Ortalama ustalık", $"%{mastery.Number("v"):0}", mastery.Number("v")));
            }

            Notes.Clear();
            // Yeterlilik toplam kayıt sayısına değil, yorum yapılan metriklerin kendi örneklemine bağlıdır.
            var taskDataSufficient = tasks >= 5;
            var attemptDataSufficient = attempts >= 10;
            var examDataSufficient = exams >= 2;
            IsSparse = !(taskDataSufficient && attemptDataSufficient && examDataSufficient);
            if (IsSparse)
            {
                Notes.Add("Yeterli veri yok. Kesin öneri için en az 5 görev, 10 soru denemesi ve 2 deneme sonucu kaydet.");
            }
            else
            {
                if (pendingReviews > 0) Notes.Add($"{pendingReviews} açık tekrar kaydı bekliyor.");
                if (tasks > doneTasks) Notes.Add("Planlanan görevlerin bir kısmı henüz tamamlanmadı.");
                if (attempts > 0 && correct * 2 < attempts) Notes.Add("Soru doğruluğu düşük; konu tekrarını öne al.");
                if (Notes.Count == 0) Notes.Add("Düzenli veri akışı var. Mevcut rotayı koru.");
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Analiz yüklenemedi: " + ex.Message;
            await _repository.LogErrorAsync(ex.Message, "analytics.load");
        }
    }

    private async Task<long> CountAsync(string sql)
    {
        var rows = await _repository.QueryAsync(sql);
        return rows.Count == 0 ? 0 : Convert.ToInt64(rows[0].Values.First().Value);
    }
}
