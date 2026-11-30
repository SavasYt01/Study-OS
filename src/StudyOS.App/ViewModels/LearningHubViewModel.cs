using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

public sealed partial class QuizQuestionViewModel(EducationContentService service, Func<Task> onAnswered) : ObservableObject
{
    private readonly EducationContentService _service = service;
    private readonly Func<Task> _onAnswered = onAnswered;

    public QuizQuestionItem Question { get; } = null!;

    public IReadOnlyList<OptionChoice> Choices { get; } = [];

    public IReadOnlyList<string> ErrorReasons => ReviewSchedulingService.ErrorReasons;

    [ObservableProperty] private OptionChoice? selectedChoice;
    [ObservableProperty] private string feedback = "";
    [ObservableProperty] private bool feedbackIsError;
    [ObservableProperty] private bool isAnswered;
    [ObservableProperty] private bool showReasonPicker;
    [ObservableProperty] private string selectedErrorReason = "Bilinmiyor";
    [ObservableProperty] private string reasonFeedback = "";
    [ObservableProperty] private bool isBusy;

    public bool CanCheckQuiz => !IsBusy && SelectedChoice is not null && !IsAnswered;
    public bool CanSaveReason => !IsBusy && ShowReasonPicker;

    partial void OnSelectedChoiceChanged(OptionChoice? value) => CheckQuizCommand.NotifyCanExecuteChanged();
    partial void OnIsAnsweredChanged(bool value) => CheckQuizCommand.NotifyCanExecuteChanged();
    partial void OnShowReasonPickerChanged(bool value) => SaveReasonCommand.NotifyCanExecuteChanged();
    partial void OnIsBusyChanged(bool value)
    {
        CheckQuizCommand.NotifyCanExecuteChanged();
        SaveReasonCommand.NotifyCanExecuteChanged();
    }

