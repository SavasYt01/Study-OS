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
    private static readonly int[] ReviewLadder = [1, 3, 7, 14, 30];

    public ModuleViewModel(ModuleDefinition definition, EntityRepository repository)
    {
        Definition = definition;
        _repository = repository;
        foreach (var field in definition.Fields)
        {
            Fields.Add(new FormField(field.Key, field.Label, field.Placeholder, field.DefaultValue));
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

    public bool CanEdit => SelectedItem is not null && !IsBusy;
    public bool IsEmpty => Items.Count == 0;

    partial void OnSelectedItemChanged(ModuleItem? value)
    {
        OnPropertyChanged(nameof(CanEdit));
        UpdateCommand.NotifyCanExecuteChanged();
        DeleteCommand.NotifyCanExecuteChanged();
        if (value is null) return;
        foreach (var field in Fields)
        {
            field.Value = value.Values.TryGetValue(field.Key, out var text) ? text : string.Empty;
        }
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEdit));
        UpdateCommand.NotifyCanExecuteChanged();
        DeleteCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            var where = string.IsNullOrWhiteSpace(Definition.Where) ? "" : "WHERE " + Definition.Where;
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
                Items.Add(new ModuleItem
                {
                    Id = row.Id,
                    DisplayText = Definition.Display(row),
                    DetailText = Definition.Detail(row),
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
            ErrorMessage = "Kayıt eklenemedi: " + ex.Message;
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

        ApplySpacedRepetition(values);
        IsBusy = true;
        try
        {
            await _repository.UpdateAsync(Definition.Table, SelectedItem.Id, values);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Kayıt güncellenemedi: " + ex.Message;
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
            await _repository.DeleteAsync(Definition.Table, SelectedItem.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Kayıt silinemedi: " + ex.Message;
            await _repository.LogErrorAsync(ex.Message, Definition.Key + ".delete");
        }
        finally
        {
            IsBusy = false;
        }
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
