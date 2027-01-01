using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;

namespace StudyOS.App.ViewModels;

/// <summary>Bir cevap başladığında geçerli olan değişmez öğrenme bağlamı.</summary>
public sealed record LearningEvidenceContext(string TopicKey, long? SessionId, long Generation);

/// <summary>Mini test seçeneği; yanıt sonrası seçenek düzeyinde geri bildirim taşır.</summary>
public sealed partial class QuizChoiceViewModel(string letter, string text) : ObservableObject
{
    public string Letter { get; } = letter;
    public string Text { get; } = text;

    [ObservableProperty] private bool isCorrect;
    [ObservableProperty] private bool isSelected;
    [ObservableProperty] private bool isWrongSelection;
    [ObservableProperty] private string stateLabel = "";
    [ObservableProperty] private string feedback = "";

    public bool HasFeedback => !string.IsNullOrWhiteSpace(Feedback);

    partial void OnFeedbackChanged(string value) => OnPropertyChanged(nameof(HasFeedback));
}

public sealed partial class QuizQuestionViewModel(
    EducationContentService service, Func<Task> onAnswered, string levelLabel = "Belirtilmedi") : ObservableObject
{
    private readonly EducationContentService _service = service;
    private readonly Func<Task> _onAnswered = onAnswered;
    private readonly Func<QuizResult, Task>? _onQuizResult;
    private readonly Func<LearningEvidenceContext>? _evidenceContextProvider;
    private readonly Func<QuizResult, LearningEvidenceContext, Task>? _onQuizResultWithContext;
    private readonly DateTime _questionShownAt = DateTime.MinValue;

    public QuizQuestionItem Question { get; } = null!;

    public IReadOnlyList<QuizChoiceViewModel> Choices { get; } = [];

    public string LevelLabel { get; } = levelLabel;

    public IReadOnlyList<string> ErrorReasons => ReviewSchedulingService.ErrorReasons;

    [ObservableProperty] private QuizChoiceViewModel? selectedChoice;
    [ObservableProperty] private string feedback = "";
    [ObservableProperty] private bool feedbackIsError;
    [ObservableProperty] private bool isAnswered;
    [ObservableProperty] private bool isCorrect;
    [ObservableProperty] private bool showReasonPicker;
    [ObservableProperty] private string selectedErrorReason = "Bilinmiyor";
    [ObservableProperty] private string reasonFeedback = "";
    [ObservableProperty] private bool isBusy;

    public bool CanCheckQuiz => !IsBusy && SelectedChoice is not null && !IsAnswered;
    public bool CanSaveReason => !IsBusy && ShowReasonPicker;

    partial void OnSelectedChoiceChanged(QuizChoiceViewModel? value) => CheckQuizCommand.NotifyCanExecuteChanged();
    partial void OnIsAnsweredChanged(bool value) => CheckQuizCommand.NotifyCanExecuteChanged();
    partial void OnShowReasonPickerChanged(bool value) => SaveReasonCommand.NotifyCanExecuteChanged();
    partial void OnIsBusyChanged(bool value)
    {
        CheckQuizCommand.NotifyCanExecuteChanged();
        SaveReasonCommand.NotifyCanExecuteChanged();
    }

    public QuizQuestionViewModel(QuizQuestionItem question, EducationContentService service, Func<Task> onAnswered)
        : this(question, service, onAnswered, "Belirtilmedi")
    {
    }

    public QuizQuestionViewModel(
        QuizQuestionItem question, EducationContentService service, Func<Task> onAnswered, string levelLabel,
        Func<QuizResult, Task>? onQuizResult = null,
        Func<LearningEvidenceContext>? evidenceContextProvider = null,
        Func<QuizResult, LearningEvidenceContext, Task>? onQuizResultWithContext = null)
        : this(service, onAnswered, levelLabel)
    {
        Question = question;
        _questionShownAt = DateTime.Now;
        _onQuizResult = onQuizResult;
        _evidenceContextProvider = evidenceContextProvider;
        _onQuizResultWithContext = onQuizResultWithContext;
        Choices =
        [
            new("A", question.OptionA),
            new("B", question.OptionB),
            new("C", question.OptionC),
            new("D", question.OptionD)
        ];
    }

    [RelayCommand(CanExecute = nameof(CanCheckQuiz))]
    private async Task CheckQuizAsync()
    {
        if (IsBusy) return;
        if (SelectedChoice is not { } chosenChoice || IsAnswered)
        {
            FeedbackIsError = true;
            Feedback = "Önce bir seçenek işaretleyin.";
            return;
        }

        // Seçili seçenek await öncesinde snapshot'lanır; feedback sonrası
        // SelectedChoice tekrar okunmaz (kullanıcı seçim değiştirse de).
        IsBusy = true;
        try
        {
            // Cevap servisi await edilirken kullanıcı başka konu açabilir;
            // kanıt bağlamını cevabın başlangıcında sabitle.
            var evidenceContext = _evidenceContextProvider?.Invoke();
            var durationSeconds = (int)Math.Clamp(
                (DateTime.Now - _questionShownAt).TotalSeconds, 1, 7200);
            var result = await _service.AnswerQuizAsync(Question.Id, chosenChoice.Letter, durationSeconds);
            IsAnswered = true;
            IsCorrect = result.IsCorrect;
            ShowReasonPicker = result.RequiresReason;
            FeedbackIsError = !result.IsCorrect;
            Feedback = result.IsCorrect
                ? $"Doğru. {result.Explanation}"
                : $"Yanlış. Doğru seçenek {result.CorrectOption}. {result.Explanation} Hata nedenini seçerek kaydı tamamla.";
            ApplyChoiceFeedback(result, chosenChoice);
            if (_onQuizResultWithContext is not null && evidenceContext is not null)
            {
                await _onQuizResultWithContext(result, evidenceContext);
            }
            else if (_onQuizResult is not null)
            {
                await _onQuizResult(result);
            }

            await _onAnswered();
        }
        catch (Exception ex)
        {
            FeedbackIsError = true;
            Feedback = "Yanıt kaydedilemedi: " + ex.Message;
            await _service.LogErrorAsync(ex, "quiz.answer");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyChoiceFeedback(QuizResult result, QuizChoiceViewModel? chosenChoice)
    {
        // chosenChoice await öncesi snapshot'tır; SelectedChoice tekrar okunmaz.
        var chosen = chosenChoice?.Letter ?? "";
        foreach (var choice in Choices)
        {
            choice.IsCorrect = string.Equals(choice.Letter, result.CorrectOption, StringComparison.OrdinalIgnoreCase);
            choice.IsSelected = string.Equals(choice.Letter, chosen, StringComparison.OrdinalIgnoreCase);
            choice.IsWrongSelection = choice.IsSelected && !result.IsCorrect;

            if (choice.IsCorrect)
            {
                choice.StateLabel = choice.IsSelected ? "✓ Doğru • senin seçimin" : "✓ Doğru cevap";
                choice.Feedback = Question.GetOptionExplanation(choice.Letter) ??
                    (string.IsNullOrWhiteSpace(result.Explanation) ? "Doğru cevap." : result.Explanation);
            }
            else if (choice.IsWrongSelection)
            {
                choice.StateLabel = "✗ Senin seçimin";
                var correctChoice = Choices.FirstOrDefault(c =>
                    string.Equals(c.Letter, result.CorrectOption, StringComparison.OrdinalIgnoreCase));
                choice.Feedback = Services.Learning.TeachingFeedbackService.BuildQuizWrongFeedback(
                    chosen, chosenChoice?.Text, result.CorrectOption, correctChoice?.Text,
                    result.Explanation, result.ChosenOptionExplanation);
            }
            else
            {
                choice.StateLabel = "";
                // Onaylanan şık açıklamaları yanıt sonrasında diğer yanlış şıklarda da görünür.
                choice.Feedback = Question.GetOptionExplanation(choice.Letter) ?? "";
            }
        }
    }

    [RelayCommand(CanExecute = nameof(CanSaveReason))]
    private async Task SaveReasonAsync()
    {
        if (IsBusy || !ShowReasonPicker) return;
        // Hata nedeni await öncesinde snapshot'lanır; await sonrası yeniden okunmaz.
        var reason = SelectedErrorReason;
        IsBusy = true;
        try
        {
            await _service.RecordWrongAnswerReasonAsync(Question.Id, reason);
            ShowReasonPicker = false;
            ReasonFeedback = $"Hata nedeni kaydedildi: {reason}. Tekrar listesinde görünecek.";
            await _onAnswered();
        }
        catch (Exception ex)
        {
            ReasonFeedback = "Hata nedeni kaydedilemedi: " + ex.Message;
            await _service.LogErrorAsync(ex, "quiz.reason");
        }
        finally
        {
            IsBusy = false;
        }
    }
}

/// <summary>Pano erişimini test edilebilir kılan küçük soyutlama.</summary>
public interface IClipboardWriter
{
    void SetText(string text);
}

public sealed class WpfClipboardWriter : IClipboardWriter
{
    public void SetText(string text) => Clipboard.SetText(text);
}

public sealed partial class ExerciseViewModel(
    LessonExerciseItem exercise, IClipboardWriter? clipboard = null,
    Func<bool, Task>? onEvaluated = null,
    Func<LessonExerciseItem, int, Task<string>>? coach = null) : ObservableObject
{
    private readonly IClipboardWriter _clipboard = clipboard ?? new WpfClipboardWriter();
    private readonly Func<bool, Task>? _onEvaluated = onEvaluated;
    private readonly Func<LessonExerciseItem, int, Task<string>>? _coach = coach;
    private int coachRevealLevel;

    public LessonExerciseItem Exercise { get; } = exercise;

    [ObservableProperty] private bool isAnswerVisible;
    [ObservableProperty] private bool isHintVisible;
    [ObservableProperty] private bool isSolved = exercise.IsSolved;
    [ObservableProperty] private string copyFeedback = "";
    [ObservableProperty] private bool copyFeedbackIsError;
    [ObservableProperty] private string userAnswer = "";
    [ObservableProperty] private string? answerStateLabel;
    [ObservableProperty] private bool answerStateIsError;
    // Faz 21 (P21-03): adım adım çözüm koçu — ilk istekte çözüm açılmaz.
    [ObservableProperty] private string coachMessage = "";
    [ObservableProperty] private bool isCoachBusy;
    private int wrongAttemptCount;

    public bool HasHint => !string.IsNullOrWhiteSpace(Exercise.Hint);
    public bool HasSolution => !string.IsNullOrWhiteSpace(Exercise.Answer) || !string.IsNullOrWhiteSpace(Exercise.Solution);

    public bool HasCoachMessage => !string.IsNullOrWhiteSpace(CoachMessage);

    partial void OnCoachMessageChanged(string value) => OnPropertyChanged(nameof(HasCoachMessage));

    [RelayCommand]
    private void ToggleAnswer() => IsAnswerVisible = !IsAnswerVisible;

    /// <summary>Kademeli ipucu (Faz 1): önce konu ipucu, sonra cevap. Çözüm en son adım.</summary>
    [RelayCommand]
    private void ToggleHint()
    {
        if (!HasHint) return;
        IsHintVisible = !IsHintVisible;
    }

    /// <summary>
    /// Yazılan cevabı değerlendirir (AnswerEvaluationService, auto tip: sayısal
    /// tolerans + metin normalizasyonu). Cevabı görünmez yapmaz — öğrenci doğru
    /// gerekçeyi görür; kanıt kaydı LearningHubViewModel'de yapılır.
    /// </summary>
    [RelayCommand]
    private async Task CheckAnswerAsync()
    {
        if (string.IsNullOrWhiteSpace(UserAnswer))
        {
            AnswerStateIsError = true;
            AnswerStateLabel = "Önce bir cevap yaz.";
            return;
        }

        try
        {
            var verdict = Services.Learning.AnswerEvaluationService.Evaluate(
                Exercise.Answer, UserAnswer, "auto");
            AnswerStateIsError = verdict != Services.Learning.AnswerVerdict.Correct;
            if (verdict == Services.Learning.AnswerVerdict.Correct)
            {
                wrongAttemptCount = 0;
                AnswerStateLabel = "Doğru! Bu alıştırmada kavramı doğru uyguladın.";
            }
            else
            {
                // Faz 2: kademeli, deterministik yanlış geri bildirimi (TeachingFeedbackService).
                wrongAttemptCount++;
                AnswerStateLabel = Services.Learning.TeachingFeedbackService.BuildExerciseWrongFeedback(
                    Exercise.Answer, UserAnswer, wrongAttemptCount);
                if (wrongAttemptCount >= 2 && HasHint)
                {
                    // İkinci yanlışta ipucu kendiliğinden açılır (progressive disclosure).
                    IsHintVisible = true;
                }
            }
            if (verdict == Services.Learning.AnswerVerdict.Correct && _onEvaluated is not null)
            {
                await _onEvaluated(true);
            }
            else if (verdict == Services.Learning.AnswerVerdict.Wrong && _onEvaluated is not null)
            {
                // Yanlış da kanıttır; mastery modeli bunu hesaba katar.
                await _onEvaluated(false);
            }
        }
        catch (InvalidOperationException)
        {
            // Beklenen cevap boşsa değerlendirme reddedilir — sahte kesinlik yok.
            AnswerStateIsError = true;
            AnswerStateLabel = "Bu alıştırmanın kayıtlı cevabı boş; otomatik değerlendirilemedi. Çözümü kendin karşılaştır.";
        }
    }

    /// <summary>
    /// Faz 21 (P21-03) — adım adım çözüm koçu. İlk istekte çözümün hiçbir
    /// adımı açılmaz, yalnızca ilk ara adım istenir; sonraki isteklerde birer
    /// adım açılır. LLM varsa yalnızca sıradaki adım ipucu eklenir (çözüm
    /// baştan verilmez); servis null dönerse deterministik mesaj kalır.
    /// </summary>
    [RelayCommand]
    private async Task RequestCoachAsync()
    {
        if (IsCoachBusy) return;
        if (_coach is null)
        {
            CoachMessage = "Çözüm koçu bu görünümde kullanılamıyor.";
            return;
        }

        IsCoachBusy = true;
        try
        {
            coachRevealLevel++;
            CoachMessage = await _coach(Exercise, coachRevealLevel);
        }
        catch (Exception exception)
        {
            CoachMessage = "Çözüm koçu üretilemedi: " + exception.Message;
        }
        finally
        {
            IsCoachBusy = false;
        }
    }

    [RelayCommand]
    private void CopyCode()
    {
        var text = string.IsNullOrWhiteSpace(Exercise.Solution)
            ? Exercise.Answer
            : Exercise.Answer + Environment.NewLine + Exercise.Solution;
        try
        {
            _clipboard.SetText(text);
            CopyFeedbackIsError = false;
            CopyFeedback = "Çözüm panoya kopyalandı.";
        }
        catch (Exception exception)
        {
            CopyFeedbackIsError = true;
            CopyFeedback = "Panoya kopyalanamadı: " + exception.Message;
        }
    }
}

public sealed partial class DueReviewViewModel(EducationContentService service, Func<Task> onChanged) : ObservableObject
{
    public LearningReviewItem Item { get; } = null!;

    public IReadOnlyList<OptionChoice> Choices { get; private set; } = [];

    [ObservableProperty] private string feedback = "";
    [ObservableProperty] private bool feedbackIsError;
    [ObservableProperty] private bool showRatings;
    [ObservableProperty] private bool canAnswerQuestion;
    [ObservableProperty] private bool hasChoiceLoadError;
    [ObservableProperty] private bool isDone;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isAnswerRevealed;

    public string ChoiceLoadMessage =>
        "Bu tekrar kaydının dört seçeneği bulunamadı; yanıt düğmeleri gösterilmiyor. " +
        "Aşağıdaki değerlendirmeyle tekrarı tamamlayabilirsiniz.";

    public bool CanAnswer => !IsBusy && CanAnswerQuestion && !IsDone;
    public bool CanRate => !IsBusy && ShowRatings && !IsDone && (!HasAnswer || IsAnswerRevealed);
    public bool CanRevealAnswer => !IsBusy && !IsDone && HasAnswer && !IsAnswerRevealed;
    public bool HasAnswer => !string.IsNullOrWhiteSpace(Item.Answer);

    partial void OnCanAnswerQuestionChanged(bool value)
    {
        AnswerCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CanAnswer));
    }
    partial void OnShowRatingsChanged(bool value)
    {
        RateCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CanRate));
    }
    partial void OnIsAnswerRevealedChanged(bool value)
    {
        RevealAnswerCommand.NotifyCanExecuteChanged();
        RateCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CanRate));
        OnPropertyChanged(nameof(CanRevealAnswer));
    }
    partial void OnIsDoneChanged(bool value)
    {
        AnswerCommand.NotifyCanExecuteChanged();
        RateCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CanAnswer));
        OnPropertyChanged(nameof(CanRate));
    }
    partial void OnIsBusyChanged(bool value)
    {
        RevealAnswerCommand.NotifyCanExecuteChanged();
        AnswerCommand.NotifyCanExecuteChanged();
        RateCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CanAnswer));
        OnPropertyChanged(nameof(CanRate));
        OnPropertyChanged(nameof(CanRevealAnswer));
    }

    public DueReviewViewModel(LearningReviewItem item, EducationContentService service, Func<Task> onChanged)
        : this(service, onChanged)
    {
        Item = item;
        // Seçenekler doğrulanmadan yanıt düğmeleri açılmaz; yalnızca derecelendirme
        // yolu, soruya bağlı olmayan kayıtlar için başlangıçta kullanılabilir.
        CanAnswerQuestion = false;
        ShowRatings = !item.HasQuestion || item.IsMastered;
    }

    /// <summary>Seçenek metinleri veritabanındaki gerçek sorudan yüklenir.</summary>
    public async Task InitializeAsync()
    {
        if (!Item.QuestionId.HasValue)
        {
            CanAnswerQuestion = false;
            HasChoiceLoadError = false;
            ShowRatings = !HasAnswer;
            return;
        }

        try
        {
            // Boş metinli satırlar gerçek seçenek sayılmaz; aksi halde dört boş
            // yanıt düğmesi görünürdü.
            var loaded = await service.GetQuestionChoicesAsync(Item.QuestionId.Value);
            Choices = loaded.Where(choice => !string.IsNullOrWhiteSpace(choice.Text)).ToList();
            OnPropertyChanged(nameof(Choices));
        }
        catch (Exception ex)
        {
            FeedbackIsError = true;
            Feedback = "Soru seçenekleri yüklenemedi: " + ex.Message;
            await service.LogErrorAsync(ex, "review.choices");
        }

        var hasFourChoices = Choices.Count == 4;
        HasChoiceLoadError = !hasFourChoices;
        CanAnswerQuestion = Item.QuestionId.HasValue && hasFourChoices && !Item.IsMastered;
        ShowRatings = !CanAnswerQuestion;
        if (HasChoiceLoadError)
        {
            FeedbackIsError = true;
            Feedback = ChoiceLoadMessage;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRevealAnswer))]
    private void RevealAnswer()
    {
        if (IsBusy || IsDone || !HasAnswer) return;
        IsAnswerRevealed = true;
        ShowRatings = true;
    }

    [RelayCommand(CanExecute = nameof(CanAnswer))]
    private async Task AnswerAsync(string letter)
    {
        if (IsBusy || IsDone || !CanAnswerQuestion) return;
        IsBusy = true;
        try
        {
            var result = await service.RetryReviewQuestionAsync(Item.ItemKey, letter);
            FeedbackIsError = !result.IsCorrect;
            Feedback = result.IsCorrect
                ? "Doğru. Açık hata kapandı; artık konu öğrenildi olarak işaretlenebilir."
                : "Yanlış. " + Services.Learning.TeachingFeedbackService.BuildQuizWrongFeedback(
                    letter,
                    Choices.FirstOrDefault(choice => choice.Letter == letter)?.Text,
                    result.CorrectOption,
                    Choices.FirstOrDefault(choice => choice.Letter == result.CorrectOption)?.Text,
                    result.Explanation,
                    result.ChosenOptionExplanation);
            if (result.IsCorrect)
            {
                IsDone = true;
                await onChanged();
            }
        }
        catch (Exception ex)
        {
            FeedbackIsError = true;
            Feedback = "Yanıt kaydedilemedi: " + ex.Message;
            await service.LogErrorAsync(ex, "review.answer");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRate))]
    private async Task RateAsync(string qualityText)
    {
        if (IsBusy || IsDone) return;
        if (!int.TryParse(qualityText, out var quality))
        {
            FeedbackIsError = true;
            Feedback = "Geçersiz tekrar değerlendirmesi.";
            return;
        }

        IsBusy = true;
        try
        {
            var interval = await service.RateReviewAsync(Item.ItemKey, quality);
            FeedbackIsError = false;
            Feedback = interval <= 0
                ? "Kaydedildi. Kayıt tekrar listesinden kapandı."
                : $"Kaydedildi. Sonraki tekrar {interval} gün sonra.";
            IsDone = true;
            await onChanged();
        }
        catch (Exception ex)
        {
            FeedbackIsError = true;
            Feedback = "Tekrar kaydedilemedi: " + ex.Message;
            await service.LogErrorAsync(ex, "review.rate");
        }
        finally
        {
            IsBusy = false;
        }
    }
}

