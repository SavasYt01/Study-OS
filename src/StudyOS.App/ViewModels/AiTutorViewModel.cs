using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Katmanlı öğretmen yardımcısı. Mod 1 (çevrimdışı kural tabanlı) her zaman
/// çalışır; Mod 2 (yerel Ollama) ve Mod 3 (OpenAI-uyumlu harici sağlayıcı)
/// isteğe bağlıdır ve kullanılamazsa çevrimdışı moda geri döner. Yanıtın hangi
/// moddan geldiği etiketle bildirilir.
/// </summary>
public sealed partial class AiTutorViewModel : ObservableObject
{
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;
    private readonly StudentContextService _studentContext;
    private readonly AiProviderManager _manager;
    private CancellationTokenSource? _askCts;

    public AiTutorViewModel(EntityRepository repository, EducationContentService? content = null, IDeleteConfirmation? confirmation = null)
    {
        _repository = repository;
        _content = content ?? new EducationContentService(repository);
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
        _studentContext = new StudentContextService(repository);
        _manager = new AiProviderManager(CreateProviderAsync);
        ProviderOptions = [ProviderOffline, ProviderOllama, ProviderExternal];
    }

    private readonly IDeleteConfirmation _confirmation;

    public ObservableCollection<string> History { get; } = [];

    [ObservableProperty] private string prompt = string.Empty;
    [ObservableProperty] private string response = "Yerel öğretmen hazır. Bir konu veya soru yaz.";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string providerStatusMessage = "Çevrimdışı kural tabanlı öğretmen hazır.";
    [ObservableProperty] private string? fallbackNotice;

    public IReadOnlyList<string> ProviderOptions { get; }
    private const string ProviderOffline = "Çevrimdışı öğretmen";
    private const string ProviderOllama = "Yerel AI (Ollama)";
    private const string ProviderExternal = "Harici sağlayıcı";

    [ObservableProperty] private string selectedProvider = ProviderOffline;

    private string SelectedKind => SelectedProvider switch
    {
        ProviderOllama => OllamaTutorProvider.KindName,
        ProviderExternal => ExternalTutorProvider.KindName,
        _ => OfflineTutorProvider.KindName
    };

