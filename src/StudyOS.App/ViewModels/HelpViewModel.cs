using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace StudyOS.App.ViewModels;

public sealed partial class HelpViewModel : ObservableObject
{
    public event Action<string?>? NavigateRequested;

    [RelayCommand]
    private void OpenExplore() => NavigateRequested?.Invoke("explore");

    [RelayCommand]
    private void OpenBilly() => NavigateRequested?.Invoke("ai");

    [RelayCommand]
    private void OpenSettings() => NavigateRequested?.Invoke("settings");
}
