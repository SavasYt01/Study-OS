using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Faz 25: İndirme Geçmişi ekranı. Gerçek <c>library_items</c> kayıtlarını
/// yerel dosya durumuyla listeler; aç, klasörde göster ve sil (kayıt + dosya)
/// komutları doğrudan dosya sistemine gider. Silme onay ister.
/// </summary>
public sealed partial class DownloadsViewModel : ObservableObject
{
    private readonly DownloadHistoryService _service;
    private readonly IDeleteConfirmation _confirmation;

    public DownloadsViewModel(DownloadHistoryService service, IDeleteConfirmation? confirmation = null)
    {
        _service = service;
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
    }

    public ObservableCollection<DownloadHistoryItem> Items { get; } = [];

    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;
    [ObservableProperty] private int totalCount;
    [ObservableProperty] private int missingCount;
    [ObservableProperty] private string totalSizeLabel = "0 B";
    [ObservableProperty] private bool hasItems;

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            await LoadCoreAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadCoreAsync()
    {
        ErrorMessage = null;
        try
        {
            var downloads = await _service.GetDownloadsAsync();
            Items.Clear();
            foreach (var download in downloads)
            {
                Items.Add(download);
            }

            TotalCount = Items.Count;
            MissingCount = Items.Count(item => !item.FileExists);
            TotalSizeLabel = DownloadHistoryItem.FormatSize(
                Items.Where(item => item.FileExists).Sum(item => item.SizeBytes));
            HasItems = Items.Count > 0;
            StatusMessage = Items.Count == 0
                ? "Henüz indirilmiş dosya yok. İnternet Kaynakları bölümünden bir PDF/video indirebilirsin."
                : MissingCount > 0
                    ? $"{Items.Count} indirme · {TotalSizeLabel} · {MissingCount} dosya eksik."
                    : $"{Items.Count} indirme · {TotalSizeLabel} · tüm dosyalar yerinde.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "İndirme geçmişi yüklenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private void Open(DownloadHistoryItem? item)
    {
        if (item is null || IsBusy) return;
        ErrorMessage = null;
        if (LibraryResourceOpener.TryOpen(item.Kind, item.PathOrUrl, out var message))
        {
            StatusMessage = $"\"{item.Title}\" varsayılan uygulamasında açıldı.";
        }
        else
        {
            ErrorMessage = message;
        }
    }

    [RelayCommand]
    private void Reveal(DownloadHistoryItem? item)
    {
        if (item is null || IsBusy) return;
        ErrorMessage = null;
        if (!item.FileExists)
        {
            ErrorMessage = "Dosya bulunamadı; kaydı yeniden indirmen gerekebilir.";
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{item.PathOrUrl}\"")
            {
                UseShellExecute = false,
            });
            StatusMessage = "Dosya klasörde gösteriliyor.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Klasör açılamadı: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(DownloadHistoryItem? item)
    {
        if (item is null || IsBusy) return;
        if (!_confirmation.Confirm(
                "İndirmeyi sil",
                $"\"{item.Title}\" kaydı ve yerel dosyası kalıcı olarak silinecek. Devam edilsin mi?"))
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var message = await _service.DeleteAsync(item, deleteFile: true);
            await LoadCoreAsync();
            // Silme sonucu liste özetiyle ezilmez; kullanıcı ne olduğunu görür.
            StatusMessage = message;
        }
        catch (Exception ex)
        {
            ErrorMessage = "Silinemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