    public bool CanAsk => !IsBusy && !string.IsNullOrWhiteSpace(Prompt);
    public bool CanEditPrompt => !IsBusy;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEditPrompt));
        AskCommand.NotifyCanExecuteChanged();
        CancelAskCommand.NotifyCanExecuteChanged();
    }

    partial void OnPromptChanged(string value) => AskCommand.NotifyCanExecuteChanged();

    /// <summary>Yapılandırılmış öğrenme bağlamı; hatalı bölümler boş geçilir.</summary>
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
                History.Add($"Sen: {question}\nÖğretmen: {answer}");
            }
            var context = await _studentContext.BuildAsync();
            ProviderStatusMessage = context.HasData
                ? $"Bağlam hazır: {context.PendingReviews} tekrar, {context.OpenTasks} açık görev, {context.UnmasteredCards} kart ustalaşmadı."
                : "Bağlam: henüz yeterli çalışma verisi yok; ilk dersini başlat.";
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

    /// <summary>Kullanıcı onayıyla sohbet geçmişini temizler: koleksiyon ve ai_interactions kayıtları.</summary>
    [RelayCommand]
    private async Task ClearHistoryAsync()
    {
        if (History.Count == 0 && Response.StartsWith("Yerel öğretmen hazır", StringComparison.Ordinal))
        {
            StatusOrError("Silinecek sohbet geçmişi yok.");
            return;
        }
        if (!_confirmation.Confirm("Sohbet geçmişi silinsin mi?", "Tüm öğretmen konuşma geçmişi veritabanından da silinecek. Bu işlem geri alınamaz."))
        {
            return;
        }
        ErrorMessage = null;
        try
        {
            await _repository.ExecuteAsync("DELETE FROM ai_interactions;");
            History.Clear();
            Response = "Sohbet geçmişi silindi. Yeni bir soru yazabilirsin.";
            StatusOrError(null);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Geçmiş silinemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.clear-history");
        }
    }

    private void StatusOrError(string? message) => ProviderStatusMessage = message ?? ProviderStatusMessage;

    [RelayCommand]
    private async Task CheckProviderAsync()    {
        ErrorMessage = null;
        var provider = await CreateProviderAsync(SelectedKind);
        var (available, message) = await provider.CheckAvailabilityAsync();
        ProviderStatusMessage = message;
        if (!available && SelectedKind != OfflineTutorProvider.KindName)
        {
            FallbackNotice = "Bu sağlayıcı şu anda kullanılamıyor; sorular çevrimdışı öğretmene yönlenir.";
        }
    }

    /// <summary>Faz 6: devam eden yapay zekâ yanıtını iptal eder.</summary>
    [RelayCommand(CanExecute = nameof(IsBusy))]
    private void CancelAsk() => _askCts?.Cancel();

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
        _askCts = new CancellationTokenSource();
        var askToken = _askCts.Token;
        try
        {
            // Faz 6: kaynak arama niyeti — YouTube araması AI zincirine bağlanır.
            // Anahtar yoksa/kota dolduysa FallbackNotice ile normal AI yanıtına devam edilir.
            string? searchNotice = null;
            if (IsVideoSearchRequest(question))
            {
                if (await TryAnswerWithVideoSearchAsync(question, askToken))
                {
                    return;
                }
                searchNotice = FallbackNotice;
            }

            var context = await _studentContext.BuildAsync();
            var preferredKind = await ResolvePreferredKindAsync();
            var answer = await _manager.AskAsync(preferredKind, question, context, askToken);

            if (answer.FallbackReason is not null)
            {
                FallbackNotice = $"Seçili sağlayıcı kullanılamadı, çevrimdışı öğretmen yanıtladı: {answer.FallbackReason}";
            }
            else
            {
                // Faz 6: kaynak arama bildirimi, sağlayıcı yanıtının üstüne korunur.
                FallbackNotice = searchNotice;
            }

            var label = answer.ProviderKind switch
            {
                OllamaTutorProvider.KindName => "[Yerel AI]",
                ExternalTutorProvider.KindName => "[Harici AI]",
                _ => "[Çevrimdışı]"
            };

            await _repository.InsertAsync("ai_interactions", new Dictionary<string, object?>
            {
                ["prompt"] = question,
                ["response"] = answer.Answer,
                ["context_key"] = answer.ProviderKind
            });
            Response = answer.Answer;
            History.Insert(0, $"Sen: {question}\nÖğretmen {label}: {answer.Answer}");
            Prompt = string.Empty;
        }
        catch (OperationCanceledException)
        {
            // Faz 6: kullanıcı yanıtı durdurdu; hata değil, açık durum mesajı.
            ErrorMessage = null;
            ProviderStatusMessage = "Yanıt iptal edildi; istediğin zaman yeniden sorabilirsin.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Yanıt üretilemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.ask");
        }
        finally
        {
            IsBusy = false;
            _askCts = null;
        }
    }

    /// <summary>Faz 6: "video bul/ara" sorularını gerçek YouTube aramasına yönlendirir.</summary>
    private static bool IsVideoSearchRequest(string question)
    {
        var lower = question.ToLowerInvariant().Replace("\u0130", "i");
        return lower.Contains("video")
            && (lower.Contains("bul") || lower.Contains("ara") || lower.Contains("öner") || lower.Contains("oner"));
    }

    /// <summary>
    /// Faz 6: kayıtlı YouTube API anahtarıyla gerçek arama yapar. Başarılıysa
    /// sonucu yanıt olarak kaydedip true döner; anahtar/kota/çevrimdışı
    /// durumunda nedeni FallbackNotice'a yazıp false döner (sahte sonuç yok).
    /// </summary>
    private async Task<bool> TryAnswerWithVideoSearchAsync(string question, CancellationToken token)
    {
        var apiKey = await AiSettingsStore.GetAsync(_repository, "youtube_api_key");
        var outcome = await new YouTubeService().SearchAsync(question, apiKey, token);
        if (!outcome.Succeeded)
        {
            FallbackNotice = outcome.ErrorMessage;
            return false;
        }

        var lines = outcome.Videos.Take(5)
            .Select(v => "\u2022 " + v.Title + " \u2014 " + v.Channel + " (" + v.WatchUrl + ")");
        var answer = "YouTube'da bulunan ders videolar\u0131 (YouTube Data API):\n" + string.Join("\n", lines);
        await _repository.InsertAsync("ai_interactions", new Dictionary<string, object?>
        {
            ["prompt"] = question,
            ["response"] = answer,
            ["context_key"] = "youtube"
        });
        Response = answer;
        History.Insert(0, "Sen: " + question + "\n\u00D6\u011Fretmen [Kaynak]: " + answer);
        Prompt = string.Empty;
        return true;
    }

    private async Task<IAiTutorProvider> CreateProviderAsync(string kind)
    {
        switch (kind)
        {
            case OllamaTutorProvider.KindName:
                return new OllamaTutorProvider(
                    endpoint: NullIfEmpty(await AiSettingsStore.GetAsync(_repository, AiSettingsStore.OllamaEndpointKey)),
                    model: NullIfEmpty(await AiSettingsStore.GetAsync(_repository, AiSettingsStore.OllamaModelKey)));
            case ExternalTutorProvider.KindName:
                return new ExternalTutorProvider(
                    endpoint: NullIfEmpty(await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ExternalEndpointKey)),
                    model: NullIfEmpty(await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ExternalModelKey)),
                    apiKey: AiSettingsStore.Unprotect(await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ExternalKeyEncKey)));
            default:
                return new OfflineTutorProvider();
        }
    }

    /// <summary>
    /// Kayıtlı sağlayıcı tercihi app_settings'ten okunur; kayıt yoksa UI
    /// seçimine göre davranılır. Tercih 'offline' ise çevrimdışı öğretmen
    /// kullanılır.
    /// </summary>
    private async Task<string> ResolvePreferredKindAsync()
    {
        var stored = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ProviderKey);
        return stored switch
        {
            OllamaTutorProvider.KindName or ExternalTutorProvider.KindName => stored,
            OfflineTutorProvider.KindName => OfflineTutorProvider.KindName,
            _ => SelectedKind
        };
    }

    private static string? NullIfEmpty(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;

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
}
