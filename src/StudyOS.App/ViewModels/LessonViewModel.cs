using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace StudyOS.App.ViewModels;

public sealed partial class LessonViewModel : ObservableObject
{
    public LessonViewModel(LearningHubViewModel learning, AiTutorViewModel billy)
    {
        Learning = learning;
        Billy = billy;
        Learning.PropertyChanged += OnLearningPropertyChanged;
    }

    public LearningHubViewModel Learning { get; }
    public AiTutorViewModel Billy { get; }

    [ObservableProperty] private bool isBillyVisible = true;
    [ObservableProperty] private string contextLabel = "Bir ders seçin";

    // Hızlı konu değişimlerinde (örn. konu → null → yeni konu) async void
    // handler'ları çakışabilir; yalnızca en güncel değişimin hata/etiket
    // güncellemesine izin vermek için generation guard.
    private int _topicContextGeneration;

    public bool HasSelectedTopic => Learning.SelectedTopic is not null;

    private async void OnLearningPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(LearningHubViewModel.SelectedTopic)) return;
        var generation = ++_topicContextGeneration;
        try
        {
            OnPropertyChanged(nameof(HasSelectedTopic));
            if (Learning.SelectedTopic is { } topic)
            {
                ContextLabel = $"{Learning.SelectedTrack?.Title} · {topic.Title}";
                await Billy.SetTopicContextAsync(topic.Key, topic.Title);
            }
            else
            {
                ContextLabel = "Bir ders seçin";
                // Ders seçimi kalktığında Billy'nin konu bağlamı, seçili öğretim
                // konusu ve açık oturumu da temizlenmeli; aksi halde eski dersin
                // bağlamıyla sohbet devam eder. Null→null dahil her clear,
                // Billy'de generation'ı invalidation eder ve açık oturumu kapatır.
                await Billy.ClearTopicContextAsync();
            }
        }
        catch (System.Exception ex)
        {
            // Daha yeni bir konu seçimi geldiysa eski hatayı gösterme.
            if (generation != _topicContextGeneration) return;
            Billy.ErrorMessage = "Ders bağlamı güncellenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private void ToggleBilly() => IsBillyVisible = !IsBillyVisible;

    [RelayCommand]
    private void OpenFullBilly() => OpenBillyRequested?.Invoke(Learning.SelectedTopic?.Key);

    [RelayCommand]
    private void BackToCourse() => NavigateRequested?.Invoke("lesson-back");

    public event Action<string?>? OpenBillyRequested;
    public event Action<string?>? NavigateRequested;
}
