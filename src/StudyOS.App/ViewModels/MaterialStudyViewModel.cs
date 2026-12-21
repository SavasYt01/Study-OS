using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>Faz 7: Materyalden çalışma içeriği üretimi (TXT/MD + yapıştırılan metin).
/// Faz 10: üretilen içerik onaya kadar taslakta kalır.</summary>
public sealed partial class MaterialStudyViewModel : ObservableObject
{
    private readonly MaterialStudyService _service;
    private readonly MaterialReviewService? _review;
    private readonly EducationContentService? _content;
    private MaterialStudyResult? _lastResult;

    public MaterialStudyViewModel(
        MaterialStudyService service,
        MaterialReviewService? review = null,
        EducationContentService? content = null)
    {
        _service = service;
        _review = review;
        _content = content;
    }

    public ObservableCollection<string> Concepts { get; } = [];
    public ObservableCollection<MaterialFlashcard> Flashcards { get; } = [];
    public ObservableCollection<MaterialTestQuestion> MiniTest { get; } = [];
    public ObservableCollection<string> ReviewQuestions { get; } = [];

    // -------------------------------------------------- Faz 10: onay akışı
    public ObservableCollection<MaterialDraft> Drafts { get; } = [];
    public ObservableCollection<ContentTrackItem> DraftTracks { get; } = [];
    public ObservableCollection<TopicListItem> DraftTopics { get; } = [];
    [ObservableProperty] private MaterialDraft? selectedDraft;
    [ObservableProperty] private string draftEditBody = string.Empty;
    [ObservableProperty] private ContentTrackItem? selectedDraftTrack;
    [ObservableProperty] private TopicListItem? selectedDraftTopic;
    [ObservableProperty] private string? draftStatusMessage;

    public bool HasReviewFeature => _review is not null;
    public string LimitsNotice => MaterialReviewService.LimitsNotice;
    public bool HasPendingDrafts => Drafts.Any(d => d.IsPending);
    public bool HasDrafts => Drafts.Count > 0;

    [ObservableProperty] private string materialText = string.Empty;
    [ObservableProperty] private string materialTitle = string.Empty;
    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private bool hasResult;
    [ObservableProperty] private string? summaryText;
    [ObservableProperty] private string? sourceLabel;
    [ObservableProperty] private string? errorMessage;

    public bool IsIdle => !IsLoading;
    public bool CanGenerate => IsIdle && !string.IsNullOrWhiteSpace(MaterialText);
    public string AiLabel => MaterialStudyResult.AiGeneratedLabel;
    public bool HasFlashcards => Flashcards.Count > 0;
    public bool HasMiniTest => MiniTest.Count > 0;

    partial void OnIsLoadingChanged(bool value)
    {
        OnPropertyChanged(nameof(IsIdle));
        GenerateCommand.NotifyCanExecuteChanged();
        LoadFileCommand.NotifyCanExecuteChanged();
    }
    partial void OnMaterialTextChanged(string value) => OnPropertyChanged(nameof(CanGenerate));

