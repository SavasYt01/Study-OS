using StudyOS.App.Models;

namespace StudyOS.App.Services;

public sealed class OnboardingService(IStudentProfileRepository repository) : IOnboardingService
{
    public IReadOnlyList<string> Validate(
        StudentProfile profile,
        IReadOnlyList<SchoolSlot> schoolSlots,
        IReadOnlyList<StudyAvailabilitySlot> availabilitySlots)
    {
        var errors = new List<string>();

        if (profile.GradeLevel is < 9 or > 12)
        {
            errors.Add("Sınıf 9 ile 12 arasında olmalı.");
        }

        if (!profile.HasAnyScope)
        {
            errors.Add("En az bir öğrenme alanı seçmelisin.");
        }

        if (profile.ScopeAyt && string.IsNullOrWhiteSpace(profile.ScoreType))
        {
            errors.Add("AYT seçildiği için puan türünü belirtmelisin.");
        }

        if (profile.DailyTargetMinutes is < 15 or > 480)
        {
            errors.Add("Günlük hedef süre 15 ile 480 dakika arasında olmalı.");
        }

        for (var i = 0; i < schoolSlots.Count; i++)
        {
            var slot = schoolSlots[i];
            if (slot.DayOfWeek is < 1 or > 7)
            {
                errors.Add($"{i + 1}. okul programı satırında geçerli bir gün seç.");
            }

            if (slot.EndTime <= slot.StartTime)
            {
                errors.Add($"{i + 1}. okul programı satırında bitiş saati başlangıçtan sonra olmalı.");
            }
        }

        for (var i = 0; i < availabilitySlots.Count; i++)
        {
            var slot = availabilitySlots[i];
            if (slot.DayOfWeek is < 1 or > 7)
            {
                errors.Add($"{i + 1}. çalışma bloğunda geçerli bir gün seç.");
            }

            if (slot.EndTime <= slot.StartTime)
            {
                errors.Add($"{i + 1}. çalışma bloğunda bitiş saati başlangıçtan sonra olmalı.");
            }
        }

        return errors;
    }

    public async Task SaveAsync(
        StudentProfile profile,
        IReadOnlyList<SchoolSlot> schoolSlots,
        IReadOnlyList<StudyAvailabilitySlot> availabilitySlots,
        CancellationToken cancellationToken = default)
    {
        var errors = Validate(profile, schoolSlots, availabilitySlots);
        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join(" ", errors));
        }

        // AYT kapatıldığında eski puan türü kalmasın.
        var scoreType = profile.ScopeAyt ? profile.ScoreType : null;
        var normalized = new StudentProfile
        {
            DisplayName = profile.DisplayName,
            GradeLevel = profile.GradeLevel,
            TargetProgram = profile.TargetProgram,
            ScopeSchool = profile.ScopeSchool,
            ScopeTyt = profile.ScopeTyt,
            ScopeAyt = profile.ScopeAyt,
            ScopeEnglish = profile.ScopeEnglish,
            ScopeCoding = profile.ScopeCoding,
            ScoreType = scoreType,
            EnglishLevel = profile.EnglishLevel,
            CodingGoal = profile.CodingGoal,
            DailyTargetMinutes = profile.DailyTargetMinutes
        };

        await repository.SaveAsync(normalized, schoolSlots, availabilitySlots, cancellationToken);
        await repository.SeedSubjectsAsync(normalized, schoolSlots, cancellationToken);
        await repository.SetDeferredAsync(false, cancellationToken);
    }
}
