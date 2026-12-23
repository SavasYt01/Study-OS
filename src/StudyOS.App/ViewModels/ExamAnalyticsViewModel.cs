using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>Faz 7: YKS sekmesi. Hedefler + deneme listesi + net trendi + ders kırılımı. Puan/sıralama tahmini üretmez.</summary>
public sealed partial class ExamAnalyticsViewModel : ObservableObject
{
    private readonly ExamAnalyticsService _service;

    public ExamAnalyticsViewModel(ExamAnalyticsService service) => _service = service;

    public ObservableCollection<ExamTargetRow> Targets { get; } = [];
    public ObservableCollection<ExamSummaryRow> Exams { get; } = [];
    public ObservableCollection<ExamNetTrendPoint> Trend { get; } = [];
    public ObservableCollection<SubjectNetTrendRow> SubjectTrends { get; } = [];
    public ObservableCollection<ExamSubjectResultRow> SelectedExamBreakdown { get; } = [];
    public ObservableCollection<ExamSubjectInput> NewExamSubjects { get; } = [];
    public ObservableCollection<WeeklyGoalRow> WeeklyGoals { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private ExamSummaryRow? selectedExam;
    [ObservableProperty] private string hasDataMessage = string.Empty;
    [ObservableProperty] private bool hasExams;

    // Hedef formu
    [ObservableProperty] private string targetExamType = "tyt";
    [ObservableProperty] private string targetYearText = string.Empty;
    [ObservableProperty] private string targetDateText = string.Empty;
    [ObservableProperty] private string targetNetText = string.Empty;
    [ObservableProperty] private string targetDepartment = string.Empty;
    [ObservableProperty] private string targetUniversity = string.Empty;

    // Deneme ekleme formu
    [ObservableProperty] private string newExamName = string.Empty;
    [ObservableProperty] private string newExamType = "tyt";
    [ObservableProperty] private string newExamDate = DateTime.Today.ToString("dd.MM.yyyy", CultureInfo.GetCultureInfo("tr-TR"));
    [ObservableProperty] private string newSubjectName = string.Empty;
    [ObservableProperty] private string newSubjectCorrect = "0";
    [ObservableProperty] private string newSubjectWrong = "0";
    [ObservableProperty] private string newSubjectBlank = "0";

    // Haftalık hedef formu
    [ObservableProperty] private string newGoalTitle = string.Empty;
    [ObservableProperty] private string newGoalMinutes = string.Empty;
    [ObservableProperty] private string newGoalCount = string.Empty;
    [ObservableProperty] private string weekProgressSummary = string.Empty;

    public bool IsIdle => !IsLoading;
    public bool HasSelectedExam => SelectedExam is not null;

    partial void OnIsLoadingChanged(bool value)
    {
        OnPropertyChanged(nameof(IsIdle));
        LoadCommand.NotifyCanExecuteChanged();
        SaveTargetCommand.NotifyCanExecuteChanged();
        AddExamCommand.NotifyCanExecuteChanged();
        AddSubjectRowCommand.NotifyCanExecuteChanged();
        SaveGoalCommand.NotifyCanExecuteChanged();
    }
    partial void OnSelectedExamChanged(ExamSummaryRow? value) => OnPropertyChanged(nameof(HasSelectedExam));

    [RelayCommand(CanExecute = nameof(IsIdle))]
    public async Task LoadAsync()
    {
        if (IsLoading) return;
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            Targets.Clear();
            foreach (var target in await _service.GetTargetsAsync()) Targets.Add(target);

            Exams.Clear();
            var exams = await _service.GetExamListAsync();
            HasExams = exams.Count > 0;
            foreach (var exam in exams) Exams.Add(exam);

            Trend.Clear();
            foreach (var point in await _service.GetNetTrendAsync()) Trend.Add(point);

            SubjectTrends.Clear();
            foreach (var row in await _service.GetSubjectTrendsAsync()) SubjectTrends.Add(row);

            HasDataMessage = HasExams
                ? $"Toplam {Exams.Count} deneme kaydı gösteriliyor (son 20)."
                : "Henüz deneme kaydı yok. Aşağıdaki formdan deneme sonucu ekleyebilirsin.";

            var weekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Today));
            WeeklyGoals.Clear();
            foreach (var goal in await _service.GetGoalsForWeekAsync(weekStart)) WeeklyGoals.Add(goal);
            var actualMinutes = (int)await _service.GetActualMinutesForWeekAsync(weekStart);
            var doneTasks = await _service.GetDoneTaskCountForWeekAsync(weekStart);
            WeekProgressSummary = WeeklyGoals.Count == 0
                ? "Bu hafta için hedef eklenmedi."
                : $"Gerçek ilerleme: {actualMinutes} dk oturum · {doneTasks} tamamlanmış görev (gerçek kayıtlardan).";
        }
        catch (Exception ex)
        {
            ErrorMessage = "YKS verileri yüklenemedi: " + ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    public async Task SaveTargetAsync()
    {
        ErrorMessage = null;
        try
        {
            int? year = int.TryParse(TargetYearText, out var y) && y > 2000 && y < 2100 ? y : null;
            DateOnly? date = null;
            if (DateOnly.TryParseExact(TargetDateText, ["dd.MM.yyyy", "yyyy-MM-dd"],
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                date = parsed;
            }
            else if (!string.IsNullOrWhiteSpace(TargetDateText))
            {
                ErrorMessage = "Hedef tarih biçimi anlaşılmadı (gg.aa.yyyy kullan).";
                return;
            }
            double? net = double.TryParse(TargetNetText, NumberStyles.Any, CultureInfo.InvariantCulture, out var n) ? n : null;

            await _service.SaveTargetAsync(TargetExamType, year, date, net, TargetDepartment, TargetUniversity, null);
            TargetYearText = TargetDateText = TargetNetText = TargetDepartment = TargetUniversity = string.Empty;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Hedef kaydedilemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    public async Task DeleteTargetAsync(long id)
    {
        try
        {
            await _service.DeleteTargetAsync(id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Hedef silinemedi: " + ex.Message;
        }
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    public void AddSubjectRow()
    {
        if (string.IsNullOrWhiteSpace(NewSubjectName)) return;
        if (!TryParseCount(NewSubjectCorrect, out var correct) ||
            !TryParseCount(NewSubjectWrong, out var wrong) ||
            !TryParseCount(NewSubjectBlank, out var blank))
        {
            ErrorMessage = "Ders doğru, yanlış ve boş değerleri 0 veya daha büyük geçerli sayılar olmalı.";
            return;
        }
        ErrorMessage = null;
        NewExamSubjects.Add(new ExamSubjectInput(
            NewSubjectName.Trim(), correct, wrong, blank));
        NewSubjectName = string.Empty;
        NewSubjectCorrect = "0";
        NewSubjectWrong = "0";
        NewSubjectBlank = "0";
    }

    [RelayCommand]
    public void RemoveSubjectRow(ExamSubjectInput row)
    {
        NewExamSubjects.Remove(row);
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    public async Task AddExamAsync()
    {
        ErrorMessage = null;
        try
        {
            if (string.IsNullOrWhiteSpace(NewExamName))
            {
                ErrorMessage = "Deneme adı boş olamaz.";
                return;
            }
            if (!DateOnly.TryParseExact(NewExamDate, ["dd.MM.yyyy", "yyyy-MM-dd"],
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var examDate))
            {
                ErrorMessage = "Deneme tarihi biçimi anlaşılmadı (gg.aa.yyyy kullan).";
                return;
            }
            if (!TryParseCount(NewSubjectCorrect, out var correct) ||
                !TryParseCount(NewSubjectWrong, out var wrong) ||
                !TryParseCount(NewSubjectBlank, out var blank) ||
                NewExamSubjects.Any(row => !IsValidCount(row.Correct) ||
                    !IsValidCount(row.Wrong) || !IsValidCount(row.Blank)))
            {
                ErrorMessage = "Deneme doğru, yanlış ve boş değerleri 0 veya daha büyük geçerli sayılar olmalı.";
                return;
            }
            var subjects = NewExamSubjects.Count > 0 ? NewExamSubjects.ToList() : null;
            if (subjects is not null)
            {
                // Formda ayrı toplam alanı yerine ders satırları kaynak: toplamları
                // açıkça aynı kırılımdan türet, servis de tutarlılığı doğrulasın.
                correct = subjects.Sum(subject => subject.Correct);
                wrong = subjects.Sum(subject => subject.Wrong);
                blank = subjects.Sum(subject => subject.Blank);
            }
            await _service.AddExamAsync(
                NewExamName, NewExamType, examDate, correct, wrong, blank, subjects);
            NewExamName = string.Empty;
            NewExamSubjects.Clear();
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Deneme kaydedilemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    public async Task ShowBreakdownAsync(long examId)
    {
        try
        {
            SelectedExam = Exams.FirstOrDefault(e => e.Id == examId);
            SelectedExamBreakdown.Clear();
            foreach (var row in await _service.GetSubjectBreakdownAsync(examId))
            {
                SelectedExamBreakdown.Add(row);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ders kırılımı yüklenemedi: " + ex.Message;
        }
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    public async Task SaveGoalAsync()
    {
        ErrorMessage = null;
        try
        {
            if (string.IsNullOrWhiteSpace(NewGoalTitle))
            {
                ErrorMessage = "Haftalık hedef başlığı boş olamaz.";
                return;
            }
            int? minutes = int.TryParse(NewGoalMinutes, out var m) && m > 0 ? m : null;
            int? count = int.TryParse(NewGoalCount, out var c) && c > 0 ? c : null;
            if (minutes is null && count is null)
            {
                ErrorMessage = "En az bir hedef gir: dakika veya görev sayısı.";
                return;
            }
            await _service.SaveGoalAsync(PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Today)),
                NewGoalTitle, minutes, count, null);
            NewGoalTitle = NewGoalMinutes = NewGoalCount = string.Empty;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Haftalık hedef kaydedilemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    public async Task DeleteGoalAsync(long id)
    {
        try
        {
            await _service.DeleteGoalAsync(id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Haftalık hedef silinemedi: " + ex.Message;
        }
    }

    private static bool TryParseCount(string? text, out double value)
    {
        var parsed = double.TryParse(text?.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out value)
            || double.TryParse(text?.Trim(), NumberStyles.Any, new CultureInfo("tr-TR"), out value);
        return parsed && IsValidCount(value);
    }

    private static bool IsValidCount(double value) => double.IsFinite(value) && value >= 0;
}
