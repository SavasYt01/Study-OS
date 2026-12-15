using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

public sealed partial class NoteItem : ObservableObject
{
    public NoteItem(long id, string title, string body, string tags, bool isPinned, string updatedAt)
    {
        Id = id;
        Title = title;
        Body = body;
        Tags = tags;
        IsPinned = isPinned;
        UpdatedAt = updatedAt;
    }

    public long Id { get; }

    [ObservableProperty]
    private string title;

    public string Body { get; set; } = string.Empty;

    [ObservableProperty]
    private string tags;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    private bool isPinned;

    public string UpdatedAt { get; set; } = string.Empty;

    public string Summary
    {
        get
        {
            var text = Body.ReplaceLineEndings(" ").Trim();
            return text.Length <= 80 ? text : text[..80] + "…";
        }
    }
}

/// <summary>Önizlemede [[Başlık]] wiki-linklerini tıklanabilir parçalara ayırır.</summary>
public sealed record NoteSegment(string Text, bool IsLink)
{
    /// <summary>Link ise hedef not başlığı (köşeli parantezler olmadan).</summary>
    public string LinkTarget => IsLink ? Text : string.Empty;
}

public partial class NotesViewModel : ObservableObject
{
    private readonly EntityRepository _entities;
    private const int MaxTitleLength = 120;

    [ObservableProperty] private ObservableCollection<NoteItem> items = [];
    [ObservableProperty] private NoteItem? selectedItem;
    [ObservableProperty] private string searchText = string.Empty;
    [ObservableProperty] private string statusMessage = string.Empty;
    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isPreview;
    [ObservableProperty] private ObservableCollection<NoteSegment> previewSegments = [];
    [ObservableProperty] private int noteCount;

    public NotesViewModel(EntityRepository entities) => _entities = entities;

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var rows = await _entities.QueryAsync("""
                SELECT id, title, body, tags, is_pinned, updated_at
                FROM notes
                ORDER BY is_pinned DESC, updated_at DESC, id DESC;
                """);
            Items.Clear();
            foreach (var row in rows)
            {
                Items.Add(new NoteItem(
                    row.Id,
                    row.Text("title") ?? "(başlıksız)",
                    row.Text("body") ?? string.Empty,
                    row.Text("tags") ?? string.Empty,
                    Convert.ToInt32(row.Number("is_pinned")) == 1,
                    row.Text("updated_at") ?? string.Empty));
            }
            NoteCount = Items.Count;
            ApplyFilter();
            if (SelectedItem is not null && Items.FirstOrDefault(n => n.Id == SelectedItem.Id) is { } kept)
                SelectedItem = kept;
            else
                SelectedItem = FilteredItems.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Notlar yüklenemedi: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    public ObservableCollection<NoteItem> FilteredItems { get; } = [];

    // ---- Faz 5: nottan çalışma materyali üretimi (üretilmiş + doğrulanmamış) ----

    [ObservableProperty] private GeneratedStudyMaterial? generatedMaterial;

    public bool HasGeneratedMaterial => GeneratedMaterial is not null
        && (GeneratedMaterial.Summary.Length > 0 || GeneratedMaterial.Flashcards.Count > 0);

    public string GeneratedMaterialMarkdown => GeneratedMaterial is null
        ? string.Empty
        : StudyMaterialGenerator.ToMarkdown(GeneratedMaterial);

    public string GeneratedKeyTermsLabel => GeneratedMaterial is null || GeneratedMaterial.KeyTerms.Count == 0
        ? string.Empty
        : string.Join(", ", GeneratedMaterial.KeyTerms);

    partial void OnGeneratedMaterialChanged(GeneratedStudyMaterial? value)
    {
        OnPropertyChanged(nameof(HasGeneratedMaterial));
        OnPropertyChanged(nameof(GeneratedMaterialMarkdown));
        OnPropertyChanged(nameof(GeneratedKeyTermsLabel));
    }

    [RelayCommand]
    private void GenerateStudyMaterial()
    {
        if (SelectedItem is null)
        {
            StatusMessage = "Materyal üretmek için önce bir not seç.";
            return;
        }
        try
        {
            GeneratedMaterial = StudyMaterialGenerator.Generate(SelectedItem.Title, SelectedItem.Body);
            StatusMessage = "Materyal üretildi. İçeriği kaynağınla karşılaştırmayı unutma.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Materyal üretilemedi: {ex.Message}";
        }
    }

    [RelayCommand]
    private void CopyStudyMaterial()
    {
        if (GeneratedMaterial is null) return;
        try
        {
            Clipboard.SetText(GeneratedMaterialMarkdown);
            StatusMessage = "Materyal Markdown olarak panoya kopyalandı (etiketle birlikte).";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Panoya kopyalanamadı: {ex.Message}";
        }
    }

    private void ApplyFilter()
    {
        var query = SearchText.Trim();
        FilteredItems.Clear();
        foreach (var note in Items)
        {
            if (query.Length == 0 ||
                note.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                note.Body.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                note.Tags.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                FilteredItems.Add(note);
            }
        }
        OnPropertyChanged(nameof(HasFilteredItems));
        OnPropertyChanged(nameof(EmptyStateMessage));
    }