    public QuizQuestionViewModel(QuizQuestionItem question, EducationContentService service, Func<Task> onAnswered)
        : this(service, onAnswered)
    {
        Question = question;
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
        if (SelectedChoice is null || IsAnswered)
        {
            FeedbackIsError = true;
            Feedback = "Önce bir seçenek işaretleyin.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _service.AnswerQuizAsync(Question.Id, SelectedChoice.Letter);
            IsAnswered = true;
            ShowReasonPicker = result.RequiresReason;
            FeedbackIsError = !result.IsCorrect;
            Feedback = result.IsCorrect
                ? $"Doğru. {result.Explanation}"
                : $"Yanlış. Doğru seçenek {result.CorrectOption}. {result.Explanation} Hata nedenini seçerek kaydı tamamla.";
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

    [RelayCommand(CanExecute = nameof(CanSaveReason))]
    private async Task SaveReasonAsync()
    {
        if (IsBusy || !ShowReasonPicker) return;
        IsBusy = true;
        try
        {
            await _service.RecordWrongAnswerReasonAsync(Question.Id, SelectedErrorReason);
            ShowReasonPicker = false;
            ReasonFeedback = $"Hata nedeni kaydedildi: {SelectedErrorReason}. Tekrar listesinde görünecek.";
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
    LessonExerciseItem exercise, IClipboardWriter? clipboard = null) : ObservableObject
{
    private readonly IClipboardWriter _clipboard = clipboard ?? new WpfClipboardWriter();

    public LessonExerciseItem Exercise { get; } = exercise;

    [ObservableProperty] private bool isAnswerVisible;
    [ObservableProperty] private bool isSolved = exercise.IsSolved;
    [ObservableProperty] private string copyFeedback = "";
    [ObservableProperty] private bool copyFeedbackIsError;

    [RelayCommand]
    private void ToggleAnswer() => IsAnswerVisible = !IsAnswerVisible;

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
                : $"Yanlış. Doğru seçenek {result.CorrectOption}. {result.Explanation}";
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
            Feedback = $"Kaydedildi. Sonraki tekrar {interval} gün sonra.";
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

public sealed partial class LearningHubViewModel : ObservableObject
{
    private readonly EducationContentService _service;
    private long _generation;

    public LearningHubViewModel(EducationContentService service)
    {
        _service = service;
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
    [ObservableProperty] private int dueCount;
    [ObservableProperty] private string reviewButtonLabel = "Tekrar listesi (0)";
    [ObservableProperty] private string note = "";
    [ObservableProperty] private string statusMessage = "Bir konu seçerek başlayın.";
    [ObservableProperty] private bool showReviewPanel;
    [ObservableProperty] private bool isBusy;

    public bool CanInteract => !IsBusy;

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
            StatusMessage = errorContext + ": " + ex.Message;
            await _service.LogErrorAsync(ex, "learninghub.command");
        }
        finally
        {
            if (IsCurrent(generation))
            {
                IsBusy = false;
            }
        }
    }

    public Task LoadAsync() => RunGuardedAsync(LoadCoreAsync, "İçerik yüklenemedi");

    private async Task LoadCoreAsync(long generation)
    {
        Tracks = await _service.GetTracksAsync();
        if (!IsCurrent(generation)) return;
        ReviewHistory = await _service.GetReviewHistoryAsync();
        await LoadDueReviewsAsync(generation);
        if (!IsCurrent(generation)) return;
        if (SelectedTrack is null && Tracks.Count > 0)
        {
            SelectedTrack = Tracks[0];
        }

        await LoadTopicsAsync(generation);
        if (!IsCurrent(generation)) return;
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
            "learned" => "Konu 'Öğrenildi' olarak işaretlendi.",
            "needs_review" => "Konu tekrar listesine eklendi.",
            "in_progress" => "Konu 'Çalışılıyor' olarak işaretlendi.",
            _ => "İlerleme sıfırlandı."
        };
        await LoadCoreAsync(generation);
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
        StatusMessage = solved
            ? "Alıştırma çözüldü olarak kaydedildi. Diğer alıştırmaların durumu değişmedi."
            : "Alıştırma çözülmedi olarak işaretlendi.";
        await LoadDetailAsync(SelectedTopic.Key, generation);
        await RefreshProgressAsync(generation);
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
        await LoadDetailAsync(SelectedTopic?.Key ?? "", generation);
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
        await LoadDetailAsync(SelectedTopic?.Key ?? "", generation);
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
        await LoadDetailAsync(SelectedTopic.Key, generation);
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task RefreshAsync() => LoadAsync();

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task ShowReviewAsync() => RunGuardedAsync(ShowReviewCoreAsync, "Tekrar listesi yüklenemedi");

    private async Task ShowReviewCoreAsync(long generation)
    {
        ShowReviewPanel = true;
        await LoadReviewAsync(generation);
        await LoadDueReviewsAsync(generation);
    }

    private async Task LoadTopicsAsync(long generation)
    {
        var trackKey = SelectedTrack?.Key;
        var topics = trackKey is null ? [] : await _service.GetTopicsAsync(trackKey);
        if (!IsCurrent(generation)) return;
        Topics = topics;
        if (SelectedTopic is null && Topics.Count > 0)
        {
            SelectedTopic = Topics[0];
        }
    }

    private async Task LoadDetailAsync(string topicKey, long generation)
    {
        if (string.IsNullOrEmpty(topicKey))
        {
            if (IsCurrent(generation)) Detail = null;
            return;
        }

        var detail = await _service.GetTopicAsync(topicKey);
        if (!IsCurrent(generation) || SelectedTopic?.Key != topicKey) return;
        Detail = detail;
        if (detail is null) return;

        Note = detail.Note;
        QuizQuestions = detail.Questions
            .Select(q => new QuizQuestionViewModel(q, _service, RefreshAfterQuizAsync)).ToList();
        Exercises = detail.Exercises.Select(e => new ExerciseViewModel(e)).ToList();
    }

    private async Task RefreshAfterQuizAsync()
    {
        var generation = _generation;
        try
        {
            await RefreshProgressAsync(generation);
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
        await LoadTopicsAsync(generation);
        var key = SelectedTopic?.Key;
        if (!IsCurrent(generation)) return;
        if (!string.IsNullOrEmpty(key))
        {
            var fresh = await _service.GetTopicAsync(key);
            if (IsCurrent(generation) && fresh is not null && Detail is not null)
            {
                Detail = Detail with { Progress = fresh.Progress };
            }
        }

        ReviewHistory = await _service.GetReviewHistoryAsync();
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
