using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Services;
using StudyOS.App.Models;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

/// <summary>Karma test kapsamı seçeneği; "" tüm rotaları temsil eder.</summary>
public sealed record MixedQuizTrackOption(string Key, string Title, int QuestionCount)
{
    public string Label => Key.Length == 0
        ? $"Tüm rotalar ({QuestionCount} soru)"
        : $"{Title} ({QuestionCount} soru)";

    /// <summary>
    /// ComboBox seçim kutusu özel şablonunda DisplayMemberPath yerine
    /// ToString çağırır; ham record metni ("MixedQuizTrackOption { Key = ... }")
    /// yerine okunur etiket görünür.
    /// </summary>
    public override string ToString() => Label;
}

/// <summary>
/// Faz 26: Karma Test — soru bankasından rastgele seçilen gerçek sorularla
/// çoktan seçmeli test. Her cevap gerçek <c>question_attempts</c> kaydına ve
/// yanlışlarda inceleme kuyruğuna yazılır (yanlışlarım/tekrar akışı beslenir).
/// Sahete soru veya sahte sonuç üretilmez.
/// </summary>
public sealed partial class MixedQuizViewModel : ObservableObject
{
    private readonly QuestionBankService _bank;
    private readonly EducationContentService _content;

    private IReadOnlyList<BankQuestion> _questions = [];
    private string _chosenOption = "";

    public MixedQuizViewModel(QuestionBankService bank, EducationContentService content)
    {
        _bank = bank;
        _content = content;
    }

    public ObservableCollection<MixedQuizTrackOption> TrackOptions { get; } = [];

    public IReadOnlyList<int> CountOptions { get; } = [10, 20, 30];

    // ---- Kurulum ----
    [ObservableProperty] private string selectedTrackKey = "";
    [ObservableProperty] private int selectedCount = 10;
    [ObservableProperty] private bool onlyUnanswered;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? setupStatus;
    [ObservableProperty] private bool isSetupVisible = true;
    [ObservableProperty] private bool hasQuestions;

    // ---- Test ----
    [ObservableProperty] private bool isQuizVisible;
    [ObservableProperty] private int currentIndex;
    [ObservableProperty] private BankQuestion? currentQuestion;
    [ObservableProperty] private bool isAnswered;
    [ObservableProperty] private bool wasCorrect;
    [ObservableProperty] private string feedbackText = "";
    [ObservableProperty] private int correctCount;
    [ObservableProperty] private int wrongCount;

    // ---- Sonuç ----
    [ObservableProperty] private bool isResultVisible;

    public string ProgressLabel => _questions.Count == 0
        ? ""
        : $"Soru {Math.Min(CurrentIndex + 1, _questions.Count)} / {_questions.Count}";

    public string ScoreLabel => $"{CorrectCount} doğru · {WrongCount} yanlış";

    public string ResultLabel => CorrectCount + WrongCount == 0
        ? "Test tamamlanmadı."
        : $"Başarı: %{CorrectCount * 100 / (CorrectCount + WrongCount)}";

    public string OptionAState => OptionState("A");
    public string OptionBState => OptionState("B");
    public string OptionCState => OptionState("C");
    public string OptionDState => OptionState("D");

    private string OptionState(string option)
    {
        if (!IsAnswered || CurrentQuestion is null) return "Normal";
        if (option == CurrentQuestion.CorrectOption) return "Correct";
        if (option == _chosenOption) return "Wrong";
        return "Normal";
    }

