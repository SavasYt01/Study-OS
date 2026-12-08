using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Notlar (Obsidian tarzı) ve kitap okuma takibi özelliğinin regresyon testleri (schema v17).</summary>
public class NotesReadingTests
{
    private static async Task<EntityRepository> InitAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return new EntityRepository(temp.Context);
    }

    // ---- Notlar ----

    [Fact]
    public async Task Notes_NewSaveAndLoad_PersistsBodyAndUpdatedAt()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new NotesViewModel(entities);
        await vm.LoadAsync();

        await vm.NewNoteCommand.ExecuteAsync(null);
        Assert.NotNull(vm.SelectedItem);
        vm.SelectedItem!.Title = "Termokimya";
        vm.SelectedItem.Body = "Entalpi [[Termodinamik]] ile bağlantılı.";
        vm.SelectedItem.Tags = "kimya";
        await vm.SaveCommand.ExecuteAsync(null);

        Assert.Equal(string.Empty, vm.ErrorMessage);
        var saved = Assert.Single(await entities.QueryAsync("SELECT * FROM notes;"));
        Assert.Equal("Termokimya", saved.Text("title"));
        Assert.Contains("[[Termodinamik]]", saved.Text("body"), StringComparison.Ordinal);
        Assert.False(string.IsNullOrWhiteSpace(saved.Text("updated_at")));
    }

    [Fact]
    public async Task Notes_DuplicateTitle_IsRejected()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new NotesViewModel(entities);
        await vm.NewNoteCommand.ExecuteAsync(null);
        vm.SelectedItem!.Title = "Deneme";
        await vm.SaveCommand.ExecuteAsync(null);
        await vm.NewNoteCommand.ExecuteAsync(null);
        vm.SelectedItem = vm.Items.Last(n => n.Title != "Deneme" || vm.Items.Count(n => n.Title == "Deneme") > 1)
                          ?? vm.SelectedItem;
        // İkinci notun başlığını aynı yapmayı dene.
        var second = vm.Items.First(n => n.Title.StartsWith("Yeni not", StringComparison.Ordinal));
        vm.SelectedItem = second;
        second.Title = "deneme"; // yalnızca büyük/küçük harf farklı
        await vm.SaveCommand.ExecuteAsync(null);

        Assert.Contains("başlıkta başka bir not var", vm.ErrorMessage, StringComparison.Ordinal);
    }

    [Fact]
    public void Notes_ParseSegments_SplitsWikiLinks()
    {
        var segments = NotesViewModel.ParseSegments("Başla [[Hedef Not]] ve [[İkinci]] bitir.");
        Assert.Equal(5, segments.Count);
        Assert.True(segments[1].IsLink);
        Assert.Equal("Hedef Not", segments[1].LinkTarget);
        Assert.True(segments[3].IsLink);
        Assert.Equal("İkinci", segments[3].LinkTarget);
        Assert.False(segments[0].IsLink);
        Assert.False(segments[^1].IsLink);
    }

    [Fact]
    public async Task Notes_TryOpenLink_ResolvesCaseInsensitiveAndReportsMissing()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new NotesViewModel(entities);
        await vm.NewNoteCommand.ExecuteAsync(null);
        vm.SelectedItem!.Title = "Termokimya";
        await vm.SaveCommand.ExecuteAsync(null);

        Assert.True(vm.TryOpenLink("termokimya"));
        Assert.Equal("Termokimya", vm.SelectedItem!.Title);

        Assert.False(vm.TryOpenLink("Yok böyle bir not"));
        Assert.Contains("başlıklı not yok", vm.StatusMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Notes_Search_FiltersByTitleBodyAndTags()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new NotesViewModel(entities);
        await vm.NewNoteCommand.ExecuteAsync(null);
        vm.SelectedItem!.Title = "Matematik özet";
        vm.SelectedItem.Tags = "tyt";
        await vm.SaveCommand.ExecuteAsync(null);
        await vm.NewNoteCommand.ExecuteAsync(null);
        var second = vm.Items.First(n => n.Title.StartsWith("Yeni not", StringComparison.Ordinal));
        second.Title = "Kitap notlarım";
        second.Body = "Sapiens hakkında düşünceler";
        await vm.SaveCommand.ExecuteAsync(null);

        vm.SearchText = "matematik";
        Assert.Single(vm.FilteredItems);
        vm.SearchText = "sapiens";
        Assert.Single(vm.FilteredItems, n => n.Title == "Kitap notlarım");
        vm.SearchText = "tyt";
        Assert.Single(vm.FilteredItems, n => n.Title == "Matematik özet");
        vm.SearchText = "";
        Assert.Equal(2, vm.FilteredItems.Count);
    }

    // ---- Okuma takibi ----

    [Fact]
    public async Task Reading_AddBookAndLog_UpdatesProgressAndTodayTotal()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new ReadingViewModel(entities);
        await vm.LoadAsync();

        vm.NewBookTitle = "Sapiens";
        vm.NewBookAuthor = "Harari";
        vm.NewBookPages = "448";
        await vm.AddBookCommand.ExecuteAsync(null);

        var book = Assert.Single(vm.Books);
        Assert.Equal("Sapiens", book.Title);
        Assert.Equal(0, book.CurrentPage);
        Assert.True(book.IsReading);

        vm.SelectedBook = book;
        vm.LogToPage = "40";
        vm.LogMinutes = "45";
        await vm.LogReadingCommand.ExecuteAsync(null);

        Assert.Equal(string.Empty, vm.ErrorMessage);
        Assert.Equal(40, Assert.Single(vm.Books).CurrentPage);
        Assert.Equal(40, vm.TotalPagesRead);
        Assert.Equal(40, vm.TodayPagesRead);
        var session = Assert.Single(await entities.QueryAsync("SELECT * FROM reading_sessions;"));
        Assert.Equal(0, session.Number("from_page"));
        Assert.Equal(40, session.Number("to_page"));
        Assert.Equal(40, session.Number("pages_read"));
        Assert.Equal(45, session.Number("minutes"));
        Assert.Equal(DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), session.Text("read_date"));
    }

    [Fact]
    public async Task Reading_LogRejectsPageBeyondTotal()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new ReadingViewModel(entities);
        vm.NewBookTitle = "Kısa kitap";
        vm.NewBookPages = "100";
        await vm.AddBookCommand.ExecuteAsync(null);
        vm.SelectedBook = vm.Books[0];
        vm.LogToPage = "150";
        await vm.LogReadingCommand.ExecuteAsync(null);

        Assert.Contains("100 sayfa", vm.ErrorMessage, StringComparison.Ordinal);
        Assert.Empty(await entities.QueryAsync("SELECT * FROM reading_sessions;"));
        Assert.Equal(0, vm.Books[0].CurrentPage);
    }

    [Fact]
    public async Task Reading_LogRejectsBackwardsPage()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new ReadingViewModel(entities);
        vm.NewBookTitle = "İlerlemeli";
        vm.NewBookPages = "200";
        await vm.AddBookCommand.ExecuteAsync(null);
        vm.SelectedBook = vm.Books[0];
        vm.LogToPage = "30";
        await vm.LogReadingCommand.ExecuteAsync(null);
        vm.LogToPage = "20"; // geriye okuma
        await vm.LogReadingCommand.ExecuteAsync(null);

        Assert.Contains("Daha büyük bir sayfa gir", vm.ErrorMessage, StringComparison.Ordinal);
        Assert.Single(await entities.QueryAsync("SELECT * FROM reading_sessions;"));
    }

    [Fact]
    public async Task Reading_FinishAndReopen_UpdatesStatus()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new ReadingViewModel(entities);
        vm.NewBookTitle = "Biten kitap";
        vm.NewBookPages = "300";
        await vm.AddBookCommand.ExecuteAsync(null);
        vm.SelectedBook = vm.Books[0];
        vm.LogToPage = "300";
        await vm.LogReadingCommand.ExecuteAsync(null);

        Assert.True(vm.Books[0].IsFinished);
        vm.SelectedBook = vm.Books[0];
        await vm.ToggleFinishedCommand.ExecuteAsync(null);
        Assert.Equal("done", vm.Books[0].Status);

        await vm.ToggleFinishedCommand.ExecuteAsync(null);
        Assert.Equal("reading", vm.Books[0].Status);
    }

    [Fact]
    public async Task Reading_DeleteBook_RemovesSessionsByCascade()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new ReadingViewModel(entities);
        vm.NewBookTitle = "Silinecek";
        await vm.AddBookCommand.ExecuteAsync(null);
        vm.SelectedBook = vm.Books[0];
        vm.LogToPage = "10";
        await vm.LogReadingCommand.ExecuteAsync(null);
        Assert.Single(await entities.QueryAsync("SELECT * FROM reading_sessions;"));

        await vm.DeleteBookCommand.ExecuteAsync(null);

        Assert.Empty(vm.Books);
        Assert.Empty(await entities.QueryAsync("SELECT * FROM reading_sessions;"));
        Assert.Empty(await entities.QueryAsync("SELECT * FROM reading_books;"));
    }

    [Fact]
    public async Task Reading_BookWithoutTotalPages_UsesFreeProgress()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new ReadingViewModel(entities);
        vm.NewBookTitle = "Sayfasız";
        await vm.AddBookCommand.ExecuteAsync(null);
        vm.SelectedBook = vm.Books[0];
        vm.LogToPage = "25";
        await vm.LogReadingCommand.ExecuteAsync(null);

        Assert.Equal(string.Empty, vm.ErrorMessage);
        Assert.Equal(25, vm.Books[0].CurrentPage);
        Assert.Equal(0d, vm.Books[0].ProgressPercent); // toplam sayfa bilinmiyorsa yüzde gösterilmez
        Assert.False(vm.Books[0].HasTotalPages);
    }
}
