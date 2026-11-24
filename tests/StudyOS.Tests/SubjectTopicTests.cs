using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Aşama 1: gerçek ders seçimi, ders CRUD, güvenli arşivleme ve bağımlılık koruması.
/// Tüm testler geçici veritabanı kullanır; üretim DB'ye erişilmez.
/// </summary>
public class SubjectTopicTests
{
    [Fact]
    public async Task SubjectCrud_AddEditArchiveRestore_PreservesTopics()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var subjectId = await InsertSubjectAsync(repository, "Matematik", "school");
        var topicId = await repository.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId, ["name"] = "Üslü ifadeler"
        });

        var viewModel = new ModuleViewModel(ModuleCatalog.All["subjects"], repository);
        await viewModel.LoadAsync();
        Assert.Single(viewModel.Items);

        viewModel.SelectedItem = viewModel.Items[0];
        Set(viewModel, "name", "Matematik 2");
        await viewModel.UpdateCommand.ExecuteAsync(null);
        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var updated = await repository.QueryAsync("SELECT name FROM subjects WHERE id = $id", ("$id", subjectId));
        Assert.Equal("Matematik 2", updated[0].Text("name"));

        viewModel.SelectedItem = viewModel.Items[0];
        await viewModel.DeleteCommand.ExecuteAsync(null);
        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var archived = await repository.QueryAsync("SELECT is_active FROM subjects WHERE id = $id", ("$id", subjectId));
        Assert.Single(archived);
        Assert.Equal(0, Convert.ToInt32(archived[0].Text("is_active")));
        Assert.Single(await repository.QueryAsync("SELECT id FROM topics WHERE id = $id", ("$id", topicId)));

        viewModel.ShowArchived = true;
        await viewModel.LoadAsync();
        Assert.Single(viewModel.Items);
        viewModel.SelectedItem = viewModel.Items[0];
        await viewModel.RestoreCommand.ExecuteAsync(null);
        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var restored = await repository.QueryAsync("SELECT is_active FROM subjects WHERE id = $id", ("$id", subjectId));
        Assert.Equal(1, Convert.ToInt32(restored[0].Text("is_active")));
    }

    [Fact]
    public async Task SubjectDelete_IsSoft_AndKeepsRelatedTopics()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var subjectId = await InsertSubjectAsync(repository, "Fizik", "tyt");
        await repository.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId, ["name"] = "Kuvvet"
        });
        await repository.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId, ["name"] = "Enerji"
        });

        var subjects = new ModuleViewModel(ModuleCatalog.All["subjects"], repository);
        await subjects.LoadAsync();
        subjects.SelectedItem = subjects.Items[0];
        await subjects.DeleteCommand.ExecuteAsync(null);

        Assert.Equal(2, await CountAsync(repository, "SELECT COUNT(*) AS n FROM topics"));
        Assert.Equal(2, await CountAsync(repository, "SELECT COUNT(*) AS n FROM topics WHERE subject_id = $id",
            ("$id", subjectId)));
        var topicView = new ModuleViewModel(ModuleCatalog.All["learning"], repository);
        await topicView.LoadAsync();
        Assert.Equal(2, topicView.Items.Count);
    }

    [Fact]
    public async Task LookupSubjectId_UsesRealSubject_AndRejectsFreeText()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        await InsertSubjectAsync(repository, "Türkçe", "tyt");
        await InsertSubjectAsync(repository, "Matematik", "tyt");

        var viewModel = new ModuleViewModel(ModuleCatalog.All["learning"], repository);
        await viewModel.LoadAsync();

        var subjectField = Assert.Single(viewModel.Fields, f => f.Key == "subject_id");
        Assert.True(subjectField.IsLookup);
        Assert.Contains(subjectField.LookupItems, i => i.Value == "1" && i.Label == "Türkçe");
        Assert.Contains(subjectField.LookupItems, i => i.Value == "2" && i.Label == "Matematik");

        Set(viewModel, "subject_id", "2");
        Set(viewModel, "name", "Parabol");
        await viewModel.AddCommand.ExecuteAsync(null);
        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var rows = await repository.QueryAsync("SELECT subject_id FROM topics WHERE name = $name", ("$name", "Parabol"));
        Assert.Single(rows);
        Assert.Equal(2, Convert.ToInt32(rows[0].Text("subject_id")));

        Set(viewModel, "subject_id", "9999");
        Set(viewModel, "name", "Geçersiz ders");
        await viewModel.AddCommand.ExecuteAsync(null);
        Assert.False(string.IsNullOrEmpty(viewModel.ErrorMessage));
        Assert.Contains("geçerli değil", viewModel.ErrorMessage!);
        Assert.Equal(1, await CountAsync(repository, "SELECT COUNT(*) AS n FROM topics"));
    }

    [Fact]
    public async Task TopicDelete_WithDependencies_IsBlocked_AndArchiveKeepsData()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var subjectId = await InsertSubjectAsync(repository, "Matematik", "tyt");
        var topicId = await repository.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId, ["name"] = "Türev"
        });
        var taskId = await repository.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "Türev tekrarı", ["topic_id"] = topicId
        });

        var viewModel = new ModuleViewModel(ModuleCatalog.All["learning"], repository);
        await viewModel.LoadAsync();
        viewModel.SelectedItem = Assert.Single(viewModel.Items);
        await viewModel.DeleteCommand.ExecuteAsync(null);

        Assert.False(string.IsNullOrEmpty(viewModel.ErrorMessage));
        Assert.Contains("korundu", viewModel.ErrorMessage!);
        Assert.Single(await repository.QueryAsync("SELECT id FROM topics WHERE id = $id", ("$id", topicId)));
        Assert.Single(await repository.QueryAsync("SELECT id FROM study_tasks WHERE id = $id", ("$id", taskId)));

        await viewModel.ArchiveCommand.ExecuteAsync(null);
        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var archived = await repository.QueryAsync("SELECT status FROM topics WHERE id = $id", ("$id", topicId));
        Assert.Equal("archived", archived[0].Text("status"));
        Assert.Single(await repository.QueryAsync("SELECT id FROM study_tasks WHERE id = $id", ("$id", taskId)));
    }

    [Fact]
    public async Task DuplicateSubjectNameSameCategory_IsRejected()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        await InsertSubjectAsync(repository, "Matematik", "school");

        var viewModel = new ModuleViewModel(ModuleCatalog.All["subjects"], repository);
        await viewModel.LoadAsync();
        Set(viewModel, "name", "Matematik");
        Set(viewModel, "category", "school");
        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.False(string.IsNullOrEmpty(viewModel.ErrorMessage));
        Assert.Contains("zaten var", viewModel.ErrorMessage!);
        Assert.Equal(1, await CountAsync(repository, "SELECT COUNT(*) AS n FROM subjects"));
        Assert.True(await CountAsync(repository, "SELECT COUNT(*) AS n FROM app_errors") > 0);
    }

    private static void Set(ModuleViewModel viewModel, string key, string value) =>
        viewModel.Fields.Single(f => f.Key == key).Value = value;

    private static Task InitializeAsync(TempDatabase temp) =>
        DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

    private static async Task<long> CountAsync(EntityRepository repository, string sql,
        params (string Name, object? Value)[] parameters)
    {
        var rows = await repository.QueryAsync(sql, parameters);
        return Convert.ToInt64(rows[0].Values.First().Value);
    }

    private static Task<long> InsertSubjectAsync(EntityRepository repository, string name, string category) =>
        repository.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = name, ["category"] = category, ["sort_order"] = 1, ["is_active"] = 1
        });
}
