using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Karga benzeri kişisel yanlış soru bankası. Mevcut yanlış defteri kayıtlarını
/// korur; görsel, zorluk, tekrar geçmişi, filtreler ve yazdırılabilir kitapçık
/// aynı ekran içinde sunulur. Silme/görsel işlemleri servis katmanında güvenli
/// sırayla yürütülür.
/// </summary>
public sealed partial class WrongBookViewModel : ObservableObject
{
    private readonly WrongQuestionService _service;
    private readonly ExportService? _exportService;
    private readonly IDeleteConfirmation _confirmation;
    private readonly SemaphoreSlim _loadGate = new(1, 1);
    private bool _suppressSelection;
    private bool _suppressFilters;
    private bool _initialized;

    public WrongBookViewModel(WrongQuestionService service, IDeleteConfirmation? confirmation = null,
        ExportService? exportService = null)
    {
        _service = service;
        _exportService = exportService;
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
    }

    public string Title => "Yanlış Defterim";
    public string Description =>
        "Soruları görsel, zorluk ve hata nedeniyle sakla; tekrar geçmişini gör ve kitapçık olarak yazdır.";

    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private WrongQuestionLookupOption? selectedSubject;
    [ObservableProperty] private WrongQuestionLookupOption? selectedTopic;
    [ObservableProperty] private string selectedReason = "Tümü";
    [ObservableProperty] private string selectedDifficulty = "Tümü";
    [ObservableProperty] private string selectedMastery = "Tümü";
    // Faz 21 (P21-04): soru türü filtresi ve içerik konusu filtresi.
    [ObservableProperty] private string selectedQuestionType = "Tümü";
    [ObservableProperty] private string? selectedContentTopicKey;
    [ObservableProperty] private IReadOnlyList<WrongQuestionLookupOption> subjects = [];
    [ObservableProperty] private IReadOnlyList<WrongQuestionLookupOption> topics = [];
    [ObservableProperty] private IReadOnlyList<WrongQuestionTopicGroup> topicGroups = [];
    [ObservableProperty] private WrongQuestionTopicGroup? selectedTopicGroup;

    public ObservableCollection<WrongQuestionItem> Items { get; } = [];
    [ObservableProperty] private WrongQuestionItem? selectedItem;
    [ObservableProperty] private IReadOnlyList<WrongReasonSummaryRow> reasonSummary = [];
    [ObservableProperty] private IReadOnlyList<WrongQuestionTypeGroup> typeSummary = [];

    public bool HasReasonSummary => ReasonSummary.Count > 0;
    public bool HasTypeSummary => TypeSummary.Count > 0;

    [ObservableProperty] private bool isNew = true;
    [ObservableProperty] private long editingId;
    [ObservableProperty] private WrongQuestionLookupOption? editSubject;
    [ObservableProperty] private WrongQuestionLookupOption? editTopic;
    [ObservableProperty] private IReadOnlyList<WrongQuestionLookupOption> editTopics = [];
    [ObservableProperty] private string questionText = "";
    [ObservableProperty] private string mistakeReason = "Bilinmiyor";
    [ObservableProperty] private string difficulty = "Orta";
    [ObservableProperty] private string editQuestionType = WrongQuestionMetadata.TypeUnspecified;
    [ObservableProperty] private string source = "";
    [ObservableProperty] private string solutionNote = "";
    [ObservableProperty] private DateTime? editNextReviewDate = DateTime.Today.AddDays(1);
    [ObservableProperty] private string editInterval = "1";
    [ObservableProperty] private bool editIsMastered;
    [ObservableProperty] private string? existingQuestionImageRaw;
    [ObservableProperty] private string? existingQuestionImageAbsolutePath;
    [ObservableProperty] private string? existingSolutionImageRaw;
    [ObservableProperty] private string? existingSolutionImageAbsolutePath;
    [ObservableProperty] private string? pendingQuestionImageSource;
    [ObservableProperty] private string? pendingSolutionImageSource;
    [ObservableProperty] private bool removeQuestionImage;
    [ObservableProperty] private bool removeSolutionImage;

    [ObservableProperty] private string reviewResult = "Başarılı";
    [ObservableProperty] private string reviewNotes = "";
    [ObservableProperty] private IReadOnlyList<WrongQuestionReview> reviews = [];

    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;
    [ObservableProperty] private bool isBusy;

