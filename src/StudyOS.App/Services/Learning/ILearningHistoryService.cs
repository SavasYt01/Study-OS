namespace StudyOS.App.Services.Learning;

/// <summary>
/// Öğrenme geçmişi okuma sözleşmesi. Somut <see cref="LearningHistoryService"/>
/// korunur; arayüz, analytics ve profil ekranlarının testlerde sahte veriyle
/// çalıştırılabilmesini sağlar.
/// </summary>
public interface ILearningHistoryService
{
    Task<IReadOnlyList<DayHistoryRow>> GetRecentDaysAsync(int days = 30);

    Task<IReadOnlyList<MonthTrendRow>> GetMonthlyTrendAsync(int months = 3);

    Task<TopicProgressReport?> GetTopicReportAsync(string topicKey);
}
