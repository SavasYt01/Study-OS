using System.IO;
using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Haftalık Plan (weekly_plan_blocks) servisi için regresyon testleri.
/// Her test izole geçici SQLite veritabanı kullanır; üretim veritabanına dokunulmaz.
/// </summary>
public sealed class StudyPlanTests
{
    private static DateOnly WeekStart()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        // Pazartesiyi bul (PlannerService.StartOfWeek kuralı).
        var offset = ((int)today.DayOfWeek + 6) % 7;
        return today.AddDays(-offset);
    }

    [Fact]
    public async Task AddBlockAsync_CreatesBlock_AndReturnsId()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new StudyPlanService(new EntityRepository(temp.Context));
        var week = WeekStart();

        var id = await service.AddBlockAsync(week, 2, "Kesirler", "Matematik", "18:30", 40, "payda eşitleme");

        Assert.True(id > 0);
        var blocks = await service.LoadWeekAsync(WeekStart());
        var block = Assert.Single(blocks);
        Assert.Equal("Kesirler", block.Title);
        Assert.Equal("Matematik", block.Category);
        Assert.Equal("18:30", block.StartTime);
        Assert.Equal(40, block.DurationMinutes);
        Assert.Equal("payda eşitleme", block.Note);
        Assert.False(block.IsDone);
        Assert.Equal(1, block.SortOrder);
    }

    [Fact]
    public async Task AddBlockAsync_RejectsInvalidInput()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new StudyPlanService(new EntityRepository(temp.Context));
        var week = WeekStart();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddBlockAsync(week, 0, "   ", "Matematik", null, null, ""));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddBlockAsync(week, 0, "Blok", "Matematik", "25:00", null, ""));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddBlockAsync(week, 0, "Blok", "Matematik", "18:5", null, ""));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddBlockAsync(week, 0, "Blok", "Matematik", null, 0, ""));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddBlockAsync(week, 0, "Blok", "Matematik", null, 601, ""));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.AddBlockAsync(week, 7, "Blok", "Matematik", null, null, ""));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.AddBlockAsync(week, -1, "Blok", "Matematik", null, null, ""));

        Assert.Empty(await service.LoadWeekAsync(week));
    }

    [Fact]
    public async Task UpdateBlockAsync_ChangesFields_AndKeepsDoneState()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new StudyPlanService(new EntityRepository(temp.Context));
        var week = WeekStart();

        var id = await service.AddBlockAsync(week, 0, "Eski", "Diğer", null, null, "");
        await service.ToggleDoneAsync(id, true);
        await service.UpdateBlockAsync(id, 3, "Yeni başlık", "İngilizce", "09:00", 25, "not");

        var block = Assert.Single(await service.LoadWeekAsync(week));
        Assert.Equal("Yeni başlık", block.Title);
        Assert.Equal("İngilizce", block.Category);
        Assert.Equal(3, block.DayOffset);
        Assert.Equal("09:00", block.StartTime);
        Assert.Equal(25, block.DurationMinutes);
        Assert.True(block.IsDone);
    }

    [Fact]
    public async Task ToggleDoneAndDelete_Work()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new StudyPlanService(new EntityRepository(temp.Context));
        var week = WeekStart();

        var id = await service.AddBlockAsync(week, 1, "Paragraf", "Türkçe", null, 20, "");
        await service.ToggleDoneAsync(id, true);
        Assert.True((await service.LoadWeekAsync(week))[0].IsDone);

        await service.DeleteBlockAsync(id);
        Assert.Empty(await service.LoadWeekAsync(week));
    }

    [Fact]
    public async Task CopyPreviousWeek_CopiesBlocks_AndResetsDone()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new StudyPlanService(new EntityRepository(temp.Context));
        var week = WeekStart();

        var prev = week.AddDays(-7);
        var a = await service.AddBlockAsync(prev, 0, "Matematik temel", "Matematik", "18:00", 40, "dört işlem");
        var b = await service.AddBlockAsync(prev, 5, "İngilizce A1", "İngilizce", null, 15, "");
        await service.ToggleDoneAsync(a, true);

        var copied = await service.CopyPreviousWeekAsync(week);
        Assert.Equal(2, copied);

        var blocks = await service.LoadWeekAsync(week);
        Assert.Equal(2, blocks.Count);
        Assert.All(blocks, block => Assert.False(block.IsDone));
        Assert.Contains(blocks, block => block.Title == "Matematik temel" && block.StartTime == "18:00");
        Assert.Contains(blocks, block => block.Title == "İngilizce A1" && block.StartTime is null);

        // Kaynak hafta değişmemeli; önceki haftanın tamamlanma durumu korunmalı.
        var prevBlocks = await service.LoadWeekAsync(prev);
        Assert.Equal(2, prevBlocks.Count);
        Assert.Contains(prevBlocks, block => block.Id == a && block.IsDone);
        Assert.Contains(prevBlocks, block => block.Id == b && !block.IsDone);
    }

    [Fact]
    public async Task CopyPreviousWeek_ThrowsWhenCurrentWeekNotEmpty()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new StudyPlanService(new EntityRepository(temp.Context));
        var week = WeekStart();

        await service.AddBlockAsync(week.AddDays(-7), 0, "Önceki", "Diğer", null, null, "");
        await service.AddBlockAsync(week, 0, "Mevcut", "Diğer", null, null, "");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CopyPreviousWeekAsync(week));
        Assert.Contains("zaten plan dolu", exception.Message);

        // Hata durumunda hafta içeriği bozulmamalı.
        var blocks = await service.LoadWeekAsync(week);
        Assert.Single(blocks);
        Assert.Equal("Mevcut", blocks[0].Title);
    }

    [Fact]
    public async Task CopyPreviousWeek_EmptyPreviousWeek_CopiesNothing()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new StudyPlanService(new EntityRepository(temp.Context));

        Assert.Equal(0, await service.CopyPreviousWeekAsync(WeekStart()));
    }

    [Fact]
    public async Task Schema_MigrationIsIdempotent_AndTableExists()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);

        // Migration ikinci kez çalıştırıldığında hata vermemeli (idempotent).
        var migration = new DatabaseMigrationService(temp.DatabasePath, temp.BackupDirectory);
        await migration.MigrateAsync();
        Assert.Empty(migration.Warnings);

        var tables = await entities.QueryAsync(
            "SELECT name FROM sqlite_master WHERE type='table' AND name='weekly_plan_blocks';");
        Assert.Single(tables);

        var indexes = await entities.QueryAsync(
            "SELECT name FROM sqlite_master WHERE type='index' AND name='ix_weekly_plan_blocks_week';");
        Assert.Single(indexes);
    }

    [Fact]
    public async Task Schema_V20_AddsTopicConfidenceColumns_AndKeepsData()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);

        var subjectId = await entities.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Matematik", ["category"] = "tyt", ["sort_order"] = 1, ["is_active"] = 1
        });
        var topicId = await entities.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId, ["name"] = "Kesirler", ["status"] = "in_progress", ["mastery_percent"] = 40
        });

        var columns = await entities.QueryAsync("PRAGMA table_info(topics);");
        Assert.Contains(columns, c => c.Text("name") == "confidence_level");
        Assert.Contains(columns, c => c.Text("name") == "last_studied_at");

        // Mevcut satır korunur; yeni kolonlar boş.
        var topic = await entities.QueryAsync("SELECT * FROM topics WHERE id = $id;", ("$id", topicId));
        Assert.Single(topic);
        Assert.Equal("Kesirler", topic[0].Text("name"));
        Assert.Null(topic[0].Text("confidence_level"));

        // Güven seviyesi yazılıp okunabilmeli (1–5).
        await entities.UpdateAsync("topics", topicId, new Dictionary<string, object?>
        {
            ["confidence_level"] = 3, ["last_studied_at"] = "2026-02-08 18:30:00"
        });
        topic = await entities.QueryAsync("SELECT * FROM topics WHERE id = $id;", ("$id", topicId));
        Assert.Equal(3, Convert.ToInt32(topic[0].Number("confidence_level")));
    }

    [Fact]
    public async Task BlockSession_StartStop_RecordsRealElapsedSeconds()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var service = new StudyPlanService(entities);
        var week = WeekStart();

        var blockId = await service.AddBlockAsync(week, 0, "Matematik", "Matematik", null, 40, "");

        // Açık oturum yokken durdurmak no-op olmalı.
        Assert.Equal(0, await service.StopBlockSessionAsync(blockId));

        var sessionId = await service.StartBlockSessionAsync(blockId);
        Assert.True(sessionId > 0);

        // İkinci Start aynı oturumu döndürmeli (idempotent).
        Assert.Equal(sessionId, await service.StartBlockSessionAsync(blockId));

        Assert.Contains(blockId, await service.LoadOpenBlockSessionsAsync());

        var elapsed = await service.StopBlockSessionAsync(blockId);
        Assert.True(elapsed >= 1);

        var session = await entities.QueryAsync(
            "SELECT ended_at, duration_seconds FROM study_sessions WHERE id = $id;", ("$id", sessionId));
        Assert.Single(session);
        Assert.False(string.IsNullOrWhiteSpace(session[0].Text("ended_at")));
        Assert.True(Convert.ToInt32(session[0].Number("duration_seconds")) >= 1);

        Assert.Empty(await service.LoadOpenBlockSessionsAsync());
        // Blok durdurulduktan sonra tekrar başlatılabilmeli (yeni oturum).
        Assert.NotEqual(sessionId, await service.StartBlockSessionAsync(blockId));
    }

    [Fact]
    public async Task BlockSession_NonexistentBlock_Throws()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new StudyPlanService(new EntityRepository(temp.Context));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.StartBlockSessionAsync(99999));
    }

    [Fact]
    public async Task ExportWrongBookAsync_WritesCsvFile()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);

        var subjectId = await entities.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Matematik", ["category"] = "tyt", ["sort_order"] = 1, ["is_active"] = 1
        });
        await entities.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId,
            ["question_text"] = "2;3 kesri nasıl toplanır?",
            ["mistake_reason"] = "İşlem hatası",
            ["solution_note"] = "Ortak payda",
            ["is_mastered"] = 0
        });

        var exportDir = Path.Combine(temp.DirectoryPath, "export");
        var path = await new ExportService(entities).ExportWrongBookAsync(exportDir);

        Assert.True(File.Exists(path));
        var content = await File.ReadAllTextAsync(path);
        Assert.Contains("yanlis_defteri_", Path.GetFileName(path));
        Assert.Contains("İşlem hatası", content);
        // Noktalı virgül içeren metin tırnak içine alınmalı.
        Assert.Contains("\"2;3 kesri nasıl toplanır?\"", content);
    }

    [Fact]
    public async Task ExportWeeklyPlanAsync_WritesMarkdownTable()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var service = new StudyPlanService(entities);
        var week = WeekStart();

        await service.AddBlockAsync(week, 0, "Kesirler", "Matematik", "18:30", 40, "payda | eşitle");
        var blocks = await service.LoadWeekAsync(week);

        var exportDir = Path.Combine(temp.DirectoryPath, "export");
        var path = await new ExportService(entities).ExportWeeklyPlanAsync(week, blocks, exportDir);

        Assert.True(File.Exists(path));
        var content = await File.ReadAllTextAsync(path);
        Assert.Contains("| Gün | Saat | Süre | Kategori | Başlık | Not | Durum |", content);
        Assert.Contains("Kesirler", content);
        // Markdown hücresinde dikey çizgi kaçışlı olmalı.
        Assert.Contains("payda \\| eşitle", content);
        Assert.Contains("☐", content);
    }

    [Fact]
    public async Task WeekSummary_ComparesPlannedAndRecorded()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var service = new StudyPlanService(entities);
        var week = WeekStart();

        // Boş hafta: sıfır özet.
        var empty = await service.GetWeekSummaryAsync(week);
        Assert.Equal(0, empty.TotalBlocks);

        var a = await service.AddBlockAsync(week, 0, "Matematik", "Matematik", "18:00", 40, "");
        var b = await service.AddBlockAsync(week, 1, "İngilizce", "İngilizce", null, 20, "");
        await service.ToggleDoneAsync(a, true);

        // Blok a için kayıtlı oturum: 25 dakika.
        var sessionId = await service.StartBlockSessionAsync(a);
        await entities.ExecuteAsync(
            "UPDATE study_sessions SET ended_at = started_at, duration_seconds = $dur WHERE id = $id;",
            ("$dur", 25 * 60), ("$id", sessionId));

        var summary = await service.GetWeekSummaryAsync(week);
        Assert.Equal(2, summary.TotalBlocks);
        Assert.Equal(1, summary.DoneBlocks);
        Assert.Equal(60, summary.PlannedMinutes);
        Assert.Equal(25, summary.RecordedMinutes);
        Assert.Contains("1/2", summary.Label);
    }

    [Fact]
    public async Task Templates_SaveListApply_ReplaceAndGuard()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var service = new StudyPlanService(entities);
        var week = WeekStart();

        await service.AddBlockAsync(week, 0, "Matematik temel", "Matematik", "18:00", 40, "");
        await service.AddBlockAsync(week, 4, "İngilizce A1", "İngilizce", null, 15, "");
        await service.SaveTemplateAsync(week, "Okul günü");

        Assert.Contains("Okul günü", await service.ListTemplatesAsync());

        // Şablonu boş bir gelecek haftaya uygula: 2 blok, done sıfır.
        var nextWeek = week.AddDays(7);
        Assert.Equal(2, await service.ApplyTemplateAsync("Okul günü", nextWeek));
        var applied = await service.LoadWeekAsync(nextWeek);
        Assert.All(applied, block => Assert.False(block.IsDone));
        Assert.Contains(applied, b => b.Title == "Matematik temel" && b.StartTime == "18:00");

        // Dolu haftaya uygulamak exception vermeli ve içeriği bozmamalı.
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ApplyTemplateAsync("Okul günü", nextWeek));
        Assert.Equal(2, (await service.LoadWeekAsync(nextWeek)).Count);

        // Aynı isimle yeniden kaydetme: eski şablon satırları değişmeli (üzerine yazma).
        await service.DeleteBlockAsync((await service.LoadWeekAsync(week))[0].Id);
        await service.SaveTemplateAsync(week, "Okul günü");
        var reapplied = week.AddDays(14);
        Assert.Equal(1, await service.ApplyTemplateAsync("Okul günü", reapplied));
        Assert.Single(await service.LoadWeekAsync(reapplied));

        // Boş isim ve boş hafta reddedilir.
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveTemplateAsync(week, "  "));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SaveTemplateAsync(week.AddDays(21), "Boş hafta şablonu"));
    }

    [Fact]
    public async Task ExportDirectory_SettingRoundTrip()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var export = new ExportService(entities);

        // Varsayılan: Belgeler\StudyOS.
        Assert.Equal(ExportService.DefaultDirectory, await export.ResolveDirectoryAsync());

        await export.SetDirectoryAsync(@"D:\Calisma\StudyOS");
        Assert.Equal(@"D:\Calisma\StudyOS", await export.ResolveDirectoryAsync());

        // Ayarı silmek varsayılana döndürür.
        await export.SetDirectoryAsync(null);
        Assert.Equal(ExportService.DefaultDirectory, await export.ResolveDirectoryAsync());
    }

    [Fact]
    public async Task GetReasonSummaryAsync_GroupsOpenErrorsByReason()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);

        await entities.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "S1", ["mistake_reason"] = "İşlem hatası", ["is_mastered"] = 0
        });
        await entities.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "S2", ["mistake_reason"] = "İşlem hatası", ["is_mastered"] = 0
        });
        await entities.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "S3", ["mistake_reason"] = null, ["is_mastered"] = 0
        });
        // Çözülmüş kayıt özet dışında kalmalı.
        await entities.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "S4", ["mistake_reason"] = "Dikkat hatası", ["is_mastered"] = 1
        });

        var summary = await new WrongQuestionService(
            entities, new AttachmentStorageService(Path.Combine(temp.DirectoryPath, "att"))).GetReasonSummaryAsync();

        Assert.Equal(2, summary.Count);
        Assert.Equal("İşlem hatası", summary[0].Reason);
        Assert.Equal(2, summary[0].Count);
        Assert.Equal("Bilinmiyor", summary[1].Reason);
    }
}