    public bool CanInteract => !IsBusy;
    public bool IsEmpty => Items.Count == 0;
    public bool HasSelection => EditingId > 0;
    public string FormTitle => IsNew ? "Yeni yanlış soru" : $"Soruyu düzenle · #{EditingId}";
    public string ItemCountLabel => $"{Items.Count} soru";
    public string SelectedCountLabel => $"{SelectedForPrintCount} seçili";
    public int SelectedForPrintCount => Items.Count(item => item.IsSelectedForPrint);

    public IReadOnlyList<string> ReasonOptions =>
        ["Tümü", .. ReviewSchedulingService.ErrorReasons];
    public IReadOnlyList<string> EditReasonOptions => ReviewSchedulingService.ErrorReasons;
    public IReadOnlyList<string> DifficultyOptions =>
        ["Tümü", .. WrongQuestionMetadata.DifficultyOptions];
    public IReadOnlyList<string> EditDifficultyOptions => WrongQuestionMetadata.DifficultyOptions;
    public IReadOnlyList<string> QuestionTypeOptions =>
        ["Tümü", .. WrongQuestionMetadata.QuestionTypeOptions];
    public IReadOnlyList<string> EditQuestionTypeOptions => WrongQuestionMetadata.QuestionTypeOptions;
    public IReadOnlyList<string> MasteryOptions => WrongQuestionMetadata.MasteryOptions;
    public IReadOnlyList<string> ReviewResultOptions => WrongQuestionMetadata.ResultOptions;

    public string? QuestionImagePreview =>
        !string.IsNullOrWhiteSpace(PendingQuestionImageSource)
            ? PendingQuestionImageSource
            : RemoveQuestionImage ? null : ExistingQuestionImageAbsolutePath;
    public string? SolutionImagePreview =>
        !string.IsNullOrWhiteSpace(PendingSolutionImageSource)
            ? PendingSolutionImageSource
            : RemoveSolutionImage ? null : ExistingSolutionImageAbsolutePath;
    public bool HasQuestionImagePreview => !string.IsNullOrWhiteSpace(QuestionImagePreview);
    public bool HasSolutionImagePreview => !string.IsNullOrWhiteSpace(SolutionImagePreview);
    public string QuestionImageStatus => ImageStatus(
        ExistingQuestionImageRaw, ExistingQuestionImageAbsolutePath, PendingQuestionImageSource, RemoveQuestionImage, "Soru görseli");
    public string SolutionImageStatus => ImageStatus(
        ExistingSolutionImageRaw, ExistingSolutionImageAbsolutePath, PendingSolutionImageSource, RemoveSolutionImage, "Çözüm görseli");

