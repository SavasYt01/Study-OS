using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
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
    private Task _loadTask = Task.CompletedTask;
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
            formField.PropertyChanged += OnFormFieldPropertyChanged;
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

            formField.IsDate = Definition.DateFields?.Contains(field.Key) == true;
            formField.PreserveUtcTime = Definition.DateTimeFields?.Contains(field.Key) == true;
            formField.IsTextInput = !formField.IsLookup && !formField.IsDate;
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

    private ModuleItem? _selectedItem;
    private readonly Dictionary<string, string> _formBaseline = new(StringComparer.Ordinal);
    private bool _suppressDirtyTracking;
    private bool _suppressSelectionGuard;
    public ModuleItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            TrySelectItem(value);
        }
    }

    /// <summary>Arama sonucundaki stabil kayıt kimliğiyle listede seçim yapar.</summary>
    public bool SelectItemById(long id)
    {
        var item = Items.FirstOrDefault(candidate => candidate.Id == id);
        return item is not null && TrySelectItem(item);
    }

    public bool TrySelectItem(ModuleItem? item)
    {
        if (ReferenceEquals(_selectedItem, item)) return true;
        if (IsBusy && !_suppressSelectionGuard)
        {
            // Meşgul bir işlem devam ederken kullanıcı seçimi değiştiremez.
            // Aksi halde async işlemler farklı bir kaydın kimliğini kullanabilir.
            OnPropertyChanged(nameof(SelectedItem));
            return false;
        }
        if (IsDirty && !_confirmation.Confirm("Kaydedilmemiş değişiklikler", "Formdaki değişiklikler kaybolacak. Devam etmek istiyor musun?"))
        {
            OnPropertyChanged(nameof(SelectedItem));
            return false;
        }
        if (SetProperty(ref _selectedItem, item)) OnSelectedItemChanged(item);
        return true;
    }
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool showArchived;
    [ObservableProperty] private bool isEditing;
    [ObservableProperty] private string? statusMessage;
    [ObservableProperty] private bool isDirty;

    public bool CanSave => !IsBusy;
    public bool CanLoad => !IsBusy;
    public string FormActionLabel => IsEditing ? "Değişiklikleri kaydet" : "Ekle";

    public bool IsSelectedArchived => SelectedItem is not null && HasArchive &&
        SelectedItem.Values.TryGetValue(Definition.ArchiveColumn, out var value) &&
        value == Definition.ArchiveArchivedValue;

    public bool CanEdit => SelectedItem is not null && !IsBusy;
    public bool CanCancelEdit => !IsBusy && (IsDirty || IsEditing);
    public bool IsLibrary => Definition.Key == "library";
    public bool CanOpenLibraryItem => IsLibrary && SelectedItem is not null && !IsBusy;
    public bool IsEmpty => Items.Count == 0;
    public bool HasArchive => Definition.ArchiveColumn.Length > 0;

    /// <summary>Manuel yanlış defteri/kelime kartı kayıtlarının legacy kuyruk tablosu.</summary>
    private string? LegacySourceTable => Definition.Key switch
    {
        "wrongbook" => "question_errors",
        "english" => "flashcards",
        _ => null
    };

    public bool CanArchive => HasArchive && CanEdit && !IsSelectedArchived;
    public bool CanDeletePermanently => !HasArchive && CanEdit;
    public bool CanRestore => HasArchive && CanEdit && IsSelectedArchived;

    private void OnSelectedItemChanged(ModuleItem? value)
    {
        StatusMessage = null;
        OnPropertyChanged(nameof(CanEdit));
        OnPropertyChanged(nameof(CanOpenLibraryItem));
        OnPropertyChanged(nameof(IsSelectedArchived));
        OnPropertyChanged(nameof(CanArchive));
        OnPropertyChanged(nameof(CanDeletePermanently));
        OnPropertyChanged(nameof(CanRestore));
        DeleteCommand.NotifyCanExecuteChanged();
        ArchiveCommand.NotifyCanExecuteChanged();
        RestoreCommand.NotifyCanExecuteChanged();
        CancelEditCommand.NotifyCanExecuteChanged();
        if (value is null)
        {
            IsEditing = false;
            _suppressDirtyTracking = true;
            try { ResetFields(); }
            finally { _suppressDirtyTracking = false; }
            CaptureFormBaseline();
            return;
        }
        _suppressDirtyTracking = true;
        try
        {
            foreach (var field in Fields)
                field.Value = value.Values.TryGetValue(field.Key, out var text) ? text : string.Empty;
        }
        finally { _suppressDirtyTracking = false; }
        CaptureFormBaseline();
        IsEditing = true;
        TrackLookupRefresh(RefreshLookupsAsync);
    }

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(FormActionLabel));
        OnPropertyChanged(nameof(CanCancelEdit));
        CancelEditCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsDirtyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanCancelEdit));
        CancelEditCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Olay kaynaklı liste yenilemelerinin bitmesini bekler (testler ve ardışık yüklemeler için).</summary>
    public Task WaitForLookupRefreshAsync() => _lookupRefresh;

    private void TrackLookupRefresh(Func<Task> refresh) =>
        _lookupRefresh = RunAfterAsync(_lookupRefresh, refresh);

    private static async Task RunAfterAsync(Task previous, Func<Task> refresh)
    {
        // Not: Bu metot Items (ObservableCollection) ve bağlanabilir özellikleri güncellediği için
        // UI context'ine dönmek zorundadır; ConfigureAwait(false) KULLANILMAZ.
        try { await previous; }
        catch { /* önceki yenileme kendi hata mesajını zaten kaydetti. */ }
        await refresh();
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEdit));
        OnPropertyChanged(nameof(CanOpenLibraryItem));
        OnPropertyChanged(nameof(CanSave));
        OnPropertyChanged(nameof(CanLoad));
        OnPropertyChanged(nameof(CanCancelEdit));
        OnPropertyChanged(nameof(IsSelectedArchived));
        OnPropertyChanged(nameof(CanArchive));
        OnPropertyChanged(nameof(CanDeletePermanently));
        OnPropertyChanged(nameof(CanRestore));
        DeleteCommand.NotifyCanExecuteChanged();
        ArchiveCommand.NotifyCanExecuteChanged();
        RestoreCommand.NotifyCanExecuteChanged();
        AddCommand.NotifyCanExecuteChanged();
        LoadCommand.NotifyCanExecuteChanged();
        OpenLibraryItemCommand.NotifyCanExecuteChanged();
    }

    partial void OnShowArchivedChanged(bool value) => TrackLoad();

    [RelayCommand(CanExecute = nameof(CanOpenLibraryItem))]
    private void OpenLibraryItem()
    {
        ErrorMessage = null;
        StatusMessage = null;
        if (!IsLibrary || SelectedItem is null) return;

        var kind = SelectedItem.Values.TryGetValue("kind", out var rawKind) ? rawKind : null;
        var location = SelectedItem.Values.TryGetValue("path_or_url", out var rawLocation) ? rawLocation : null;
        if (LibraryResourceOpener.TryOpen(kind, location, out var message))
        {
            StatusMessage = "Kaynak açılıyor.";
            return;
        }
        ErrorMessage = message;
    }

    private void TrackLoad() => _loadTask = RunAfterAsync(_loadTask, LoadAsync);

    [RelayCommand(CanExecute = nameof(CanLoad))]
    public async Task LoadAsync()
    {
        if (IsDirty && !_confirmation.Confirm("Kaydedilmemiş değişiklikler",
                "Yenileme formdaki değişiklikleri silecek. Devam etmek istiyor musun?")) return;
        IsDirty = false;
        await _lookupRefresh; // UI context'inde kal (Items koleksiyonu UI thread'inde güncellenir).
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

            var select = Definition.ListSelectSql ?? $"SELECT * FROM {Definition.Table}";
            var rows = await _repository.QueryAsync(
                $"{select} {where} ORDER BY {Definition.OrderBy}");
            Items.Clear();
            OnPropertyChanged(nameof(IsEmpty));
            foreach (var row in rows)
            {
                var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var field in Definition.Fields)
                {
                    var value = row.Text(field.Key) ?? string.Empty;
                    if (field.Key == "status" && Definition.Key is "learning" or "coding")
                        value = NormalizeWorkStatus(value);
                    values[field.Key] = value;
                }
                if (Definition.Key == "planner")
                    values["completed_at"] = row.Text("completed_at") ?? string.Empty;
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
            _suppressSelectionGuard = true;
            try { SelectedItem = null; }
            finally { _suppressSelectionGuard = false; }
            _suppressDirtyTracking = true;
            try { ResetFields(); }
            finally { _suppressDirtyTracking = false; }
            CaptureFormBaseline();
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

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task AddAsync()
    {
        if (IsBusy) return;
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            if (IsEditing)
            {
                await SaveCurrentRecordAsync();
            }
            else
            {
                await InsertCurrentRecordAsync();
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = FriendlyError(ex, IsEditing ? "güncellenemedi" : "eklenemedi");
            await _repository.LogErrorAsync(ex.Message, Definition.Key + (IsEditing ? ".update" : ".add"));
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanCancelEdit))]
    private void CancelEdit()
    {
        if (IsBusy) return;
        if (IsDirty && !_confirmation.Confirm("Değişiklikleri at",
                "Kaydedilmemiş değişiklikleri atmak istiyor musun?")) return;
        IsDirty = false;
        SelectedItem = null;
        _suppressDirtyTracking = true;
        try { ResetFields(); }
        finally { _suppressDirtyTracking = false; }
        CaptureFormBaseline();
    }

    private async Task InsertCurrentRecordAsync()
    {
        if (!TryBuildValues(out var values)) return;
        var relationError = await ValidateRelationsAsync(values, null);
        if (relationError is not null)
        {
            ErrorMessage = relationError;
            return;
        }

        if (LegacySourceTable is not null)
        {
            EnsureLegacyReviewDefaults(values);
            // Gerçek yeni id aynı bağlantı/transaction içinden alınır; çizelge
            // kaydı ana kayıtla birlikte ya tamamlanır ya da birlikte geri alınır.
            await _repository.ExecuteInTransactionAsync(async db =>
            {
                var newId = await db.InsertAsync(Definition.Table, values);
                await SyncLegacyScheduleAsync(db, newId, values);
            });
        }
        else if (Definition.ExtraTable.Length > 0)
        {
            await _repository.ExecuteInTransactionAsync(async db =>
            {
                var (main, extra) = SplitExtraValues(values);
                var newId = await db.InsertAsync(Definition.Table, main);
                await PersistExtraValuesAsync(db, newId, extra);
            });
        }
        else
        {
            await _repository.InsertAsync(Definition.Table, values);
        }
        CaptureFormBaseline();
        await LoadAsync();
    }

    private async Task SaveCurrentRecordAsync()
    {
        var selectedItem = SelectedItem;
        if (selectedItem is null || !TryBuildValues(out var values)) return;
        if (Definition.Key == "learning")
        {
            var parentError = await ValidateTopicParentAsync(selectedItem.Id, OptionalId(values, "parent_topic_id"));
            if (parentError is not null)
            {
                ErrorMessage = parentError;
                return;
            }
        }
        var relationError = await ValidateRelationsAsync(values, selectedItem.Id);
        if (relationError is not null)
        {
            ErrorMessage = relationError;
            return;
        }
        ApplySpacedRepetition(values, selectedItem);
        ApplyReviewReopen(values, selectedItem);
        EnsureLegacyReviewDefaults(values);
        if (Definition.Key == "planner")
        {
            var newStatus = values.TryGetValue("status", out var statusValue) ? statusValue?.ToString() : null;
            var oldStatus = selectedItem.Values.TryGetValue("status", out var oldStatusValue) ? oldStatusValue : null;
            var completedAt = selectedItem.Values.TryGetValue("completed_at", out var oldCompletedAt)
                ? oldCompletedAt
                : string.Empty;
            values["completed_at"] = string.Equals(newStatus, "done", StringComparison.OrdinalIgnoreCase)
                ? string.Equals(oldStatus, "done", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(completedAt)
                    ? completedAt
                    : DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                : null;
        }
        await _repository.ExecuteInTransactionAsync(async scoped =>
        {
            var (main, extra) = SplitExtraValues(values);
            await scoped.UpdateAsync(Definition.Table, selectedItem.Id, main);
            if (extra.Count > 0) await PersistExtraValuesAsync(scoped, selectedItem.Id, extra);
            // Ustalık açık/kapalı fark etmeksizin kaynak ve çizelge aynı transaction'da
            // güncellenir; tarih veya aralık düzenlemesi kuyruğa yansır.
            await SyncLegacyScheduleAsync(scoped, selectedItem.Id, values);
        });
        CaptureFormBaseline();
        await LoadAsync();
    }

    [RelayCommand(CanExecute = nameof(CanDeletePermanently))]
    private async Task DeleteAsync()
    {
        ErrorMessage = null;
        var selectedItem = SelectedItem;
        if (selectedItem is null) return;
        IsBusy = true;
        try
        {
            if (Definition.DeleteGuard is not null)
            {
                var reason = await Definition.DeleteGuard(_repository, selectedItem.Id);
                if (reason is not null)
                {
                    ErrorMessage = reason;
                    return;
                }
            }

            const string summary = "Bu kayıt kalıcı olarak silinecek.";
            if (!_confirmation.Confirm(
                    $"{Definition.Title} kaydı",
                    summary + Environment.NewLine + Environment.NewLine +
                    $"“{selectedItem.DisplayText}” için devam edilsin mi?"))
            {
                return;
            }

            if (LegacySourceTable is { } sourceTable)
            {
                // legacy_review_schedule'da FK/cascade yok; temizlik aynı
                // transaction'da yapılmazsa yetim çizelge satırı kalır.
                await _repository.ExecuteInTransactionAsync(async db =>
                {
                    if (Definition.Key == "wrongbook")
                    {
                        var linked = await db.QueryAsync(
                            "SELECT review_item_key FROM question_error_review_links WHERE question_error_id = $id;",
                            ("$id", selectedItem.Id));
                        foreach (var link in linked)
                        {
                            var itemKey = link.Text("review_item_key");
                            if (string.IsNullOrWhiteSpace(itemKey)) continue;
                            var otherLinks = await db.QueryAsync(
                                "SELECT COUNT(*) AS n FROM question_error_review_links WHERE review_item_key = $key AND question_error_id <> $id;",
                                ("$key", itemKey), ("$id", selectedItem.Id));
                            if (Convert.ToInt32(otherLinks[0].Number("n")) == 0)
                                await db.ExecuteAsync("DELETE FROM learning_review_items WHERE item_key = $key;", ("$key", itemKey));
                        }
                    }
                    await db.ExecuteAsync(
                        "DELETE FROM legacy_review_schedule WHERE source_table = $table AND source_id = $id;",
                        ("$table", sourceTable), ("$id", selectedItem.Id));
                    await db.DeleteAsync(Definition.Table, selectedItem.Id);
                });
            }
            else
            {
                await _repository.DeleteAsync(Definition.Table, selectedItem.Id);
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
        var selectedItem = SelectedItem;
        if (selectedItem is null || !HasArchive) return;
        IsBusy = true;
        try
        {
            if (!_confirmation.Confirm(
                    $"{Definition.Title} kaydını arşivle",
                    $"“{selectedItem.DisplayText}” arşivlenecek. İstediğinde geri alabilirsin. Devam edilsin mi?"))
            {
                return;
            }
            await ArchiveInTransactionAsync(selectedItem, Definition.ArchiveArchivedValue);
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
        var selectedItem = SelectedItem;
        if (selectedItem is null || !HasArchive) return;
        IsBusy = true;
        try
        {
            await _repository.ExecuteInTransactionAsync(async scoped =>
            {
                var value = Definition.ArchiveRestoreValue;
                if (Definition.Key == "learning")
                {
                    var rows = await scoped.QueryAsync(
                        "SELECT previous_status FROM topic_archive_states WHERE topic_id = $id;",
                        ("$id", selectedItem.Id));
                    if (rows.Count > 0 && !string.IsNullOrWhiteSpace(rows[0].Text("previous_status")))
                        value = NormalizeWorkStatus(rows[0].Text("previous_status")!);
                }
                await scoped.ExecuteAsync(
                    $"UPDATE {Definition.Table} SET {Definition.ArchiveColumn} = $value WHERE id = $id",
                    ("$value", value), ("$id", selectedItem.Id));
            });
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

    private async Task ArchiveInTransactionAsync(ModuleItem selectedItem, string archivedValue)
    {
        await _repository.ExecuteInTransactionAsync(async scoped =>
        {
            await scoped.ExecuteAsync(
                $"UPDATE {Definition.Table} SET {Definition.ArchiveColumn} = $value WHERE id = $id",
                ("$value", archivedValue), ("$id", selectedItem.Id));
            await SaveArchiveStateAsync(scoped, selectedItem);
        });
    }

    private async Task SaveArchiveStateAsync(EntityRepository repository, ModuleItem selectedItem)
    {
        if (Definition.Key != "learning") return;
        string? previous = null;
        if (selectedItem.Values.TryGetValue("status", out var value))
        {
            previous = value;
        }
        if (string.IsNullOrWhiteSpace(previous) || previous == "archived") previous = "not_started";
        await repository.ExecuteAsync(
            """
            INSERT INTO topic_archive_states (topic_id, previous_status, archived_at)
            VALUES ($id, $status, CURRENT_TIMESTAMP)
            ON CONFLICT(topic_id) DO UPDATE SET
                previous_status = excluded.previous_status,
                archived_at = excluded.archived_at;
            """,
            ("$id", selectedItem.Id), ("$status", previous));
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

    private async Task<string?> ValidateRelationsAsync(IReadOnlyDictionary<string, object?> values, long? excludeId)
    {
        if (Definition.Key == "topic-map")
        {
            return await ValidateTopicMappingAsync(values, excludeId);
        }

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

    /// <summary>
    /// Kullanıcı seçimini korur: aynı çift iki kez eklenemez ve geçersiz/eski
    /// kimlikler sessizce yazılmaz. Kalıcı kimlikler (id / stable_key) kullanılır.
    /// </summary>
    private async Task<string?> ValidateTopicMappingAsync(
        IReadOnlyDictionary<string, object?> values, long? excludeId)
    {
        var topicId = OptionalId(values, "topic_id");
        if (topicId is null) return "Geçerli bir kullanıcı konusu seçin.";

        var contentKey = values.TryGetValue("content_topic_key", out var raw)
            ? raw?.ToString()?.Trim()
            : null;
        if (string.IsNullOrEmpty(contentKey)) return "Geçerli bir içerik konusu seçin.";

        var duplicate = await _repository.QueryAsync(
            """
            SELECT id FROM topic_content_links
            WHERE topic_id = $topic AND content_topic_key = $key AND id <> $exclude
            LIMIT 1;
            """,
            ("$topic", topicId.Value), ("$key", contentKey), ("$exclude", excludeId ?? -1));
        return duplicate.Count == 0 ? null : "Bu konu ve içerik konusu zaten eşleştirildi.";
    }

    private async Task<bool> BelongsToSubjectAsync(string table, long id, long subjectId)
    {
        var rows = await _repository.QueryAsync(
            $"SELECT subject_id FROM {table} WHERE id = $id", ("$id", id));
        return rows.Count > 0 && Convert.ToInt64(rows[0].Number("subject_id")) == subjectId;
    }

    private bool IsInRange(ModuleField field, double number)
    {
        if (Definition.Ranges is null ||
            !Definition.Ranges.TryGetValue(field.Key, out var range))
        {
            return true;
        }
        if (number >= range.Min && number <= range.Max)
        {
            return true;
        }
        ErrorMessage = $"{field.Label} alanı {range.Min:0.##}–{range.Max:0.##} aralığında olmalı.";
        return false;
    }

    private (Dictionary<string, object?> Main, Dictionary<string, object?> Extra) SplitExtraValues(
        IReadOnlyDictionary<string, object?> values)
    {
        var main = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var extra = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var keys = Definition.ExtraFieldKeys ?? [];
        foreach (var (key, value) in values)
        {
            if (keys.Contains(key, StringComparer.OrdinalIgnoreCase)) extra[key] = value;
            else main[key] = value;
        }
        return (main, extra);
    }

    private async Task PersistExtraValuesAsync(
        EntityRepository repository, long id, IReadOnlyDictionary<string, object?> extra)
    {
        if (extra.Count == 0) return;
        var columns = string.Join(", ", extra.Keys.Select(k => $"{k} = excluded.{k}"));
        var names = string.Join(", ", extra.Keys.Select(k => "$" + k));
        var keyColumn = Definition.ExtraKeyColumn;
        var parameters = new List<(string Name, object? Value)> { ("$id", id) };
        parameters.AddRange(extra.Select(pair => (
            "$" + pair.Key,
            pair.Value is string text && string.IsNullOrWhiteSpace(text) ? DBNull.Value : pair.Value)));
        await repository.ExecuteAsync(
            $"""
            INSERT INTO {Definition.ExtraTable} ({keyColumn}, {string.Join(", ", extra.Keys)})
            VALUES ($id, {names})
            ON CONFLICT({keyColumn}) DO UPDATE SET {columns}, updated_at = CURRENT_TIMESTAMP;
            """,
            parameters.ToArray());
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
                                    Definition.RealFields.Contains(field.Key) ||
                                    Definition.TimeFields?.Contains(field.Key) == true
                    ? DBNull.Value
                    : string.Empty;
                continue;
            }

            if (field.Choices is not null && !field.Choices.Any(c => c.Value == raw))
            {
                ErrorMessage = $"{field.Label} alanı geçerli bir seçenek olmalı.";
                return false;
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
                    ErrorMessage = $"{field.Label} alanı tam sayı olmalı.";
                    return false;
                }
                if (!IsInRange(field, number))
                {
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
                if (!IsInRange(field, real))
                {
                    return false;
                }
                values[field.Key] = real;
            }
            else if (Definition.DateFields?.Contains(field.Key) == true)
            {
                if (!DateText.TryParse(raw, out var date))
                {
                    ErrorMessage = $"{field.Label} alanı geçerli bir tarih olmalı (yyyy-MM-dd, gg.AA.yyyy veya UTC ISO 8601).";
                    return false;
                }
                var original = Fields.First(f => f.Key == field.Key).Value;
                values[field.Key] = DateText.FormatForStorage(
                    date, original, Definition.DateTimeFields?.Contains(field.Key) == true);
            }
            else if (Definition.TimeFields?.Contains(field.Key) == true)
            {
                if (!TimeSpan.TryParseExact(raw, @"hh\:mm", CultureInfo.InvariantCulture, out _))
                {
                    ErrorMessage = $"{field.Label} alanı HH:mm biçiminde olmalı.";
                    return false;
                }
                values[field.Key] = raw;
            }
            else if (Definition.PathOrUrlFields?.Contains(field.Key) == true)
            {
                if (!EducationLinkOpener.IsAllowedUrl(raw) &&
                    !(Path.IsPathRooted(raw) && File.Exists(raw)))
                {
                    ErrorMessage = $"{field.Label} alanı http(s) bağlantısı veya erişilebilir bir dosya yolu olmalı.";
                    return false;
                }
                values[field.Key] = raw;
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

    private static string NormalizeWorkStatus(string value) => value switch
    {
        "studying" => "in_progress",
        "done" => "learned",
        _ => value
    };

    /// <summary>Yanlış defteri ve kelime kartları için aralıklı tekrar değerlerini hesaplar.</summary>
    private bool ApplySpacedRepetition(Dictionary<string, object?> values, ModuleItem selectedItem)
    {
        if (Definition.Key is not ("wrongbook" or "english")) return false;
        var mastered = string.Equals(values.TryGetValue("is_mastered", out var m) ? m?.ToString() : "0", "1");
        if (!mastered) return false;

        var current = 0;
        if (selectedItem.Values.TryGetValue("review_interval_days", out var raw) &&
            int.TryParse(raw, out var parsed)) current = parsed;
        var next = ReviewLadder.FirstOrDefault(x => x > current, ReviewLadder[^1]);
        values["review_interval_days"] = next;
        var existingDue = values.TryGetValue("next_review_at", out var due) ? due?.ToString() ?? string.Empty : string.Empty;
        values["next_review_at"] = DateText.FormatForStorage(DateTime.Today.AddDays(next), existingDue, true);
        return true;
    }

    private static bool IsMastered(IReadOnlyDictionary<string, object?> values) =>
        string.Equals(values.TryGetValue("is_mastered", out var value) ? value?.ToString() : "0",
            "1", StringComparison.Ordinal);

    private static int LegacyInterval(IReadOnlyDictionary<string, object?> values)
    {
        if (values.TryGetValue("review_interval_days", out var raw) && raw is not null && raw != DBNull.Value &&
            int.TryParse(raw.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var interval) &&
            interval > 0)
        {
            return interval;
        }
        return 1;
    }

    /// <summary>Boş tekrar tarihini quiz akışıyla aynı varsayılana çeker; kullanıcı tarihine dokunmaz.</summary>
    private void EnsureLegacyReviewDefaults(Dictionary<string, object?> values)
    {
        if (LegacySourceTable is null) return;
        if (!values.TryGetValue("next_review_at", out var raw) || string.IsNullOrWhiteSpace(raw?.ToString()))
        {
            values["next_review_at"] = DateTime.Now.AddDays(1)
                .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }
        values["review_interval_days"] = LegacyInterval(values);
    }

    /// <summary>Ustalaşılmış kaydı yeniden açınca yeni hata gibi ilk güne döner.</summary>
    private bool ApplyReviewReopen(Dictionary<string, object?> values, ModuleItem selectedItem)
    {
        if (LegacySourceTable is null || IsMastered(values)) return false;
        var wasMastered = selectedItem.Values.TryGetValue("is_mastered", out var old) &&
                          string.Equals(old?.ToString(), "1", StringComparison.Ordinal);
        if (!wasMastered) return false;

        values["review_interval_days"] = 1;
        var original = values.TryGetValue("next_review_at", out var due) ? due?.ToString() ?? string.Empty : string.Empty;
        values["next_review_at"] = DateText.FormatForStorage(
            DateTime.Now.AddDays(1), original, true);
        return true;
    }

    private static async Task<bool> HasSrsLinkAsync(EntityRepository repository, long id)
    {
        var links = await repository.QueryAsync(
            """
            SELECT 1 AS n FROM question_error_review_links
            WHERE question_error_id = $id AND review_item_key IS NOT NULL
            LIMIT 1;
            """,
            ("$id", id));
        return links.Count > 0;
    }

    /// <summary>Yerel zaman metnini learning_review_items.due_at'ın UTC standardına çevirir.</summary>
    private static string ToUtcText(string localDueText)
    {
        if (DateTime.TryParse(localDueText, CultureInfo.InvariantCulture, DateTimeStyles.None, out var local))
        {
            var utc = DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime();
            return utc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }
        return localDueText;
    }

    private async Task SyncLegacyScheduleAsync(
        EntityRepository repository, long id, IReadOnlyDictionary<string, object?> values)
    {
        var sourceTable = LegacySourceTable;
        if (sourceTable is null) return;

        // Quiz kaynağından gelen kayıt tek bir SRS kartında kalır; yanlış defteri
        // düzenlemesi de o kanonik kartın açık/kapalı ve vade durumunu eşitler.
        if (sourceTable == "question_errors" && await HasSrsLinkAsync(repository, id))
        {
            var linked = await repository.QueryAsync(
                "SELECT review_item_key FROM question_error_review_links WHERE question_error_id = $id AND review_item_key IS NOT NULL;",
                ("$id", id));
            var linkedDueAt = values.TryGetValue("next_review_at", out var linkedDue)
                ? linkedDue?.ToString()
                : null;
            // learning_review_items.due_at UTC standardıyla yazılır (GetDueReviewsAsync
            // CURRENT_TIMESTAMP = UTC ile karşılaştırır); formdan gelen next_review_at yereldir.
            if (!string.IsNullOrWhiteSpace(linkedDueAt))
                linkedDueAt = ToUtcText(linkedDueAt);
            var interval = LegacyInterval(values);
            foreach (var link in linked)
            {
                await repository.ExecuteAsync(
                    "UPDATE learning_review_items SET is_mastered = $mastered, due_at = COALESCE($due, due_at), interval_days = $interval, updated_at = CURRENT_TIMESTAMP WHERE item_key = $key;",
                    ("$key", link.Text("review_item_key")),
                    ("$mastered", IsMastered(values) ? 1 : 0),
                    ("$due", linkedDueAt),
                    ("$interval", interval));
            }
            return;
        }

        var due = values.TryGetValue("next_review_at", out var rawDue) ? rawDue?.ToString() : null;
        if (string.IsNullOrWhiteSpace(due))
        {
            due = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }

        await repository.ExecuteAsync(
            """
            INSERT INTO legacy_review_schedule (source_table, source_id, is_open, due_at, interval_days)
            VALUES ($table, $id, $open, $due, $interval)
            ON CONFLICT(source_table, source_id) DO UPDATE SET
                is_open = excluded.is_open,
                due_at = excluded.due_at,
                interval_days = excluded.interval_days;
            """,
            ("$table", sourceTable), ("$id", id), ("$open", IsMastered(values) ? 0 : 1),
            ("$due", due), ("$interval", LegacyInterval(values)));
    }

    private void ResetFields()
    {
        foreach (var field in Definition.Fields)
        {
            Fields.First(f => f.Key == field.Key).Value = field.DefaultValue;
        }
    }

    private void OnFormFieldPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_suppressDirtyTracking || e.PropertyName != nameof(FormField.Value)) return;
        IsDirty = Fields.Any(field => !_formBaseline.TryGetValue(field.Key, out var original) ||
            !string.Equals(field.Value ?? string.Empty, original, StringComparison.Ordinal));
        CancelEditCommand.NotifyCanExecuteChanged();
    }

    private void CaptureFormBaseline()
    {
        _formBaseline.Clear();
        foreach (var field in Fields) _formBaseline[field.Key] = field.Value ?? string.Empty;
        IsDirty = false;
        CancelEditCommand.NotifyCanExecuteChanged();
    }
}
