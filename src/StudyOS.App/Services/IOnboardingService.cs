using StudyOS.App.Models;

namespace StudyOS.App.Services;

public interface IOnboardingService
{
    IReadOnlyList<string> Validate(
        StudentProfile profile,
        IReadOnlyList<SchoolSlot> schoolSlots,
        IReadOnlyList<StudyAvailabilitySlot> availabilitySlots);

    Task SaveAsync(
        StudentProfile profile,
        IReadOnlyList<SchoolSlot> schoolSlots,
        IReadOnlyList<StudyAvailabilitySlot> availabilitySlots,
        CancellationToken cancellationToken = default);
}
