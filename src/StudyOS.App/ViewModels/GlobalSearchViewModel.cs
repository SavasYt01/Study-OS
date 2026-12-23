using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

public sealed partial class GlobalSearchViewModel : ObservableObject
{
    private readonly GlobalSearchService _search;
    // Her SearchText değişiminde artan sayaç; bekleyen aramanın success/catch/
    // finally yollarının hepsinde eski sorgu yeni sorgunun durumunu
    // işaretlemesin diye generation guard olarak kullanılır.
    private int _searchGeneration;

    public GlobalSearchViewModel(GlobalSearchService search) => _search = search;

    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string statusMessage = "Eğitim, ders, kaynak, not, soru ve öğrenme geçmişinde ara.";
    [ObservableProperty] private bool hasCompletedSearch;

    public ObservableCollection<SearchResultItem> Results { get; } = [];
    public bool HasResults => Results.Count > 0;
    public bool HasQuery => !string.IsNullOrWhiteSpace(SearchText);
    public bool ShowEmptyState => HasQuery && HasCompletedSearch && !IsBusy && Results.Count == 0 && ErrorMessage is null;

    partial void OnSearchTextChanged(string value)
    {
        // Metin her değiştiğinde bekleyen aramayı geçersiz kıl.
        _searchGeneration++;
        HasCompletedSearch = false;
        OnPropertyChanged(nameof(HasQuery));
        OnPropertyChanged(nameof(ShowEmptyState));
    }

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(ShowEmptyState));
    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(ShowEmptyState));
    partial void OnHasCompletedSearchChanged(bool value) => OnPropertyChanged(nameof(ShowEmptyState));

    [RelayCommand]
    public async Task SearchAsync()
    {
        if (IsBusy) return;
        // Sorgu snapshot'lanır; await boyunca metin değişirse eski sorgunun
        // sonuçları yeni sorguyla eşleşmiş gibi gösterilmez. Generation,
        // success/catch/finally yollarının TÜMÜNDE guard olarak kullanılır:
        // eski sorgu throw ettiğinde queryChanged henüz set edilmediği için
        // catch/finally yeni sorguyu eski hata/completed olarak işaretleyebilirdi.
        var query = SearchText;
        var generation = _searchGeneration;
        ErrorMessage = null;
        HasCompletedSearch = false;
        Results.Clear();
        OnPropertyChanged(nameof(HasResults));
        OnPropertyChanged(nameof(ShowEmptyState));
        if (string.IsNullOrWhiteSpace(query))
        {
            StatusMessage = "Aramak için bir kelime veya konu adı yaz.";
            return;
        }

        IsBusy = true;
        try
        {
            var results = await _search.SearchAsync(query);
            if (generation != _searchGeneration)
            {
                StatusMessage = "Arama metni değişti; sonuçlar gösterilmedi. Lütfen yeniden ara.";
                return;
            }
            foreach (var result in results) Results.Add(result);
            StatusMessage = Results.Count == 0
                ? "Bu aramayla eşleşen kayıt bulunamadı."
                : $"{Results.Count} gerçek kayıt bulundu.";
        }
        catch (Exception ex)
        {
            // Eski sorgunun hatası yeni sorgunun error durumuna yazılmasın;
            // yalnızca hâlâ geçerli olan sorgunun hatası gösterilir.
            if (generation != _searchGeneration) return;
            ErrorMessage = "Arama tamamlanamadı: " + ex.Message;
            StatusMessage = "Arama sırasında bir sorun oluştu.";
        }
        finally
        {
            // completed bayrağı yalnızca halen geçerli sorgu için set edilir;
            // metin değişmişse OnSearchTextChanged zaten false yapmıştır.
            if (generation == _searchGeneration)
            {
                HasCompletedSearch = !string.IsNullOrWhiteSpace(SearchText);
            }
            IsBusy = false;
            OnPropertyChanged(nameof(HasResults));
            OnPropertyChanged(nameof(ShowEmptyState));
        }
    }

    [RelayCommand]
    private void OpenResult(SearchResultItem? result)
    {
        if (result is not null) OpenRequested?.Invoke(result);
    }

    public event Action<SearchResultItem>? OpenRequested;
}
