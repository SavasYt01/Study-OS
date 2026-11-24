using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

public sealed partial class QuizQuestionViewModel(EducationContentService service, Action onAnswered) : ObservableObject
{
    private readonly EducationContentService _service = service;
    private readonly Action _onAnswered = onAnswered;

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

    public QuizQuestionViewModel(QuizQuestionItem question, EducationContentService service, Action onAnswered)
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

    [RelayCommand]
    private async Task CheckQuizAsync()
    {
        if (SelectedChoice is null || IsAnswered)
        {
            FeedbackIsError = true;
            Feedback = "Önce bir seçenek işaretleyin.";
            return;
        }

        var result = await _service.AnswerQuizAsync(Question.Id, SelectedChoice.Letter);
        IsAnswered = true;
        ShowReasonPicker = result.RequiresReason;
        FeedbackIsError = !result.IsCorrect;
        Feedback = result.IsCorrect
            ? $"Doğru. {result.Explanation}"
            : $"Yanlış. Doğru seçenek {result.CorrectOption}. {result.Explanation} Hata nedenini seçerek kaydı tamamla.";
        _onAnswered();
    }

    [RelayCommand]
    private async Task SaveReasonAsync()
    {
        await _service.RecordWrongAnswerReasonAsync(Question.Id, SelectedErrorReason);
        ShowReasonPicker = false;
        ReasonFeedback = $"Hata nedeni kaydedildi: {SelectedErrorReason}. Tekrar listesinde görünecek.";
        _onAnswered();
    }
}

public sealed partial class ExerciseViewModel(LessonExerciseItem exercise) : ObservableObject
{
    public LessonExerciseItem Exercise { get; } = exercise;

    [ObservableProperty] private bool isAnswerVisible;

    [RelayCommand]
    private void ToggleAnswer() => IsAnswerVisible = !IsAnswerVisible;

    [RelayCommand]
    private void CopyCode()
    {
        var text = string.IsNullOrWhiteSpace(Exercise.Solution)
            ? Exercise.Answer
            : Exercise.Answer + Environment.NewLine + Exercise.Solution;
        Clipboard.SetText(text);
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
    [ObservableProperty] private bool isDone;

    public DueReviewViewModel(LearningReviewItem item, EducationContentService service, Func<Task> onChanged)
        : this(service, onChanged)
    {
        Item = item;
        CanAnswerQuestion = item.HasQuestion && !item.IsMastered;
        ShowRatings = !item.HasQuestion || item.IsMastered;
    }

    /// <summary>Seçenek metinleri veritabanındaki gerçek sorudan yüklenir.</summary>
    public async Task InitializeAsync()
    {
        if (!Item.HasQuestion)
        {
            return;
        }

        try
        {
            Choices = await service.GetQuestionChoicesAsync(Item.QuestionId!.Value);
        }
        catch (Exception ex)
        {
            FeedbackIsError = true;
            Feedback = "Soru seçenekleri yüklenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task AnswerAsync(string letter)
    {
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
        }
    }

    [RelayCommand]
    private async Task RateAsync(string qualityText)
    {
        if (!int.TryParse(qualityText, out var quality))
        {
            FeedbackIsError = true;
            Feedback = "Geçersiz tekrar değerlendirmesi.";
            return;
        }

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
        }
    }
}

public sealed partial class LearningHubViewModel : ObservableObject
{
    private readonly EducationContentService _service;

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

    public async Task LoadAsync()
    {
        Tracks = await _service.GetTracksAsync();
        ReviewHistory = await _service.GetReviewHistoryAsync();
        await LoadDueReviewsAsync();
        if (SelectedTrack is null && Tracks.Count > 0)
        {
            SelectedTrack = Tracks[0];
        }

        await LoadTopicsAsync();
        if (SelectedTopic is not null)
        {
            await LoadDetailAsync(SelectedTopic.Key);
            if (StatusMessage == "Bir konu seçerek başlayın.")
            {
                StatusMessage = "Konu hazır. Anlatımı inceleyip alıştırmaları çözebilirsiniz.";
            }
        }
    }

    [RelayCommand]
    private async Task SelectTrackAsync(ContentTrackItem track)
    {
        SelectedTrack = track;
        SelectedTopic = null;
        Detail = null;
        ShowReviewPanel = false;
        await LoadTopicsAsync();
    }

    [RelayCommand]
    private async Task SelectTopicAsync(TopicListItem topic)
    {
        SelectedTopic = topic;
        ShowReviewPanel = false;
        await LoadDetailAsync(topic.Key);
    }

    [RelayCommand]
    private async Task SetStatusAsync(string status)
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
        await LoadAsync();
    }

