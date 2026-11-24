using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Aşama 3–9 modülleri için ortak listeleme/ekleme/düzenleme/silme davranışı.
/// SQL yalnızca EntityRepository üzerinden, parametreli olarak çalışır.
/// </summary>
public sealed partial class ModuleViewModel : ObservableObject
{
    private readonly EntityRepository _repository;
    private readonly IDeleteConfirmation _confirmation;
    private readonly SemaphoreSlim _loadGate = new(1, 1);
    private Task _lookupRefresh = Task.CompletedTask;
    private bool _refreshingLookups;
    private static readonly int[] ReviewLadder = [1, 3, 7, 14, 30];

    public ModuleViewModel(
        ModuleDefinition definition,
        EntityRepository repository,
        IDeleteConfirmation? confirmation = null)
    {
        Definition = definition;
        _repository = repository;
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
        foreach (var field in definition.Fields)
        {
            var formField = new FormField(field.Key, field.Label, field.Placeholder, field.DefaultValue);
            if (field.Choices is not null)
            {
                formField.IsLookup = true;
                foreach (var choice in field.Choices)
                    formField.LookupItems.Add(new LookupItem(choice.Value, choice.Display));
            }
            else if (field.Lookup is not null)
            {
                formField.IsLookup = true;
            }
            Fields.Add(formField);
        }

        foreach (var dependency in definition.Fields
                     .Select(f => f.Lookup?.DependsOnField)
                     .Where(k => !string.IsNullOrWhiteSpace(k))
                     .Distinct(StringComparer.Ordinal))
        {
            var source = Fields.First(f => f.Key == dependency);
            source.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(FormField.Value) && !_refreshingLookups)
                TrackLookupRefresh(RefreshDependentLookupsAsync);
            };
        }
    }

    public ModuleDefinition Definition { get; }
    public string Title => Definition.Title;
    public string Description => Definition.Description;
    public string DeleteLabel => Definition.DeleteLabel;

    public ObservableCollection<ModuleItem> Items { get; } = [];
    public ObservableCollection<FormField> Fields { get; } = [];

    [ObservableProperty] private ModuleItem? selectedItem;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool showArchived;

    public bool IsSelectedArchived => SelectedItem is not null && HasArchive &&
        SelectedItem.Values.TryGetValue(Definition.ArchiveColumn, out var value) &&
        value == Definition.ArchiveArchivedValue;

    public bool CanEdit => SelectedItem is not null && !IsBusy;
    public bool IsEmpty => Items.Count == 0;
    public bool HasArchive => Definition.ArchiveColumn.Length > 0;
    public bool CanArchive => HasArchive && Definition.DeleteGuard is not null && CanEdit && !IsSelectedArchived;
    public bool CanRestore => HasArchive && CanEdit && IsSelectedArchived;

    partial void OnSelectedItemChanged(ModuleItem? value)
    {
        OnPropertyChanged(nameof(CanEdit));
        OnPropertyChanged(nameof(IsSelectedArchived));
        OnPropertyChanged(nameof(CanArchive));
        OnPropertyChanged(nameof(CanRestore));
        UpdateCommand.NotifyCanExecuteChanged();
        DeleteCommand.NotifyCanExecuteChanged();
        ArchiveCommand.NotifyCanExecuteChanged();
        RestoreCommand.NotifyCanExecuteChanged();
        if (value is null) return;
        foreach (var field in Fields)
        {
            field.Value = value.Values.TryGetValue(field.Key, out var text) ? text : string.Empty;
        }
        TrackLookupRefresh(RefreshLookupsAsync);
    }

    /// <summary>Olay kaynaklı liste yenilemelerinin bitmesini bekler (testler ve ardışık yüklemeler için).</summary>
    public Task WaitForLookupRefreshAsync() => _lookupRefresh;

    private void TrackLookupRefresh(Func<Task> refresh) =>
        _lookupRefresh = RunAfterAsync(_lookupRefresh, refresh);

    private static async Task RunAfterAsync(Task previous, Func<Task> refresh)
    {
        try { await previous.ConfigureAwait(false); }
        catch { /* önceki yenileme kendi hata mesajını zaten kaydetti. */ }
        await refresh().ConfigureAwait(false);
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEdit));
        OnPropertyChanged(nameof(IsSelectedArchived));
        OnPropertyChanged(nameof(CanArchive));
        OnPropertyChanged(nameof(CanRestore));
        UpdateCommand.NotifyCanExecuteChanged();
        DeleteCommand.NotifyCanExecuteChanged();
        ArchiveCommand.NotifyCanExecuteChanged();
        RestoreCommand.NotifyCanExecuteChanged();
    }

    partial void OnShowArchivedChanged(bool value) => _ = LoadAsync();

    [RelayCommand]
    public async Task LoadAsync()
    {
        await _lookupRefresh.ConfigureAwait(false);
        await _loadGate.WaitAsync();
        try
        {
            await LoadCoreAsync();
        }
        finally
        {
            _loadGate.Release();
        }
    }

    private async Task LoadCoreAsync()
    {
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            await LoadLookupsAsync();

            var conditions = new List<string>();
            if (!string.IsNullOrWhiteSpace(Definition.Where)) conditions.Add(Definition.Where);
            if (HasArchive && !ShowArchived && Definition.ArchiveActiveFilter.Length > 0)
                conditions.Add(Definition.ArchiveActiveFilter);
            var where = conditions.Count == 0 ? "" : "WHERE " + string.Join(" AND ", conditions);

            var rows = await _repository.QueryAsync(
                $"SELECT * FROM {Definition.Table} {where} ORDER BY {Definition.OrderBy}");
            Items.Clear();
            OnPropertyChanged(nameof(IsEmpty));
            foreach (var row in rows)
            {
                var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var field in Definition.Fields)
                {
                    values[field.Key] = row.Text(field.Key) ?? string.Empty;
                }
                var detail = Definition.Detail(row);
                if (HasArchive && Definition.ArchiveColumn.Length > 0 &&
                    row.Text(Definition.ArchiveColumn) == Definition.ArchiveArchivedValue)
                {
                    detail += " · arşivli";
                }
                Items.Add(new ModuleItem
                {
                    Id = row.Id,
                    DisplayText = Definition.Display(row),
                    DetailText = detail,
                    Values = values
                });
            }
            SelectedItem = null;
            OnPropertyChanged(nameof(IsEmpty));
        }
        catch (Exception ex)
        {
            ErrorMessage = "Liste yüklenemedi: " + ex.Message;
            await _repository.LogErrorAsync(ex.Message, Definition.Key + ".load");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadLookupsAsync()
    {
        // WPF ComboBox, Items kaynak koleksiyonu yenilenirken SelectedValue bağlamasını
        // null yazabilir. Tüm seçimleri önce yakalayıp liste yenilendikten sonra geri
        // koyuyoruz; aksi halde bağımlı liste yenilemesi "Ders" seçimini siliyor.
        var lookupFields = Definition.Fields.Where(f => f.Lookup is not null).ToArray();
        var valuesBefore = lookupFields.ToDictionary(
            field => field.Key,
            field => Fields.First(f => f.Key == field.Key).Value ?? string.Empty,
            StringComparer.Ordinal);

        _refreshingLookups = true;
        try
        {
            foreach (var field in lookupFields)
            {
                var lookup = field.Lookup!;
                var formField = Fields.First(f => f.Key == field.Key);
                var current = valuesBefore[field.Key].Trim();
                var sql = lookup.SelectSql;
                var parameters = new List<(string Name, object? Value)>();

                if (!string.IsNullOrWhiteSpace(lookup.DependsOnField) && lookup.FilteredSql.Length > 0)
                {
                    var parent = valuesBefore.TryGetValue(lookup.DependsOnField, out var parentValue)
                        ? parentValue.Trim()
                        : Fields.First(f => f.Key == lookup.DependsOnField).Value.Trim();
                    if (long.TryParse(parent, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parentId))
                    {
                        sql = lookup.FilteredSql;
                        parameters.Add(("$subjectId", parentId));
                    }
                }

                var rows = await _repository.QueryAsync(sql, parameters.ToArray());
                formField.LookupItems.Clear();
                formField.LookupItems.Add(new LookupItem("", "— seçiniz —"));
                foreach (var row in rows)
                {
                    var value = row.Text("value") ?? "";
                    var display = row.Text("display") ?? "";
                    if (formField.LookupItems.Any(i => i.Value == value)) continue;
                    formField.LookupItems.Add(new LookupItem(value, display));
                }

                if (lookup.IncludeCurrentSql.Length > 0 && current.Length > 0 &&
                    !formField.LookupItems.Any(i => i.Value == current))
                {
                    var currentRows = await _repository.QueryAsync(
                        lookup.IncludeCurrentSql, ("$current", current));
                    foreach (var row in currentRows)
                    {
                        formField.LookupItems.Add(new LookupItem(
                            row.Text("value") ?? current, row.Text("display") ?? current));
                    }
                }

                formField.Value = current;
            }
        }
        finally
        {
            _refreshingLookups = false;
        }
    }

    private async Task RefreshLookupsAsync()
    {
        try
        {
            await LoadLookupsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Seçim listesi yenilenemedi: " + ex.Message;
        }
    }

    private async Task RefreshDependentLookupsAsync()
    {
        try
        {
            await LoadLookupsAsync();
            foreach (var field in Definition.Fields
                         .Where(f => !string.IsNullOrWhiteSpace(f.Lookup?.DependsOnField)))
            {
                var formField = Fields.First(f => f.Key == field.Key);
                var value = formField.Value.Trim();
                if (value.Length > 0 && !formField.LookupItems.Any(i => i.Value == value))
                    formField.Value = string.Empty;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Bağımlı seçim listesi yenilenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        ErrorMessage = null;
        if (!TryBuildValues(out var values)) return;
        var relationError = await ValidateRelationsAsync(values);
        if (relationError is not null)
        {
            ErrorMessage = relationError;
            return;
        }
        IsBusy = true;
        try
        {
            await _repository.InsertAsync(Definition.Table, values);
            ResetFields();
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = FriendlyError(ex, "eklenemedi");
            await _repository.LogErrorAsync(ex.Message, Definition.Key + ".add");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanEdit))]
    private async Task UpdateAsync()
    {
        ErrorMessage = null;
        if (SelectedItem is null || !TryBuildValues(out var values)) return;
        if (Definition.Key == "learning")
        {
            var parentError = await ValidateTopicParentAsync(SelectedItem.Id, OptionalId(values, "parent_topic_id"));
            if (parentError is not null)
            {
                ErrorMessage = parentError;
                return;
            }
        }
        var relationError = await ValidateRelationsAsync(values);
        if (relationError is not null)
        {
            ErrorMessage = relationError;
            return;
        }
        await ApplySpacedRepetitionAsync(values);
        IsBusy = true;
        try
        {
            await _repository.UpdateAsync(Definition.Table, SelectedItem.Id, values);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = FriendlyError(ex, "güncellenemedi");
            await _repository.LogErrorAsync(ex.Message, Definition.Key + ".update");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanEdit))]
    private async Task DeleteAsync()
    {
        ErrorMessage = null;
        if (SelectedItem is null) return;
        IsBusy = true;
        try
        {
            if (Definition.DeleteGuard is not null)
            {
                var reason = await Definition.DeleteGuard(_repository, SelectedItem.Id);
                if (reason is not null)
                {
                    ErrorMessage = reason;
                    return;
                }
            }

            var summary = HasArchive
                ? "Bu kayıt arşivlenecek; ilişkili veriler korunacak."
                : "Bu kayıt kalıcı olarak silinecek.";
            if (!_confirmation.Confirm(
                    $"{Definition.Title} kaydı",
                    summary + Environment.NewLine + Environment.NewLine +
                    $"“{SelectedItem.DisplayText}” için devam edilsin mi?"))
            {
                return;
            }

            if (HasArchive)
            {
                await _repository.ExecuteAsync(
                    $"UPDATE {Definition.Table} SET {Definition.ArchiveColumn} = $value WHERE id = $id",
                    ("$value", Definition.ArchiveArchivedValue), ("$id", SelectedItem.Id));
                await SaveArchiveStateAsync();
            }
            else
            {
                await _repository.DeleteAsync(Definition.Table, SelectedItem.Id);
            }
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = FriendlyError(ex, "silinemedi");
            await _repository.LogErrorAsync(ex.Message, Definition.Key + ".delete");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanArchive))]
    private async Task ArchiveAsync()
    {
        ErrorMessage = null;
        if (SelectedItem is null || !HasArchive) return;
        IsBusy = true;
        try
        {
            await SaveArchiveStateAsync();
            await _repository.ExecuteAsync(
                $"UPDATE {Definition.Table} SET {Definition.ArchiveColumn} = $value WHERE id = $id",
                ("$value", Definition.ArchiveArchivedValue), ("$id", SelectedItem.Id));
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = FriendlyError(ex, "arşivlenemedi");
            await _repository.LogErrorAsync(ex.Message, Definition.Key + ".archive");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRestore))]
    private async Task RestoreAsync()
    {
        ErrorMessage = null;
        if (SelectedItem is null || !HasArchive) return;
        IsBusy = true;
        try
        {
            var value = Definition.ArchiveRestoreValue;
            if (Definition.Key == "learning")
            {
                var rows = await _repository.QueryAsync(
                    "SELECT previous_status FROM topic_archive_states WHERE topic_id = $id;",
                    ("$id", SelectedItem.Id));
                if (rows.Count > 0 && !string.IsNullOrWhiteSpace(rows[0].Text("previous_status")))
                    value = rows[0].Text("previous_status")!;
            }
            await _repository.ExecuteAsync(
                $"UPDATE {Definition.Table} SET {Definition.ArchiveColumn} = $value WHERE id = $id",
                ("$value", value), ("$id", SelectedItem.Id));
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = FriendlyError(ex, "geri alınamadı");
            await _repository.LogErrorAsync(ex.Message, Definition.Key + ".restore");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SaveArchiveStateAsync()
    {
        if (Definition.Key != "learning" || SelectedItem is null) return;
        var previous = SelectedItem.Values.TryGetValue("status", out var value) ? value : "not_started";
        if (string.IsNullOrWhiteSpace(previous) || previous == "archived") previous = "not_started";
        await _repository.ExecuteAsync(
            """
            INSERT INTO topic_archive_states (topic_id, previous_status, archived_at)
            VALUES ($id, $status, CURRENT_TIMESTAMP)
            ON CONFLICT(topic_id) DO UPDATE SET
                previous_status = excluded.previous_status,
                archived_at = excluded.archived_at;
            """,
            ("$id", SelectedItem.Id), ("$status", previous));
    }

    private static long? OptionalId(IReadOnlyDictionary<string, object?> values, string key)
    {
        if (!values.TryGetValue(key, out var raw) || raw is null || raw is DBNull) return null;
        return long.TryParse(raw.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ? id : null;
    }

    private async Task<string?> ValidateTopicParentAsync(long id, long? parentId)
    {
        if (parentId is null) return null;
        if (parentId.Value == id) return "Bir konu kendi üst konusu olamaz.";

        var current = parentId.Value;
        var visited = new HashSet<long>();
        while (visited.Add(current))
        {
            var rows = await _repository.QueryAsync(
                "SELECT parent_topic_id FROM topics WHERE id = $id", ("$id", current));
            if (rows.Count == 0) return null;
            var raw = rows[0].Text("parent_topic_id");
            if (string.IsNullOrWhiteSpace(raw) ||
                !long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var next)) return null;
            if (next == id) return "Üst konu seçimi döngü oluşturuyor.";
            current = next;
        }
        return "Üst konu zincirinde döngü algılandı.";
    }

    private async Task<string?> ValidateRelationsAsync(IReadOnlyDictionary<string, object?> values)
    {
        var hasSubject = values.TryGetValue("subject_id", out var subjectRaw);
        var hasTopic = values.TryGetValue("topic_id", out var topicRaw);
        var hasParent = values.TryGetValue("parent_topic_id", out var parentRaw);
        if (!hasSubject || (!hasTopic && !hasParent)) return null;

        var subjectId = OptionalId(values, "subject_id");
        if (subjectId is null) return null;

        if (hasTopic)
        {
            var topicId = OptionalId(values, "topic_id");
            if (topicId is not null && !await BelongsToSubjectAsync("topics", topicId.Value, subjectId.Value))
                return "Seçilen konu, seçilen derse ait değil.";
        }

        if (hasParent)
        {
            var parentId = OptionalId(values, "parent_topic_id");
            if (parentId is not null && !await BelongsToSubjectAsync("topics", parentId.Value, subjectId.Value))
                return "Seçilen üst konu, seçilen derse ait değil.";
        }
        return null;
    }

    private async Task<bool> BelongsToSubjectAsync(string table, long id, long subjectId)
    {
        var rows = await _repository.QueryAsync(
            $"SELECT subject_id FROM {table} WHERE id = $id", ("$id", id));
        return rows.Count > 0 && Convert.ToInt64(rows[0].Number("subject_id")) == subjectId;
    }

    private bool TryBuildValues(out Dictionary<string, object?> values)
    {
        values = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var field in Definition.Fields)
        {
            var raw = Fields.First(f => f.Key == field.Key).Value.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                if (Definition.RequiredFields.Contains(field.Key))
                {
                    ErrorMessage = $"{field.Label} alanı zorunlu.";
                    return false;
                }
                values[field.Key] = Definition.IntegerFields.Contains(field.Key) ||
                                    Definition.RealFields.Contains(field.Key)
                    ? DBNull.Value
                    : string.Empty;
                continue;
            }

            if (field.Lookup is not null)
            {
                var options = Fields.First(f => f.Key == field.Key).LookupItems;
                if (!options.Any(o => o.Value.Length > 0 && o.Value == raw))
                {
                    ErrorMessage = $"{field.Label} alanındaki seçim artık geçerli değil. Yenileyip tekrar deneyin.";
                    return false;
                }
            }

            if (Definition.IntegerFields.Contains(field.Key))
            {
                if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
                {
                    ErrorMessage = $"{field.Label} alanı sayı olmalı.";
                    return false;
                }
                values[field.Key] = number;
            }
            else if (Definition.RealFields.Contains(field.Key))
            {
                if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var real))
                {
                    ErrorMessage = $"{field.Label} alanı sayı olmalı.";
                    return false;
                }
                values[field.Key] = real;
            }
            else
            {
                values[field.Key] = raw;
            }
        }

        if (Definition.Key == "questions")
        {
            var correct = values["correct_option"]?.ToString()?.ToUpperInvariant();
            if (correct is not ("A" or "B" or "C" or "D"))
            {
                ErrorMessage = "Doğru seçenek A, B, C veya D olmalı.";
                return false;
            }
            values["correct_option"] = correct;
        }

        if (Definition.FixedValues is not null)
        {
            foreach (var (key, value) in Definition.FixedValues) values[key] = value;
        }
        if (Definition.ExtraValues is not null)
        {
            foreach (var (key, value) in Definition.ExtraValues(values)) values[key] = value;
        }
        return true;
    }

    private static string FriendlyError(Exception ex, string action)
    {
        var message = ex.Message;
        if (message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
            return "Bu kayıt zaten var (aynı ad ve kategori). Farklı bir değer deneyin.";
        if (message.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
            return "Seçili kayıt başka verilerle bağlantılı; silme veya değiştirme engellendi.";
        return "Kayıt " + action + ": " + message;
    }

    /// <summary>Yanlış defteri ve kelime kartları için aralıklı tekrar.</summary>
    private async Task ApplySpacedRepetitionAsync(Dictionary<string, object?> values)
    {
        if (Definition.Key is not ("wrongbook" or "english") || SelectedItem is null) return;
        var mastered = string.Equals(values.TryGetValue("is_mastered", out var m) ? m?.ToString() : "0", "1");
        if (!mastered) return;

        var current = 0;
        if (SelectedItem.Values.TryGetValue("review_interval_days", out var raw) &&
            int.TryParse(raw, out var parsed)) current = parsed;
        var next = ReviewLadder.FirstOrDefault(x => x > current, ReviewLadder[^1]);
        values["review_interval_days"] = next;
        values["next_review_at"] = DateTime.Today.AddDays(next).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var sourceTable = Definition.Key == "wrongbook" ? "question_errors" : "flashcards";
        var due = values["next_review_at"]?.ToString() ?? DateTime.Today.AddDays(next).ToString("yyyy-MM-dd");
        await _repository.ExecuteAsync(
            """
            INSERT INTO legacy_review_schedule (source_table, source_id, is_open, due_at, interval_days)
            VALUES ($table, $id, 0, $due, $interval)
            ON CONFLICT(source_table, source_id) DO UPDATE SET
                is_open = 0, due_at = excluded.due_at, interval_days = excluded.interval_days;
            """,
            ("$table", sourceTable), ("$id", SelectedItem.Id), ("$due", due), ("$interval", next));
    }

    private void ResetFields()
    {
        foreach (var field in Definition.Fields)
        {
            Fields.First(f => f.Key == field.Key).Value = field.DefaultValue;
        }
    }
}
