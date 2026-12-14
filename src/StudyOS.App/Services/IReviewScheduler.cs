namespace StudyOS.App.Services;

/// <summary>
/// Aralıklı tekrar (SRS) hesaplama sözleşmesi. Kural tek yerde kalır
/// (<see cref="ReviewSchedulingService"/>); arayüz yalnızca testlerde ve
/// gelecekteki alternatif uygulamalarda değiştirilebilirlik sağlar.
/// </summary>
public interface IReviewScheduler
{
    int[] Ladder { get; }

    (int IntervalDays, int Repetitions) Schedule(int quality, int repetitions);

    (int IntervalDays, int Repetitions) ScheduleCorrectAnswer(int repetitions);
}

/// <summary>Statik <see cref="ReviewSchedulingService"/> kuralını delege eden varsayılan uygulama.</summary>
public sealed class ReviewScheduler : IReviewScheduler
{
    public int[] Ladder => ReviewSchedulingService.Ladder;

    public (int IntervalDays, int Repetitions) Schedule(int quality, int repetitions) =>
        ReviewSchedulingService.Schedule(quality, repetitions);

    public (int IntervalDays, int Repetitions) ScheduleCorrectAnswer(int repetitions) =>
        ReviewSchedulingService.ScheduleCorrectAnswer(repetitions);
}
