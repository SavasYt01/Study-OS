namespace StudyOS.App.ViewModels;

public sealed class PlaceholderPageViewModel(string title, string description) 
{
    public string Title { get; } = title;
    public string Description { get; } = description;
    public string StatusText { get; } = "Bu modül geliştirme yol haritasında. İlk sürümde temel ekran ve gezinme altyapısı hazırlanıyor.";
}
