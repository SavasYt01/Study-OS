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
    private readonly SemaphoreSlim _loadGate = new(1, 1);
    private static readonly int[] ReviewLadder = [1, 3, 7, 14, 30];

    public ModuleViewModel(ModuleDefinition definition, EntityRepository repository)
    {
        Definition = definition;
        _repository = repository;
        foreach (var field in definition.Fields)
        {
            var formField = new FormField(field.Key, field.Label, field.Placeholder, field.DefaultValue);
            if (field.Choices is not null)
            {
                formField.IsLookup = true;
                foreach (var choice in field.Choices) formField.LookupItems.Add(new LookupItem(choice.Value, choice.Display));
            }
            else if (field.Lookup is not null)
            {
                formField.IsLookup = true;
            }
            Fields.Add(formField);
        }
    }

    public ModuleDefinition Definition { get; }
    public string Title => Definition.Title;
    public string Description => Definition.Description;

    public ObservableCollection<ModuleItem> Items { get; } = [];
    public ObservableCollection<FormField> Fields { get; } = [];

    [ObservableProperty] private ModuleItem? selectedItem;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool showArchived;

    public bool CanEdit => SelectedItem is not null && !IsBusy;
    public bool IsEmpty => Items.Count == 0;
    public bool HasArchive => Definition.ArchiveColumn.Length > 0;
    public bool CanArchive => HasArchive && Definition.DeleteGuard is not null && CanEdit;
    public bool CanRestore => HasArchive && CanEdit;

    partial void OnSelectedItemChanged(ModuleItem? value)
    {
        OnPropertyChanged(nameof(CanEdit));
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
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEdit));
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
        foreach (var field in Definition.Fields.Where(f => f.Lookup is not null))
        {
            var formField = Fields.First(f => f.Key == field.Key);
            var rows = await _repository.QueryAsync(field.Lookup!.SelectSql);
            formField.LookupItems.Clear();
            formField.LookupItems.Add(new LookupItem("", "— seçiniz —"));
            foreach (var row in rows)
            {
                formField.LookupItems.Add(new LookupItem(row.Text("value") ?? "", row.Text("display") ?? ""));
            }
        }
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        ErrorMessage = null;
        if (!TryBuildValues(out var values)) return;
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
        ApplySpacedRepetition(values);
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

            if (HasArchive)
            {
                await _repository.ExecuteAsync(
                    $"UPDATE {Definition.Table} SET {Definition.ArchiveColumn} = $value WHERE id = $id",
                    ("$value", Definition.ArchiveArchivedValue), ("$id", SelectedItem.Id));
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
            await _repository.ExecuteAsync(
                $"UPDATE {Definition.Table} SET {Definition.ArchiveColumn} = $value WHERE id = $id",
                ("$value", Definition.ArchiveRestoreValue), ("$id", SelectedItem.Id));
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
                // Boş isteğe bağlı sayısal alanlar NULL yazılmalı; metin "" SQLite'da
                // foreign key kolonuna geçersiz değer olarak girilir.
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
    private void ApplySpacedRepetition(Dictionary<string, object?> values)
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
    }

    private void ResetFields()
    {
        foreach (var field in Definition.Fields)
        {
            Fields.First(f => f.Key == field.Key).Value = field.DefaultValue;
        }
    }
}
