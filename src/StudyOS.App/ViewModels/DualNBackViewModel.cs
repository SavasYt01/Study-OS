using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Dual N-Back: konum (3×3 ızgara) + harf çift akışı; N adım önceki uyaranla eşleşme kararı.
/// Kanıt: n-back antrenmanının akıcı zekâya küçük ama anlamlı transferi (meta-analiz, 20 çalışma).
/// </summary>
public partial class DualNBackViewModel : ObservableObject
{
    private readonly EntityRepository _entities;
    private readonly Stopwatch _stopwatch = new();

    public const int TrialCount = 20;
    public static readonly string[] Letters = ["C", "H", "K", "L", "Q", "R", "S", "T"];

    /// <summary>Oturum tamamlandığında (kategori, dakika) ile bildirim verir.</summary>
    public event Action<string, int>? SessionCompleted;

    public DualNBackViewModel(EntityRepository entities) => _entities = entities;

    /// <summary>3×3 ızgaradaki tek hücre; yalnızca aktif hücre dolu görünür.</summary>
    public sealed partial class NBackCell : ObservableObject
    {
        public int Index { get; }

        public NBackCell(int index) => Index = index;

        [ObservableProperty] private bool isCurrent;
        [ObservableProperty] private string letter = string.Empty;
    }

    [ObservableProperty] private bool isActive;
    [ObservableProperty] private int level = 2;
    [ObservableProperty] private string currentLetter = string.Empty;
    [ObservableProperty] private int trialIndex;
    [ObservableProperty] private int hits;
    [ObservableProperty] private int falseAlarms;
    [ObservableProperty] private int misses;
    [ObservableProperty] private string feedback = string.Empty;
    [ObservableProperty] private bool positionMatchedThisTrial;
    [ObservableProperty] private bool letterMatchedThisTrial;

    // Sinyaller: mevcut uyaran N adım öncekiyle eşleşiyor mu (yalnızca tam test için görünür).
    public bool CurrentPositionIsMatch { get; private set; }
    public bool CurrentLetterIsMatch { get; private set; }

    private readonly List<(int position, string letter, bool posMatch, bool letterMatch,
        bool posResponse, bool letterResponse)> _trials = [];

    public ObservableCollection<NBackCell> Cells { get; } =
        new(Enumerable.Range(0, 9).Select(i => new NBackCell(i)));

    public IReadOnlyList<string> LevelOptions { get; } = ["2", "3"];

    [RelayCommand]
    public void Start()
    {
        Level = Math.Clamp(Level, 2, 3);
        CurrentLetter = string.Empty;
        TrialIndex = 0;
        Hits = 0;
        FalseAlarms = 0;
        Misses = 0;
        Feedback = string.Empty;
        PositionMatchedThisTrial = false;
        LetterMatchedThisTrial = false;
        _trials.Clear();
        ClearCells();
        IsActive = true;
        _stopwatch.Restart();
        Tick();
    }

    [RelayCommand]
    public void Stop()
    {
        if (!IsActive) return;
        Finish("Oturum erken bitirildi.");
    }

    /// <summary>Bir sonraki uyaranı üretir; önceki denemenin cevapsız eşleşmelerini kaçırma sayar.
    /// UI'da DispatcherTimer/async döngü ile, testlerde doğrudan çağrılır.</summary>
    public void Tick()
    {
        if (!IsActive) return;

        if (_trials.Count > 0)
        {
            var last = _trials[^1];
            if (last.posMatch && !last.posResponse) Misses++;
            if (last.letterMatch && !last.letterResponse) Misses++;
        }

        if (TrialIndex >= TrialCount)
        {
            Finish("Oturum tamamlandı!");
            return;
        }

        var n = Level;
        var posMatch = _trials.Count >= n && Random.Shared.Next(100) < 30;
        var letterMatch = _trials.Count >= n && Random.Shared.Next(100) < 30;

        var position = posMatch
            ? _trials[^n].position
            : DrawDifferentPosition(_trials.Count >= n ? _trials[^n].position : -1);
        var letter = letterMatch
            ? _trials[^n].letter
            : Letters[Random.Shared.Next(Letters.Length)];
        if (!letterMatch && _trials.Count >= n && letter == _trials[^n].letter)
            letter = Letters[(Array.IndexOf(Letters, letter) + 1) % Letters.Length];

        PositionMatchedThisTrial = false;
        LetterMatchedThisTrial = false;
        CurrentPositionIsMatch = posMatch;
        CurrentLetterIsMatch = letterMatch;
        _trials.Add((position, letter, posMatch, letterMatch, false, false));

        CurrentLetter = letter;
        ClearCells();
        Cells[position].IsCurrent = true;
        Cells[position].Letter = letter;
        TrialIndex++;
        OnPropertyChanged(nameof(TrialProgressLabel));
    }

    private void ClearCells()
    {
        foreach (var cell in Cells)
        {
            cell.IsCurrent = false;
            cell.Letter = string.Empty;
        }
    }

    private static int DrawDifferentPosition(int notThis)
    {
        var p = Random.Shared.Next(9);
        while (p == notThis) p = Random.Shared.Next(9);
        return p;
    }

    [RelayCommand]
    private void RespondPosition()
    {
        if (!IsActive || _trials.Count == 0 || PositionMatchedThisTrial) return;
        PositionMatchedThisTrial = true;
        var last = _trials[^1];
        _trials[^1] = last with { posResponse = true };
        if (last.posMatch) Hits++; else FalseAlarms++;
    }

    [RelayCommand]
    private void RespondLetter()
    {
        if (!IsActive || _trials.Count == 0 || LetterMatchedThisTrial) return;
        LetterMatchedThisTrial = true;
        var last = _trials[^1];
        _trials[^1] = last with { letterResponse = true };
        if (last.letterMatch) Hits++; else FalseAlarms++;
    }

    private void Finish(string message)
    {
        IsActive = false;
        _stopwatch.Stop();
        Feedback = $"{message} Doğru: {Hits} · Kaçırma: {Misses} · Yanlış alarm: {FalseAlarms}";
        var minutes = Math.Max(1, (int)Math.Round(_stopwatch.Elapsed.TotalMinutes));
        SessionCompleted?.Invoke("memory", minutes);
    }

    public string TrialProgressLabel => $"Deneme {Math.Min(TrialIndex, TrialCount)}/{TrialCount} · N={Level}";
}
