using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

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
    private bool _suppressFilters;
    private bool _initialized;

    public EnglishHubViewModel(VocabularyService service, IDeleteConfirmation? confirmation = null)
    {
        _service = service;
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
    }

    public string Title => "İngilizce Öğrenme";
    public string Description =>
        "A1–A2 kelimeler, V1–V2–V3 düzensiz fiiller, okuma parçaları ve aralıklı tekrar çalışma modları.";

    [ObservableProperty] private string activeTab = "words";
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

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(CanInteract));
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
        if (value is not null) LoadWordIntoEditor(value);
    }
    partial void OnSelectedReadingChanged(ReadingText? value) => RefreshSelectedReading();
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
        if (!_initialized)
        {
            _initialized = true;
            if (Words.Count > 0 && SelectedWord is null)
            {
                SelectedWord = Words[0];
            }
        }
    }

    private async Task LoadWordsCoreAsync()
    {
        var list = await _service.ListVocabularyAsync(SearchText, LevelFilter, StatusFilter);
        Words.Clear();
        foreach (var item in list) Words.Add(item);
        OnPropertyChanged(nameof(IsWordsEmpty));
        OnPropertyChanged(nameof(WordCountLabel));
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
        RefreshSelectedReading();
        SelectedWord = Words.FirstOrDefault(w => w.Id == targetId);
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

        var level = SelectedReading?.Level ?? "A1";
        var saved = await _service.AddOrQueueWordAsync(
            SelectedTokenWord, ReadingWordMeaning, level,
            $"Okuma: {SelectedReading?.Title}");
        await LoadWordsCoreAsync();
        RefreshSelectedReading();
        if (saved is not null)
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
        var correct = string.Equals(
            choice.Trim(), CurrentCard.ExpectedAnswer.Trim(), StringComparison.OrdinalIgnoreCase);
        IsAnswerRevealed = true;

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
