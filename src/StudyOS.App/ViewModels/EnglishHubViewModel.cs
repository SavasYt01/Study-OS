using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;

namespace StudyOS.App.ViewModels;

public sealed partial class ReadingQuestionItemViewModel : ObservableObject
{
    public ReadingQuestionItemViewModel(ReadingQuestion question) => Question = question;

    public ReadingQuestion Question { get; }
    [ObservableProperty] private string? selectedOption;
    [ObservableProperty] private string? feedbackMessage;
    [ObservableProperty] private bool? isCorrect;

    [RelayCommand]
    private void Choose(string option)
    {
        SelectedOption = option;
        var ok = string.Equals(option, Question.CorrectOption, StringComparison.OrdinalIgnoreCase);
        IsCorrect = ok;
        FeedbackMessage = ok
            ? $"Doğru! {Question.Explanation}".Trim()
            : $"Yanlış (Doğru: {Question.CorrectOption}). {Question.Explanation}".Trim();
    }
}

public sealed partial class EnglishHubViewModel : ObservableObject
{
    private readonly VocabularyService _service;
    private readonly IDeleteConfirmation _confirmation;
    private readonly EnglishConversationService _conversation;
    private readonly EnglishSkillService? _skills;
    private readonly TtsService? _tts;
    private readonly DailyEnglishLessonService? _daily;
    private readonly EnglishListeningService? _listening;
    // Faz 19: AI koç (P19-03/04) ve yanlış kelime/diyalog durumu için isteğe
    // bağlı DB erişimi. Yoksa ilgili özellikler dürüstçe "etkin değil" der.
    private readonly EntityRepository? _entities;
    private readonly ITutorOrchestrator? _tutorInjected;
    private readonly EnglishWrongWordService? _wrongWords;
    private readonly EnglishDialogueService? _dialogue;
    private readonly StudentContextService? _studentContext;
    private ITutorOrchestrator? _tutor;
    private int _dialogueStepIndex = 1;
    private int _dialogueRounds;
    private bool _suppressFilters;
    private bool _initialized;
    private int _submittedConversationStep = -1;
    private string? _submittedConversationAnswer;
    private EnglishPracticeCard? _lastGradedCard;
    private string? _lastGradedChoice;
    private bool _suppressWordSelection;
    private long _conversationGeneration;

    public EnglishHubViewModel(
        VocabularyService service,
        IDeleteConfirmation? confirmation = null,
        EnglishConversationService? conversation = null,
        EnglishSkillService? skills = null,
        TtsService? tts = null,
        DailyEnglishLessonService? dailyLesson = null,
        EnglishListeningService? listening = null,
        EntityRepository? entities = null,
        ITutorOrchestrator? tutor = null)
    {
        _service = service;
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
        _conversation = conversation ?? new EnglishConversationService();
        _skills = skills;
        _tts = tts;
        _daily = dailyLesson;
        _listening = listening;
        _entities = entities;
        _tutorInjected = tutor;
        _wrongWords = entities is null ? null : new EnglishWrongWordService(entities);
        _dialogue = entities is null ? null : new EnglishDialogueService(entities);
        _studentContext = entities is null ? null : new StudentContextService(entities);
    }

    public string Title => "İngilizce Öğrenme";
    public string Description =>
        "A1–A2 kelimeler, V1–V2–V3 düzensiz fiiller, okuma parçaları ve aralıklı tekrar çalışma modları.";

    [ObservableProperty] private string activeTab = "daily";
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;
    public bool CanInteract => !IsBusy;

    // Kelimeler sekmesi
    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private string levelFilter = "Tümü";
    [ObservableProperty] private string statusFilter = "Tümü";
    public ObservableCollection<VocabularyEntry> Words { get; } = [];
    [ObservableProperty] private VocabularyEntry? selectedWord;

    /// <summary>Faz 7: seçili kelimeyi ve örnek cümleyi Windows yerel sesiyle okur (çevrimdışı TTS).</summary>
    [RelayCommand]
    private void SpeakWord()
    {
        if (_tts is null)
        {
            StatusMessage = "Sesli okuma bu kurulumda etkin değil.";
            return;
        }
        if (!HasSelectedWord || string.IsNullOrWhiteSpace(EditFront))
        {
            StatusMessage = "Sesli dinlemek için önce listeden bir kelime seç.";
            return;
        }
        var text = EditFront.Trim();
        if (!string.IsNullOrWhiteSpace(EditExampleEn)) text += ". " + EditExampleEn.Trim();
        var started = _tts.Speak(text);
        StatusMessage = started
            ? "Sesli okuma başlatıldı."
            : "Sesli okuma bu cihazda kullanılamıyor" + (string.IsNullOrEmpty(_tts.LastError) ? "." : ": " + _tts.LastError);
    }
    public bool IsWordsEmpty => Words.Count == 0;
    public string WordCountLabel => $"{Words.Count} kelime";

    [ObservableProperty] private long editingWordId;
    [ObservableProperty] private bool isNewWord = true;
    [ObservableProperty] private string editLevel = "A1";
    [ObservableProperty] private string editFront = "";
    [ObservableProperty] private string editBack = "";
    [ObservableProperty] private string editWordType = "noun";
    [ObservableProperty] private string editIpa = "";
    [ObservableProperty] private string editPronunciation = "";
    [ObservableProperty] private string editExampleEn = "";
    [ObservableProperty] private string editExampleTr = "";
    [ObservableProperty] private string editNotes = "";
    [ObservableProperty] private string editInterval = "1";
    [ObservableProperty] private bool editIsMastered;
    public bool HasSelectedWord => EditingWordId > 0;
    public string WordFormTitle => IsNewWord ? "Yeni kelime ekle" : $"Kelimeyi düzenle · #{EditingWordId}";

    public IReadOnlyList<string> LevelFilterOptions { get; } = ["Tümü", "A1", "A2", "B1", "B2"];
    public IReadOnlyList<string> LevelEditOptions { get; } = ["A1", "A2", "B1", "B2"];
    public IReadOnlyList<string> StatusFilterOptions { get; } = ["Tümü", "Bugün tekrar", "Açık", "Ustalaşıldı"];
    public IReadOnlyList<string> WordTypeOptions { get; } = ["noun", "verb", "adjective", "adverb", "phrase", "determiner"];

    // Düzensiz fiiller sekmesi
    [ObservableProperty] private string verbSearchText = "";
    public ObservableCollection<IrregularVerb> Verbs { get; } = [];
    [ObservableProperty] private IrregularVerb? selectedVerb;
    public string VerbCountLabel => $"{Verbs.Count} fiil";

    // Okuma sekmesi
    [ObservableProperty] private string readingLevelFilter = "Tümü";
    public ObservableCollection<ReadingText> Readings { get; } = [];
    [ObservableProperty] private ReadingText? selectedReading;
    public ObservableCollection<ReadingWordToken> ReadingTokens { get; } = [];
    public ObservableCollection<ReadingQuestionItemViewModel> ReadingQuestions { get; } = [];
    [ObservableProperty] private string selectedTokenWord = "";
    [ObservableProperty] private string selectedTokenInfo = "Metindeki bir kelimenin üzerine tıkla.";
    [ObservableProperty] private string readingWordMeaning = "";
    [ObservableProperty] private bool hasSelectedToken;

    // Çalışma & Tekrar sekmesi
    [ObservableProperty] private string selectedStudyMode = EnglishStudyModes.Flashcards;
    public IReadOnlyList<string> StudyModeOptions => EnglishStudyModes.All;
    public ObservableCollection<EnglishPracticeCard> SessionCards { get; } = [];
    [ObservableProperty] private int currentCardIndex;
    [ObservableProperty] private EnglishPracticeCard? currentCard;
    [ObservableProperty] private bool isAnswerRevealed;
    [ObservableProperty] private string writtenAnswer = "";
    [ObservableProperty] private string? practiceFeedback;
    [ObservableProperty] private bool hasPracticeSession;
    [ObservableProperty] private int sessionCompletedCount;

