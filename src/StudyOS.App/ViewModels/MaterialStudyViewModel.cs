using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>Faz 7: Materyalden çalışma içeriği üretimi (TXT/MD + yapıştırılan metin).</summary>
public sealed partial class MaterialStudyViewModel : ObservableObject
{
    private readonly MaterialStudyService _service;

    public MaterialStudyViewModel(MaterialStudyService service) => _service = service;

    public ObservableCollection<string> Concepts { get; } = [];
    public ObservableCollection<MaterialFlashcard> Flashcards { get; } = [];
    public ObservableCollection<MaterialTestQuestion> MiniTest { get; } = [];
    public ObservableCollection<string> ReviewQuestions { get; } = [];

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
}
