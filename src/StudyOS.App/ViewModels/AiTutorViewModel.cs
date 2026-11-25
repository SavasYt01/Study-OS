using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Çevrimdışı kural tabanlı öğretmen yardımcısı. Ağ isteği, API anahtarı veya
/// gizli servis kullanmaz; yalnızca yerel veritabanındaki kayıtları okur.
/// </summary>
public sealed partial class AiTutorViewModel : ObservableObject
{
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;

    public AiTutorViewModel(EntityRepository repository, EducationContentService? content = null)
    {
        _repository = repository;
        _content = content ?? new EducationContentService(repository);
    }

    public ObservableCollection<string> History { get; } = [];

    [ObservableProperty] private string prompt = string.Empty;
    [ObservableProperty] private string response = "Yerel öğretmen hazır. Bir konu veya soru yaz.";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;

    public bool CanAsk => !IsBusy && !string.IsNullOrWhiteSpace(Prompt);
    public bool CanEditPrompt => !IsBusy;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEditPrompt));
        AskCommand.NotifyCanExecuteChanged();
    }

    partial void OnPromptChanged(string value) => AskCommand.NotifyCanExecuteChanged();

    /// <summary>Kayıtlı etkileşimler güvenli biçimde okunur; bozuk kayıtlar arayüzü düşürmez.</summary>
    public async Task LoadHistoryAsync(int take = 20)
    {
        if (IsBusy) return;
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            var rows = await _repository.QueryAsync(
                "SELECT prompt, response FROM ai_interactions ORDER BY id DESC LIMIT $take;",
                ("$take", Math.Clamp(take, 1, 100)));
            History.Clear();
            foreach (var row in rows)
            {
                var question = row.Text("prompt");
                var answer = row.Text("response");
                if (string.IsNullOrWhiteSpace(question) && string.IsNullOrWhiteSpace(answer)) continue;
                History.Add($"Sen: {question}\nYerel öğretmen: {answer}");
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Geçmiş yüklenemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.history");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAsk))]
    public async Task AskAsync()
    {
        if (IsBusy) return;
        ErrorMessage = null;
        var question = Prompt.Trim();
        if (question.Length == 0)
        {
            ErrorMessage = "Lütfen bir soru veya konu yaz.";
            return;
        }

        IsBusy = true;
        try
        {
            var answer = await BuildOfflineAnswerAsync(question);
            await _repository.InsertAsync("ai_interactions", new Dictionary<string, object?>
            {
                ["prompt"] = question,
                ["response"] = answer,
                ["context_key"] = "offline"
            });
            Response = answer;
            History.Insert(0, $"Sen: {question}\nYerel öğretmen: {answer}");
            Prompt = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = "Yanıt üretilemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.ask");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task TryLogAsync(Exception exception, string source)
    {
        try
        {
            await _repository.LogErrorAsync(exception.Message, source);
        }
        catch
        {
            // Hata kaydı yazılamadıysa kullanıcı mesajı korunur; ikincil hata yutulur.
        }
    }

    private async Task<string> BuildOfflineAnswerAsync(string question)
    {
        // "İ" küçültülünce birleşik noktalı i olur; anahtar sözcükle eşleşmesi
        // için sadece bu birleşik karakteri sadeleştirir, diğer harfleri korur.
        var lower = question.ToLowerInvariant().Replace("i\u0307", "i");
        var contentTopics = await CountAsync("SELECT COUNT(*) AS n FROM content_topics");
        var pending = await _content.GetPendingReviewCountAsync();
        var tasksOpen = await CountAsync("SELECT COUNT(*) AS n FROM study_tasks WHERE status <> 'done'");
        var cards = await CountAsync("SELECT COUNT(*) AS n FROM flashcards WHERE is_mastered = 0");

        // Özel niyetler genel "çalışma/plan" anahtarlarından önce değerlendirilir;
        // "İngilizce kelime tekrarı" yanlış defteri yanıtına düşmesin.
        if (lower.Contains("ingilizce") || lower.Contains("ıngılızce") ||
            lower.Contains("kelime") || lower.Contains("english"))
        {
            return cards == 0
                ? "İngilizce ekranından seviyene uygun kelime kartları ekle. Kartlar aralıklı tekrar takvimine girer."
                : $"Ustalaşılmamış {cards} kelime kartın var. Günde küçük bir grup halinde tekrar et; kartı 'ustalaşıldı' olarak güncellediğinde sonraki tarih otomatik ilerler.";
        }
        if (lower.Contains("tekrar") || lower.Contains("yanlış"))
        {
            return pending == 0
                ? "Tekrar kuyruğunda açık kayıt yok. Yanlış cevap ve ustalaşılmamış kelime kartları tek kuyrukta planlanır; doğru tekrarlarda aralık otomatik uzar."
                : $"Tekrar kuyruğunda {pending} açık kayıt var. Önce en eski tekrar tarihli olanları çöz; doğru cevapta aralık tek SRS kuralıyla uzar.";
        }
        if (lower.Contains("matematik") || lower.Contains("tyt") || lower.Contains("ayt") || lower.Contains("yazılım") || lower.Contains("c#"))
        {
            return contentTopics == 0
                ? "Bu alan için henüz içerik konusu yok. İçerik Merkezi'nden ilk konuyu aç; durum ve ilerlemeyi orada takip et."
                : $"{contentTopics} içerik konun var. Zayıf olduğun konuyu çalışıp ilerleme durumunu güncelle, ardından o konuya kısa bir görev bağla.";
        }
        if (lower.Contains("plan") || lower.Contains("görev") || lower.Contains("çalışma"))
        {
            return tasksOpen == 0
                ? "Açık görev yok. Çalışma Planım ekranından tarih ve süreli bir görev ekleyerek başla."
                : $"{tasksOpen} açık görevin var. Günlük hedef süreni aşmayacak şekilde en erken tarihli olanı seç; küçük ve bitirilebilir bloklar daha sürdürülebilir.";
        }
        if (lower.Contains("ai") || lower.Contains("yapay") || lower.Contains("internet"))
        {
            return "Bu ekran çevrimdışı çalışır: kural tabanlı öneriler yalnızca yerel verilerini kullanır. API anahtarı saklanmaz ve ağ isteği yapılmaz. İsteğe bağlı çevrim içi sağlayıcı sonraki bir sürümde eklenecek.";
        }

        return "Yerel öğretmen şu konularda yardımcı olabilir: tekrar, çalışma planı, İngilizce kelime kartları, TYT/AYT konuları ve yazılım rotası. Verilerini okuyup sana özel kısa bir öneri üretirim.";
    }

    private async Task<long> CountAsync(string sql)
    {
        var rows = await _repository.QueryAsync(sql);
        if (rows.Count == 0 || !rows[0].Values.TryGetValue("n", out var value) || value is null)
        {
            return 0;
        }
        return Convert.ToInt64(value);
    }
}
