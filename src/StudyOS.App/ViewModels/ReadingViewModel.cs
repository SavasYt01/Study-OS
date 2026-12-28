using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;

namespace StudyOS.App.ViewModels;

public sealed partial class BookItem : ObservableObject
{
    /// <summary>ComboBox seçim kutusu ham sınıf adı yerine okunur kitap başlığı gösterir.</summary>
    public override string ToString() => Title;

    public BookItem(long id, string title, string author, int totalPages, int currentPage, string status)
    {
        Id = id;
        Title = title;
        Author = author;
        TotalPages = totalPages;
        CurrentPage = currentPage;
        Status = status;
    }

    public long Id { get; }

    [ObservableProperty] private string title;
    [ObservableProperty] private string author;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ProgressPercent))]
    [NotifyPropertyChangedFor(nameof(ProgressLabel))]
    [NotifyPropertyChangedFor(nameof(HasTotalPages))]
    private int totalPages;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ProgressPercent))]
    [NotifyPropertyChangedFor(nameof(ProgressLabel))]
    [NotifyPropertyChangedFor(nameof(IsFinished))]
    private int currentPage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusLabel))]
    private string status;

    public bool IsReading => Status == "reading";
    public bool IsFinished => Status == "done" || (TotalPages > 0 && CurrentPage >= TotalPages);
    public bool HasTotalPages => TotalPages > 0;

    public string StatusLabel => Status switch
    {
        "done" => "Bitti",
        "paused" => "Duraklatıldı",
        _ => "Okunuyor"
    };

    public double ProgressPercent => TotalPages <= 0
        ? 0
        : Math.Clamp(CurrentPage * 100d / TotalPages, 0, 100);

    public string ProgressLabel => TotalPages > 0
        ? $"{CurrentPage} / {TotalPages} sayfa"
        : $"{CurrentPage} sayfa okundu";
}

public sealed record ReadingLogItem(
    long Id, long BookId, string BookTitle, string ReadDate,
    int FromPage, int ToPage, int PagesRead, int? Minutes, string? Note)
{
    public string Label => $"{ReadDate} · {BookTitle}: s.{FromPage}–{ToPage} ({PagesRead} sayfa)" +
        (Minutes is > 0 ? $" · {Minutes} dk" : "");
}

public partial class ReadingViewModel : ObservableObject
{
    private readonly EntityRepository _entities;

    [ObservableProperty] private ObservableCollection<BookItem> books = [];
    [ObservableProperty] private ObservableCollection<ReadingLogItem> recentLogs = [];
    [ObservableProperty] private BookItem? selectedBook;
    [ObservableProperty] private string newBookTitle = string.Empty;
    [ObservableProperty] private string newBookAuthor = string.Empty;
    [ObservableProperty] private string newBookPages = string.Empty;
    [ObservableProperty] private string logToPage = string.Empty;
    [ObservableProperty] private string logMinutes = string.Empty;
    [ObservableProperty] private string logNote = string.Empty;
    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private string statusMessage = string.Empty;
    [ObservableProperty] private bool isBusy;

    [ObservableProperty] private int totalPagesRead;
    [ObservableProperty] private int todayPagesRead;
    [ObservableProperty] private int activeBookCount;
    [ObservableProperty] private bool hasBooks;
    [ObservableProperty] private bool hasLogs;

    public ReadingViewModel(EntityRepository entities) => _entities = entities;

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var bookRows = await _entities.QueryAsync("""
                SELECT id, title, author, total_pages, current_page, status
                FROM reading_books
                ORDER BY CASE status WHEN 'reading' THEN 0 WHEN 'paused' THEN 1 ELSE 2 END, id DESC;
                """);
            Books.Clear();
            foreach (var row in bookRows)
            {
                Books.Add(new BookItem(
                    row.Id,
                    row.Text("title") ?? "(kitap)",
                    row.Text("author") ?? string.Empty,
                    Convert.ToInt32(row.Number("total_pages")),
                    Convert.ToInt32(row.Number("current_page")),
                    row.Text("status") ?? "reading"));
            }
            HasBooks = Books.Count > 0;
            ActiveBookCount = Books.Count(b => b.Status == "reading");

            var logRows = await _entities.QueryAsync("""
                SELECT l.id, l.book_id, b.title AS book_title, l.read_date, l.from_page, l.to_page,
                       l.pages_read, l.minutes, l.note
                FROM reading_sessions l
                JOIN reading_books b ON b.id = l.book_id
                ORDER BY l.read_date DESC, l.id DESC
                LIMIT 30;
                """);
            RecentLogs.Clear();
            foreach (var row in logRows)
            {
                RecentLogs.Add(new ReadingLogItem(
                    row.Id,
                    Convert.ToInt64(row.Number("book_id")),
                    row.Text("book_title") ?? "(kitap)",
                    row.Text("read_date") ?? string.Empty,
                    Convert.ToInt32(row.Number("from_page")),
                    Convert.ToInt32(row.Number("to_page")),
                    Convert.ToInt32(row.Number("pages_read")),
                    row.Number("minutes") is double m && !double.IsNaN(m) ? Convert.ToInt32(m) : null,
                    row.Text("note")));
            }
            HasLogs = RecentLogs.Count > 0;