    [RelayCommand]
    private async Task SaveNoteAsync()
    {
        if (SelectedTopic is null) return;
        await _service.SaveNoteAsync(SelectedTopic.Key, Note);
        StatusMessage = "Kişisel notunuz kaydedildi.";
        await LoadReviewAsync();
    }

    [RelayCommand]
    private async Task MarkExerciseAsync()
    {
        if (SelectedTopic is null) return;
        await _service.MarkExerciseSolvedAsync(SelectedTopic.Key);
        StatusMessage = "Alıştırma çalışıldı olarak kaydedildi.";
        await LoadAsync();
    }

    [RelayCommand]
    private async Task ToggleFavoriteAsync(ResourceItem resource)
    {
        await _service.ToggleFavoriteAsync(resource.Id);
        StatusMessage = resource.IsFavorite
            ? $"'{resource.Title}' favorilerden çıkarıldı."
            : $"'{resource.Title}' favorilere eklendi.";
        await LoadDetailAsync(SelectedTopic?.Key ?? "");
        await LoadReviewAsync();
    }

    [RelayCommand]
    private async Task OpenResourceAsync(ResourceItem resource)
    {
        if (!EducationLinkOpener.Open(resource.Url))
        {
            StatusMessage = "Bağlantı güvenli olmadığı için açılmadı (yalnızca http/https).";
            return;
        }

        await _service.MarkResourceOpenedAsync(resource.Id, SelectedTopic?.Key);
        StatusMessage = $"'{resource.Title}' tarayıcıda açıldı. İzlediyseniz ayrıca işaretleyin.";
        await LoadDetailAsync(SelectedTopic?.Key ?? "");
    }

    [RelayCommand]
    private async Task MarkVideoWatchedAsync(ResourceItem resource)
    {
        if (SelectedTopic is null)
        {
            StatusMessage = "Önce bir konu seçin.";
            return;
        }

        await _service.MarkVideoWatchedAsync(SelectedTopic.Key);
        StatusMessage = $"'{resource.Title}' için video izleme ayrıca kaydedildi.";
        await LoadDetailAsync(SelectedTopic.Key);
    }

    [RelayCommand]
    private async Task RefreshAsync() => await LoadAsync();

    [RelayCommand]
    private async Task ShowReviewAsync()
    {
        ShowReviewPanel = true;
        await LoadReviewAsync();
        await LoadDueReviewsAsync();
    }

    private async Task LoadTopicsAsync()
    {
        Topics = SelectedTrack is null
            ? []
            : await _service.GetTopicsAsync(SelectedTrack.Key);
        if (SelectedTopic is null && Topics.Count > 0)
        {
            SelectedTopic = Topics[0];
        }
    }

    private async Task LoadDetailAsync(string topicKey)
    {
        if (string.IsNullOrEmpty(topicKey))
        {
            Detail = null;
            return;
        }

        Detail = await _service.GetTopicAsync(topicKey);
        if (Detail is null)
        {
            return;
        }

        Note = Detail.Note;
        QuizQuestions = Detail.Questions
            .Select(q => new QuizQuestionViewModel(q, _service, () => _ = RefreshAfterQuizAsync())).ToList();
        Exercises = Detail.Exercises.Select(e => new ExerciseViewModel(e)).ToList();
    }

    private async Task RefreshAfterQuizAsync()
    {
        await RefreshProgressAsync();
        StatusMessage = "Mini test yanıtı kaydedildi.";
    }

    private async Task RefreshProgressAsync()
    {
        await LoadTopicsAsync();
        var key = SelectedTopic?.Key;
        if (!string.IsNullOrEmpty(key))
        {
            var fresh = await _service.GetTopicAsync(key);
            if (fresh is not null && Detail is not null)
            {
                Detail = Detail with { Progress = fresh.Progress };
            }
        }

        ReviewHistory = await _service.GetReviewHistoryAsync();
        await LoadDueReviewsAsync();
    }

    private async Task LoadDueReviewsAsync()
    {
        var items = await _service.GetDueReviewsAsync();
        var reviews = new List<DueReviewViewModel>();
        foreach (var item in items)
        {
            var review = new DueReviewViewModel(item, _service, () => _ = RefreshProgressAsync());
            await review.InitializeAsync();
            reviews.Add(review);
        }
        DueReviews = reviews;
        DueCount = DueReviews.Count;
        ReviewButtonLabel = $"Tekrar listesi ({DueCount})";
    }

    private async Task LoadReviewAsync() => ReviewHistory = await _service.GetReviewHistoryAsync();
}
