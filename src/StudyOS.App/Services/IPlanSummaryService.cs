namespace StudyOS.App.Services;

/// <summary>
/// Plan okuma/yazma sözleşmesinin bağlam kurucu için gereken küçük yüzü.
/// Somut <see cref="StudyPlanService"/> tüm plan işlevlerini korur; bu arayüz
/// yalnızca bağımlılığı daraltmak için kullanılır.
/// </summary>
public interface IPlanSummaryService
{
    Task<StudyPlanService.WeekSummary> GetWeekSummaryAsync(DateOnly weekStart, CancellationToken cancellationToken = default);
}
