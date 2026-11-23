using StudyOS.App.Models;

namespace StudyOS.App.Services;

public interface IStudentProfileRepository
{
    Task<StudentProfile?> LoadAsync(CancellationToken cancellationToken = default);
    Task<bool> HasProfileAsync(CancellationToken cancellationToken = default);
    Task<bool> IsDeferredAsync(CancellationToken cancellationToken = default);
    Task SetDeferredAsync(bool deferred, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<SchoolSlot> SchoolSlots, IReadOnlyList<StudyAvailabilitySlot> AvailabilitySlots)> LoadSlotsAsync(
        CancellationToken cancellationToken = default);

    Task SaveAsync(
        StudentProfile profile,
        IReadOnlyList<SchoolSlot> schoolSlots,
        IReadOnlyList<StudyAvailabilitySlot> availabilitySlots,
        CancellationToken cancellationToken = default);

    Task<int> SeedSubjectsAsync(
        StudentProfile profile,
        IReadOnlyList<SchoolSlot> schoolSlots,
        CancellationToken cancellationToken = default);
}