    [RelayCommand]
    public async Task LoadSetupAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var tracks = await _bank.GetTrackOptionsAsync();
            TrackOptions.Clear();
            var total = tracks.Sum(t => t.QuestionCount);
            TrackOptions.Add(new MixedQuizTrackOption("", "Tüm rotalar", total));
            foreach (var track in tracks)
            {
                TrackOptions.Add(new MixedQuizTrackOption(track.Key, track.Title, track.QuestionCount));
            }
            HasQuestions = total > 0;
            SetupStatus = total == 0
                ? "Soru bankası boş; önce konu içerikleri yüklenmeli."
                : $"{total} soru hazır — kapsam ve soru sayısı seç.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Soru bankası okunamadı: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task StartAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var questions = await _bank.GetRandomQuestionsAsync(
                SelectedCount,
                string.IsNullOrWhiteSpace(SelectedTrackKey) ? null : SelectedTrackKey,
                OnlyUnanswered);
            if (questions.Count == 0)
            {
                ErrorMessage = OnlyUnanswered
                    ? "Bu kapsamda çözülmemiş soru kalmadı; filtreyi kaldırıp tekrar dene."
                    : "Seçilen kapsamda soru yok; başka bir kapsam seç.";
                return;
            }

            _questions = questions;
            CorrectCount = 0;
            WrongCount = 0;
            CurrentIndex = 0;
            IsAnswered = false;
            IsResultVisible = false;
            IsSetupVisible = false;
            IsQuizVisible = true;
            ShowCurrentQuestion();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Test başlatılamadı: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ShowCurrentQuestion()
    {
        CurrentQuestion = _questions[CurrentIndex];
        IsAnswered = false;
        WasCorrect = false;
        FeedbackText = "";
        OnPropertyChanged(nameof(ProgressLabel));
        OnPropertyChanged(nameof(OptionAState));
        OnPropertyChanged(nameof(OptionBState));
        OnPropertyChanged(nameof(OptionCState));
        OnPropertyChanged(nameof(OptionDState));
    }

    [RelayCommand]
    public async Task AnswerAsync(string? option)
    {
        var normalized = (option ?? "").Trim().ToUpperInvariant();
        if (IsAnswered || CurrentQuestion is null) return;
        if (normalized is not ("A" or "B" or "C" or "D")) return;

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            QuizResult result = await _content.AnswerQuizAsync(CurrentQuestion.Id, normalized);
            _chosenOption = normalized;
            IsAnswered = true;
            WasCorrect = result.IsCorrect;
            if (result.IsCorrect)
            {
                CorrectCount++;
                FeedbackText = "Doğru! " +
                    (CurrentQuestion.GetOptionExplanation(normalized) ?? result.Explanation ?? "").Trim();
            }
            else
            {
                WrongCount++;
                FeedbackText = "Yanlış. " + TeachingFeedbackService.BuildQuizWrongFeedback(
                    normalized,
                    CurrentQuestion.GetOptionText(normalized),
                    result.CorrectOption,
                    CurrentQuestion.GetOptionText(result.CorrectOption),
                    result.Explanation,
                    result.ChosenOptionExplanation);
            }

            OnPropertyChanged(nameof(ScoreLabel));
            OnPropertyChanged(nameof(OptionAState));
            OnPropertyChanged(nameof(OptionBState));
            OnPropertyChanged(nameof(OptionCState));
            OnPropertyChanged(nameof(OptionDState));
        }
        catch (Exception ex)
        {
            ErrorMessage = "Cevap kaydedilemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Next()
    {
        if (!IsAnswered) return;
        if (CurrentIndex + 1 >= _questions.Count)
        {
            IsQuizVisible = false;
            IsResultVisible = true;
            OnPropertyChanged(nameof(ScoreLabel));
            OnPropertyChanged(nameof(ResultLabel));
            return;
        }
        CurrentIndex++;
        ShowCurrentQuestion();
    }

    [RelayCommand]
    public async Task RestartAsync()
    {
        IsResultVisible = false;
        IsQuizVisible = false;
        IsSetupVisible = true;
        ErrorMessage = null;
        await LoadSetupCommand.ExecuteAsync(null);
    }

    /// <summary>Sonuç ekranından yeni bir rastgele test başlatır.</summary>
    [RelayCommand]
    public async Task StartNewAsync()
    {
        IsResultVisible = false;
        await StartCommand.ExecuteAsync(null);
    }
}