    /// <summary>Faz 13: liste boşken dürüst boş durum mesajı gösterilir.</summary>
    public bool HasFilteredItems => FilteredItems.Count > 0;

    public string EmptyStateMessage => Items.Count == 0
        ? "Henüz notun yok. 'Yeni not' ile ilk notunu oluştur; notlarından materyal de üretebilirsin."
        : "Bu aramayla eşleşen not yok. Aramayı temizle veya yeni bir not oluştur.";

    [RelayCommand]
    private async Task NewNoteAsync()
    {
        ErrorMessage = string.Empty;
        var title = "Yeni not";
        var existing = Items.Count(n => n.Title.StartsWith(title, StringComparison.Ordinal));
        if (existing > 0) title = $"Yeni not {existing + 1}";

        var id = await _entities.InsertAsync("notes", new Dictionary<string, object?>
        {
            ["title"] = title,
            ["body"] = string.Empty,
            ["tags"] = string.Empty,
            ["is_pinned"] = 0
        });
        await LoadAsync();
        SelectedItem = Items.FirstOrDefault(n => n.Id == id);
        StatusMessage = $"“{title}” oluşturuldu.";
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ErrorMessage = string.Empty;
        if (SelectedItem is null) return;
        var title = SelectedItem.Title.Trim();
        if (title.Length == 0)
        {
            ErrorMessage = "Not başlığı boş olamaz.";
            return;
        }
        if (title.Length > MaxTitleLength) title = title[..MaxTitleLength];

        // Başlık başka bir notta kullanılıyorsa engelle: wiki-linkler başlıkla çözülür.
        var duplicate = Items.Any(n => n.Id != SelectedItem.Id &&
            string.Equals(n.Title.Trim(), title, StringComparison.OrdinalIgnoreCase));
        if (duplicate)
        {
            ErrorMessage = "Bu başlıkta başka bir not var. Wiki-linkler başlıkla çözüldüğü için başlıklar tekil olmalı.";
            return;
        }

        await _entities.ExecuteAsync("""
            UPDATE notes SET title = $title, body = $body, tags = $tags, updated_at = CURRENT_TIMESTAMP
            WHERE id = $id;
            """,
            ("$title", title), ("$body", SelectedItem.Body), ("$tags", SelectedItem.Tags.Trim()),
            ("$id", SelectedItem.Id));
        StatusMessage = $"“{title}” kaydedildi.";
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedItem is null) return;
        var note = SelectedItem;
        await _entities.ExecuteAsync("DELETE FROM notes WHERE id = $id;", ("$id", note.Id));
        StatusMessage = $"“{note.Title}” silindi.";
        await LoadAsync();
    }

    [RelayCommand]
    private async Task TogglePinAsync()
    {
        if (SelectedItem is null) return;
        var pinned = SelectedItem.IsPinned ? 0 : 1;
        await _entities.ExecuteAsync(
            "UPDATE notes SET is_pinned = $pinned, updated_at = CURRENT_TIMESTAMP WHERE id = $id;",
            ("$pinned", pinned), ("$id", SelectedItem.Id));
        await LoadAsync();
    }

    [RelayCommand]
    private void TogglePreview()
    {
        IsPreview = !IsPreview;
        if (IsPreview) BuildPreview();
    }

    private void BuildPreview()
    {
        PreviewSegments.Clear();
        if (SelectedItem is null) return;
        foreach (var segment in ParseSegments(SelectedItem.Body))
            PreviewSegments.Add(segment);
    }

    partial void OnSelectedItemChanged(NoteItem? value)
    {
        OnPropertyChanged(nameof(HasSelection));
        if (IsPreview) BuildPreview();
    }

    public bool HasSelection => SelectedItem is not null;

    /// <summary>Gövdeyi düz metin ve [[wiki-link]] parçalarına ayırır.</summary>
    public static IReadOnlyList<NoteSegment> ParseSegments(string body)
    {
        var segments = new List<NoteSegment>();
        if (string.IsNullOrEmpty(body)) return segments;
        var matches = Regex.Matches(body, @"\[\[([^\[\]]+)\]\]");
        var cursor = 0;
        foreach (Match match in matches)
        {
            if (match.Index > cursor)
                segments.Add(new NoteSegment(body[cursor..match.Index], false));
            segments.Add(new NoteSegment(match.Groups[1].Value.Trim(), true));
            cursor = match.Index + match.Length;
        }
        if (cursor < body.Length)
            segments.Add(new NoteSegment(body[cursor..], false));
        return segments;
    }

    /// <summary>Wiki-link hedefini başlığa göre çözer; bulunursa not açar, bulunamazsa false döner.</summary>
    public bool TryOpenLink(string target)
    {
        var match = Items.FirstOrDefault(n =>
            string.Equals(n.Title.Trim(), target.Trim(), StringComparison.OrdinalIgnoreCase));
        if (match is null)
        {
            StatusMessage = $"“{target}” başlıklı not yok. Yeni not oluşturup bu başlığı verebilirsin.";
            return false;
        }
        SelectedItem = match;
        return true;
    }
}
