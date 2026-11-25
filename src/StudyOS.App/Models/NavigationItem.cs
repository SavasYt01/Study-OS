namespace StudyOS.App.Models;

/// <summary>Kullanıcı profiline göre öne çıkarılan menü kısayolu.</summary>
public sealed record NavigationItem(string Key, string Title, string Icon);