            var totals = await _entities.QueryAsync("""
                SELECT COALESCE(SUM(pages_read), 0) AS total_pages,
                       COALESCE(SUM(CASE WHEN read_date = date('now', 'localtime') THEN pages_read ELSE 0 END), 0) AS today_pages
                FROM reading_sessions;
                """);
            var totalRow = totals.FirstOrDefault();
            TotalPagesRead = totalRow is null ? 0 : Convert.ToInt32(totalRow.Number("total_pages"));
            TodayPagesRead = totalRow is null ? 0 : Convert.ToInt32(totalRow.Number("today_pages"));

            if (SelectedBook is not null && Books.FirstOrDefault(b => b.Id == SelectedBook.Id) is { } kept)
                SelectedBook = kept;
            else
                SelectedBook = Books.FirstOrDefault(b => b.Status == "reading") ?? Books.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Okuma verileri yüklenemedi: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddBookAsync()
    {
        ErrorMessage = string.Empty;
        var title = NewBookTitle.Trim();
        if (title.Length == 0)
        {
            ErrorMessage = "Kitap adı boş olamaz.";
            return;
        }
        var totalPages = 0;
        if (NewBookPages.Trim().Length > 0 &&
            (!int.TryParse(NewBookPages.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out totalPages) || totalPages < 0))
        {
            ErrorMessage = "Sayfa sayısı geçersiz. Boş bırakabilir veya 0'dan büyük bir sayı yazabilirsin.";
            return;
        }

        await _entities.InsertAsync("reading_books", new Dictionary<string, object?>
        {
            ["title"] = title,
            ["author"] = NewBookAuthor.Trim(),
            ["total_pages"] = totalPages,
            ["current_page"] = 0,
            ["status"] = "reading"
        });
        NewBookTitle = string.Empty;
        NewBookAuthor = string.Empty;
        NewBookPages = string.Empty;
        StatusMessage = $"“{title}” kitaplığa eklendi.";
        await LoadAsync();
    }

    /// <summary>Bugünün okumasını kaydeder: girilen sayfa, kitabın yeni current_page olur.</summary>
    [RelayCommand]
    private async Task LogReadingAsync()
    {
        ErrorMessage = string.Empty;
        if (SelectedBook is null)
        {
            ErrorMessage = "Önce listeden bir kitap seç.";
            return;
        }
        var book = SelectedBook;
        if (!int.TryParse(LogToPage.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var toPage) || toPage <= 0)
        {
            ErrorMessage = "Hangi sayfaya kadar okuduğunu gir (1'den büyük bir sayı).";
            return;
        }
        if (book.TotalPages > 0 && toPage > book.TotalPages)
        {
            ErrorMessage = $"Bu kitap {book.TotalPages} sayfa; {toPage}. sayfa olamaz.";
            return;
        }
        var fromPage = book.CurrentPage;
        if (toPage <= fromPage)
        {
            ErrorMessage = $"Kitap zaten {fromPage}. sayfada. Daha büyük bir sayfa gir.";
            return;
        }

        var minutes = 0;
        if (LogMinutes.Trim().Length > 0 &&
            (!int.TryParse(LogMinutes.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out minutes) || minutes < 0))
        {
            ErrorMessage = "Dakika geçersiz; boş bırakabilir veya 0'dan büyük bir sayı yazabilirsin.";
            return;
        }

        await _entities.InsertAsync("reading_sessions", new Dictionary<string, object?>
        {
            ["book_id"] = book.Id,
            ["read_date"] = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["from_page"] = fromPage,
            ["to_page"] = toPage,
            ["pages_read"] = toPage - fromPage,
            ["minutes"] = minutes > 0 ? minutes : null,
            ["note"] = string.IsNullOrWhiteSpace(LogNote) ? null : LogNote.Trim()
        });
        await _entities.ExecuteAsync(
            "UPDATE reading_books SET current_page = $page WHERE id = $id;",
            ("$page", toPage), ("$id", book.Id));

        var pages = toPage - fromPage;
        LogToPage = string.Empty;
        LogMinutes = string.Empty;
        LogNote = string.Empty;
        StatusMessage = book.TotalPages > 0 && toPage >= book.TotalPages
            ? $"“{book.Title}” bitti — tebrikler! ({pages} sayfa kaydedildi.)"
            : $"“{book.Title}”: bugün {pages} sayfa kaydedildi.";
        await LoadAsync();
    }

    [RelayCommand]
    private async Task ToggleFinishedAsync()
    {
        if (SelectedBook is null) return;
        var book = SelectedBook;
        var newStatus = book.Status == "done" ? "reading" : "done";
        await _entities.ExecuteAsync("UPDATE reading_books SET status = $status WHERE id = $id;",
            ("$status", newStatus), ("$id", book.Id));
        StatusMessage = newStatus == "done"
            ? $"“{book.Title}” bitti olarak işaretlendi."
            : $"“{book.Title}” yeniden okunuyor.";
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteBookAsync()
    {
        if (SelectedBook is null) return;
        var book = SelectedBook;
        await _entities.ExecuteAsync("DELETE FROM reading_books WHERE id = $id;", ("$id", book.Id));
        StatusMessage = $"“{book.Title}” ve okuma kayıtları silindi.";
        await LoadAsync();
    }
}
