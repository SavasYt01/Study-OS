using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;

namespace StudyOS.App.ViewModels;

public sealed record MathQuestion(string Prompt, int Answer);

/// <summary>
/// Mental aritmetik drill: kafadan işlem; yüksek tekrarlı, odaklı sayısal pratik
/// çalışma belleği ve bilişsel kontrolü güçlendirir (transfer sayısal alana yoğundur).
/// </summary>
public partial class MathDrillViewModel : ObservableObject
{
    private readonly EntityRepository _entities;
    private readonly Stopwatch _stopwatch = new();

    public const int QuestionCount = 10;

    public event Action<string, int>? SessionCompleted;

    public MathDrillViewModel(EntityRepository entities) => _entities = entities;

    [ObservableProperty] private bool isActive;
    [ObservableProperty] private string level = "1";
    [ObservableProperty] private MathQuestion? currentQuestion;
    [ObservableProperty] private string answerInput = string.Empty;
    [ObservableProperty] private int questionIndex;
    [ObservableProperty] private int score;
    [ObservableProperty] private string feedback = string.Empty;
    [ObservableProperty] private bool lastAnswerCorrect;

    private List<MathQuestion> _questions = [];

    public IReadOnlyList<string> LevelOptions { get; } = ["1", "2", "3"];
    public string ProgressLabel => $"Soru {Math.Min(QuestionIndex + 1, QuestionCount)}/{QuestionCount} · Skor: {Score}";

    [RelayCommand]
    public void Start()
    {
        _questions = Enumerable.Range(0, QuestionCount)
            .Select(_ => BuildQuestion(Math.Clamp(int.Parse(Level), 1, 3)))
            .ToList();
        QuestionIndex = 0;
        Score = 0;
        Feedback = string.Empty;
        AnswerInput = string.Empty;
        IsActive = true;
        CurrentQuestion = _questions[0];
        _stopwatch.Restart();
        OnPropertyChanged(nameof(ProgressLabel));
    }

    /// <summary>Seviyeye göre tek soru üretir; cevap her zaman işlemin gerçek sonucudur (saf, test edilebilir).</summary>
    public static MathQuestion BuildQuestion(int level)
    {
        var r = Random.Shared;
        return level switch
        {
            1 => r.Next(2) == 0
                ? Add(r.Next(12, 98), r.Next(12, 98))
                : Subtract(Math.Max(r.Next(40, 199), 60), r.Next(12, 59)),
            2 => r.Next(2) == 0
                ? Multiply(r.Next(3, 13), r.Next(3, 13))
                : Add(r.Next(101, 499), r.Next(101, 499)),
            _ => r.Next(3) switch
            {
                0 => Multiply(r.Next(12, 30), r.Next(12, 30)),
                1 => Subtract(r.Next(600, 1999), r.Next(101, 599)),
                _ => Percent(r.Next(2, 6) * 10, r.Next(2, 26) * 100)
            }
        };

        static MathQuestion Add(int a, int b) => new($"{a} + {b} = ?", a + b);
        static MathQuestion Subtract(int a, int b) => new($"{a} − {b} = ?", a - b);
        static MathQuestion Multiply(int a, int b) => new($"{a} × {b} = ?", a * b);
        static MathQuestion Percent(int p, int of) => new($"%{p} × {of} = ?", of * p / 100);
    }

    [RelayCommand]
    private void Submit()
    {
        if (!IsActive || CurrentQuestion is not { } question) return;
        if (!int.TryParse(AnswerInput.Trim(), out var answer))
        {
            Feedback = "Bir sayı yaz.";
            return;
        }

        LastAnswerCorrect = answer == question.Answer;
        if (LastAnswerCorrect) Score++;
        Feedback = LastAnswerCorrect ? "Doğru! ✔" : $"Yanlış. Doğrusu: {question.Answer}";

        QuestionIndex++;
        if (QuestionIndex >= QuestionCount)
        {
            Finish();
            return;
        }
        CurrentQuestion = _questions[QuestionIndex];
        AnswerInput = string.Empty;
        OnPropertyChanged(nameof(ProgressLabel));
    }

    private void Finish()
    {
        IsActive = false;
        _stopwatch.Stop();
        CurrentQuestion = null;
        Feedback = $"Bitti! {Score}/{QuestionCount} doğru · {_stopwatch.Elapsed.TotalSeconds:0} saniye.";
        var minutes = Math.Max(1, (int)Math.Round(_stopwatch.Elapsed.TotalMinutes));
        SessionCompleted?.Invoke("math", minutes);
    }

    [RelayCommand]
    private void Cancel()
    {
        if (!IsActive) return;
        IsActive = false;
        CurrentQuestion = null;
        Feedback = "Drill iptal edildi.";
        _stopwatch.Reset();
    }
}
