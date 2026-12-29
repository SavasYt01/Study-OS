using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Katmanlı öğretmen yardımcısı. Mod 1 (çevrimdışı kural tabanlı) her zaman
/// çalışır; Groq/Gemini bulut sağlayıcıları ve onaylı Auto modu isteğe bağlıdır
/// ve kullanılamazsa çevrimdışı moda geri döner. Yanıtın hangi moddan geldiği
/// etiketle bildirilir; Offline Basic kendini LLM olarak göstermez.
///
/// Faz 18-A: öğretmen iş mantığı (oturum, bağlam, sağlayıcı, kayıt) servis
/// katmanındaki <see cref="ITutorOrchestrator"/>'a taşındı; bu sınıf yalnızca
/// UI durumu, komutlar ve kullanıcıya gösterimle ilgilenir.
/// </summary>
public sealed partial class AiTutorViewModel : ObservableObject
{
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;
    private readonly StudentContextService _studentContext;
    private readonly AiProviderManager _manager;
    private readonly TeachingSessionService _teaching;
    private readonly ITutorOrchestrator _tutor;
    private readonly StudentMemoryService _memory;
    private TeachingSessionState? _teachingState;
    private TeachingStep? _currentStep;
    private long? _sessionId;
    private CancellationTokenSource? _askCts;
    private LocalTeacherIntent _quickIntent = LocalTeacherIntent.Chat;
    private int _topicContextGeneration;
    private string? _contextTopicKey;

    public AiTutorViewModel(
        EntityRepository repository,
        EducationContentService? content = null,
        IDeleteConfirmation? confirmation = null,
        AiProviderManager? manager = null,
        ITutorOrchestrator? tutor = null,
        StudentContextService? studentContext = null,
        TeachingSessionService? teaching = null,
        StudentMemoryService? memory = null)
    {
        _repository = repository;
        _content = content ?? new EducationContentService(repository);
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
        _studentContext = studentContext ?? new StudentContextService(repository);
        _teaching = teaching ?? new TeachingSessionService(repository);
        _manager = manager ?? new AiProviderManager(CreateProviderAsync);
        _tutor = tutor ?? new TutorOrchestrator(repository, _manager, _studentContext, _content, _teaching);
        _memory = memory ?? new StudentMemoryService(repository);
        ProviderOptions = [ProviderGroq, ProviderGemini, ProviderOllama, ProviderExternal, ProviderAuto, ProviderOffline];
        TeachingDifficultyOptions = [DifficultyEasy, DifficultyStandard, DifficultyHard];
    }

    private readonly IDeleteConfirmation _confirmation;

    public ObservableCollection<string> History { get; } = [];

    [ObservableProperty] private string prompt = string.Empty;
    [ObservableProperty] private string response = "Yerel öğretmen hazır. Bir konu veya soru yaz.";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string providerStatusMessage = "Çevrimdışı kural tabanlı öğretmen hazır.";
    [ObservableProperty] private string? fallbackNotice;

    // Faz 18-G: şeffaflık — öğretmenin hangi bilgilere göre yönlendiği,
    // oturum durumu ve isteğe bağlı AI anlatım etiketi.
    [ObservableProperty] private string? contextSummary;
    [ObservableProperty] private string sessionLabel = "Yeni sohbet";
    [ObservableProperty] private string? teachingEnrichmentNotice;
    [ObservableProperty] private string memoryNoteInput = string.Empty;

    /// <summary>Faz 18-C: öğretmen hafızası (kaynaklı notlar).</summary>
    public ObservableCollection<MemoryNote> MemoryNotes { get; } = [];

    public IReadOnlyList<string> ProviderOptions { get; }
    private const string ProviderOffline = "Çevrimdışı öğretmen";
    private const string ProviderOllama = "Yerel AI (Ollama)";
    private const string ProviderExternal = "Harici sağlayıcı";
    private const string ProviderGroq = "Groq";
    private const string ProviderGemini = "Gemini";
    private const string ProviderAuto = "Otomatik (onaylı)";

    private const string DifficultyEasy = "Kolay";
    private const string DifficultyStandard = "Standart";
    private const string DifficultyHard = "Zor";

    public IReadOnlyList<string> TeachingDifficultyOptions { get; }

    /// <summary>Faz 3: rehberli ders için konu listesi (gerçek içerik kayıtları).</summary>
    public ObservableCollection<TeachingTopicOption> TeachingTopics { get; } = [];

    [ObservableProperty] private TeachingTopicOption? selectedTeachingTopic;
    [ObservableProperty] private string selectedTeachingDifficulty = DifficultyStandard;
    [ObservableProperty] private bool isTeachingActive;
    [ObservableProperty] private bool teachingExpectsAnswer;
    [ObservableProperty] private string teachingStepLabel = string.Empty;
    [ObservableProperty] private string teachingStepContent = string.Empty;
    [ObservableProperty] private string teachingProgress = string.Empty;
    [ObservableProperty] private string? teachingFeedback;
    [ObservableProperty] private string? teachingReport;
    [ObservableProperty] private string? teachingRecommendation;
    [ObservableProperty] private bool isTeachingBusy;