    public event Func<string?>? RequestQuestionImage;
    public event Func<string?>? RequestSolutionImage;

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(CanInteract));
    partial void OnIsNewChanged(bool value) => OnPropertyChanged(nameof(FormTitle));
    partial void OnEditingIdChanged(long value)
    {
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(FormTitle));
    }

    partial void OnSelectedItemChanged(WrongQuestionItem? value)
    {
        if (_suppressSelection || value is null) return;
        _ = LoadEditorGuardedAsync(value);
    }

    partial void OnSearchTextChanged(string value) => TriggerFilterLoad();
    partial void OnSelectedReasonChanged(string value) => TriggerFilterLoad();
    partial void OnSelectedDifficultyChanged(string value) => TriggerFilterLoad();
    partial void OnSelectedMasteryChanged(string value) => TriggerFilterLoad();
    partial void OnSelectedQuestionTypeChanged(string value) => TriggerFilterLoad();
    partial void OnSelectedSubjectChanged(WrongQuestionLookupOption? value) => TriggerFilterLoad();
    partial void OnSelectedTopicChanged(WrongQuestionLookupOption? value)
    {
        // Elle seçilen kişisel konu, içerik konusu filtresini geçersiz kılar.
        SelectedContentTopicKey = null;
        TriggerFilterLoad();
    }

    partial void OnEditSubjectChanged(WrongQuestionLookupOption? value)
    {
        if (!_initialized) return;
        _ = RefreshEditTopicsGuardedAsync(value?.Value);
    }

    partial void OnPendingQuestionImageSourceChanged(string? value)
    {
        OnPropertyChanged(nameof(QuestionImagePreview));
        OnPropertyChanged(nameof(HasQuestionImagePreview));
        OnPropertyChanged(nameof(QuestionImageStatus));
    }
    partial void OnPendingSolutionImageSourceChanged(string? value)
    {
        OnPropertyChanged(nameof(SolutionImagePreview));
        OnPropertyChanged(nameof(HasSolutionImagePreview));
        OnPropertyChanged(nameof(SolutionImageStatus));
    }
    partial void OnRemoveQuestionImageChanged(bool value)
    {
        OnPropertyChanged(nameof(QuestionImagePreview));
        OnPropertyChanged(nameof(HasQuestionImagePreview));
        OnPropertyChanged(nameof(QuestionImageStatus));
    }
    partial void OnRemoveSolutionImageChanged(bool value)
    {
        OnPropertyChanged(nameof(SolutionImagePreview));
        OnPropertyChanged(nameof(HasSolutionImagePreview));
        OnPropertyChanged(nameof(SolutionImageStatus));
    }

    private void TriggerFilterLoad()
    {
        if (!_initialized || _suppressFilters) return;
        _ = RunGuardedAsync(LoadCoreAsync, "Filtre uygulanamadı");
    }

    public Task LoadAsync() => RunGuardedAsync(LoadCoreAsync, "Yanlış defteri yüklenemedi");

    /// <summary>Tüm yanlış kayıtlarını CSV olarak Belgeler\StudyOS klasörüne aktarır.</summary>
    [RelayCommand]
    private async Task ExportCsvAsync()
    {
        if (_exportService is null)
        {
            StatusMessage = "Dışa aktarma bu ekranda kullanılamıyor.";
            return;
        }

        try
        {
            var path = await _exportService.ExportWrongBookAsync();
            StatusMessage = $"CSV kaydedildi: {path}";
        }
        catch (Exception exception)
        {
            StatusMessage = "Dışa aktarma başarısız: " + exception.Message;
        }
    }

    private async Task LoadCoreAsync()
    {
        await _loadGate.WaitAsync();
        try
        {
            await LoadLookupsCoreAsync();

            var filter = new WrongQuestionFilter(
                SearchText,
                SelectedSubject?.Value,
                SelectedTopic?.Value,
                SelectedReason,
                SelectedDifficulty,
                SelectedMastery,
                SelectedQuestionType,
                SelectedContentTopicKey);
            var items = await _service.ListAsync(filter);

            foreach (var item in Items) item.PropertyChanged -= OnItemPropertyChanged;
            Items.Clear();
            foreach (var item in items)
            {
                item.PropertyChanged += OnItemPropertyChanged;
                Items.Add(item);
            }

            TopicGroups = await _service.GetTopicGroupsAsync();

            // Hata türü dağılımı: açık (mastered değil) kayıtların nedenlerine göre
            // adetleri. Filtreden bağımsızdır; genel tabloyu gösterir.
            ReasonSummary = await _service.GetReasonSummaryAsync();
            OnPropertyChanged(nameof(HasReasonSummary));
            // Faz 21 (P21-04): soru türü dağılımı (ders/konu/tür analizinin üçüncü ayağı).
            TypeSummary = await _service.GetTypeGroupsAsync();
            OnPropertyChanged(nameof(HasTypeSummary));
            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(ItemCountLabel));
            OnPropertyChanged(nameof(SelectedForPrintCount));
            OnPropertyChanged(nameof(SelectedCountLabel));

            var match = EditingId > 0 ? Items.FirstOrDefault(item => item.Id == EditingId) : null;
            _suppressSelection = true;
            SelectedItem = match;
            _suppressSelection = false;

            if (!_initialized)
            {
                _initialized = true;
                if (Items.Count > 0)
                {
                    await LoadEditorAsync(Items[0]);
                }
                else
                {
                    StartNewCore();
                }
            }
            else if (EditingId > 0 && match is null)
            {
                StartNewCore();
            }
        }
        finally
        {
            _loadGate.Release();
        }
    }

    private async Task LoadLookupsCoreAsync()
    {
        Subjects = await _service.GetSubjectOptionsAsync();
        Topics = await _service.GetTopicOptionsAsync(null);

        _suppressFilters = true;
        try
        {
            if (SelectedSubject is not null &&
                !Subjects.Any(option => option.Value == SelectedSubject.Value))
            {
                SelectedSubject = Subjects.FirstOrDefault();
            }
            if (SelectedTopic is not null &&
                !Topics.Any(option => option.Value == SelectedTopic.Value))
            {
                SelectedTopic = Topics.FirstOrDefault();
            }
        }
        finally
        {
            _suppressFilters = false;
        }
    }

    private async Task RefreshEditTopicsGuardedAsync(long? subjectId)
    {
        try
        {
            await RefreshEditTopicsAsync(subjectId);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Konu listesi yüklenemedi: " + ex.Message;
        }
    }

    private async Task RefreshEditTopicsAsync(long? subjectId)
    {
        EditTopics = await _service.GetTopicOptionsAsync(subjectId);
        if (EditTopic is not null && !EditTopics.Any(option => option.Value == EditTopic.Value))
        {
            EditTopic = EditTopics.FirstOrDefault();
        }
    }

    private async Task LoadEditorGuardedAsync(WrongQuestionItem item)
    {
        try
        {
            await LoadEditorAsync(item);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Soru ayrıntısı yüklenemedi: " + ex.Message;
        }
    }

    private async Task LoadEditorAsync(WrongQuestionItem item)
    {
        ErrorMessage = null;
        StatusMessage = null;
        EditingId = item.Id;
        IsNew = false;
        EditSubject = Subjects.FirstOrDefault(option => option.Value == item.SubjectId)
                      ?? Subjects.FirstOrDefault();
        await RefreshEditTopicsAsync(EditSubject?.Value);
        EditTopic = EditTopics.FirstOrDefault(option => option.Value == item.TopicId)
                    ?? EditTopics.FirstOrDefault();
        QuestionText = item.QuestionText;
        MistakeReason = string.IsNullOrWhiteSpace(item.MistakeReason) ? "Bilinmiyor" : item.MistakeReason;
        Difficulty = item.DifficultyLabel;
        EditQuestionType = item.TypeLabel;
        Source = item.Source ?? "";
        SolutionNote = item.SolutionNote;
        EditNextReviewDate = DateTime.TryParse(item.NextReviewAt, out var due)
            ? due
            : DateTime.Today.AddDays(1);
        EditInterval = item.ReviewIntervalDays.ToString(CultureInfo.InvariantCulture);
        EditIsMastered = item.IsMastered;
        ExistingQuestionImageRaw = item.ImagePath;
        ExistingQuestionImageAbsolutePath = item.QuestionImageAbsolutePath;
        ExistingSolutionImageRaw = item.SolutionImagePath;
        ExistingSolutionImageAbsolutePath = item.SolutionImageAbsolutePath;
        PendingQuestionImageSource = null;
        PendingSolutionImageSource = null;
        RemoveQuestionImage = false;
        RemoveSolutionImage = false;
        Reviews = await _service.GetReviewsAsync(item.Id);
        ReviewNotes = "";
        NotifyImageProperties();
    }

    private void StartNewCore()
    {
        _suppressSelection = true;
        SelectedItem = null;
        _suppressSelection = false;
        EditingId = 0;
        IsNew = true;
        EditSubject = Subjects.FirstOrDefault();
        EditTopics = Topics;
        EditTopic = Topics.FirstOrDefault();
        QuestionText = "";
        MistakeReason = "Bilinmiyor";
        Difficulty = "Orta";
        EditQuestionType = WrongQuestionMetadata.TypeUnspecified;
        Source = "";
        SolutionNote = "";
        EditNextReviewDate = DateTime.Today.AddDays(1);
        EditInterval = "1";
        EditIsMastered = false;
        ExistingQuestionImageRaw = null;
        ExistingQuestionImageAbsolutePath = null;
        ExistingSolutionImageRaw = null;
        ExistingSolutionImageAbsolutePath = null;
        PendingQuestionImageSource = null;
        PendingSolutionImageSource = null;
        RemoveQuestionImage = false;
        RemoveSolutionImage = false;
        Reviews = [];
        ReviewNotes = "";
        ErrorMessage = null;
        NotifyImageProperties();
    }

    [RelayCommand]
    private void NewQuestion() => StartNewCore();

    [RelayCommand]
    private void Refresh() => _ = RunGuardedAsync(LoadCoreAsync, "Liste yenilenemedi");

    [RelayCommand]
    private void ApplyFilters() => _ = RunGuardedAsync(LoadCoreAsync, "Filtre uygulanamadı");

    [RelayCommand]
    private void ClearFilters()
    {
        _suppressFilters = true;
        try
        {
            SearchText = "";
            SelectedSubject = Subjects.FirstOrDefault();
            SelectedTopic = Topics.FirstOrDefault();
            SelectedReason = "Tümü";
            SelectedDifficulty = "Tümü";
            SelectedMastery = "Tümü";
            SelectedQuestionType = "Tümü";
            SelectedContentTopicKey = null;
            SelectedTopicGroup = null;
        }
        finally
        {
            _suppressFilters = false;
        }
        _ = RunGuardedAsync(LoadCoreAsync, "Filtreler temizlenemedi");
    }

    [RelayCommand]
    private void SelectTopicGroup(WrongQuestionTopicGroup? group)
    {
        if (group is null) return;
        _suppressFilters = true;
        try
        {
            // Kişisel konu grubu KONU listesine; içerik konu grubu yalnızca
            // içerik anahtarına bağlanır (iki filtre birlikte AND üretmez).
            SelectedTopic = group.TopicId is not null
                ? new WrongQuestionLookupOption(group.TopicId, group.TopicName)
                : Topics.FirstOrDefault();
            SelectedContentTopicKey = group.ContentTopicKey;
            SelectedTopicGroup = group;
        }
        finally
        {
            _suppressFilters = false;
        }
        _ = RunGuardedAsync(LoadCoreAsync, "Konu filtresi uygulanamadı");
    }

    [RelayCommand]
    private void PickQuestionImage()
    {
        var path = RequestQuestionImage?.Invoke();
        if (string.IsNullOrWhiteSpace(path)) return;
        PendingQuestionImageSource = path;
        RemoveQuestionImage = false;
    }

    [RelayCommand]
    private void RemoveQuestionImageFile()
    {
        PendingQuestionImageSource = null;
        RemoveQuestionImage = true;
    }

    [RelayCommand]
    private void PickSolutionImage()
    {
        var path = RequestSolutionImage?.Invoke();
        if (string.IsNullOrWhiteSpace(path)) return;
        PendingSolutionImageSource = path;
        RemoveSolutionImage = false;
    }

    [RelayCommand]
    private void RemoveSolutionImageFile()
    {
        PendingSolutionImageSource = null;
        RemoveSolutionImage = true;
    }

    [RelayCommand]
    private Task SaveAsync() => RunGuardedAsync(SaveCoreAsync, "Soru kaydedilemedi");

    private async Task SaveCoreAsync()
    {
        if (string.IsNullOrWhiteSpace(QuestionText))
        {
            ErrorMessage = "Soru veya hatırlatma metni zorunlu.";
            return;
        }
        if (!int.TryParse(EditInterval, NumberStyles.Integer, CultureInfo.InvariantCulture, out var interval) ||
            interval is < 1 or > 365)
        {
            ErrorMessage = "Tekrar aralığı 1–365 gün arasında olmalı.";
            return;
        }

        var draft = new WrongQuestionDraft(
            QuestionText.Trim(),
            EditSubject?.Value,
            EditTopic?.Value,
            string.IsNullOrWhiteSpace(MistakeReason) ? "Bilinmiyor" : MistakeReason.Trim(),
            SolutionNote.Trim(),
            WrongQuestionMetadata.DifficultyValue(Difficulty),
            string.IsNullOrWhiteSpace(Source) ? null : Source.Trim(),
            (EditNextReviewDate ?? DateTime.Today.AddDays(1))
                .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            interval,
            EditIsMastered,
            string.IsNullOrWhiteSpace(EditQuestionType) ? null : EditQuestionType.Trim());

        long savedId;
        if (EditingId == 0)
        {
            savedId = await _service.CreateAsync(draft, PendingQuestionImageSource, PendingSolutionImageSource);
        }
        else
        {
            savedId = EditingId;
            await _service.UpdateAsync(
                EditingId, draft, PendingQuestionImageSource, RemoveQuestionImage,
                PendingSolutionImageSource, RemoveSolutionImage);
        }

        StatusMessage = EditingId == 0 ? "Yeni soru eklendi." : "Soru güncellendi.";
        EditingId = savedId;
        await LoadCoreAsync();
        var saved = Items.FirstOrDefault(item => item.Id == savedId);
        if (saved is not null)
        {
            _suppressSelection = true;
            SelectedItem = saved;
            _suppressSelection = false;
            await LoadEditorAsync(saved);
        }
    }

    [RelayCommand]
    private Task DeleteAsync() => RunGuardedAsync(DeleteCoreAsync, "Soru silinemedi");

    private async Task DeleteCoreAsync()
    {
        if (EditingId == 0) return;
        if (!_confirmation.Confirm(
                "Yanlış soru kaydı",
                "Bu soru, tekrar geçmişi ve ilişkili görseller kalıcı olarak silinecek. Devam edilsin mi?"))
        {
            return;
        }
        var id = EditingId;
        await _service.DeleteAsync(id);
        StatusMessage = "Soru silindi.";
        StartNewCore();
        await LoadCoreAsync();
    }

    [RelayCommand]
    private Task AddReviewAsync() => RunGuardedAsync(AddReviewCoreAsync, "Tekrar kaydedilemedi");

    private async Task AddReviewCoreAsync()
    {
        if (EditingId == 0)
        {
            ErrorMessage = "Tekrar eklemek için önce bir soru seç.";
            return;
        }
        var result = await _service.AddReviewAsync(EditingId, ReviewResult, ReviewNotes);
        Reviews = [result, .. Reviews];
        ReviewNotes = "";
        StatusMessage = $"Tekrar kaydedildi: {result.ResultLabel}, {result.IntervalDays} gün sonra.";
        await LoadCoreAsync();
        var saved = Items.FirstOrDefault(item => item.Id == EditingId);
        if (saved is not null)
        {
            _suppressSelection = true;
            SelectedItem = saved;
            _suppressSelection = false;
            await LoadEditorAsync(saved);
        }
    }

    [RelayCommand]
    private Task PrintAsync() => RunGuardedAsync(PrintCoreAsync, "Kitapçık yazdırılamadı");

    private async Task PrintCoreAsync()
    {
        await Task.CompletedTask;
        var selected = Items.Where(item => item.IsSelectedForPrint).ToList();
        if (selected.Count == 0)
        {
            ErrorMessage = "Yazdırmak için en az bir soru seç veya filtreyi daralt.";
            return;
        }
        var document = WrongBookletDocumentBuilder.Build(selected, "Yanlış Defterim");
        StatusMessage = WrongBookletDocumentBuilder.TryPrint(document, out var message)
            ? message
            : message;
    }

    [RelayCommand]
    private void SelectAllForPrint()
    {
        foreach (var item in Items) item.IsSelectedForPrint = true;
        OnPropertyChanged(nameof(SelectedForPrintCount));
        OnPropertyChanged(nameof(SelectedCountLabel));
    }

    [RelayCommand]
    private void ClearPrintSelection()
    {
        foreach (var item in Items) item.IsSelectedForPrint = false;
        OnPropertyChanged(nameof(SelectedForPrintCount));
        OnPropertyChanged(nameof(SelectedCountLabel));
    }

    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(WrongQuestionItem.IsSelectedForPrint)) return;
        OnPropertyChanged(nameof(SelectedForPrintCount));
        OnPropertyChanged(nameof(SelectedCountLabel));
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
            try { await _service.LogErrorAsync(ex, "wrongbook.command"); }
            catch { /* hata kaydı yazılamazsa ana hata gösterildi. */ }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static string ImageStatus(
        string? existingRaw, string? existingResolved, string? pending, bool removed, string label)
    {
        if (!string.IsNullOrWhiteSpace(pending)) return $"{label}: yeni dosya seçildi.";
        if (removed) return $"{label}: kaydedince kaldırılacak.";
        if (!string.IsNullOrWhiteSpace(existingRaw))
        {
            return string.IsNullOrWhiteSpace(existingResolved)
                ? $"{label}: dosya bulunamadı (taşınmış veya silinmiş)."
                : $"{label}: yüklü.";
        }
        return $"{label} eklenmedi.";
    }

    private void NotifyImageProperties()
    {
        OnPropertyChanged(nameof(QuestionImagePreview));
        OnPropertyChanged(nameof(SolutionImagePreview));
        OnPropertyChanged(nameof(HasQuestionImagePreview));
        OnPropertyChanged(nameof(HasSolutionImagePreview));
        OnPropertyChanged(nameof(QuestionImageStatus));
        OnPropertyChanged(nameof(SolutionImageStatus));
    }
}