    [RelayCommand(CanExecute = nameof(CanGenerate))]
    public async Task GenerateAsync()
    {
        if (IsLoading) return;
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            // Ağır metin işleme UI thread'ini bloklamasın diye kısa bir alan bırakılır.
            var text = MaterialText;
            var title = MaterialTitle;
            var result = await Task.Run(() => _service.GenerateFromText(text, title));
            ApplyResult(result);
        }
        catch (Exception ex)
        {
            ErrorMessage = "İçerik üretilemedi: " + ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    public async Task LoadFileAsync()
    {
        ErrorMessage = null;
        try
        {
            var dialog = new OpenFileDialog
            {
                Title = "Materyal dosyası seç (TXT/MD)",
                Filter = "Metin dosyaları (*.txt;*.md)|*.txt;*.md",
                CheckFileExists = true,
            };
            if (dialog.ShowDialog() != true) return;
            var path = dialog.FileName;
            var titleOverride = string.IsNullOrWhiteSpace(MaterialTitle) ? null : MaterialTitle.Trim();
            var result = await Task.Run(() => _service.GenerateFromFileAsync(path, titleOverride));
            MaterialText = await File.ReadAllTextAsync(path);
            ApplyResult(result);
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorMessage = "Dosya okunamadı: " + ex.Message;
        }
    }

    private void ApplyResult(MaterialStudyResult result)
    {
        _lastResult = result;
        SummaryText = result.Summary;
        SourceLabel = $"{result.SourceLabel} · {MaterialStudyResult.AiGeneratedLabel}";
        Concepts.Clear();
        foreach (var concept in result.Concepts) Concepts.Add(concept);
        Flashcards.Clear();
        foreach (var card in result.Flashcards) Flashcards.Add(card);
        MiniTest.Clear();
        foreach (var question in result.MiniTest) MiniTest.Add(question);
        ReviewQuestions.Clear();
        foreach (var question in result.ReviewQuestions) ReviewQuestions.Add(question);
        HasResult = true;
        OnPropertyChanged(nameof(HasFlashcards));
        OnPropertyChanged(nameof(HasMiniTest));
    }

    // -------------------------------------------------------- Faz 10: onay akışı

    partial void OnSelectedDraftChanged(MaterialDraft? value)
    {
        DraftEditBody = value?.EffectiveBody ?? string.Empty;
    }

    partial void OnSelectedDraftTrackChanged(ContentTrackItem? value)
    {
        SelectedDraftTopic = null;
        _ = LoadDraftTopicsAsync();
    }

    /// <summary>Taslak listesini ve konu seçicisini yükler.</summary>
    [RelayCommand]
    public async Task LoadDraftsAsync()
    {
        if (_review is null || _content is null)
        {
            DraftStatusMessage = "Taslak onay özelliği bu kurulumda etkin değil.";
            return;
        }
        ErrorMessage = null;
        try
        {
            var drafts = await _review.ListDraftsAsync(status: null);
            Drafts.Clear();
            foreach (var draft in drafts) Drafts.Add(draft);
            OnPropertyChanged(nameof(HasPendingDrafts));
            OnPropertyChanged(nameof(HasDrafts));
            SelectedDraft = Drafts.FirstOrDefault(draft => draft.IsPending) ?? Drafts.FirstOrDefault();

            if (DraftTracks.Count == 0)
            {
                var tracks = await _content.GetTracksAsync();
                foreach (var track in tracks) DraftTracks.Add(track);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Taslaklar yüklenemedi: " + ex.Message;
        }
    }

    private async Task LoadDraftTopicsAsync()
    {
        DraftTopics.Clear();
        if (_content is null || SelectedDraftTrack is null) return;
        var topics = await _content.GetTopicsAsync(SelectedDraftTrack.Key);
        foreach (var topic in topics) DraftTopics.Add(topic);
    }

    /// <summary>Son üretilen içeriği onay bekleyen taslak olarak kaydeder.</summary>
    [RelayCommand(CanExecute = nameof(HasResult))]
    public async Task SaveDraftAsync()
    {
        if (_review is null) return;
        if (_lastResult is null)
        {
            DraftStatusMessage = "Önce içerik üret; son üretilen içerik taslak olarak kaydedilir.";
            return;
        }
        try
        {
            var body = BuildDraftBody(_lastResult);
            var id = await _review.SaveDraftAsync("text", _lastResult.Title, _lastResult.SourceLabel, body);
            DraftStatusMessage = $"Taslak kaydedildi (#{id}). İçerik onaylanana kadar kalıcı müfredat kaydı değildir.";
            await LoadDraftsAsync();
        }
        catch (Exception ex)
        {
            DraftStatusMessage = "Taslak kaydedilemedi: " + ex.Message;
        }
    }

    /// <summary>Pending taslağın kullanıcı düzenlemesini güvenlik kontrolüyle kaydeder.</summary>
    [RelayCommand]
    public async Task SaveDraftEditAsync()
    {
        if (_review is null || SelectedDraft is null || !SelectedDraft.IsPending) return;
        try
        {
            var updated = await _review.UpdateDraftAsync(SelectedDraft.Id, DraftEditBody);
            DraftStatusMessage = $"Taslak düzenlemesi kaydedildi (#{updated.Id}). Onay hâlâ gerekli.";
            await LoadDraftsAsync();
            SelectedDraft = Drafts.FirstOrDefault(draft => draft.Id == updated.Id);
        }
        catch (Exception ex)
        {
            DraftStatusMessage = "Düzenleme kaydedilemedi: " + ex.Message;
        }
    }

    /// <summary>Seçili taslağı onaylar; konu seçildiyse müfredata bağlar.</summary>
    [RelayCommand]
    public async Task ApproveDraftAsync()
    {
        if (_review is null) return;
        if (SelectedDraft is null || !SelectedDraft.IsPending)
        {
            DraftStatusMessage = "Önce listeden onay bekleyen bir taslak seç.";
            return;
        }
        try
        {
            var result = await _review.ApproveAsync(SelectedDraft.Id, SelectedDraftTopic?.Key);
            DraftStatusMessage = result.Message;
            await LoadDraftsAsync();
            SelectedDraft = Drafts.FirstOrDefault(d => d.Id == result.Draft.Id);
        }
        catch (Exception ex)
        {
            DraftStatusMessage = "Onaylanamadı: " + ex.Message;
        }
    }

    /// <summary>Seçili taslağı reddeder; kalıcı kayda işlenmez.</summary>
    [RelayCommand]
    public async Task RejectDraftAsync()
    {
        if (_review is null) return;
        if (SelectedDraft is null || !SelectedDraft.IsPending)
        {
            DraftStatusMessage = "Önce listeden onay bekleyen bir taslak seç.";
            return;
        }
        try
        {
            var result = await _review.RejectAsync(SelectedDraft.Id);
            DraftStatusMessage = result.Message;
            await LoadDraftsAsync();
        }
        catch (Exception ex)
        {
            DraftStatusMessage = "Reddedilemedi: " + ex.Message;
        }
    }

    private static string BuildDraftBody(MaterialStudyResult result)
    {
        var sb = new StringBuilder();
        sb.AppendLine("## Özet");
        sb.AppendLine(result.Summary);
        if (result.Concepts.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("## Kavramlar");
            foreach (var concept in result.Concepts) sb.AppendLine("- " + concept);
        }
        if (result.Flashcards.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("## Bilgi kartları");
            foreach (var card in result.Flashcards) sb.AppendLine($"- {card.Front} = {card.Back}");
        }
        if (result.MiniTest.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("## Mini test");
            foreach (var question in result.MiniTest)
            {
                sb.AppendLine("- " + question.Question);
                for (var i = 0; i < question.Options.Count; i++)
                {
                    var mark = i == question.CorrectIndex ? "*" : " ";
                    sb.AppendLine($"  {mark} {question.Options[i]}");
                }
            }
        }
        if (result.ReviewQuestions.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("## Tekrar soruları");
            foreach (var question in result.ReviewQuestions) sb.AppendLine("- " + question);
        }
        sb.AppendLine();
        sb.AppendLine($"> {MaterialStudyResult.AiGeneratedLabel} · Kaynak: {result.SourceLabel}");
        return sb.ToString();
    }
}
