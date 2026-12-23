using System.Net;
using System.Net.Http;
using System.Text;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class ResourceCatalogBusyTests
{
    [Fact]
    public async Task BookSearch_UsesIndependentBusyState_AndAllowsCatalogReload()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var content = new EducationContentService(repository);
        var handler = new DelayedHandler();
        var openLibrary = new OpenLibraryService(new HttpClient(handler));
        var viewModel = new ResourceCatalogViewModel(content, openLibrary)
        {
            BookSearchQuery = "study os"
        };

        var searchTask = viewModel.SearchBooksCommand.ExecuteAsync(null);
        await handler.Started.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.True(viewModel.IsBookSearchBusy);
        Assert.False(viewModel.IsBusy);
        Assert.False(viewModel.CanBookSearch);

        await viewModel.LoadAsync();

        Assert.False(viewModel.IsBusy);
        Assert.True(viewModel.IsBookSearchBusy);
        handler.Release();
        await searchTask;

        Assert.False(viewModel.IsBookSearchBusy);
        Assert.True(viewModel.CanBookSearch);
        Assert.False(viewModel.IsBusy);
        Assert.Contains("kitap", viewModel.BookSearchMessage, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class DelayedHandler : HttpMessageHandler
    {
        private readonly TaskCompletionSource<bool> _started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource<bool> _release = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Started => _started.Task;
        public void Release() => _release.TrySetResult(true);

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            _started.TrySetResult(true);
            await _release.Task.WaitAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"docs\":[]}", Encoding.UTF8, "application/json")
            };
        }
    }
}