    public string PracticeProgressLabel => SessionCards.Count == 0
        ? "Oturum başlatılmadı"
        : $"Kart {Math.Min(CurrentCardIndex + 1, SessionCards.Count)} / {SessionCards.Count} · Tamamlanan: {SessionCompletedCount}";

    public bool HasPracticeCompletionSummary =>
        CurrentCard is null && !string.IsNullOrWhiteSpace(PracticeFeedback);

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanInteract));
        OnPropertyChanged(nameof(CanSubmitConversation));
    }
    partial void OnIsNewWordChanged(bool value) => OnPropertyChanged(nameof(WordFormTitle));
    partial void OnEditingWordIdChanged(long value)
    {
        OnPropertyChanged(nameof(HasSelectedWord));
        OnPropertyChanged(nameof(WordFormTitle));
    }
    partial void OnSearchTextChanged(string value) => TriggerWordsReload();
    partial void OnLevelFilterChanged(string value) => TriggerWordsReload();
    partial void OnStatusFilterChanged(string value) => TriggerWordsReload();
    partial void OnVerbSearchTextChanged(string value)
    {
        if (_initialized) _ = RunGuardedAsync(LoadVerbsCoreAsync, "Düzensiz fiiller yüklenemedi");
    }
    partial void OnReadingLevelFilterChanged(string value)
    {
        if (_initialized) _ = RunGuardedAsync(LoadReadingsCoreAsync, "Okuma metinleri yüklenemedi");
    }
    partial void OnSelectedWordChanged(VocabularyEntry? value)
    {
        if (_suppressWordSelection) return;
        if (value is not null) LoadWordIntoEditor(value);
    }
    partial void OnSelectedReadingChanged(ReadingText? value)
    {
        // Okuma değiştiğinde token/meaning state sıfırlansın; eski token
        // yeni reading level/title ile kaydedilmesin.
        HasSelectedToken = false;
        SelectedTokenWord = "";
        SelectedTokenInfo = "Metindeki bir kelimenin üzerine tıkla.";
        ReadingWordMeaning = "";
        RefreshSelectedReading();
    }
    partial void OnCurrentCardChanged(EnglishPracticeCard? value)
    {
        OnPropertyChanged(nameof(PracticeProgressLabel));
        OnPropertyChanged(nameof(HasPracticeCompletionSummary));
        OnPropertyChanged(nameof(HasCurrentCard));
    }

    /// <summary>Aktif kart panelinin görünürlüğü için bool sinyali; BooleanToVisibilityConverter nesne kabul etmez.</summary>
    public bool HasCurrentCard => CurrentCard is not null;
    partial void OnPracticeFeedbackChanged(string? value) =>
        OnPropertyChanged(nameof(HasPracticeCompletionSummary));
    partial void OnCurrentCardIndexChanged(int value) => OnPropertyChanged(nameof(PracticeProgressLabel));

    public Task LoadAsync() => RunGuardedAsync(LoadAllCoreAsync, "İngilizce modülü yüklenemedi");

    private void TriggerWordsReload()
    {
        if (!_initialized || _suppressFilters) return;
        _ = RunGuardedAsync(LoadWordsCoreAsync, "Kelime listesi filtrelenemedi");
    }

    private async Task LoadAllCoreAsync()
    {
        await _service.EnsureSeededAsync();
        await LoadWordsCoreAsync();
        await LoadVerbsCoreAsync();
        await LoadReadingsCoreAsync();
        await LoadWordStatsCoreAsync();
        await LoadDailyCoreAsync();
        await LoadListeningCoreAsync();
        await LoadSkillBoardCoreAsync();
        await LoadWrongWordsCoreAsync();
        await LoadDialogueStateCoreAsync();
        if (!_initialized)
        {
            _initialized = true;
            if (Words.Count > 0 && SelectedWord is null)
            {
                SelectedWord = Words[0];
            }
        }
    }

    // ---- Özet istatistikleri (gerçek veri; sahte değer yok) ----
    [ObservableProperty] private int totalWordCount;
    [ObservableProperty] private int dueTodayCount;
    [ObservableProperty] private int masteredCount;
    public string MasteryPercentLabel => TotalWordCount == 0
        ? "—"
        : $"{(int)Math.Round(MasteredCount * 100d / TotalWordCount)}%";
    public string DueTodayLabel => DueTodayCount > 0
        ? $"{DueTodayCount} kelime bugün tekrar bekliyor"
        : "Bugün tekrar bekleyen kelime yok — harika!";

    private async Task LoadWordStatsCoreAsync()
    {
        var all = await _service.ListVocabularyAsync("", "Tümü", "Tümü");
        var due = await _service.ListVocabularyAsync("", "Tümü", "Bugün tekrar");
        var mastered = await _service.ListVocabularyAsync("", "Tümü", "Ustalaşıldı");
        TotalWordCount = all.Count;
        DueTodayCount = due.Count;
        MasteredCount = mastered.Count;
        OnPropertyChanged(nameof(MasteryPercentLabel));
        OnPropertyChanged(nameof(DueTodayLabel));
    }

    // ---- Hızlı quiz (TR → EN, gerçek kelimelerden) ----
    public sealed record QuizQuestion(string Prompt, string Correct, IReadOnlyList<string> Options);

    [ObservableProperty] private ObservableCollection<QuizQuestion> quizQuestions = [];
    [ObservableProperty] private int quizIndex;
    [ObservableProperty] private int quizScore;
    [ObservableProperty] private string? selectedQuizOption;
    [ObservableProperty] private string? quizFeedback;

    public QuizQuestion? CurrentQuiz => QuizIndex >= 0 && QuizIndex < QuizQuestions.Count ? QuizQuestions[QuizIndex] : null;
    public bool QuizActive => QuizQuestions.Count > 0 && QuizIndex < QuizQuestions.Count;
    public bool QuizFinished => QuizQuestions.Count > 0 && QuizIndex >= QuizQuestions.Count;
    public bool HasQuizContent => QuizQuestions.Count > 0;
    public string QuizProgressLabel => $"Soru {Math.Min(QuizIndex + 1, QuizQuestions.Count)}/{QuizQuestions.Count}";

    partial void OnQuizIndexChanged(int value)
    {
        OnPropertyChanged(nameof(CurrentQuiz));
        OnPropertyChanged(nameof(QuizActive));
        OnPropertyChanged(nameof(QuizFinished));
        OnPropertyChanged(nameof(QuizProgressLabel));
    }

    partial void OnQuizQuestionsChanged(ObservableCollection<QuizQuestion> value)
    {
        OnPropertyChanged(nameof(CurrentQuiz));
        OnPropertyChanged(nameof(QuizActive));
        OnPropertyChanged(nameof(QuizFinished));
        OnPropertyChanged(nameof(HasQuizContent));
        OnPropertyChanged(nameof(QuizProgressLabel));
    }

    [RelayCommand]
    private void StartQuiz()
    {
        QuizFeedback = null;
        SelectedQuizOption = null;
        QuizScore = 0;
        // Yalnızca anlamı ve karşılığı dolu gerçek kelimeler kullanılır.
        var pool = Words
            .Where(w => !string.IsNullOrWhiteSpace(w.Front) && !string.IsNullOrWhiteSpace(w.Back))
            .DistinctBy(w => w.Front.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (pool.Count < 4)
        {
            QuizFeedback = "Quiz için en az 4 kelime gerekli. Önce Kelimeler sekmesinden kelime ekle.";
            QuizQuestions = [];
            QuizIndex = 0;
            return;
        }

        var picked = pool.OrderBy(_ => Random.Shared.Next()).Take(10).ToList();
        var questions = new List<QuizQuestion>();
        foreach (var word in picked)
        {
            var distractors = pool
                .Where(w => !string.Equals(w.Front, word.Front, StringComparison.OrdinalIgnoreCase))
                .OrderBy(_ => Random.Shared.Next())
                .Take(3)
                .Select(w => w.Front);
            var options = new List<string> { word.Front.Trim() };
            options.AddRange(distractors);
            // Seçenekleri karıştır, doğruyu işaretlemeden listeyi sun.
            options = options.OrderBy(_ => Random.Shared.Next()).ToList();
            questions.Add(new QuizQuestion(word.Back.Trim(), word.Front.Trim(), options));
        }
        QuizQuestions = new ObservableCollection<QuizQuestion>(questions);
        QuizIndex = 0;
    }

    [RelayCommand]
    private void AnswerQuiz(string option)
    {
        if (CurrentQuiz is not { } question || SelectedQuizOption is not null) return;
        SelectedQuizOption = option;
        if (string.Equals(option, question.Correct, StringComparison.OrdinalIgnoreCase))
        {
            QuizScore++;
            QuizFeedback = "Doğru! ✔";
        }
        else
        {
            QuizFeedback = $"Yanlış. Doğru cevap: {question.Correct}";
        }
    }

    [RelayCommand]
    private void NextQuiz()
    {
        if (!QuizActive) return;
        SelectedQuizOption = null;
        QuizFeedback = null;
        QuizIndex++;
        if (QuizFinished)
            QuizFeedback = $"Quiz bitti: {QuizScore}/{QuizQuestions.Count} doğru.";
    }

    [RelayCommand]
    private void EndQuiz()
    {
        QuizQuestions = [];
        QuizIndex = 0;
        QuizScore = 0;
        QuizFeedback = null;
        SelectedQuizOption = null;
    }

    private async Task LoadWordsCoreAsync()
    {
        var list = await _service.ListVocabularyAsync(SearchText, LevelFilter, StatusFilter);
        Words.Clear();
        foreach (var item in list) Words.Add(item);
        ReconcileWordSelection();
        OnPropertyChanged(nameof(IsWordsEmpty));
        OnPropertyChanged(nameof(WordCountLabel));
    }

    /// <summary>
    /// Filtre/reload sonrası SelectedWord ve EditingWordId'yi yeni listeyle
    /// uyumlu hale getirir; filtre dışı kalan kelime editor'de kalmaz ve
    /// eski ID ile güncelleme yapılmaz.
    /// </summary>
    private void ReconcileWordSelection()
    {
        // Words.Clear() TwoWay seçiliyi null'a çekebilir; editor hâlâ bir
        // kelime üzerindeyse (EditingWordId) SelectedWord'u yeni liste
        // örneğine geri bağla ki ListBox seçimi kaybolmasın.
        if (SelectedWord is null && EditingWordId > 0)
        {
            var restored = Words.FirstOrDefault(word => word.Id == EditingWordId);
            if (restored is not null)
            {
                _suppressWordSelection = true;
                SelectedWord = restored;
                _suppressWordSelection = false;
            }
        }

        if (SelectedWord is { } selected)
        {
            var match = Words.FirstOrDefault(word => word.Id == selected.Id);
            if (match is null)
            {
                _suppressWordSelection = true;
                SelectedWord = null;
                _suppressWordSelection = false;
            }
            else if (!ReferenceEquals(match, selected))
            {
                // Aynı kimlik; seçiliyi yeni liste örneğine bağla, editor'deki
                // devam eden düzenlemeyi ezmeden.
                _suppressWordSelection = true;
                SelectedWord = match;
                _suppressWordSelection = false;
            }
        }

        if (EditingWordId > 0 && Words.FirstOrDefault(word => word.Id == EditingWordId) is null)
        {
            NewWord();
        }
    }

    private async Task LoadVerbsCoreAsync()
    {
        var list = await _service.ListIrregularVerbsAsync(VerbSearchText);
        Verbs.Clear();
        foreach (var verb in list) Verbs.Add(verb);
        if (SelectedVerb is null && Verbs.Count > 0) SelectedVerb = Verbs[0];
        OnPropertyChanged(nameof(VerbCountLabel));
    }

    private async Task LoadReadingsCoreAsync()
    {
        var list = await _service.ListReadingTextsAsync(ReadingLevelFilter);
        Readings.Clear();
        foreach (var text in list) Readings.Add(text);
        if (Readings.Count > 0)
        {
            var match = SelectedReading is not null
                ? Readings.FirstOrDefault(r => r.Id == SelectedReading.Id)
                : null;
            SelectedReading = match ?? Readings[0];
        }
        else
        {
            SelectedReading = null;
        }
    }

    private void RefreshSelectedReading()
    {
        ReadingTokens.Clear();
        ReadingQuestions.Clear();
        if (SelectedReading is null) return;

        foreach (var token in VocabularyService.TokenizeReadingBody(SelectedReading.Body, Words))
        {
            ReadingTokens.Add(token);
        }
        foreach (var q in SelectedReading.Questions)
        {
            ReadingQuestions.Add(new ReadingQuestionItemViewModel(q));
        }
    }

    private void LoadWordIntoEditor(VocabularyEntry item)
    {
        EditingWordId = item.Id;
        IsNewWord = false;
        EditLevel = string.IsNullOrWhiteSpace(item.Level) ? "A1" : item.Level;
        EditFront = item.Front;
        EditBack = item.Back;
        EditWordType = string.IsNullOrWhiteSpace(item.WordType) ? "noun" : item.WordType;
        EditIpa = item.Ipa;
        EditPronunciation = item.Pronunciation;
        EditExampleEn = item.ExampleEn;
        EditExampleTr = item.ExampleTr;
        EditNotes = item.Notes;
        EditInterval = item.ReviewIntervalDays.ToString(CultureInfo.InvariantCulture);
        EditIsMastered = item.IsMastered;
    }

    [RelayCommand]
    private void SwitchTab(string tabKey) => ActiveTab = tabKey;

    // -------------------------------------------------- Konuşma pratiği sekmesi
    [ObservableProperty] private ConversationStep? currentConversationStep;
    [ObservableProperty] private string conversationAnswer = "";
    [ObservableProperty] private string? conversationFeedback;
    [ObservableProperty] private bool isConversationAccepted;
    [ObservableProperty] private bool hasConversationFeedback;
    /// <summary>Rol yapma diyalogunun dürüst etiketi (seviye + adım sayısı).</summary>
    public string ConversationLevelLabel =>
        $"Rol yapma · A1 seviyesi · {_conversation.Steps.Count} adım";
    /// <summary>AI öğretmen etkinse yanıt etiketi; değilse sınır metni (boşken gizli).</summary>
    [ObservableProperty] private string? conversationAiLabel;
    public int ConversationStepPosition =>
        CurrentConversationStep is null ? 0 : CurrentConversationStep.Index;
    public int ConversationStepCount => _conversation.Steps.Count;
    public bool CanSubmitConversation =>
        CanInteract && !IsConversationAccepted && !string.IsNullOrWhiteSpace(ConversationAnswer);

    partial void OnIsConversationAcceptedChanged(bool value) => OnPropertyChanged(nameof(CanSubmitConversation));
    partial void OnConversationAnswerChanged(string value) => OnPropertyChanged(nameof(CanSubmitConversation));

    /// <summary>
    /// Faz 19 (P19-04) — kalıcı diyalog ilerlemesi: kayıtlı adımdan devam eder;
    /// kayıt yoksa 1. adımdan başlar. DB yoksa her zaman 1. adım.
    /// </summary>
    private async Task LoadDialogueStateCoreAsync()
    {
        if (_dialogue is null) return;
        var state = await _dialogue.GetStateAsync();
        _dialogueStepIndex = Math.Clamp(state.StepIndex, 1, _conversation.Steps.Count);
        _dialogueRounds = state.RoundCount;
    }

    [RelayCommand]
    private void StartConversation()
    {
        // Yeni diyalog: bekleyen submit'in await devamlarını geçersiz kıl.
        _conversationGeneration++;
        var start = Math.Clamp(_dialogueStepIndex, 1, _conversation.Steps.Count);
        CurrentConversationStep = _conversation.GetStep(start);
        ConversationAnswer = "";
        ConversationFeedback = null;
        HasConversationFeedback = false;
        IsConversationAccepted = false;
        _submittedConversationStep = -1;
        _submittedConversationAnswer = null;
        ConversationAiLabel = null;
        StatusMessage = start > 1
            ? $"Diyalog {start}. adımdan devam ediyor (ilerleme kalıcı)."
            : null;
    }

    [RelayCommand]
    private async Task NextConversationStepAsync()
    {
        // Kabul edilen cevabın submit'i sürerken adım değişmesin.
        if (IsBusy) return;
        // SaveStepAsync await'ı sırasında da IsBusy kalsın: submit veya ikinci
        // "sonraki adım" isteği araya girip adım/tur yazımını izinsiz
        // sıralayamasın (out-of-order step/round yazımı).
        IsBusy = true;
        try
        {
            // Yeni adım: bekleyen submit'in feedback/kalıcı adım yazmasını önler.
            _conversationGeneration++;
            var next = _conversation.Steps.FirstOrDefault(s => s.Index == ConversationStepPosition + 1);
            if (next is null)
            {
                StatusMessage = "Diyalog tamamlandı! Yeni tur için 'Konuşmayı başlat'a bas.";
                CurrentConversationStep = null;
                if (_dialogue is not null)
                {
                    // Tur bitti: sıfırdan başlamak üzere 1. adıma dön (tur sayısı korunur).
                    _dialogueStepIndex = 1;
                    await _dialogue.SaveStepAsync(1, _dialogueRounds);
                }
                return;
            }
            CurrentConversationStep = next;
            ConversationAnswer = "";
            ConversationFeedback = null;
            HasConversationFeedback = false;
            IsConversationAccepted = false;
            _submittedConversationStep = -1;
            _submittedConversationAnswer = null;
            ConversationAiLabel = null;
            if (_dialogue is not null)
            {
                _dialogueStepIndex = next.Index;
                await _dialogue.SaveStepAsync(next.Index, _dialogueRounds);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SubmitConversationAnswerAsync()
    {
        if (CurrentConversationStep is null)
        {
            ErrorMessage = "Önce 'Konuşmayı başlat'a bas.";
            return;
        }
        if (IsBusy || IsConversationAccepted) return;
        if (ConversationStepPosition == _submittedConversationStep &&
            string.Equals(ConversationAnswer, _submittedConversationAnswer, StringComparison.Ordinal)) return;

        var step = CurrentConversationStep;
        var answer = ConversationAnswer;
        // Generation guard: await boyunca diyalog yeniden başlatılırsa eski
        // submit yeni step'e feedback/kalıcı adım yazmasın.
        var generation = _conversationGeneration;
        ErrorMessage = null;
        IsBusy = true;
        _submittedConversationStep = step.Index;
        _submittedConversationAnswer = answer;
        try
        {
            var result = _conversation.Evaluate(step.Index, answer);
            ConversationFeedback = result.Feedback;
            HasConversationFeedback = true;
            IsConversationAccepted = result.IsAcceptable;
            if (_skills is not null)
            {
                await _skills.LogAsync(EnglishSkills.Speaking, "conversation_step",
                    $"adım {step.Index}; kabul={result.IsAcceptable}");
            }
            if (!IsConversationCurrent(generation, step)) return;

            if (result.IsAcceptable)
            {
                // Kalıcı ilerleme: kabul edilen tur kaydedilir, adım değişmez
                // (adım "Sonraki adım" ile ilerler).
                if (_dialogue is not null)
                {
                    _dialogueRounds++;
                    _dialogueStepIndex = step.Index;
                    await _dialogue.SaveStepAsync(step.Index, _dialogueRounds);
                    if (!IsConversationCurrent(generation, step)) return;
                }

                // AI öğretmen etkinse rol içinde kısa bir replik eklenir;
                // değerlendirme her zaman deterministiktir, AI karara karışmaz.
                var ai = await AskCoachAsync(
                    TutorPromptBuilder.BuildRoleplayReplyPrompt(
                        step.TeacherLine, step.ExpectedPattern, answer.Trim()));
                if (!IsConversationCurrent(generation, step)) return;
                if (ai is null)
                {
                    ConversationAiLabel =
                        "AI öğretmen etkin değil; diyalog sabit A1 senaryosuyla sürer. " +
                        "Telaffuz puanı üretilmez (mikrofon/STT yok).";
                }
                else
                {
                    ConversationFeedback = ConversationFeedback + "\n" + ai.Text.Trim();
                    ConversationAiLabel = ai.ProviderLabel + " rol yapma öğretmeni (A1)";
                }
            }
        }
        catch (Exception exception)
        {
            if (IsConversationCurrent(generation, step))
            {
                _submittedConversationStep = -1;
                _submittedConversationAnswer = null;
                ErrorMessage = "Konuşma değerlendirmesi başarısız: " + exception.Message;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool IsConversationCurrent(long generation, ConversationStep step) =>
        generation == _conversationGeneration && ReferenceEquals(CurrentConversationStep, step);

    // -------------------------------------------------- Yazma kontrolü sekmesi
    [ObservableProperty] private string writingInput = "";
    [ObservableProperty] private string? writingMethodLabel;
    [ObservableProperty] private bool hasWritingReport;
    /// <summary>AI anlam değerlendirmesi (varsa) ve dürüst etiketi.</summary>
    [ObservableProperty] private string? writingAiFeedback;
    [ObservableProperty] private string? writingAiLabel;
    public bool HasWritingAi => WritingAiFeedback is not null;
    public ObservableCollection<string> WritingFindings { get; } = [];
    public ObservableCollection<string> WritingSuggestions { get; } = [];

    partial void OnWritingAiFeedbackChanged(string? value) =>
        OnPropertyChanged(nameof(HasWritingAi));

    [RelayCommand]
    private async Task CheckWritingAsync()
    {
        ErrorMessage = null;
        try
        {
            // Deterministik çekirdek her zaman çalışır; AI yalnızca ek anlamsal
            // geri bildirimdir, bulguları veya kararı değiştirmez.
            var report = WritingFeedbackService.Analyze(WritingInput);
            WritingFindings.Clear();
            WritingSuggestions.Clear();
            foreach (var finding in report.Findings)
            {
                WritingFindings.Add($"{finding.Rule}: {finding.Message}");
            }
            foreach (var suggestion in report.Suggestions)
            {
                WritingSuggestions.Add(suggestion);
            }
            WritingMethodLabel = report.MethodLabel;
            HasWritingReport = true;
            await AttachWritingCoachAsync(WritingInput);
            if (_skills is not null)
            {
                await _skills.LogAsync(EnglishSkills.Writing, "writing_check",
                    $"bulgu={report.Findings.Count}");
            }
        }
        catch (Exception exception)
        {
            ErrorMessage = "Yazma kontrolü başarısız: " + exception.Message;
        }
    }

    /// <summary>
    /// Faz 19 (P19-03) — anlam odaklı yazma geri bildirimi. AI öğretmen
    /// etkinse Türkçe gerekçeli öneri eklenir; etkin değilse sınır açıkça yazılır.
    /// </summary>
    private async Task AttachWritingCoachAsync(string text)
    {
        var ai = await AskCoachAsync(TutorPromptBuilder.BuildWritingFeedbackPrompt(text));
        if (ai is null)
        {
            WritingAiFeedback = null;
            WritingAiLabel =
                "AI anlam değerlendirmesi etkin değil; yalnızca kural tabanlı kontrol yapıldı — " +
                "anlam değerlendirilmedi.";
            return;
        }

        WritingAiFeedback = ai.Text.Trim();
        WritingAiLabel = ai.ProviderLabel + " anlam değerlendirmesi (öneri; kesin hüküm değil)";
    }

    [RelayCommand]
    private void NewWord()
    {
        SelectedWord = null;
        EditingWordId = 0;
        IsNewWord = true;
        EditLevel = "A1";
        EditFront = "";
        EditBack = "";
        EditWordType = "noun";
        EditIpa = "";
        EditPronunciation = "";
        EditExampleEn = "";
        EditExampleTr = "";
        EditNotes = "";
        EditInterval = "1";
        EditIsMastered = false;
        ErrorMessage = null;
    }

    [RelayCommand]
    private void ClearWordFilters()
    {
        _suppressFilters = true;
        try
        {
            SearchText = "";
            LevelFilter = "Tümü";
            StatusFilter = "Tümü";
        }
        finally
        {
            _suppressFilters = false;
        }
        _ = RunGuardedAsync(LoadWordsCoreAsync, "Filtre temizlenemedi");
    }

    [RelayCommand]
    private Task SaveWordAsync() => RunGuardedAsync(SaveWordCoreAsync, "Kelime kaydedilemedi");

    private async Task SaveWordCoreAsync()
    {
        if (string.IsNullOrWhiteSpace(EditFront) || string.IsNullOrWhiteSpace(EditBack))
        {
            ErrorMessage = "İngilizce kelime ve Türkçe anlamı zorunlu.";
            return;
        }
        if (!int.TryParse(EditInterval, NumberStyles.Integer, CultureInfo.InvariantCulture, out var interval) ||
            interval is < 1 or > 365)
        {
            ErrorMessage = "Tekrar aralığı 1–365 gün arasında olmalı.";
            return;
        }

        var due = SelectedWord?.NextReviewAt is { Length: > 0 } existingDue && EditingWordId > 0
            ? existingDue
            : DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        var draft = new VocabularyDraft(
            EditLevel, EditFront, EditBack, EditWordType, EditIpa, EditPronunciation,
            EditExampleEn, EditExampleTr, EditNotes, due, interval, EditIsMastered);

        long targetId;
        if (EditingWordId == 0)
        {
            targetId = await _service.CreateWordAsync(draft);
            StatusMessage = "Yeni kelime eklendi.";
        }
        else
        {
            targetId = EditingWordId;
            await _service.UpdateWordAsync(targetId, draft);
            StatusMessage = "Kelime güncellendi.";
        }

        await LoadWordsCoreAsync();
        await LoadWordStatsCoreAsync();
        RefreshSelectedReading();
        var saved = Words.FirstOrDefault(w => w.Id == targetId);
        if (saved is not null)
        {
            // Reconcile seçiliyi zaten bağladı; editor'u kaydedilen veriyle
            // açıkça yenile.
            _suppressWordSelection = true;
            SelectedWord = saved;
            _suppressWordSelection = false;
            LoadWordIntoEditor(saved);
        }
    }

    [RelayCommand]
    private Task DeleteWordAsync() => RunGuardedAsync(DeleteWordCoreAsync, "Kelime silinemedi");

    private async Task DeleteWordCoreAsync()
    {
        if (EditingWordId == 0) return;
        if (!_confirmation.Confirm("Kelimeyi sil", $"'{EditFront}' kelimesi silinecek. Devam edilsin mi?"))
        {
            return;
        }

        await _service.DeleteWordAsync(EditingWordId);
        StatusMessage = "Kelime silindi.";
        NewWord();
        await LoadWordsCoreAsync();
        await LoadWordStatsCoreAsync();
        RefreshSelectedReading();
    }

    [RelayCommand]
    private void SelectReadingToken(ReadingWordToken? token)
    {
        if (token is null || !token.IsWord) return;
        HasSelectedToken = true;
        SelectedTokenWord = token.CleanWord;

        var entry = Words.FirstOrDefault(w =>
            string.Equals(w.Front, token.CleanWord, StringComparison.OrdinalIgnoreCase));
        if (entry is not null)
        {
            ReadingWordMeaning = entry.Back;
            var pron = string.IsNullOrWhiteSpace(entry.PronunciationLine) ? "" : $" ({entry.PronunciationLine})";
            var ex = string.IsNullOrWhiteSpace(entry.ExampleEn) ? "" : $"\nÖrnek: {entry.ExampleEn} — {entry.ExampleTr}";
            SelectedTokenInfo = $"{entry.Front}{pron} → {entry.Back}{ex}";
            return;
        }

        var verb = Verbs.FirstOrDefault(v =>
            string.Equals(v.Base, token.CleanWord, StringComparison.OrdinalIgnoreCase) ||
            v.Past.Split('/').Any(p => string.Equals(p.Trim(), token.CleanWord, StringComparison.OrdinalIgnoreCase)) ||
            v.Participle.Split('/').Any(p => string.Equals(p.Trim(), token.CleanWord, StringComparison.OrdinalIgnoreCase)));
        if (verb is not null)
        {
            ReadingWordMeaning = verb.MeaningTr;
            SelectedTokenInfo = $"Düzensiz fiil: {verb.FormsLine} → {verb.MeaningTr}";
            return;
        }

        ReadingWordMeaning = "";
        SelectedTokenInfo = $"\"{token.CleanWord}\" sözlükte yok. Türkçe anlamını yazıp kelime/tekrar listene ekleyebilirsin.";
    }

    [RelayCommand]
    private Task AddTokenToVocabularyAsync() =>
        RunGuardedAsync(AddTokenToVocabularyCoreAsync, "Kelime eklenemedi");

    private async Task AddTokenToVocabularyCoreAsync()
    {
        if (string.IsNullOrWhiteSpace(SelectedTokenWord))
        {
            ErrorMessage = "Önce metinden bir kelime seç.";
            return;
        }
        if (string.IsNullOrWhiteSpace(ReadingWordMeaning))
        {
            ErrorMessage = "Listeye eklemek için kelimenin Türkçe anlamını yaz.";
            return;
        }

        // Snapshot: await boyunca okuma/token değişse de tutarlı kayıt yapılır.
        var tokenWord = SelectedTokenWord;
        var meaning = ReadingWordMeaning;
        var reading = SelectedReading;
        var level = reading?.Level ?? "A1";
        var saved = await _service.AddOrQueueWordAsync(
            tokenWord, meaning, level,
            $"Okuma: {reading?.Title}");
        await LoadWordsCoreAsync();
        RefreshSelectedReading();
        // Okuma/token değişimi sırasında await devam ediyorsa eski token'ın
        // kayıt bilgisini yeni token panel'ına yazma.
        if (saved is not null &&
            ReferenceEquals(SelectedReading, reading) &&
            string.Equals(SelectedTokenWord, tokenWord, StringComparison.Ordinal))
        {
            StatusMessage = $"'{saved.Front}' kelime listene ve bugünkü tekrar kuyruğuna eklendi.";
            SelectedTokenInfo = $"{saved.Front} → {saved.Back} (tekrar listesine eklendi)";
        }
    }

    [RelayCommand]
    private Task StartPracticeAsync() =>
        RunGuardedAsync(StartPracticeCoreAsync, "Çalışma oturumu başlatılamadı");

    [RelayCommand]
    private Task StartVerbQuizAsync()
    {
        SelectedStudyMode = EnglishStudyModes.IrregularVerbQuiz;
        ActiveTab = "practice";
        return StartPracticeAsync();
    }

    private async Task StartPracticeCoreAsync()
    {
        var cards = await _service.BuildPracticeSessionAsync(SelectedStudyMode, LevelFilter, 12);
        SessionCards.Clear();
        foreach (var card in cards) SessionCards.Add(card);
        CurrentCardIndex = 0;
        SessionCompletedCount = 0;
        CurrentCard = SessionCards.Count > 0 ? SessionCards[0] : null;
        HasPracticeSession = SessionCards.Count > 0;
        IsAnswerRevealed = false;
        WrittenAnswer = "";
        PracticeFeedback = SessionCards.Count == 0
            ? "Bu filtreye uygun çalışma kartı bulunamadı."
            : null;
    }

    [RelayCommand]
    private void RevealAnswer()
    {
        if (CurrentCard is null) return;
        IsAnswerRevealed = true;
        PracticeFeedback = $"Cevap: {CurrentCard.ExpectedAnswer}\n{CurrentCard.ExtraInfo}".Trim();
    }

    [RelayCommand]
    private Task SelectChoiceAsync(string? choice) =>
        RunGuardedAsync(() => GradeChoiceCoreAsync(choice), "Cevap değerlendirilemedi");

    private async Task GradeChoiceCoreAsync(string? choice)
    {
        if (CurrentCard is null || string.IsNullOrWhiteSpace(choice)) return;
        var normalizedChoice = choice.Trim();
        if (ReferenceEquals(CurrentCard, _lastGradedCard) &&
            string.Equals(normalizedChoice, _lastGradedChoice, StringComparison.OrdinalIgnoreCase)) return;
        _lastGradedCard = CurrentCard;
        _lastGradedChoice = normalizedChoice;
        var correct = string.Equals(
            normalizedChoice, CurrentCard.ExpectedAnswer.Trim(), StringComparison.OrdinalIgnoreCase);
        IsAnswerRevealed = true;

        // Faz 19 (P19-01): her pratik cevabı kendi becerisine yazılır —
        // fiil testi dilbilgisine, kelime kartı kelimeye sayılır; çakışma yok.
        if (_skills is not null)
        {
            var skill = SelectedStudyMode == EnglishStudyModes.IrregularVerbQuiz
                ? EnglishSkills.Grammar
                : EnglishSkills.Vocabulary;
            await _skills.LogAsync(skill, "practice_check",
                $"{(correct ? "doğru" : "yanlış")} · {CurrentCard.Mode}");
        }

        // Faz 19 (P19-05): yanlış kelimeler birikir ve tekrar planına girer;
        // doğru cevap açık yanlış kaydı kapatır.
        if (_wrongWords is not null)
        {
            if (correct)
            {
                await _wrongWords.ResolvePracticeCorrectAsync(
                    CurrentCard.FlashcardId, CurrentCard.IrregularVerbId);
            }
            else
            {
                await _wrongWords.RecordPracticeWrongAsync(
                    CurrentCard.FlashcardId, CurrentCard.IrregularVerbId);
            }
            await LoadWrongWordsCoreAsync();
        }

        if (CurrentCard.FlashcardId is long cardId)
        {
            var quality = correct ? ReviewSchedulingService.CorrectAnswerQuality : 0;
            var (interval, _, _) = await _service.RecordStudyOutcomeAsync(cardId, quality);
            await LoadWordsCoreAsync();
            PracticeFeedback = correct
                ? $"Doğru! Sonraki tekrar: {interval} gün sonra.\n{CurrentCard.ExtraInfo}"
                : $"Yanlış. Doğru cevap: {CurrentCard.ExpectedAnswer}. Tekrar 1 güne alındı.\n{CurrentCard.ExtraInfo}";
        }
        else
        {
            PracticeFeedback = correct
                ? $"Doğru! {CurrentCard.ExtraInfo}"
                : $"Yanlış. Doğru cevap: {CurrentCard.ExpectedAnswer}.\n{CurrentCard.ExtraInfo}";
        }
        SessionCompletedCount++;
        OnPropertyChanged(nameof(PracticeProgressLabel));
    }

    [RelayCommand]
    private Task SubmitWrittenAnswerAsync() =>
        RunGuardedAsync(() => GradeChoiceCoreAsync(WrittenAnswer), "Yazılı cevap değerlendirilemedi");

    [RelayCommand]
    private Task RateCardAsync(string? qualityText) =>
        RunGuardedAsync(() => RateCardCoreAsync(qualityText), "Kart derecelendirilemedi");

    private async Task RateCardCoreAsync(string? qualityText)
    {
        if (CurrentCard?.FlashcardId is not long cardId) return;
        if (!int.TryParse(qualityText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quality))
        {
            return;
        }
        var (interval, _, _) = await _service.RecordStudyOutcomeAsync(cardId, quality);
        if (_skills is not null)
        {
            await _skills.LogAsync(EnglishSkills.Vocabulary, "review_grade",
                $"kalite={Math.Clamp(quality, 0, 3)}");
        }
        if (_wrongWords is not null && quality >= ReviewSchedulingService.CorrectAnswerQuality)
        {
            await _wrongWords.ResolvePracticeCorrectAsync(cardId, null);
            await LoadWrongWordsCoreAsync();
        }
        await LoadWordsCoreAsync();
        SessionCompletedCount++;
        PracticeFeedback = $"Kaydedildi: sonraki tekrar {interval} gün sonra.";
        MoveNextCard();
    }

    [RelayCommand]
    private void NextCard() => MoveNextCard();

    private void MoveNextCard()
    {
        if (SessionCards.Count == 0) return;
        if (CurrentCardIndex + 1 < SessionCards.Count)
        {
            CurrentCardIndex++;
            CurrentCard = SessionCards[CurrentCardIndex];
            IsAnswerRevealed = false;
            WrittenAnswer = "";
            PracticeFeedback = null;
        }
        else
        {
            CurrentCard = null;
            PracticeFeedback = $"Oturum tamamlandı! {SessionCompletedCount} kart çalışıldı.";
        }
    }

    // -------------------------------------------------- Günlük ders (Faz 5)
    public ObservableCollection<DailyEnglishStep> DailySteps { get; } = [];
    public ObservableCollection<VocabularyEntry> DailyWords { get; } = [];
    [ObservableProperty] private DailyEnglishLesson? dailyLesson;
    [ObservableProperty] private ReadingText? dailyReading;
    [ObservableProperty] private string dailyProgress = "Günlük ders yüklenmedi.";
    [ObservableProperty] private string? dailyStatus;
    [ObservableProperty] private string? dailyConversationPrompt;
    [ObservableProperty] private string? dailyConversationHint;
    [ObservableProperty] private string dailyConversationAnswer = "";
    [ObservableProperty] private string? dailyConversationFeedback;
    [ObservableProperty] private string dailyWritingInput = "";
    [ObservableProperty] private string? dailyWritingFeedback;
    [ObservableProperty] private bool dailyCompleted;
    [ObservableProperty] private bool dailyVocabularyDone;
    [ObservableProperty] private bool dailyReadingDone;
    [ObservableProperty] private bool dailyConversationDone;
    [ObservableProperty] private bool dailyWritingDone;
    /// <summary>Faz 19 (P19-02) — bugünün A1 müfredat çapası (dürüst sıra etiketi).</summary>
    [ObservableProperty] private string dailyTopicLabel = "A1 müfredatı çapası yüklenmedi.";
    public bool HasDailyLesson => DailyLesson is not null;

    partial void OnDailyLessonChanged(DailyEnglishLesson? value) =>
        OnPropertyChanged(nameof(HasDailyLesson));

    [RelayCommand]
    private Task RefreshDailyLessonAsync() =>
        RunGuardedAsync(LoadDailyCoreAsync, "Günlük ders yüklenemedi");

    [RelayCommand]
    private Task CompleteDailyStepAsync(string? stepKey) =>
        RunGuardedAsync(() => CompleteDailyStepCoreAsync(stepKey), "Ders adımı tamamlanamadı");

    private async Task LoadDailyCoreAsync()
    {
        if (_daily is null)
        {
            DailyProgress = "Günlük ders bu kurulumda etkin değil.";
            return;
        }

        // Phase 5 + Faz 1.4: rota bazlı kaynak modu davranışları ayrıdır.
        // SorbilPrimary → Sorbil ana kaynak, günlük ders üretimi durur.
        // Disabled → kaynak modu devre dışı, günlük ders üretimi durur.
        // Hybrid → yerel ders üretimi devam eder; harici kayıtlar manuel birlikte izlenir.
        // StudyOSPrimary → varsayılan, değişiklik yok.
        var routeMode = await GetEnglishDailyRouteModeAsync();
        if (routeMode is not null && ExternalLearningService.SuppressesLocalDailyLesson(routeMode))
        {
            DailyLesson = null;
            DailyWords.Clear();
            DailyReading = null;
            DailyConversationPrompt = "";
            DailyConversationHint = "";
            DailyProgress = routeMode == ExternalLearningService.SorbilPrimary
                ? "Günlük ders üretimi pasif: İngilizce A1 için ana kaynak Sorbil olarak seçildi. " +
                  "Kelime tekrarı, yanlış kelime ve beceri panosu çalışmaya devam eder."
                : "Günlük ders üretimi pasif: İngilizce A1 rotası devre dışı (duraklatıldı). " +
                  "Tüm kullanıcı verileri korunur; kelime tekrarı, yanlış kelime ve beceri panosu çalışmaya devam eder. " +
                  "Rotayı Sorbil Merkezi'nden yeniden etkinleştirebilirsiniz.";
            return;
        }

        var lesson = await _daily.EnsureTodayAsync();
        RefreshDaily(lesson);
        if (routeMode == ExternalLearningService.Hybrid)
        {
            DailyProgress = $"{DailyProgress} Hibrit mod: yerel ders devam ediyor; Sorbil çalışmanızı Sorbil Merkezi'nden manuel kaydedebilirsiniz.";
        }

        DailyWords.Clear();
        foreach (var word in await _daily.GetTodayWordsAsync()) DailyWords.Add(word);
        DailyReading = await _daily.GetTodayReadingAsync();
        var prompt = _daily.GetConversationPrompt();
        DailyConversationPrompt = prompt.TeacherLine + " — " + prompt.TeacherLineTr;
        DailyConversationHint = prompt.HintTr;
    }

    /// <summary>Rota modu ayarı; kayıt yoksa/eski şema ise null (varsayılan davranış değişmez).</summary>
    private async Task<string?> GetEnglishDailyRouteModeAsync()
    {
        if (_entities is null) return null;
        try
        {
            var rows = await _entities.QueryAsync(
                "SELECT value FROM integration_settings WHERE key = 'route-mode:ingilizce-a1';");
            if (rows.Count == 0) return null;
            var mode = rows[0].Text("value");
            return ExternalLearningService.RouteModes.Contains(mode, StringComparer.Ordinal) ? mode : null;
        }
        catch
        {
            // Ayar tablosu yoksa (eski şema) günlük ders akışı etkilenmez.
            return null;
        }
    }

    private async Task CompleteDailyStepCoreAsync(string? stepKey)
    {
        if (_daily is null || DailyLesson is null || string.IsNullOrWhiteSpace(stepKey)) return;
        var updated = await _daily.CompleteStepAsync(DailyLesson, stepKey);
        RefreshDaily(updated);
        DailyStatus = stepKey switch
        {
            "vocabulary" => "Kelime tekrarı tamamlandı ve beceri kaydına yazıldı.",
            "reading" => "Okuma adımı tamamlandı.",
            _ => "Adım tamamlandı."
        };
    }

    [RelayCommand]
    private Task SubmitDailyConversationAsync() =>
        RunGuardedAsync(SubmitDailyConversationCoreAsync, "Konuşma cevabı değerlendirilemedi");

    private async Task SubmitDailyConversationCoreAsync()
    {
        if (_daily is null || DailyLesson is null) return;
        var answer = DailyConversationAnswer.Trim();
        if (answer.Length == 0)
        {
            DailyConversationFeedback = "Önce İngilizce cevabını yaz.";
            return;
        }

        var (result, lesson) = await _daily.SubmitConversationAsync(DailyLesson, answer);
        DailyConversationFeedback = result.Feedback;
        RefreshDaily(lesson);
        if (result.IsAcceptable)
        {
            DailyConversationAnswer = "";
            DailyStatus = "Konuşma adımı tamamlandı (metin tabanlı değerlendirme).";
        }
    }

    [RelayCommand]
    private Task CheckDailyWritingAsync() =>
        RunGuardedAsync(CheckDailyWritingCoreAsync, "Yazma adımı değerlendirilemedi");

    private async Task CheckDailyWritingCoreAsync()
    {
        if (_daily is null || DailyLesson is null) return;
        var text = DailyWritingInput.Trim();
        if (text.Length == 0)
        {
            DailyWritingFeedback = "Önce İngilizce cümlelerini yaz.";
            return;
        }

        var sentenceCount = text
            .Split(['.', '!', '?'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Count(part => part.Length > 0);
        if (sentenceCount < 3)
        {
            DailyWritingFeedback = $"En az 3 cümle gerekli; şu an {sentenceCount} cümle var.";
            return;
        }

        var report = WritingFeedbackService.Analyze(text);
        DailyWritingFeedback = report.Findings.Count == 0
            ? "Kural tabanlı kontrol: büyük harf/noktalama açısından bulgu yok. Anlam değerlendirilmedi."
            : "Kural tabanlı bulgular: " +
              string.Join(" · ", report.Findings.Take(3).Select(f => f.Rule + ": " + f.Message)) +
              " (anlam değerlendirilmedi)";

        var updated = await _daily.CompleteStepAsync(
            DailyLesson, "writing", report.Findings.Count == 0 ? 1 : 0.5);
        RefreshDaily(updated);
        DailyStatus = "Yazma adımı kaydedildi.";
    }

    private void RefreshDaily(DailyEnglishLesson lesson)
    {
        DailyLesson = lesson;
        DailySteps.Clear();
        foreach (var step in lesson.Steps) DailySteps.Add(step);
        DailyProgress = lesson.ProgressLabel;
        DailyTopicLabel = string.IsNullOrWhiteSpace(lesson.TopicLabel)
            ? "A1 müfredatı çapası yok."
            : lesson.TopicLabel;
        DailyCompleted = lesson.IsCompleted;
        DailyVocabularyDone = lesson.Steps.Any(s => s.Key == "vocabulary" && s.IsDone);
        DailyReadingDone = lesson.Steps.Any(s => s.Key == "reading" && s.IsDone);
        DailyConversationDone = lesson.Steps.Any(s => s.Key == "conversation" && s.IsDone);
        DailyWritingDone = lesson.Steps.Any(s => s.Key == "writing" && s.IsDone);
        if (lesson.IsCompleted)
        {
            DailyStatus = "Günlük ders tamamlandı. Tüm adımlar beceri geçmişine ve birleşik öğrenme akışına işlendi.";
        }
    }

    // -------------------------------------------------- Dinleme (Faz 6)
    public ObservableCollection<ListeningExercise> ListeningExercises { get; } = [];
    [ObservableProperty] private ListeningExercise? selectedListeningExercise;
    [ObservableProperty] private string listeningAnswer = "";
    [ObservableProperty] private string? listeningFeedback;
    [ObservableProperty] private string? listeningStatus;
    public string ListeningLimitsNotice => EnglishListeningService.LimitsNotice;

    [RelayCommand]
    private Task LoadListeningAsync() =>
        RunGuardedAsync(LoadListeningCoreAsync, "Dinleme alıştırmaları yüklenemedi");

    private async Task LoadListeningCoreAsync()
    {
        if (_listening is null)
        {
            ListeningStatus = "Dinleme alıştırmaları bu kurulumda etkin değil.";
            return;
        }

        var exercises = await _listening.GetExercisesAsync();
        ListeningExercises.Clear();
        foreach (var exercise in exercises) ListeningExercises.Add(exercise);
        SelectedListeningExercise = ListeningExercises.FirstOrDefault();
        ListeningFeedback = null;
        ListeningStatus = ListeningExercises.Count == 0
            ? "Bu seviyede dinleme cümlesi bulunamadı."
            : $"{ListeningExercises.Count} dinleme cümlesi hazır.";
    }

    [RelayCommand]
    private void SpeakListening()
    {
        if (_listening is null || SelectedListeningExercise is null)
        {
            ListeningStatus = "Önce bir dinleme cümlesi seç.";
            return;
        }
        _listening.Speak(SelectedListeningExercise, out var message);
        ListeningStatus = message;
    }

    [RelayCommand]
    private Task CheckListeningAsync() =>
        RunGuardedAsync(CheckListeningCoreAsync, "Dinleme cevabı değerlendirilemedi");

    private async Task CheckListeningCoreAsync()
    {
        if (_listening is null || SelectedListeningExercise is null) return;
        var evaluation = EnglishListeningService.Evaluate(SelectedListeningExercise, ListeningAnswer);
        ListeningFeedback = evaluation.Feedback;
        await _listening.RecordAttemptAsync(SelectedListeningExercise, ListeningAnswer, evaluation);
    }

    [RelayCommand]
    private void NextListeningExercise()
    {
        if (ListeningExercises.Count == 0) return;
        var index = SelectedListeningExercise is null
            ? -1
            : ListeningExercises.IndexOf(SelectedListeningExercise);
        SelectedListeningExercise = ListeningExercises[(index + 1) % ListeningExercises.Count];
        ListeningAnswer = "";
        ListeningFeedback = null;
    }

    // -------------------------------------------------- Beceri panosu (Faz 19, P19-01)
    /// <summary>Beceri panosu satırı; sayımlar gerçek olaylardan, boş beceri dürüst "kayıt yok".</summary>
    public sealed record SkillBoardItem(string Key, string Label, int TotalEvents, int Last7Days)
    {
        public string CountLabel => TotalEvents == 0
            ? "kayıt yok"
            : $"{TotalEvents} kayıt · son 7 gün: {Last7Days}";
    }

    public ObservableCollection<SkillBoardItem> SkillBoard { get; } = [];
    [ObservableProperty] private string skillBoardNote = "Beceri panosu yüklenmedi.";

    // -------------------------------------------------- Yanlış kelimeler (Faz 19, P19-05)
    public ObservableCollection<EnglishWrongWordItem> WrongWords { get; } = [];
    [ObservableProperty] private string wrongWordsLabel = "Yanlış kelimeler yüklenmedi.";
    [ObservableProperty] private bool hasWrongWords;

    [RelayCommand]
    private Task RefreshSkillsAsync() => RunGuardedAsync(async () =>
    {
        await LoadSkillBoardCoreAsync();
        await LoadWrongWordsCoreAsync();
    }, "Beceri panosu yenilenemedi");

    private async Task LoadSkillBoardCoreAsync()
    {
        if (_skills is null)
        {
            SkillBoardNote = "Beceri ölçümü bu kurulumda etkin değil.";
            return;
        }

        var board = await _skills.GetBoardAsync();
        SkillBoard.Clear();
        foreach (var summary in board)
        {
            SkillBoard.Add(new SkillBoardItem(
                summary.Skill, SkillLabel(summary.Skill), summary.TotalEvents, summary.Last7Days));
        }
        SkillBoardNote = "Olaylar yalnızca gerçek etkinliklerden sayılır; bir beceri diğerine uygulanmaz.";
    }

    private async Task LoadWrongWordsCoreAsync()
    {
        if (_wrongWords is null)
        {
            WrongWordsLabel = "Yanlış kelime kaydı bu kurulumda etkin değil.";
            HasWrongWords = false;
            return;
        }

        var items = await _wrongWords.ListAsync();
        WrongWords.Clear();
        foreach (var item in items)
        {
            WrongWords.Add(item);
        }
        HasWrongWords = items.Count > 0;
        WrongWordsLabel = items.Count == 0
            ? "Açık yanlış kelime kaydı yok."
            : $"{items.Count} açık yanlış kelime — yanlış kelimeler tekrar planına girer.";
    }

    private static string SkillLabel(string skill) => skill switch
    {
        EnglishSkills.Vocabulary => "Kelime",
        EnglishSkills.Grammar => "Dilbilgisi",
        EnglishSkills.Reading => "Okuma",
        EnglishSkills.Listening => "Dinleme",
        EnglishSkills.Writing => "Yazma",
        EnglishSkills.Speaking => "Konuşma",
        _ => skill
    };

    // -------------------------------------------------- AI koç (Faz 19, P19-03/04)
    private ITutorOrchestrator? GetTutor()
    {
        if (_tutorInjected is not null) return _tutorInjected;
        if (_entities is null) return null;
        _tutor ??= new TutorOrchestrator(
            _entities, new AiProviderManager(kind => AiTutorProviderFactory.CreateAsync(_entities, kind)),
            skill: new AiSkillFileService());
        return _tutor;
    }

    /// <summary>Kayıtlı sağlayıcı tercihi; offline/boş ise çevrimdışı (sahte AI yok).</summary>
    private async Task<string> ResolveCoachProviderAsync()
    {
        if (_entities is null) return OfflineTutorProvider.KindName;
        return await AiProviderPreference.ResolvePreferredKindAsync(_entities);
    }

    /// <summary>
    /// AI koç isteği (yazma geri bildirimi ve rol yapma repliği). Sağlayıcı
    /// yoksa, çevrimdışıysa veya LLM düşerse null döner — bu durumda arayüz
    /// sınırı açıkça yazar; sahte AI yanıtı üretilmez.
    /// </summary>
    private async Task<TutorResponse?> AskCoachAsync(string userMessage)
    {
        var tutor = GetTutor();
        if (tutor is null || _studentContext is null) return null;
        try
        {
            var provider = await ResolveCoachProviderAsync();
            if (provider == OfflineTutorProvider.KindName) return null;

            var response = await tutor.AskAsync(new TutorRequest(
                userMessage, TutorRequest.ModeChat, provider, await _studentContext.BuildAsync(),
                Screen: TutorRequest.ScreenEnglish));
            return response.IsRuleBased || string.IsNullOrWhiteSpace(response.Text)
                ? null
                : response;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            await _service.LogErrorAsync(exception, "english.ai_coach");
            return null;
        }
    }

    private async Task RunGuardedAsync(Func<Task> action, string context)
    {
        if (IsBusy) return;
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            ErrorMessage = context + ": " + ex.Message;
            try { await _service.LogErrorAsync(ex, "english.command"); }
            catch { }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