/// <summary>
/// Faz 21 (P21-02) — ölçme sorusu kartı. Seçenekler gerçek quiz sorusundan gelir;
/// yanıt PlacementService üzerinden deterministik değerlendirilir. Sorusu olmayan
/// veya kapsam dışı konularda yalnız dürüst durum notu gösterilir.
/// </summary>
public sealed partial class PlacementQuestionViewModel(
    PlacementItem item, PlacementService service, EducationContentService content, Func<Task> onAnswered)
    : ObservableObject
{
    public PlacementItem Item { get; } = item;

    public string TopicTitle => Item.TopicTitle;

    public string Prompt => Item.Question?.Prompt ?? "";

    public string Note => Item.Note;

    public string StateLabel => Item.StateLabel;

    public bool IsAnswerable => Item.IsAnswerable;

    public IReadOnlyList<QuizChoiceViewModel> Choices { get; } = BuildChoices(item);

    [ObservableProperty] private QuizChoiceViewModel? selectedChoice;
    [ObservableProperty] private bool isAnswered;
    [ObservableProperty] private bool isCorrect;
    [ObservableProperty] private string feedback = "";
    [ObservableProperty] private bool feedbackIsError;
    [ObservableProperty] private bool isBusy;

    public bool CanSubmit => IsAnswerable && !IsBusy && !IsAnswered && SelectedChoice is not null;

    partial void OnSelectedChoiceChanged(QuizChoiceViewModel? value) => SubmitCommand.NotifyCanExecuteChanged();
    partial void OnIsAnsweredChanged(bool value) => SubmitCommand.NotifyCanExecuteChanged();
    partial void OnIsBusyChanged(bool value) => SubmitCommand.NotifyCanExecuteChanged();

    private static IReadOnlyList<QuizChoiceViewModel> BuildChoices(PlacementItem item) =>
        item.Question is null
            ? []
            :
            [
                new("A", item.Question.OptionA),
                new("B", item.Question.OptionB),
                new("C", item.Question.OptionC),
                new("D", item.Question.OptionD)
            ];

    /// <summary>Ölçme cevabı: doğru → konu learned (rota değişir); yanlış → tekrar akışı.</summary>
    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private async Task SubmitAsync()
    {
        if (IsBusy || IsAnswered || Item.Question is null || SelectedChoice is not { } chosenChoice) return;
        // Seçili seçenek await öncesinde snapshot'lanır; feedback sonrası
        // SelectedChoice tekrar okunmaz.
        IsBusy = true;
        try
        {
            var result = await service.AnswerAsync(Item.TopicKey, Item.Question.Id, chosenChoice.Letter);
            IsAnswered = true;
            IsCorrect = result.IsCorrect;
            FeedbackIsError = !result.IsCorrect;
            Feedback = result.Message;
            ApplyChoiceFeedback(result, chosenChoice);
            await onAnswered();
        }
        catch (Exception ex)
        {
            FeedbackIsError = true;
            Feedback = "Ölçme kaydedilemedi: " + ex.Message;
            await content.LogErrorAsync(ex, "placement.answer");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyChoiceFeedback(PlacementAnswerResult result, QuizChoiceViewModel? chosenChoice)
    {
        // chosenChoice await öncesi snapshot'tır; SelectedChoice tekrar okunmaz.
        var chosen = chosenChoice?.Letter ?? "";
        var correctChoice = Choices.FirstOrDefault(choice =>
            string.Equals(choice.Letter, result.CorrectOption, StringComparison.OrdinalIgnoreCase));
        foreach (var choice in Choices)
        {
            choice.IsCorrect = string.Equals(choice.Letter, result.CorrectOption, StringComparison.OrdinalIgnoreCase);
            choice.IsSelected = string.Equals(choice.Letter, chosen, StringComparison.OrdinalIgnoreCase);
            choice.IsWrongSelection = choice.IsSelected && !result.IsCorrect;
            choice.StateLabel = choice.IsCorrect
                ? choice.IsSelected ? "✓ Doğru • senin seçimin" : "✓ Doğru cevap"
                : choice.IsWrongSelection ? "✗ Senin seçimin" : "";
            choice.Feedback = choice.IsCorrect
                ? Item.Question?.GetOptionExplanation(choice.Letter) ??
                  (string.IsNullOrWhiteSpace(result.Explanation) ? "Doğru cevap." : result.Explanation)
                : choice.IsWrongSelection
                    ? Services.Learning.TeachingFeedbackService.BuildQuizWrongFeedback(
                        chosen, chosenChoice?.Text, result.CorrectOption, correctChoice?.Text,
                        result.Explanation, result.ChosenOptionExplanation)
                    : Item.Question?.GetOptionExplanation(choice.Letter) ?? "";
        }
    }
}

public sealed partial class LearningHubViewModel : ObservableObject
{
    private static readonly string[] StepKeys =
    [
        "intro", "concept", "explanation", "example", "mistakes",
        "practice", "quiz", "result", "status", "review"
    ];

    private readonly EducationContentService _service;
    private readonly EntityRepository? _entities;
    private readonly LessonSessionService? _lessonSessions;
    private readonly RecommendationService? _recommendations;
    private readonly LearningHistoryService? _history;
    // Faz 21 (P21-01): önkoşul çözümleyici — öneri ve rozetler buradan gelir.
    private readonly PrerequisiteService? _prerequisites;
    // Faz 21 (P21-02): ölçme-first başlangıç seviyesi — deterministik placement.
    private readonly PlacementService? _placement;
    // Faz 21 (P21-03): adım adım çözüm koçu — deterministik çekirdek + isteğe bağlı LLM ipucu.
    private readonly SolutionCoachService _solutionCoach = new();
    private ITutorOrchestrator? _tutor;
    private long? _activeLearningSessionId;
    private readonly HashSet<string> _visitedSteps = new(StringComparer.Ordinal);
    private long _generation;
    // Busy sırasında ListBox'tan gelen konu seçimi yutulmasın diye bekletilir.
    private TopicListItem? _pendingTopicSelection;
    // Liste yenilenirken ItemsSource değişimi TwoWay seçiliyi geçici olarak
    // null'a çekebilir; bu geçici değişimleri bastırmak için kullanılır.
    private bool _suppressTopicSelection;

    public LearningHubViewModel(
        EducationContentService service,
        EntityRepository? entities = null,
        LearningHistoryService? history = null,
        LessonSessionService? lessonSessions = null,
        RecommendationService? recommendations = null)
    {
        _service = service;
        _entities = entities;
        if (entities is not null)
        {
            _lessonSessions = lessonSessions ?? new LessonSessionService(entities);
            _recommendations = recommendations ?? new RecommendationService(entities);
            _history = history ?? new LearningHistoryService(entities);
            _prerequisites = new PrerequisiteService(entities);
            _placement = new PlacementService(entities, service);
        }
    }

    [ObservableProperty] private IReadOnlyList<ContentTrackItem> tracks = [];
    [ObservableProperty] private ContentTrackItem? selectedTrack;
    [ObservableProperty] private IReadOnlyList<TopicListItem> topics = [];
    [ObservableProperty] private TopicListItem? selectedTopic;
    [ObservableProperty] private TopicDetail? detail;
    [ObservableProperty] private IReadOnlyList<QuizQuestionViewModel> quizQuestions = [];
    [ObservableProperty] private IReadOnlyList<ExerciseViewModel> exercises = [];
    [ObservableProperty] private IReadOnlyList<ReviewHistoryItem> reviewHistory = [];
    [ObservableProperty] private IReadOnlyList<DueReviewViewModel> dueReviews = [];
    [ObservableProperty] private IReadOnlyList<LinkedPersonalTopic> linkedPersonalTopics = [];
    [ObservableProperty] private IReadOnlyList<LearningSessionStep> sessionSteps = [];
    [ObservableProperty] private string currentStepKey = "intro";
    [ObservableProperty] private string stepProgressLabel = "Adım 1/10";
    [ObservableProperty] private string learningStateLabel = "Başlanmadı";
    [ObservableProperty] private string learningStateDescription = LearningProgressPolicy.Description(LearningStage.NotStarted);
    // Faz 3: kanıt tabanlı mastery (LessonSessionService.ComputeMasteryAsync).
    [ObservableProperty] private string masteryLabel = "";
    [ObservableProperty] private string masteryReason = "";
    // Faz 4: rota tipine göre öğretim stratejisi (SubjectStrategyCatalog).
    [ObservableProperty] private string subjectStrategyLabel = "";
    [ObservableProperty] private string subjectIntroGuidance = "";
    [ObservableProperty] private string subjectPracticeGuidance = "";
    [ObservableProperty] private string practiceSummary = "Alıştırma: 0/0 çözüldü";
    [ObservableProperty] private string quizSummary = "Mini test: 0/0 yanıtlandı • 0 doğru";
    [ObservableProperty] private string sessionNextAction = LearningProgressPolicy.NextAction(LearningStage.NotStarted);
    [ObservableProperty] private int dueCount;
    [ObservableProperty] private string reviewButtonLabel = "Tekrar listesi (0)";
    [ObservableProperty] private string note = "";
    [ObservableProperty] private string statusMessage = "Bir konu seçerek başlayın.";
    // Faz 21 (P21-01): seçili konunun önkoşul uyarısı (boşsa banner gizlenir).
    [ObservableProperty] private string prerequisiteWarning = "";
    // Faz 21 (P21-02): ölçme-first başlangıç seviyesi paneli.
    [ObservableProperty] private IReadOnlyList<PlacementQuestionViewModel> placementQuestions = [];
    [ObservableProperty] private string placementSummaryLabel = "";
    [ObservableProperty] private bool showReviewPanel;
    [ObservableProperty] private bool isBusy;

    public bool CanInteract => !IsBusy;

    public bool HasPlacementQuestions => PlacementQuestions.Count > 0;

    partial void OnPlacementQuestionsChanged(IReadOnlyList<PlacementQuestionViewModel> value) =>
        OnPropertyChanged(nameof(HasPlacementQuestions));

    public LearningSessionStep? CurrentStep =>
        SessionSteps.FirstOrDefault(step => step.IsCurrent);

    private string? StoredStepTitle => Detail?.StepContents
        .FirstOrDefault(step => step.StepKey == CurrentStepKey && !string.IsNullOrWhiteSpace(step.Title))?.Title;

    private string? StoredStepContent => Detail?.StepContents
        .FirstOrDefault(step => step.StepKey == CurrentStepKey && !string.IsNullOrWhiteSpace(step.Content))?.Content;

    public string CurrentStepContentTitle => StoredStepTitle ?? (CurrentStepKey switch
    {
        "concept" => "Temel kavramlar",
        "explanation" => "Konu anlatımı",
        "example" => "Örnekler ve uygulama",
        "mistakes" => "Sık yapılan hatalar",
        "practice" => "Alıştırma",
        "quiz" => "Mini test",
        "result" => "Oturum sonucu",
        "status" => "Durum ve not",
        "review" => "Sonraki tekrar",
        _ => "Konuya giriş"
    });

    public string CurrentStepContent
    {
        get
        {
            var fallback = CurrentStepKey switch
            {
                "concept" => JoinText(Detail?.Summary, Detail?.Objectives, Detail?.Prerequisites),
                "explanation" => JoinText(Detail?.Explanation, Detail?.Rules),
                "example" => JoinText(Detail?.Examples, Detail?.Exercise),
                "mistakes" => JoinText(Detail?.CommonMistakes, Detail?.Rules),
                "practice" => JoinText(Detail?.Exercise, Detail?.Summary),
                "quiz" => QuizSummary,
                "result" => JoinText(LearningStateLabel, PracticeSummary, QuizSummary),
                "status" => "Konu durumunu gerçek ilerleme kayıtlarına işle ve kişisel notunu buradan kaydet.",
                "review" => Detail?.Progress.NextReviewLabel ?? "Tekrar takvimi henüz oluşturulmadı.",
                _ => JoinText(Detail?.Summary, Detail?.Objectives)
            };
            var stored = StoredStepContent;
            if (string.IsNullOrWhiteSpace(stored)) return fallback;

            // Sonuç, durum ve tekrar adımları dinamik ilerleme verisini korur;
            // katalog metni yalnızca ek yönerge olarak eklenir.
            return CurrentStepKey is "result" or "status" or "review"
                ? JoinText(stored, fallback)
                : stored;
        }
    }

    private static string JoinText(params string?[] parts) => string.Join(
        Environment.NewLine + Environment.NewLine,
        parts.Where(part => !string.IsNullOrWhiteSpace(part)));

    /// <summary>
    /// Adım içeriğinin bloklara ayrılmış hâli: paragraf, madde listesi ve
    /// örnek alanları arayüzde ayrı biçimlerde sunulur (LessonView).
    /// </summary>
    public IReadOnlyList<LessonContentBlock> CurrentStepBlocks =>
        LessonContentBlock.Parse(CurrentStepContent);

    public bool CanGoNext
    {
        get
        {
            var index = IndexOfCurrentStep();
            return index >= 0 && index < SessionSteps.Count - 1;
        }
    }

    public bool CanGoPrevious => IndexOfCurrentStep() > 0;

    public bool HasLinkedPersonalTopics => LinkedPersonalTopics.Count > 0;

    public int QuizAnsweredCount => QuizQuestions.Count(question => question.IsAnswered);

    public int QuizCorrectCount => QuizQuestions.Count(question => question.IsAnswered && question.IsCorrect);

    partial void OnSelectedTopicChanged(TopicListItem? value)
    {
        // Liste yenilenirken ItemsSource değişiminin geçici null/yeniden bağlama
        // bildirimleri bastırılır (LoadTopicsAsync).
        if (_suppressTopicSelection) return;
        // ListBox seçimi doğrudan SelectedTopic'i günceller; aynı konu için
        // zaten yüklü detay varsa tekrar yükleme yapılmaz.
        if (value is null)
        {
            // Seçim tamamen kalktı: eski konunun detayı, mini test soruları,
            // alıştırmaları ve adımları ekranda kalmasın.
            ClearTopicContent();
            return;
        }
        if (Detail?.Key == value.Key) return;
        if (IsBusy)
        {
            // Busy sırasında seçim yok sayılmasın; güncel komut bitince
            // seçim uygulanır (RunGuardedAsync finally).
            _pendingTopicSelection = value;
            return;
        }
        SelectTopicCommand.Execute(value);
    }

    /// <summary>Konu seçimi kalktığında detayı ve çocuklarını (quiz/egzersiz/adım) temizler.</summary>
    private void ClearTopicContent()
    {
        Detail = null;
        QuizQuestions = [];
        Exercises = [];
        Note = "";
        LinkedPersonalTopics = [];
        _activeLearningSessionId = null;
        RebuildSessionSteps();
        RefreshPrerequisiteWarning();
    }

    partial void OnCurrentStepKeyChanged(string value)
    {
        OnPropertyChanged(nameof(CurrentStep));
        OnPropertyChanged(nameof(CanGoNext));
        OnPropertyChanged(nameof(CanGoPrevious));
        OnPropertyChanged(nameof(CurrentStepContentTitle));
        OnPropertyChanged(nameof(CurrentStepContent));
        OnPropertyChanged(nameof(CurrentStepBlocks));
        ShowReviewPanel = value == "review";
    }

    partial void OnDetailChanged(TopicDetail? value)
    {
        OnPropertyChanged(nameof(CurrentStepContentTitle));
        OnPropertyChanged(nameof(CurrentStepContent));
        OnPropertyChanged(nameof(CurrentStepBlocks));
    }

    // Özet alanları canlı güncellenir (quiz yanıtı/alıştırma); "quiz" ve
    // "result" adımlarının içeriği de bunlarla tazelensin.
    partial void OnQuizSummaryChanged(string value)
    {
        OnPropertyChanged(nameof(CurrentStepContent));
        OnPropertyChanged(nameof(CurrentStepBlocks));
    }

    partial void OnPracticeSummaryChanged(string value)
    {
        OnPropertyChanged(nameof(CurrentStepContent));
        OnPropertyChanged(nameof(CurrentStepBlocks));
    }

    partial void OnLearningStateLabelChanged(string value)
    {
        OnPropertyChanged(nameof(CurrentStepContent));
        OnPropertyChanged(nameof(CurrentStepBlocks));
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanInteract));
        SelectTrackCommand.NotifyCanExecuteChanged();
        SelectTopicCommand.NotifyCanExecuteChanged();
        SetStatusCommand.NotifyCanExecuteChanged();
        SaveNoteCommand.NotifyCanExecuteChanged();
        ToggleExerciseSolvedCommand.NotifyCanExecuteChanged();
        ToggleFavoriteCommand.NotifyCanExecuteChanged();
        OpenResourceCommand.NotifyCanExecuteChanged();
        MarkVideoWatchedCommand.NotifyCanExecuteChanged();
        RefreshCommand.NotifyCanExecuteChanged();
        ShowReviewCommand.NotifyCanExecuteChanged();
        SelectStepCommand.NotifyCanExecuteChanged();
        NextStepCommand.NotifyCanExecuteChanged();
        PreviousStepCommand.NotifyCanExecuteChanged();
    }

    private bool IsCurrent(long generation) => generation == _generation;

    /// <summary>Tüm komutlar tek kilitle çalışır; hatalar kullanıcıya ve hata kaydına yazılır.</summary>
    private async Task RunGuardedAsync(Func<long, Task> action, string errorContext)
    {
        if (IsBusy) return;
        var generation = ++_generation;
        IsBusy = true;
        try
        {
            await action(generation);
        }
        catch (Exception ex)
        {
            // Komut generation'ı geçersiz olduysa (başka bir komut/konu
            // seçimi araya girdiyse) eski hata mesajını yazma; kayıt tut.
            if (IsCurrent(generation))
            {
                StatusMessage = errorContext + ": " + ex.Message;
            }
            await _service.LogErrorAsync(ex, "learninghub.command");
        }
        finally
        {
            if (IsCurrent(generation))
            {
                IsBusy = false;
                if (_pendingTopicSelection is { } pending)
                {
                    _pendingTopicSelection = null;
                    // Referans yerine konu anahtarıyla karşılaştır: reload
                    // sırasında SelectedTopic aynı konunun yeni örneğine
                    // bağlanmış olabilir; istek hâlâ geçerliyse güncel
                    // örnekle uygula (referans kontrolü isteği yutmasın).
                    if (SelectedTopic is { } current &&
                        current.Key == pending.Key &&
                        Detail?.Key != current.Key)
                    {
                        SelectTopicCommand.Execute(current);
                    }
                }
            }
        }
    }

    private int IndexOfCurrentStep()
    {
        for (var index = 0; index < SessionSteps.Count; index++)
        {
            if (SessionSteps[index].IsCurrent)
            {
                return index;
            }
        }

        return -1;
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private void SelectStep(LearningSessionStep step)
    {
        if (!StepKeys.Contains(step.Key, StringComparer.Ordinal))
        {
            return;
        }

        _visitedSteps.Add(step.Key);
        CurrentStepKey = step.Key;
        RebuildSessionSteps();
    }

    /// <summary>
    /// Faz 33: ders ekranındaki sekmeler (Konu Anlatımı, Örnekler, …)
    /// adım anahtarıyla doğrudan gerçek adıma gider. Geçersiz veya meşgul
    /// durumda hiçbir şey yapmaz.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanInteract))]
    private void SelectStepByKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key) || !StepKeys.Contains(key, StringComparer.Ordinal))
        {
            return;
        }

        _visitedSteps.Add(key);
        CurrentStepKey = key;
        RebuildSessionSteps();
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private void NextStep()
    {
        var index = IndexOfCurrentStep();
        if (index < 0 || index >= SessionSteps.Count - 1)
        {
            return;
        }

        _visitedSteps.Add(CurrentStepKey);
        CurrentStepKey = SessionSteps[index + 1].Key;
        RebuildSessionSteps();
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private void PreviousStep()
    {
        var index = IndexOfCurrentStep();
        if (index <= 0)
        {
            return;
        }

        CurrentStepKey = SessionSteps[index - 1].Key;
        RebuildSessionSteps();
    }

    private async Task StartSessionAsync(long generation)
    {
        _visitedSteps.Clear();
        _visitedSteps.Add("intro");
        CurrentStepKey = "intro";
        RebuildSessionSteps();

        // Öğrenme oturumu kaydı (Faz 1): konu açıldığında learning_sessions'a
        // yazılır; kanıtlar bu oturuma bağlanır. Hata öğrenmeyi engellemez.
        var topicKey = SelectedTopic?.Key;
        if (_lessonSessions is null || string.IsNullOrEmpty(topicKey)) return;
        await StartLearningSessionRecordAsync(topicKey, generation);
    }

    private async Task StartLearningSessionRecordAsync(string topicKey, long generation)
    {
        try
        {
            var sessionId = await _lessonSessions!.StartSessionAsync(topicKey);
            if (IsCurrent(generation) && SelectedTopic?.Key == topicKey)
            {
                _activeLearningSessionId = sessionId;
            }
        }
        catch (Exception exception)
        {
            await _service.LogErrorAsync(exception, "learning.session.start");
        }
    }

    /// <summary>
    /// Alıştırma cevabından öğrenme kanıtı (Faz 3): doğru/yanlış her ikisi de
    /// mastery_evidence'a yazılır; tamamlanan tekrar görevi ilerletilir.
    /// Faz 21 (P21-04): yanlış cevap ayrıca yanlış defterine ve tekrar planına
    /// işlenir — "her yanlış kayıtlı, tekrara girer".
    /// </summary>
    private async Task OnExerciseEvaluatedAsync(LessonExerciseItem exercise, bool correct)
    {
        var topicKey = SelectedTopic?.Key;
        if (_lessonSessions is null || string.IsNullOrEmpty(topicKey)) return;
        var sessionId = _activeLearningSessionId;
        var generation = _generation;
        try
        {
            await _lessonSessions.AddEvidenceAsync(
                topicKey, correct ? "correct" : "wrong", "exercise", sessionId);
            if (!correct)
            {
                await _service.RecordExerciseWrongAsync(
                    topicKey, exercise.ExerciseKey, exercise.Prompt, exercise.Solution);
            }
        }
        catch (Exception exception)
        {
            await _service.LogErrorAsync(exception, "learning.evidence");
        }
        finally
        {
            await RefreshMasteryAsync(generation, topicKey);
        }
    }

    /// <summary>
    /// Faz 21 (P21-03) — adım adım çözüm koçu akışı. Deterministik çekirdek
    /// her zaman çalışır (ilk istekte çözüm açılmaz); tercih edilen sağlayıcı
    /// LLM ise ve kullanılabilirse yalnızca sıradaki adım ipucu eklenir.
    /// Çevrimdışıysa/LLM yoksa deterministik mesaj aynen kalır — sahte AI yok.
    /// </summary>
    private async Task<string> CoachExerciseAsync(LessonExerciseItem exercise, int revealLevel)
    {
        var cue = _solutionCoach.BuildCue(exercise, revealLevel);
        if (_entities is null || string.IsNullOrEmpty(SelectedTopic?.Key))
        {
            return cue.BuildText();
        }
        var topicKey = SelectedTopic.Key;

        try
        {
            var provider = await ResolveCoachProviderAsync();
            if (provider == OfflineTutorProvider.KindName)
            {
                return cue.BuildText();
            }

            _tutor ??= new TutorOrchestrator(
                _entities, new AiProviderManager(kind => AiTutorProviderFactory.CreateAsync(_entities, kind)),
                skill: new AiSkillFileService());
            var coach = await _tutor.CoachExerciseAsync(
                topicKey, exercise, revealLevel, provider);
            if (coach is null)
            {
                return cue.BuildText();
            }

            var label = coach.ProviderKind == "ollama" ? "Yerel AI" : "Harici AI";
            var enriched = cue with { AiHint = coach.Hint, AiProviderLabel = label };
            return enriched.BuildText();
        }
        catch (Exception exception)
        {
            await _service.LogErrorAsync(exception, "learning.solution_coach");
            return cue.BuildText();
        }
    }

    /// <summary>Koç için kayıtlı sağlayıcı tercihi; offline/boş ise çevrimdışı.</summary>
    private async Task<string> ResolveCoachProviderAsync()
    {
        if (_entities is null) return OfflineTutorProvider.KindName;
        return await AiProviderPreference.ResolvePreferredKindAsync(_entities);
    }

    /// <summary>Mini test cevabından öğrenme kanıtı (Faz 3).</summary>
    private async Task OnQuizResultAsync(QuizResult result, LearningEvidenceContext context)
    {
        if (_lessonSessions is null || string.IsNullOrEmpty(context.TopicKey)) return;
        try
        {
            await _lessonSessions.AddEvidenceAsync(
                context.TopicKey, result.IsCorrect ? "correct" : "wrong", "quiz", context.SessionId);
        }
        catch (Exception exception)
        {
            await _service.LogErrorAsync(exception, "learning.evidence.quiz");
        }
        finally
        {
            await RefreshMasteryAsync(context.Generation, context.TopicKey);
        }
    }

    private void RebuildSessionSteps()
    {
        if (Detail is null)
        {
            SessionSteps = [];
            StepProgressLabel = "Adım 0/10";
            return;
        }

        if (!StepKeys.Contains(CurrentStepKey, StringComparer.Ordinal))
        {
            CurrentStepKey = StepKeys[0];
        }

        SessionSteps = StepKeys
            .Select((key, index) => new LearningSessionStep(
                key,
                index + 1,
                StepTitle(key),
                StepDescription(key),
                IsStepComplete(key),
                key == CurrentStepKey))
            .ToList();
        StepProgressLabel = $"Adım {Array.IndexOf(StepKeys, CurrentStepKey) + 1}/{StepKeys.Length}";
        OnPropertyChanged(nameof(CurrentStep));
        OnPropertyChanged(nameof(CanGoNext));
        OnPropertyChanged(nameof(CanGoPrevious));
        RefreshSessionSummary();
    }

    private bool IsStepComplete(string key)
    {
        if (Detail is null)
        {
            return false;
        }

        var progress = Detail.Progress;
        var evidence = key switch
        {
            "intro" => progress.LearningStage != LearningStage.NotStarted,
            "practice" => Exercises.Count > 0 && Exercises.All(exercise => exercise.IsSolved),
            "quiz" => progress.QuizSolved ||
                      (QuizQuestions.Count > 0 && QuizQuestions.All(question => question.IsAnswered)),
            "status" => !string.IsNullOrEmpty(progress.Status) && progress.Status != "not_started",
            "review" => progress.LearningStage == LearningStage.WellLearned,
            _ => false
        };

        // Bir adım, ziyaret edilip geçildiğinde tamamlanır; geçerli adım her zaman açıktır.
        return evidence ||
               (_visitedSteps.Contains(key) &&
                !string.Equals(key, CurrentStepKey, StringComparison.Ordinal));
    }

    private void RefreshSessionSummary()
    {
        var progress = Detail?.Progress;
        var stage = progress?.LearningStage ?? LearningStage.NotStarted;
        LearningStateLabel = progress?.StatusLabel ?? LearningProgressPolicy.Label(stage);
        LearningStateDescription = progress?.StageDescription ?? LearningProgressPolicy.Description(stage);
        SessionNextAction = progress?.NextAction ?? LearningProgressPolicy.NextAction(stage);
        PracticeSummary = Exercises.Count == 0
            ? "Alıştırma yok; doğrudan mini teste geçebilirsin."
            : $"Alıştırma: {Exercises.Count(exercise => exercise.IsSolved)}/{Exercises.Count} çözüldü";
        QuizSummary = QuizQuestions.Count == 0
            ? "Mini test sorusu yok."
            : $"Mini test: {QuizAnsweredCount}/{QuizQuestions.Count} yanıtlandı • {QuizCorrectCount} doğru";
        OnPropertyChanged(nameof(QuizAnsweredCount));
        OnPropertyChanged(nameof(QuizCorrectCount));
        OnPropertyChanged(nameof(HasLinkedPersonalTopics));
        OnPropertyChanged(nameof(CurrentStepContent));
    }

    /// <summary>Kanıt tabanlı mastery kartı (Faz 3): durum + gerekçe, sahte yüzde yok.</summary>
    private async Task RefreshMasteryAsync(long generation, string? topicKey = null)
    {
        var key = topicKey ?? SelectedTopic?.Key;
        if (_lessonSessions is null || string.IsNullOrEmpty(key))
        {
            MasteryLabel = "";
            MasteryReason = "";
            return;
        }
        try
        {
            var mastery = await _lessonSessions.ComputeMasteryAsync(key);
            if (!IsCurrent(generation) || SelectedTopic?.Key != key) return;
            MasteryLabel = MasteryStateLabels.Label(mastery.State);
            MasteryReason = mastery.Reason;
            await RefreshTopicReportAsync(generation, key);
        }
        catch (Exception exception)
        {
            await _service.LogErrorAsync(exception, "learning.mastery");
        }
    }

    /// <summary>Faz 5: seviye doğrulama — ayrı 'verify' kanıtı kaydeder, konuyu learned yapar.</summary>
    [RelayCommand]
    private async Task VerifyMasteryAsync()
    {
        if (_lessonSessions is null || SelectedTopic is null) return;
        // Await boyunca konu değiştirilebilir; sonucun eski konunun
        // mastery kartına yazılmasın diye generation + konu anahtarı sabitle.
        var topicKey = SelectedTopic.Key;
        var generation = _generation;
        try
        {
            var result = await _lessonSessions.VerifyMasteryAsync(topicKey);
            if (!IsCurrent(generation) || SelectedTopic?.Key != topicKey) return;
            if (result.Verified)
            {
                await RefreshMasteryAsync(generation, topicKey);
                if (!IsCurrent(generation) || SelectedTopic?.Key != topicKey) return;
                MasteryReason = result.Message;
            }
            else
            {
                MasteryReason = result.Message;
            }
        }
        catch (Exception exception)
        {
            await _service.LogErrorAsync(exception, "learning.mastery.verify");
        }
    }

    /// <summary>Faz 2: konu gelişim raporu — tek kartlık gerçek veri özeti.</summary>
    [ObservableProperty] private TopicProgressReport? topicReport;

    public bool HasTopicReport => TopicReport is not null;

    public string TopicReportQuestionLabel => TopicReport is null
        ? string.Empty
        : TopicReport.Questions == 0 ? "soru çözülmedi" : $"{TopicReport.Correct}/{TopicReport.Questions} doğru";

    partial void OnTopicReportChanged(TopicProgressReport? value)
    {
        OnPropertyChanged(nameof(HasTopicReport));
        OnPropertyChanged(nameof(TopicReportQuestionLabel));
    }

    private async Task RefreshTopicReportAsync(long generation, string? topicKey = null)
    {
        var key = topicKey ?? SelectedTopic?.Key;
        if (_history is null || string.IsNullOrEmpty(key))
        {
            TopicReport = null;
            return;
        }
        try
        {
            var report = await _history.GetTopicReportAsync(key);
            if (!IsCurrent(generation) || SelectedTopic?.Key != key) return;
            TopicReport = report;
        }
        catch (Exception exception)
        {
            await _service.LogErrorAsync(exception, "learning.history");
        }
    }

    private static string StepTitle(string key) => key switch
    {
        "concept" => "Kavram",
        "explanation" => "Anlatım",
        "example" => "Örnek",
        "mistakes" => "Sık hatalar",
        "practice" => "Uygulama",
        "quiz" => "Mini test",
        "result" => "Sonuç",
        "status" => "Durum güncelleme",
        "review" => "Sonraki tekrar",
        _ => "Giriş"
    };

    private static string StepDescription(string key) => key switch
    {
        "concept" => "Konunun temel kural ve kavramlarını incele.",
        "explanation" => "Konunun ayrıntılı anlatımını oku.",
        "example" => "Örnekleri inceleyerek kuralın nasıl uygulandığını gör.",
        "mistakes" => "Sık yapılan hataları öğren ve kendini kontrol et.",
        "practice" => "Alıştırmaları çöz, kaynakları incele ve notunu kaydet.",
        "quiz" => "Kolay, orta ve zor sorularla anladığını test et.",
        "result" => "Oturum sonucunu ve öğrenme durumunu değerlendir.",
        "status" => "Konu durumunu güncelle ve kişisel notunu kaydet.",
        "review" => "Tekrar listesini ve sonraki tekrar tarihini takip et.",
        _ => "Konunun hedeflerini, ön koşullarını ve bağlantılarını gör."
    };

    public Task LoadAsync() => RunGuardedAsync(LoadCoreAsync, "İçerik yüklenemedi");

    /// <summary>
    /// Dashboard "Öğrenmeye Başla" önerisiyle açılacak konunun anahtarı.
    /// Tüketilince temizlenir; null ise normal yükleme yapılır.
    /// </summary>
    public string? PendingTopicKey { get; set; }

    /// <summary>Katalogdan gelen dersin rota anahtarı; konu tek başına yeterliyse de rota seçilir.</summary>
    public string? PendingTrackKey { get; set; }

    private void ClearSelectionForMissingRoute(string message)
    {
        PendingTrackKey = null;
        PendingTopicKey = null;
        SelectedTrack = null;
        SelectedTopic = null;
        Detail = null;
        Topics = [];
        QuizQuestions = [];
        Exercises = [];
        SessionSteps = [];
        LinkedPersonalTopics = [];
        Note = "";
        _activeLearningSessionId = null;
        StatusMessage = message;
    }

    private async Task LoadCoreAsync(long generation)
    {
        Tracks = await _service.GetTracksAsync();
        if (!IsCurrent(generation)) return;
        var history = await _service.GetReviewHistoryAsync();
        if (!IsCurrent(generation)) return;
        ReviewHistory = history;
        await LoadDueReviewsAsync(generation);
        if (!IsCurrent(generation)) return;

        var requestedTopicKey = PendingTopicKey;
        var requestedTrackKey = PendingTrackKey;

        // Öneri yalnızca topic key taşıyorsa önce gerçek detaydan rota çözülür.
        if (!string.IsNullOrWhiteSpace(requestedTopicKey) && string.IsNullOrWhiteSpace(requestedTrackKey))
        {
            var pendingDetail = await _service.GetTopicAsync(requestedTopicKey);
            if (!IsCurrent(generation)) return;
            if (pendingDetail is null)
            {
                ClearSelectionForMissingRoute("İstenen konu bulunamadı; yeni bir ders seçebilirsin.");
                return;
            }
            requestedTrackKey = pendingDetail.TrackKey;
        }

        var requestedTrack = Tracks.FirstOrDefault(track =>
            string.Equals(track.Key, requestedTrackKey, StringComparison.Ordinal));
        if (!string.IsNullOrWhiteSpace(requestedTrackKey) && requestedTrack is null)
        {
            ClearSelectionForMissingRoute("İstenen eğitim bulunamadı; katalogdan yeni bir ders seçebilirsin.");
            return;
        }

        if (requestedTrack is not null)
        {
            if (!string.Equals(SelectedTrack?.Key, requestedTrack.Key, StringComparison.Ordinal))
            {
                SelectedTopic = null;
                Detail = null;
            }
            SelectedTrack = requestedTrack;
            PendingTrackKey = null;
        }
        else if (SelectedTrack is null && Tracks.Count > 0)
        {
            SelectedTrack = Tracks[0];
        }

        await LoadTopicsAsync(generation);
        if (!IsCurrent(generation)) return;

        // Dashboard önerisiyle gelindiyse ilgili konuyu doğrudan seç.
        if (!string.IsNullOrWhiteSpace(requestedTopicKey))
        {
            PendingTopicKey = null;
            var match = Topics.FirstOrDefault(topic =>
                string.Equals(topic.Key, requestedTopicKey, StringComparison.Ordinal));
            if (match is not null)
            {
                SelectedTopic = match;
                await LoadDetailAsync(match.Key, generation);
                if (!IsCurrent(generation)) return;
                StatusMessage = "Bugünün önerisi hazır. Derse başlayabilirsin.";
                return;
            }
            StatusMessage = "İstenen konu bu eğitimde bulunamadı; ilk uygun konu açıldı.";
        }

        if (SelectedTopic is not null)
        {
            await LoadDetailAsync(SelectedTopic.Key, generation);
        }
        if (IsCurrent(generation) && StatusMessage == "Bir konu seçerek başlayın.")
        {
            StatusMessage = "Konu hazır. Anlatımı inceleyip alıştırmaları çözebilirsiniz.";
        }
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task SelectTrackAsync(ContentTrackItem track) =>
        RunGuardedAsync(generation => SelectTrackCoreAsync(track, generation), "Rota seçilemedi");

    private async Task SelectTrackCoreAsync(ContentTrackItem track, long generation)
    {
        SelectedTrack = track;
        SelectedTopic = null;
        Detail = null;
        ShowReviewPanel = false;
        await LoadTopicsAsync(generation);
        if (!IsCurrent(generation) || SelectedTopic is null) return;
        await LoadDetailAsync(SelectedTopic.Key, generation);
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task SelectTopicAsync(TopicListItem topic) =>
        RunGuardedAsync(generation => SelectTopicCoreAsync(topic, generation), "Konu seçilemedi");

    private Task SelectTopicCoreAsync(TopicListItem topic, long generation)
    {
        SelectedTopic = topic;
        ShowReviewPanel = false;
        RefreshPrerequisiteWarning();
        return LoadDetailAsync(topic.Key, generation);
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task SetStatusAsync(string status) =>
        RunGuardedAsync(generation => SetStatusCoreAsync(status, generation), "Durum kaydedilemedi");

    private async Task SetStatusCoreAsync(string status, long generation)
    {
        if (SelectedTopic is null) return;
        try
        {
            await _service.SetTopicStatusAsync(SelectedTopic.Key, status);
        }
        catch (InvalidOperationException ex)
        {
            StatusMessage = ex.Message;
            return;
        }

        StatusMessage = status switch
        {
            "learned" => "Konu 'İyi öğrenildi' olarak işaretlendi. Sonraki tekrar adımına geçebilirsin.",
            "needs_review" => "Konu tekrar listesine eklendi.",
            "in_progress" => "Konu 'Öğreniliyor' olarak işaretlendi.",
            _ => "İlerleme sıfırlandı."
        };
        await RefreshProgressAsync(generation);
        if (!IsCurrent(generation)) return;

        if (status == "learned")
        {
            _visitedSteps.Add("status");
            CurrentStepKey = "review";
        }
        RebuildSessionSteps();
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task SaveNoteAsync() => RunGuardedAsync(SaveNoteCoreAsync, "Not kaydedilemedi");

    private async Task SaveNoteCoreAsync(long generation)
    {
        if (SelectedTopic is null) return;
        await _service.SaveNoteAsync(SelectedTopic.Key, Note);
        StatusMessage = "Kişisel notunuz kaydedildi.";
        await LoadReviewAsync(generation);
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task ToggleExerciseSolvedAsync(ExerciseViewModel exercise) =>
        RunGuardedAsync(generation => ToggleExerciseSolvedCoreAsync(exercise, generation), "Alıştırma durumu kaydedilemedi");

    private async Task ToggleExerciseSolvedCoreAsync(ExerciseViewModel exercise, long generation)
    {
        if (SelectedTopic is null || string.IsNullOrEmpty(exercise.Exercise.ExerciseKey)) return;
        var solved = !exercise.IsSolved;
        await _service.SetExerciseSolvedAsync(exercise.Exercise.ExerciseKey, solved);
        exercise.IsSolved = solved;
        StatusMessage = solved
            ? "Alıştırma çözüldü olarak kaydedildi. Diğer alıştırmaların durumu değişmedi."
            : "Alıştırma çözülmedi olarak işaretlendi.";
        await RefreshProgressAsync(generation);
        if (!IsCurrent(generation)) return;
        RebuildSessionSteps();
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task ToggleFavoriteAsync(ResourceItem resource) =>
        RunGuardedAsync(generation => ToggleFavoriteCoreAsync(resource, generation), "Favori güncellenemedi");

    private async Task ToggleFavoriteCoreAsync(ResourceItem resource, long generation)
    {
        await _service.ToggleFavoriteAsync(resource.Id);
        StatusMessage = resource.IsFavorite
            ? $"'{resource.Title}' favorilerden çıkarıldı."
            : $"'{resource.Title}' favorilere eklendi.";
        await LoadDetailAsync(SelectedTopic?.Key ?? "", generation, resetSession: false);
        await LoadReviewAsync(generation);
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task OpenResourceAsync(ResourceItem resource) =>
        RunGuardedAsync(generation => OpenResourceCoreAsync(resource, generation), "Bağlantı açılamadı");

    private async Task OpenResourceCoreAsync(ResourceItem resource, long generation)
    {
        if (!EducationLinkOpener.Open(resource.Url))
        {
            StatusMessage = "Bağlantı güvenli olmadığı için açılmadı (yalnızca http/https).";
            return;
        }

        await _service.MarkResourceOpenedAsync(resource.Id, SelectedTopic?.Key);
        StatusMessage = $"'{resource.Title}' tarayıcıda açıldı. İzlediyseniz ayrıca işaretleyin.";
        await LoadDetailAsync(SelectedTopic?.Key ?? "", generation, resetSession: false);
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task MarkVideoWatchedAsync(ResourceItem resource) =>
        RunGuardedAsync(generation => MarkVideoCoreAsync(resource, generation), "Video durumu kaydedilemedi");

    private async Task MarkVideoCoreAsync(ResourceItem resource, long generation)
    {
        if (SelectedTopic is null)
        {
            StatusMessage = "Önce bir konu seçin.";
            return;
        }

        var watched = !resource.IsWatched;
        await _service.SetResourceWatchedAsync(resource.Id, watched, SelectedTopic.Key);
        StatusMessage = watched
            ? $"'{resource.Title}' izlendi olarak kaydedildi."
            : $"'{resource.Title}' için izleme işareti kaldırıldı.";
        await LoadDetailAsync(SelectedTopic.Key, generation, resetSession: false);
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task RefreshAsync() => LoadAsync();

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task ShowReviewAsync() => RunGuardedAsync(ShowReviewCoreAsync, "Tekrar listesi yüklenemedi");

    private async Task ShowReviewCoreAsync(long generation)
    {
        ShowReviewPanel = true;
        CurrentStepKey = "review";
        await LoadReviewAsync(generation);
        await LoadDueReviewsAsync(generation);
    }

    /// <summary>
    /// Faz 21 (P21-02) — ölçme-first başlangıç seviyesi. Seçili rotanın konuları
    /// sırayla ölçme listesine alınır; kapsam dışı konular (öğrenilmiş, tekrar
    /// listesinde, sorusuz) dürüst notlarıyla birlikte gösterilir.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task StartPlacementAsync() =>
        RunGuardedAsync(StartPlacementCoreAsync, "Ölçme testi hazırlanamadı");

    private async Task StartPlacementCoreAsync(long generation)
    {
        if (_placement is null)
        {
            PlacementSummaryLabel = "Ölçme testi bu görünümde kullanılamıyor.";
            return;
        }

        if (SelectedTrack is null)
        {
            PlacementSummaryLabel = "Ölçme testi için önce bir öğrenme yolu seçin.";
            return;
        }

        var test = await _placement.GetPlacementAsync(SelectedTrack.Key);
        if (!IsCurrent(generation)) return;
        PlacementQuestions = test.Items
            .Select(item => new PlacementQuestionViewModel(
                item, _placement, _service, OnPlacementAnsweredAsync))
            .ToList();
        PlacementSummaryLabel = BuildPlacementSummary(test);
        StatusMessage = test.ReadyCount == 0
            ? "Ölçme testi: bu rotada ölçülecek konu yok. Öğrenilmiş, tekrar listesindeki ve " +
              "sorusuz konular ölçme dışı bırakıldı."
            : "Ölçme testi hazır. Sırayla cevaplayın: doğru cevap konuyu öğrenildi sayar ve " +
              "rota atlar; yanlış cevap konuyu tekrar listesine geçirir.";
    }

    private static string BuildPlacementSummary(PlacementTest test)
    {
        if (test.Items.Count == 0)
        {
            return "Bu rotada konu yok.";
        }

        var parts = new List<string> { $"{test.ReadyCount} konu ölçülecek" };
        if (test.LearnedSkipCount > 0) parts.Add($"{test.LearnedSkipCount} öğrenildi (atlandı)");
        if (test.ReviewSkipCount > 0) parts.Add($"{test.ReviewSkipCount} tekrar listesinde");
        if (test.NoQuestionCount > 0) parts.Add($"{test.NoQuestionCount} soru yok");
        return string.Join(" · ", parts) + ".";
    }

    /// <summary>
    /// Faz 21 (P21-02): ölçme cevabından sonra rota değiştiği için konu listesi,
    /// özet, tekrar geçmişi ve tekrar bekleyen kayıt sayısı yenilenir.
    /// </summary>
    private async Task OnPlacementAnsweredAsync()
    {
        await LoadTopicsAsync(_generation);
        if (!IsCurrent(_generation)) return;
        ReviewHistory = await _service.GetReviewHistoryAsync();
        await LoadDueReviewsAsync(_generation);
    }

    private async Task LoadTopicsAsync(long generation)
    {
        var trackKey = SelectedTrack?.Key;
        var topics = trackKey is null ? [] : await _service.GetTopicsAsync(trackKey);
        if (!IsCurrent(generation)) return;
        var annotated = await AnnotatePrerequisitesAsync(topics, trackKey);
        if (!IsCurrent(generation)) return;

        // Seçili konu anahtarını Topics atamasından ÖNCE sabitle: ItemsSource
        // değişimi TwoWay seçiliyi geçici olarak null'a çekebilir ve anahtar
        // okunursa önceki seçim kaybolur. Atama+yeniden bağlama arasındaki
        // geçici seçim bildirimleri de bastırılır.
        var selectedKey = SelectedTopic?.Key;
        _suppressTopicSelection = true;
        try
        {
            Topics = annotated;
            RefreshTrackSummary();

            // Rota değiştiğinde önceki rotadan kalan konu seçili kalmamalı.
            // Aynı konu yeni listede varsa korunsun; yoksa ilk uygun konu seçilsin.
            var selectedInNewList = selectedKey is null
                ? null
                : Topics.FirstOrDefault(topic => topic.Key == selectedKey);
            SelectedTopic = selectedInNewList ?? Topics.FirstOrDefault();
        }
        finally
        {
            _suppressTopicSelection = false;
        }
        // Liste boşaldıysa (veya seçili konu kalmadıysa) bastırılan null
        // seçimi için detay/çocukları da temizle.
        if (SelectedTopic is null)
        {
            ClearTopicContent();
        }
        RefreshPrerequisiteWarning();
    }

    /// <summary>
    /// Faz 21 (P21-01): konu listesine önkoşul durumunu ekler. Konu inceleme
    /// hakkı korunur; yalnızca rozet ve öneri davranışı değişir.
    /// </summary>
    private async Task<IReadOnlyList<TopicListItem>> AnnotatePrerequisitesAsync(
        IReadOnlyList<TopicListItem> topics, string? trackKey)
    {
        if (_prerequisites is null || string.IsNullOrWhiteSpace(trackKey) || topics.Count == 0)
        {
            return topics;
        }

        var states = await _prerequisites.ResolveTrackAsync(trackKey);
        return topics.Select(topic => states.TryGetValue(topic.Key, out var state) && state.IsLocked
            ? topic with { PrerequisiteLocked = true, PrerequisiteLabel = state.LockLabel }
            : topic).ToList();
    }

    /// <summary>Seçili konunun önkoşul uyarısını üretir; önkoşul tamamsa metni temizler.</summary>
    private void RefreshPrerequisiteWarning()
    {
        var selectedKey = SelectedTopic?.Key;
        var current = string.IsNullOrEmpty(selectedKey)
            ? null
            : Topics.FirstOrDefault(topic => topic.Key == selectedKey);
        if (current is null || !current.PrerequisiteLocked)
        {
            PrerequisiteWarning = "";
            return;
        }

        PrerequisiteWarning =
            $"Önkoşul tamamlanmadı: {current.PrerequisiteLabel}. " +
            "Sıradaki adımın bu konu olmaması daha sağlıklı; yine de inceleyebilirsin.";
    }

    /// <summary>
    /// Faz 6: rota (beceri haritası) özeti. Konu durumları gerçek kayıtlardan
    /// gelir; gerileme sayısı kanıt tabanlı NeedsReview konularını gösterir.
    /// </summary>
    private void RefreshTrackSummary()
    {
        var total = Topics.Count;
        if (total == 0)
        {
            TrackSummaryLabel = "";
            TrackLearnedCount = 0;
            TrackTotalCount = 0;
            TrackLearnedPercent = 0;
            TrackInProgressCount = 0;
            TrackNeedsReviewCount = 0;
            return;
        }

        TrackLearnedCount = Topics.Count(topic => topic.StageKey == LearningProgressPolicy.WellLearnedKey || topic.Status == "learned");
        TrackNeedsReviewCount = Topics.Count(topic => topic.StageKey == LearningProgressPolicy.NeedsReviewKey);
        TrackInProgressCount = total - TrackLearnedCount - TrackNeedsReviewCount;
        TrackTotalCount = total;
        TrackLearnedPercent = Math.Round(100d * TrackLearnedCount / total);
        TrackSummaryLabel = $"{TrackLearnedCount}/{total} konu öğrenildi · " +
                            $"{TrackInProgressCount} çalışılıyor · {TrackNeedsReviewCount} tekrar gerekli";
        RebuildLearningMap();
    }

    /// <summary>
    /// Faz 1: görsel öğrenme haritası. Her düğüm gerçek konu durumunu taşır;
    /// sıralama rotanın takip sırasıdır (dekoratif düğüm yoktur).
    /// </summary>
    private void RebuildLearningMap()
    {
        MapNodes.Clear();
        foreach (var topic in Topics)
        {
            MapNodes.Add(new LearningMapNodeViewModel(
                topic.Key, topic.Title, topic.StageKey, topic.StatusLabel));
        }
        OnPropertyChanged(nameof(HasMapNodes));
    }

    public bool HasMapNodes => MapNodes.Count > 0;

    public ObservableCollection<LearningMapNodeViewModel> MapNodes { get; } = [];

    [RelayCommand]
    private Task SelectMapNodeAsync(LearningMapNodeViewModel node) =>
        RunGuardedAsync(generation =>
        {
            var match = Topics.FirstOrDefault(topic => topic.Key == node.TopicKey);
            if (match is null) return Task.CompletedTask;
            SelectedTopic = match;
            return SelectTopicCoreAsync(match, generation);
        }, "Harita düğümü seçilemedi");

    // Faz 1: odak modu — sol panel gizlenir, dikkat dağıtıcı azalır.
    [ObservableProperty] private bool isFocusMode;

    [RelayCommand]
    private void ToggleFocusMode() => IsFocusMode = !IsFocusMode;

    [ObservableProperty] private string trackSummaryLabel = "";
    [ObservableProperty] private int trackLearnedCount;
    /// <summary>Seçili rotanın toplam konu sayısı (İlerleme Durumu kartı "X/Y").</summary>
    [ObservableProperty] private int trackTotalCount;
    /// <summary>Öğrenilen konu oranı (0–100); mockup'taki ilerleme kartının yüzdesi.</summary>
    [ObservableProperty] private double trackLearnedPercent;
    [ObservableProperty] private int trackInProgressCount;
    [ObservableProperty] private int trackNeedsReviewCount;

    private async Task LoadDetailAsync(string topicKey, long generation, bool resetSession = true)
    {
        if (string.IsNullOrEmpty(topicKey))
        {
            if (IsCurrent(generation))
            {
                Detail = null;
                QuizQuestions = [];
                Exercises = [];
                Note = "";
                SessionSteps = [];
                LinkedPersonalTopics = [];
                _activeLearningSessionId = null;
            }
            return;
        }

        var previousDetail = Detail;
        var isTopicChange = previousDetail is null || previousDetail.Key != topicKey;
        var shouldResetSession = isTopicChange || (resetSession && SessionSteps.Count == 0);
        if (shouldResetSession) _activeLearningSessionId = null;
        if (isTopicChange)
        {
            // Yeni konu detayı yüklenene kadar eski konunun detayı ve
            // çocukları (quiz/egzersiz/adımlar) ekranda kalmasın.
            Detail = null;
            QuizQuestions = [];
            Exercises = [];
            Note = "";
            LinkedPersonalTopics = [];
            RebuildSessionSteps();
        }

        var detail = await _service.GetTopicAsync(topicKey);
        if (!IsCurrent(generation) || SelectedTopic?.Key != topicKey) return;
        if (detail is null)
        {
            Detail = null;
            SessionSteps = [];
            LinkedPersonalTopics = [];
            if (isTopicChange)
            {
                QuizQuestions = [];
                Exercises = [];
                Note = "";
            }
            return;
        }

        // Faz 4: konu tipine göre öğretim yönlendirmesi (deterministik eşleme).
        var topicForStrategy = SelectedTopic is not null && SelectedTopic.Key == topicKey
            ? SelectedTopic
            : Topics.FirstOrDefault(candidate => candidate.Key == topicKey);
        var strategy = SubjectStrategyCatalog.For(topicForStrategy?.TrackKey);
        SubjectStrategyLabel = strategy.StrategyLabel;
        SubjectIntroGuidance = strategy.IntroGuidance;
        SubjectPracticeGuidance = strategy.PracticeGuidance;

        var preserveChildren = !isTopicChange
            && QuizQuestions.Count == detail.Questions.Count
            && Exercises.Count == detail.Exercises.Count
            && QuizQuestions.Select(question => question.Question.Id)
                .SequenceEqual(detail.Questions.Select(question => question.Id))
            && QuizQuestions.Select(question => question.Question).Zip(detail.Questions)
                .All(pair => pair.First.HasSameMetadata(pair.Second))
            && Exercises.Select(exercise => exercise.Exercise.Id)
                .SequenceEqual(detail.Exercises.Select(exercise => exercise.Id));

        Detail = detail;
        if (isTopicChange) Note = detail.Note;

        if (!preserveChildren)
        {
            QuizQuestions = detail.Questions
                .Select(question => new QuizQuestionViewModel(
                    question,
                    _service,
                    RefreshAfterQuizAsync,
                    QuizLevelPolicy.For(question.Difficulty),
                    evidenceContextProvider: () => new LearningEvidenceContext(
                        SelectedTopic?.Key ?? topicKey, _activeLearningSessionId, _generation),
                    onQuizResultWithContext: OnQuizResultAsync))
                .ToList();
            Exercises = detail.Exercises.Select(exercise => new ExerciseViewModel(
                exercise,
                onEvaluated: correct => OnExerciseEvaluatedAsync(exercise, correct),
                coach: CoachExerciseAsync)).ToList();
        }

        var linked = await _service.GetLinkedPersonalTopicsAsync(topicKey);
        if (!IsCurrent(generation) || SelectedTopic?.Key != topicKey) return;
        LinkedPersonalTopics = linked;
        await RefreshMasteryAsync(generation, topicKey);
        if (!IsCurrent(generation) || SelectedTopic?.Key != topicKey) return;

        if (shouldResetSession)
        {
            await StartSessionAsync(generation);
        }
        else
        {
            // Aynı konuya kaynak/favori gibi bir işlem sonrası dönüldüğünde
            // açık adım ve cevap state'i korunur.
            RebuildSessionSteps();
        }
    }

    private async Task RefreshAfterQuizAsync()
    {
        var generation = _generation;
        try
        {
            await RefreshProgressAsync(generation);
            if (!IsCurrent(generation)) return;
            RebuildSessionSteps();
            StatusMessage = "Mini test yanıtı kaydedildi.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Mini test durumu yenilenemedi: " + ex.Message;
            await _service.LogErrorAsync(ex, "learninghub.quiz.refresh");
        }
    }

    private async Task RefreshProgressAsync(long generation)
    {
        var key = SelectedTopic?.Key;
        await LoadTopicsAsync(generation);
        if (!IsCurrent(generation)) return;

        if (!string.IsNullOrEmpty(key))
        {
            // Liste yenilendiğinde seçili kaydın yeni örneğini bağla; aksi halde
            // ListBox seçimi kaybolabilir ve ayrıntı eski ilerlemeyi gösterir.
            var updated = Topics.FirstOrDefault(topic => topic.Key == key);
            if (updated is not null)
            {
                SelectedTopic = updated;
            }

            var fresh = await _service.GetTopicAsync(key);
            if (IsCurrent(generation) && fresh is not null && Detail is not null)
            {
                Detail = Detail with { Progress = fresh.Progress };
            }
        }

        var history = await _service.GetReviewHistoryAsync();
        if (IsCurrent(generation)) ReviewHistory = history;
        await LoadDueReviewsAsync(generation);
    }

    private async Task LoadDueReviewsAsync(long generation)
    {
        var items = await _service.GetDueReviewsAsync();
        var reviews = new List<DueReviewViewModel>();
        foreach (var item in items)
        {
            var review = new DueReviewViewModel(item, _service, RefreshAfterQuizAsync);
            await review.InitializeAsync();
            reviews.Add(review);
        }
        if (!IsCurrent(generation)) return;
        DueReviews = reviews;
        DueCount = DueReviews.Count;
        ReviewButtonLabel = $"Tekrar listesi ({DueCount})";
    }

    private async Task LoadReviewAsync(long generation)
    {
        var history = await _service.GetReviewHistoryAsync();
        if (IsCurrent(generation)) ReviewHistory = history;
    }
}

/// <summary>
/// Faz 1: öğrenme haritası düğümü. StageKey gerçek konu durumudur
/// (LearningProgressPolicy anahtarları); XAML renk eşlemesi yapar.
/// </summary>
public sealed class LearningMapNodeViewModel(string topicKey, string title, string stageKey, string statusLabel)
{
    public string TopicKey { get; } = topicKey;
    public string Title { get; } = title;
    public string StageKey { get; } = stageKey;
    public string StatusLabel { get; } = statusLabel;
}