    public bool CanStartTeaching => !IsTeachingBusy && !IsTeachingActive && SelectedTeachingTopic is not null;
    public bool CanContinueTeaching => !IsTeachingBusy && IsTeachingActive && !TeachingExpectsAnswer;
    public bool CanStopTeaching => !IsTeachingBusy && IsTeachingActive;
    public bool CanSubmitTeachingAnswer => !IsTeachingBusy && IsTeachingActive && TeachingExpectsAnswer
                                           && !string.IsNullOrWhiteSpace(Prompt);

    partial void OnSelectedTeachingTopicChanged(TeachingTopicOption? value)
    {
        StartTeachingCommand.NotifyCanExecuteChanged();
        // Aktif derste seçili konu bağlamı belirlemez; aksi halde kullanıcı
        // elle farklı konu seçtiğinde konu bağlamı değişir: bekleyen Ask
        // yanıtı eski konuya ait olamaz, oturum sıfırlanır.
        if (_teachingState is { IsActive: true }) return;
        var key = value?.Key;
        if (!string.Equals(_contextTopicKey, key, StringComparison.Ordinal))
        {
            _contextTopicKey = key;
            _topicContextGeneration++;
            _sessionId = null;
        }
    }

    partial void OnIsTeachingBusyChanged(bool value)
    {
        StartTeachingCommand.NotifyCanExecuteChanged();
        ContinueTeachingCommand.NotifyCanExecuteChanged();
        SubmitTeachingAnswerCommand.NotifyCanExecuteChanged();
        StopTeachingCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsTeachingActiveChanged(bool value)
    {
        StartTeachingCommand.NotifyCanExecuteChanged();
        ContinueTeachingCommand.NotifyCanExecuteChanged();
        SubmitTeachingAnswerCommand.NotifyCanExecuteChanged();
        StopTeachingCommand.NotifyCanExecuteChanged();
    }

    partial void OnTeachingExpectsAnswerChanged(bool value)
    {
        ContinueTeachingCommand.NotifyCanExecuteChanged();
        SubmitTeachingAnswerCommand.NotifyCanExecuteChanged();
    }

    [ObservableProperty] private string selectedProvider = ProviderOffline;
    private bool _providerPreferenceLoaded;
    private bool _providerSelectionTouched;
    private bool _suppressProviderSelectionChange;

    /// <summary>Faz 28: Ollama kurulum rehberi yalnız "Yerel AI" seçiliyken görünür.</summary>
    public bool IsOllamaSelected => SelectedProvider == ProviderOllama;

    partial void OnSelectedProviderChanged(string value)
    {
        if (!_suppressProviderSelectionChange) _providerSelectionTouched = true;
        OnPropertyChanged(nameof(IsOllamaSelected));
    }

    private string SelectedKind => SelectedProvider switch
    {
        ProviderOllama => OllamaTutorProvider.KindName,
        ProviderExternal => ExternalTutorProvider.KindName,
        ProviderGroq => GroqTutorProvider.KindName,
        ProviderGemini => GeminiTutorProvider.KindName,
        ProviderAuto => AutoTutorProvider.KindName,
        _ => OfflineTutorProvider.KindName
    };

    public bool CanAsk => !IsBusy && !string.IsNullOrWhiteSpace(Prompt);
    public bool CanEditPrompt => !IsBusy;
    public bool CanNewChat => !IsBusy;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEditPrompt));
        OnPropertyChanged(nameof(CanNewChat));
        AskCommand.NotifyCanExecuteChanged();
        CancelAskCommand.NotifyCanExecuteChanged();
        NewChatCommand.NotifyCanExecuteChanged();
    }

    partial void OnPromptChanged(string value)
    {
        AskCommand.NotifyCanExecuteChanged();
        SubmitTeachingAnswerCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Yapılandırılmış öğrenme bağlamı; hatalı bölümler boş geçilir.</summary>
    public async Task LoadHistoryAsync(int take = 20)
    {
        if (IsBusy) return;
        // Ask ile overlap'ı önlemek için busy işaretini İLK await'dan önce koy.
        IsBusy = true;
        try
        {
            ErrorMessage = null;
            await EnsureProviderPreferenceLoadedAsync();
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
                ? $"Bağlam hazır: {context.PendingReviews} tekrar, {context.OpenTasks} açık görev, {context.UnmasteredCards} kartta henüz ustalaşmadın."
                : "Bağlam: henüz yeterli çalışma verisi yok; ilk dersini başlat.";

            // Faz 3: rehberli ders konuları gerçek içerik tablosundan yüklenir.
            if (TeachingTopics.Count == 0)
            {
                var topics = await _teaching.GetTopicsAsync();
                foreach (var teachingTopic in topics) TeachingTopics.Add(teachingTopic);
                SelectedTeachingTopic ??= TeachingTopics.FirstOrDefault();
            }

            // Faz 18-C: öğretmen hafızası görünür ve denetlenebilir olmalı.
            await LoadMemoryNotesAsync();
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

    private async Task LoadMemoryNotesAsync()
    {
        var notes = await _memory.GetAsync(take: 50);
        MemoryNotes.Clear();
        foreach (var note in notes) MemoryNotes.Add(note);
    }

    /// <summary>Kullanıcı onayıyla sohbet geçmişini temizler: koleksiyon ve ai_interactions kayıtları.</summary>
    [RelayCommand]
    private async Task ClearHistoryAsync()
    {
        if (IsBusy)
        {
            StatusOrError("Başka bir işlem devam ediyor; sohbet geçmişini sonra temizleyebilirsiniz.");
            return;
        }
        if (History.Count == 0 && Response.StartsWith("Yerel öğretmen hazır", StringComparison.Ordinal))
        {
            StatusOrError("Silinecek sohbet geçmişi yok.");
            return;
        }
        if (!_confirmation.Confirm("Sohbet geçmişi silinsin mi?", "Tüm öğretmen konuşma geçmişi veritabanından da silinecek. Bu işlem geri alınamaz."))
        {
            return;
        }

        // Silme sırasında Ask başlayamasın diye busy işaretle (race guard).
        IsBusy = true;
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
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Faz 18-D: "Yeni sohbet" — açık oturumu kapatır; sonraki soru yeni oturumda başlar.</summary>
    [RelayCommand(CanExecute = nameof(CanNewChat))]
    private async Task NewChatAsync()
    {
        if (IsBusy) return;
        ErrorMessage = null;
        try
        {
            if (_sessionId is long sessionId)
            {
                await _tutor.EndSessionAsync(sessionId);
            }
            _sessionId = null;
            Response = "Yeni sohbet başladı. Konu veya soru yazabilirsin.";
            SessionLabel = "Yeni sohbet";
            ContextSummary = null;
            StatusOrError("Yeni sohbet oturumu hazır.");
        }
        catch (Exception ex)
        {
            ErrorMessage = "Yeni sohbet başlatılamadı: " + ex.Message;
            await TryLogAsync(ex, "ai.new-chat");
        }
    }

    /// <summary>Faz 18-C: kullanıcı hafızasına kaynaklı not ekler.</summary>
    [RelayCommand(CanExecute = nameof(CanAddMemoryNote))]
    private async Task AddMemoryNoteAsync()
    {
        var text = MemoryNoteInput.Trim();
        if (text.Length == 0) return;
        ErrorMessage = null;
        try
        {
            var topicKey = ActiveTopicKey;
            await _memory.AddAsync(text, "fact", topicKey, StudentMemoryService.SourceUser);
            MemoryNoteInput = string.Empty;
            await LoadMemoryNotesAsync();
            StatusOrError("Not öğretmen hafızasına eklendi.");
        }
        catch (Exception ex)
        {
            ErrorMessage = "Not eklenemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.memory.add");
        }
    }

    public bool CanAddMemoryNote => !IsBusy && !string.IsNullOrWhiteSpace(MemoryNoteInput);

    partial void OnMemoryNoteInputChanged(string value) =>
        AddMemoryNoteCommand.NotifyCanExecuteChanged();

    /// <summary>Faz 18-C: kullanıcı onayıyla hafıza notunu siler.</summary>
    [RelayCommand]
    private async Task DeleteMemoryNoteAsync(MemoryNote? note)
    {
        if (note is null) return;
        if (!_confirmation.Confirm("Bu öğretmen notu silinsin mi?", "Not ve kaynağı hafızadan kaldırılacak."))
        {
            return;
        }

        ErrorMessage = null;
        try
        {
            await _memory.DeleteAsync(note.Id);
            await LoadMemoryNotesAsync();
            StatusOrError("Not silindi.");
        }
        catch (Exception ex)
        {
            ErrorMessage = "Not silinemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.memory.delete");
        }
    }

    private void StatusOrError(string? message) => ProviderStatusMessage = message ?? ProviderStatusMessage;

    [RelayCommand]
    private async Task CheckProviderAsync()
    {
        ErrorMessage = null;
        try
        {
            await EnsureProviderPreferenceLoadedAsync();
            var provider = await CreateProviderAsync(SelectedKind);
            var (available, message) = await provider.CheckAvailabilityAsync();
            ProviderStatusMessage = message;
            if (!available && SelectedKind != OfflineTutorProvider.KindName)
            {
                FallbackNotice = "Bu sağlayıcı şu anda kullanılamıyor; sorular çevrimdışı öğretmene yönlenir.";
            }
        }
        catch (Exception ex)
        {
            // Bozuk anahtar blob'u/Geçersiz uç nokta gibi yapısal hatalar
            // komutu çökertmesin; açık hata mesajı göstersin.
            ErrorMessage = "Sağlayıcı denetlenemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.provider-check");
        }
    }

    /// <summary>Faz 6: devam eden yapay zekâ yanıtını iptal eder.</summary>
    [RelayCommand(CanExecute = nameof(IsBusy))]
    private void CancelAsk() => _askCts?.Cancel();

    /// <summary>Faz 3: seçili konudan rehberli ders başlatır.</summary>
    [RelayCommand(CanExecute = nameof(CanStartTeaching))]
    private Task StartTeachingAsync() => StartTeachingCoreAsync(TeachingSessionService.ModeGuided);

    /// <summary>Faz 18-G: aynı konuyu tekrar modunda (hızlı tekrar) başlatır.</summary>
    [RelayCommand(CanExecute = nameof(CanStartTeaching))]
    private Task StartQuickReviewAsync() => StartTeachingCoreAsync(TeachingSessionService.ModeReview);

    private async Task StartTeachingCoreAsync(string mode)
    {
        if (SelectedTeachingTopic is not { } topic) return;
        ErrorMessage = null;
        IsTeachingBusy = true;
        try
        {
            if (_teachingState is { IsActive: true })
            {
                await _teaching.AbandonAsync(_teachingState.Id);
            }

            var (state, step) = await _teaching.StartAsync(
                topic.Key,
                mode,
                MapDifficulty(SelectedTeachingDifficulty));
            TeachingFeedback = null;
            TeachingReport = null;
            var recommended = await _teaching.GetRecommendedDifficultyAsync(topic.Key);
            TeachingRecommendation = "Bu konu için önerilen zorluk: " +
                                     TeachingSessionService.DifficultyLabel(recommended) + ".";
            ApplyStep(state, step);
            await EnrichStepAsync(state.TopicKey, step);
            History.Insert(0, (mode == TeachingSessionService.ModeReview ? "Hızlı tekrar başladı: " : "Ders başladı: ") +
                              $"{state.TopicTitle} · {state.TotalSteps} adım");
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ders başlatılamadı: " + ex.Message;
            await TryLogAsync(ex, "ai.teaching.start");
        }
        finally
        {
            IsTeachingBusy = false;
        }
    }

    /// <summary>
    /// Faz 18-E: anlatım adımlarını (kavram/örnek/kural/özet) kullanılabilir
    /// LLM ile zenginleştirir. Sağlayıcı yoksa/düşerse deterministik adım
    /// metni korunur ve sahte "AI anlatımı" gösterilmez.
    /// </summary>
    private async Task EnrichStepAsync(string topicKey, TeachingStep step)
    {
        TeachingEnrichmentNotice = null;
        try
        {
            var preferred = await ResolvePreferredKindAsync();
            if (preferred == OfflineTutorProvider.KindName) return;

            var enrichment = await _tutor.EnrichStepAsync(topicKey, step, preferred);
            if (enrichment is null) return;

            TeachingStepContent = enrichment.Text;
            TeachingEnrichmentNotice =
                (enrichment.ProviderKind == OllamaTutorProvider.KindName ? "[Yerel AI anlatımı]" : "[Harici AI anlatımı]") +
                " · Öğretmen anlatımı; adımın deterministik metni yerine gösteriliyor.";
        }
        catch (OperationCanceledException)
        {
            // İptal edildi; deterministik metin kalır.
        }
        catch (Exception ex)
        {
            await TryLogAsync(ex, "ai.teaching.enrich");
        }
    }

    /// <summary>Faz 3: cevap beklemeyen adımı ilerletir.</summary>
    [RelayCommand(CanExecute = nameof(CanContinueTeaching))]
    private async Task ContinueTeachingAsync()
    {
        if (_teachingState is not { IsActive: true } state || TeachingExpectsAnswer) return;
        ErrorMessage = null;
        IsTeachingBusy = true;
        try
        {
            var result = await _teaching.AdvanceAsync(state.Id);
            TeachingFeedback = result.Feedback;
            ApplyStep(result.State, result.NextStep);
            if (result.NextStep is { } nextStep)
            {
                await EnrichStepAsync(result.State.TopicKey, nextStep);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ders ilerletilemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.teaching.advance");
        }
        finally
        {
            IsTeachingBusy = false;
        }
    }

    /// <summary>Faz 3: öğrenci cevabını değerlendirir ve dersi ilerletir.</summary>
    [RelayCommand(CanExecute = nameof(CanSubmitTeachingAnswer))]
    private async Task SubmitTeachingAnswerAsync()
    {
        if (_teachingState is not { IsActive: true } state) return;
        var answer = Prompt.Trim();
        if (answer.Length == 0)
        {
            ErrorMessage = "Önce cevabını yaz.";
            return;
        }

        ErrorMessage = null;
        IsTeachingBusy = true;
        try
        {
            // Deterministik değerlendirme + kanıt kaydı (değişmez çekirdek).
            var result = await _teaching.SubmitAnswerAsync(state.Id, answer);
            var feedback = result.Feedback;

            // Faz 18-E: serbest cevap için açıklayıcı AI koçluğu. Kesin karar
            // zaten verildi; koçluk yalnızca "neden / doğru yaklaşım / sonraki
            // adım" ekler, kayıt ve mastery etkilemez. Quiz yoluna hiç girilmez.
            if (_currentStep is { ExpectsAnswer: true } step &&
                step.Kind == TeachingContextBuilder.KindExercise)
            {
                var preferred = await ResolvePreferredKindAsync();
                var evaluation = new TeachingEvaluation(
                    result.IsCorrect,
                    result.IsCorrect is null ? null : result.IsCorrect.Value ? 1 : 0,
                    result.Feedback,
                    result.Misconception);
                var review = await _tutor.ReviewAnswerAsync(
                    state.TopicKey, step, answer, evaluation, preferred, CancellationToken.None);
                if (review is not null)
                {
                    feedback += "\n\n[AI koçluğu · " + (review.ProviderKind == OllamaTutorProvider.KindName
                        ? "yerel model"
                        : "harici model") + "] " + review.Explanation;
                    if (!string.IsNullOrWhiteSpace(review.FollowUp))
                    {
                        feedback += "\nTakip sorusu: " + review.FollowUp;
                    }
                }
            }

            TeachingFeedback = feedback;
            Prompt = string.Empty;
            History.Insert(0, $"Sen: {answer}\nÖğretmen: {feedback}");
            ApplyStep(result.State, result.NextStep);
            if (result.NextStep is { } nextStep)
            {
                await EnrichStepAsync(result.State.TopicKey, nextStep);
            }
            if (result.State.IsCompleted)
            {
                TeachingReport = result.State.Report;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Cevap değerlendirilemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.teaching.answer");
        }
        finally
        {
            IsTeachingBusy = false;
        }
    }

    /// <summary>Faz 3: açık dersi kullanıcı isteğiyle kapatır ve raporu gösterir.</summary>
    [RelayCommand(CanExecute = nameof(CanStopTeaching))]
    private async Task StopTeachingAsync()
    {
        if (_teachingState is not { IsActive: true } state) return;
        ErrorMessage = null;
        IsTeachingBusy = true;
        try
        {
            var stopped = await _teaching.AbandonAsync(state.Id);
            _teachingState = stopped;
            // Ders kapatıldığında aktif bağlam konusu değişir (ders konusu →
            // seçili konu); bekleyen Ask yanıtı eski konuya ait olamaz.
            if (!string.Equals(state.TopicKey, SelectedTeachingTopic?.Key, StringComparison.Ordinal))
            {
                _topicContextGeneration++;
                _sessionId = null;
            }
            TeachingReport = stopped.Report;
            TeachingFeedback = "Ders durduruldu.";
            TeachingStepLabel = "Ders durduruldu";
            TeachingStepContent = string.Empty;
            TeachingExpectsAnswer = false;
            IsTeachingActive = false;
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ders durdurulamadı: " + ex.Message;
            await TryLogAsync(ex, "ai.teaching.stop");
        }
        finally
        {
            IsTeachingBusy = false;
        }
    }

    private async Task RefreshMiniQuizSessionAsync(string? topicKey)
    {
        if (string.IsNullOrWhiteSpace(topicKey)) return;
        try
        {
            var state = await _teaching.GetActiveSessionAsync(topicKey);
            if (state is null) return;
            var step = await _teaching.GetCurrentStepAsync(state);
            ApplyStep(state, step);
        }
        catch (Exception ex)
        {
            await TryLogAsync(ex, "ai.mini_quiz.refresh");
        }
    }

    private void ApplyStep(TeachingSessionState state, TeachingStep? step)
    {
        var previousContextTopic = _teachingState is { IsActive: true } previous
            ? previous.TopicKey
            : SelectedTeachingTopic?.Key;
        _teachingState = state;
        _currentStep = step;
        var newContextTopic = state.IsActive ? state.TopicKey : SelectedTeachingTopic?.Key;
        if (!string.Equals(previousContextTopic, newContextTopic, StringComparison.Ordinal))
        {
            // Aktif bağlam konusu değişti: bekleyen Ask yanıtı eski konuya ait
            // olamaz; generation'ı büyüt ve oturumu sıfırla.
            _topicContextGeneration++;
            _sessionId = null;
        }
        IsTeachingActive = state.IsActive;
        TeachingEnrichmentNotice = null;
        TeachingProgress = state.TotalSteps == 0
            ? string.Empty
            : $"Adım {state.DisplayStep}/{state.TotalSteps}";
        if (step is null)
        {
            TeachingStepLabel = state.IsCompleted ? "Ders tamamlandı" : "Adım yok";
            TeachingStepContent = string.Empty;
            TeachingExpectsAnswer = false;
            return;
        }

        TeachingStepLabel = step.KindLabel;
        TeachingStepContent = string.IsNullOrWhiteSpace(step.TeacherContent)
            ? step.Prompt
            : step.TeacherContent + "\n\n" + step.Prompt;
        TeachingExpectsAnswer = step.ExpectsAnswer;
    }

    /// <summary>
    /// Ders ekranından gelen konu bağlamını, öğretmen oturumu başlatmadan ayarlar.
    /// Bu yöntem yalnızca salt okunur UI bağlamını günceller; sağlayıcı veya
    /// harici veri aktarımı yapmaz.
    /// </summary>
    public async Task SetTopicContextAsync(string topicKey, string? topicTitle = null)
    {
        if (string.IsNullOrWhiteSpace(topicKey)) return;

        try
        {
            ErrorMessage = null;
            // Konu değişikliğini ve generation yakalamasını await'dan ÖNCE
            // senkron yap: aksi halde EndSessionAsync pending iken paralel
            // konu değişimi newer generation'ı capture edip eski konuyu
            // yeniden populate edebilir. Aynı konuysa oturum korunur
            // ("aynı konuysa hiçbir şey yapmaz").
            var oldSessionId = BeginTopicContextChange(topicKey, force: false);
            var generation = _topicContextGeneration;
            if (oldSessionId is long endingSessionId)
            {
                await EndSessionQuietlyAsync(endingSessionId);
                if (generation != _topicContextGeneration) return;
            }

            // Ders değiştikçe en güncel konu kazanır. Geçmiş yüklemesi bu salt
            // okunur bağlam güncellemesini engellememeli; aksi halde AI isteği
            // sürerken ders bağlamı sessizce eski konuya bağlı kalır.
            if (TeachingTopics.Count == 0)
            {
                var topics = await _teaching.GetTopicsAsync();
                if (generation != _topicContextGeneration) return;
                foreach (var teachingTopic in topics) TeachingTopics.Add(teachingTopic);
            }

            var detail = await _content.GetTopicAsync(topicKey);
            if (generation != _topicContextGeneration) return;

            var topic = TeachingTopics.FirstOrDefault(item => item.Key == topicKey);
            if (topic is not null) SelectedTeachingTopic = topic;
            ContextSummary = detail is null
                ? $"Ders bağlamı: {topicTitle ?? topicKey}"
                : $"Ders bağlamı: {detail.Title} · {detail.Summary}";
            SessionLabel = detail is null ? "Ders bağlamlı sohbet" : $"Ders: {detail.Title}";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ders bağlamı yüklenemedi: " + ex.Message;
            await TryLogAsync(ex, "ai.topic-context");
        }
    }

    /// <summary>
    /// Konu bağlamı değişimini senkron uygular: generation'ı büyütür, açık
    /// oturum kimliğini sıfırlar ve kapatılacak eski oturum kimliğini döner.
    /// Dönen null, oturum kapatılması gerekmediği anlamına gelir.
    /// <paramref name="force"/> true olduğunda konu aynı kalsa bile (null→null
    /// dahil) oturum kapatılır ve bekleyen istekler geçersiz kılınır; aksi
    /// halde erken dönüş açık oturumu ve generation invalidation'ı atlar.
    /// Generation'ın await'dan ÖNCE yakalanabilmesi için bu metod senkron
    /// çalışmalıdır.
    /// </summary>
    private long? BeginTopicContextChange(string? topicKey, bool force)
    {
        var normalized = string.IsNullOrWhiteSpace(topicKey) ? null : topicKey;
        var changed = !string.Equals(_contextTopicKey, normalized, StringComparison.Ordinal);
        if (!changed && (!force || _sessionId is null)) return null;

        _contextTopicKey = normalized;
        _topicContextGeneration++;
        var oldSessionId = _sessionId;
        _sessionId = null;
        return oldSessionId;
    }

    /// <summary>Açık sohbet oturumunu sessizce kapatır; hata UI'ı bozmaz.</summary>
    private async Task EndSessionQuietlyAsync(long sessionId)
    {
        try
        {
            await _tutor.EndSessionAsync(sessionId);
        }
        catch
        {
            // Oturum veritabanında açık kalabilir; orkestratör konu+mod
            // eşleşmesini kontrol ettiği için yine de yeni oturum açar.
        }
    }

    /// <summary>
    /// Ders seçimi kaldırıldığında öğretmen konu bağlamını temizler: seçili
    /// öğretim konusu, bağlam özeti ve açık oturum sıfırlanır; bekleyen Ask
    /// yanıtının eski konuya yazması generation ile engellenir. Null→null
    /// geçişte bile açık oturum kapatılır; EndSessionAsync await'ı sırasında
    /// yeni bir konu seçildiyse clear o seçimi silmesin diye generation
    /// kontrolü yapılır.
    /// </summary>
    public async Task ClearTopicContextAsync()
    {
        var oldSessionId = BeginTopicContextChange(null, force: true);
        var generation = _topicContextGeneration;
        if (oldSessionId is long endingSessionId)
        {
            await EndSessionQuietlyAsync(endingSessionId);
            // Bu arada yeni bir konu bağlamı set edildiyse clear onu silmesin.
            if (generation != _topicContextGeneration) return;
        }

        SelectedTeachingTopic = null;
        ContextSummary = null;
        SessionLabel = "Yeni sohbet";
    }

    /// <summary>Hızlı öğretmen istekleri için promptu hazırlar ve mevcut Ask akışını kullanır.</summary>
    [RelayCommand]
    public async Task QuickAskAsync(string? text)
    {
        if (IsBusy || string.IsNullOrWhiteSpace(text)) return;
        var intent = ParseQuickIntent(text);
        if (intent == LocalTeacherIntent.EvaluateAnswer && CanSubmitTeachingAnswer)
        {
            // Kullanıcının yazdığı cevap Prompt'tadır; hızlı buton metnini üzerine yazmayız.
            await SubmitTeachingAnswerAsync();
            return;
        }

        _quickIntent = intent;
        Prompt = intent == LocalTeacherIntent.Chat ? text.Trim() : DefaultQuickPrompt(intent);
        try
        {
            await AskAsync();
        }
        finally
        {
            _quickIntent = LocalTeacherIntent.Chat;
        }
    }

    private static LocalTeacherIntent ParseQuickIntent(string? text)
    {
        var value = (text ?? string.Empty).ToLower(new CultureInfo("tr-TR")).Trim();
        if (value.Contains("değerlendir") || value.Contains("degerlendir") || value == "evaluate")
            return LocalTeacherIntent.EvaluateAnswer;
        // "Yanlışımı açıkla" aktif ders/mini sınavda cevabın değerlendirilmesini ister.
        if (value.Contains("yanlışımı") || value.Contains("yanlisimi"))
            return LocalTeacherIntent.EvaluateAnswer;
        if (value.Contains("örnek") || value.Contains("ornek") || value == "example")
            return LocalTeacherIntent.ShowExample;
        if ((value.Contains("mini") && (value.Contains("sınav") || value.Contains("sinav") || value.Contains("test"))) ||
            value is "quiz" or "mini")
            return LocalTeacherIntent.CreateMiniQuiz;
        // "basitleştirerek anlat" ibaresi "anlat" içerdiği için ExplainTopic'ten
        // önce değerlendirilmeli.
        if (value.Contains("basitleştir") || value.Contains("basitlestir"))
            return LocalTeacherIntent.SimplifyTopic;
        if (value.Contains("alıştırma") || value.Contains("alistirma"))
            return LocalTeacherIntent.CreateExercise;
        if ((value.Contains("konu") && value.Contains("anlat")) || value == "explain")
            return LocalTeacherIntent.ExplainTopic;
        return LocalTeacherIntent.Chat;
    }

    private static string DefaultQuickPrompt(LocalTeacherIntent intent) => intent switch
    {
        LocalTeacherIntent.ExplainTopic => "Bu konuyu bana adım adım anlat.",
        LocalTeacherIntent.ShowExample => "Bu konuya bir örnek göster.",
        LocalTeacherIntent.CreateMiniQuiz => "Bu konu için bana mini sınav hazırla.",
        LocalTeacherIntent.EvaluateAnswer => "Cevabımı değerlendir ve hatanın nedenini açıkla.",
        LocalTeacherIntent.SimplifyTopic => "Bu konuyu basitleştirerek anlat.",
        LocalTeacherIntent.CreateExercise => "Bu konu için alıştırma oluştur.",
        _ => string.Empty
    };

    /// <summary>Aktif ders varsa onun konusu; yoksa seçili konu (bağlam için).</summary>
    private string? ActiveTopicKey =>
        _teachingState is { IsActive: true } active ? active.TopicKey : SelectedTeachingTopic?.Key;

    private static string MapDifficulty(string label) => label switch
    {
        DifficultyEasy => "easy",
        DifficultyHard => "hard",
        _ => "standard"
    };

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
        var requestTopicKey = ActiveTopicKey;
        var requestSessionId = _sessionId;
        var requestStep = _currentStep;
        var requestContextGeneration = _topicContextGeneration;
        try
        {
            // Faz 6: kaynak arama niyeti — YouTube araması AI zincirine bağlanır.
            // Anahtar yoksa/kota dolduysa FallbackNotice ile normal AI yanıtına devam edilir.
            string? searchNotice = null;
            if (IsVideoSearchRequest(question))
            {
                if (await TryAnswerWithVideoSearchAsync(question, askToken, requestContextGeneration))
                {
                    return;
                }
                if (requestContextGeneration == _topicContextGeneration) searchNotice = FallbackNotice;
            }

            // Faz 18-A/D: bağlam, oturum, sağlayıcı seçimi, fallback ve
            // kalıcı kayıt orkestratörde; burada yalnızca UI'a yansıtılır.
            var context = await _studentContext.BuildAsync();
            var preferredKind = await ResolvePreferredKindAsync();
            var request = new TutorRequest(
                question,
                TutorRequest.ModeChat,
                preferredKind,
                context,
                TopicKey: requestTopicKey,
                SessionId: requestSessionId,
                ActiveStep: requestStep,
                Intent: _quickIntent,
                TeachingSessionId: _teachingState?.Id);
            var answer = await _tutor.AskAsync(request, askToken);

            // Konu bağlamı isteğin ortasında değiştiyse (ders ekranından konu
            // değişimi, ders başlatma/durdurma vb.) bu yanıt eski konuya
            // aittir: yeni konu UI'sına ve history'e yazılmaz.
            if (requestContextGeneration != _topicContextGeneration) return;

            _sessionId = answer.SessionId;

            var label = answer.ProviderLabel;
            if (answer.FallbackReason is not null)
            {
                // Fallback reason yalnızca çevrimdışı fallback'te "çevrimdışı
                // öğretmen yanıtladı" diye yorumlanır; bulut sağlayıcının
                // başarılı yanıtı (retry/ikincil sağlayıcı) böyle etiketlenmez.
                FallbackNotice = answer.IsRuleBased
                    ? $"Seçili sağlayıcı kullanılamadı, çevrimdışı öğretmen yanıtladı: {answer.FallbackReason}"
                    : $"Yanıt {label} sağlayıcıdan geldi. Not: {answer.FallbackReason}";
            }
            else
            {
                // Faz 6: kaynak arama bildirimi, sağlayıcı yanıtının üstüne korunur.
                FallbackNotice = searchNotice;
            }

            var shown = answer.Text;
            if (!string.IsNullOrWhiteSpace(answer.FollowUp))
            {
                shown += "\n\nTakip sorusu: " + answer.FollowUp;
            }

            Response = shown;
            ContextSummary = answer.ContextSummary;
            SessionLabel = _sessionId is null ? "Yeni sohbet" : "Sohbet oturumu · " + label;
            History.Insert(0, $"Sen: {question}\nÖğretmen {label}: {shown}");
            if (string.Equals(Prompt, question, StringComparison.Ordinal)) Prompt = string.Empty;
            if (_quickIntent == LocalTeacherIntent.CreateMiniQuiz)
            {
                await RefreshMiniQuizSessionAsync(requestTopicKey);
            }
        }
        catch (OperationCanceledException)
        {
            // Faz 6: kullanıcı yanıtı durdurdu; hata değil, açık durum mesajı.
            ErrorMessage = null;
            ProviderStatusMessage = "Yanıt iptal edildi; istediğin zaman yeniden sorabilirsin.";
        }
        catch (Exception ex)
        {
            if (requestContextGeneration == _topicContextGeneration)
            {
                ErrorMessage = "Yanıt üretilemedi: " + ex.Message;
            }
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
    private async Task<bool> TryAnswerWithVideoSearchAsync(string question, CancellationToken token, int contextGeneration)
    {
        var apiKey = await AiSettingsStore.GetYouTubeApiKeyAsync(_repository);
        var outcome = await new YouTubeService().SearchAsync(question, apiKey, token);
        if (!outcome.Succeeded)
        {
            if (contextGeneration == _topicContextGeneration) FallbackNotice = outcome.ErrorMessage;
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
        // Konu bağlamı arama sırasında değişmişse veritabanı kaydı kalır ama
        // yeni konu UI'sına/history'e yazılmaz.
        if (contextGeneration != _topicContextGeneration) return true;
        Response = answer;
        History.Insert(0, "Sen: " + question + "\n\u00D6\u011Fretmen [Kaynak]: " + answer);
        Prompt = string.Empty;
        return true;
    }

    private async Task<IAiTutorProvider> CreateProviderAsync(string kind) =>
        await AiTutorProviderFactory.CreateAsync(_repository, kind);

    /// <summary>
    /// Kayıtlı sağlayıcı tercihi ilk yüklemede UI seçimine aktarılır;
    /// sonraki istekler güncel açılır menü seçimiyle aynı sağlayıcıyı kullanır.
    /// </summary>
    private async Task<string> ResolvePreferredKindAsync()
    {
        await EnsureProviderPreferenceLoadedAsync();
        return SelectedKind;
    }

    private async Task EnsureProviderPreferenceLoadedAsync()
    {
        if (_providerPreferenceLoaded) return;
        _providerPreferenceLoaded = true;
        var kind = await AiProviderPreference.ResolvePreferredKindAsync(_repository);
        if (_providerSelectionTouched) return;

        _suppressProviderSelectionChange = true;
        try
        {
            SelectedProvider = kind switch
            {
                OllamaTutorProvider.KindName => ProviderOllama,
                ExternalTutorProvider.KindName => ProviderExternal,
                GroqTutorProvider.KindName => ProviderGroq,
                GeminiTutorProvider.KindName => ProviderGemini,
                AutoTutorProvider.KindName => ProviderAuto,
                _ => ProviderOffline
            };
        }
        finally
        {
            _suppressProviderSelectionChange = false;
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
}
