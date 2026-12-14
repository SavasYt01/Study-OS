namespace StudyOS.App.Services.Learning;

/// <summary>
/// Öğretmen/planner/analytics için öğrenci bağlamı üreten servis sözleşmesi.
/// Faz 1'de somut <see cref="StudentContextService"/> korunur; arayüz sayesinde
/// ViewModel testlerinde sahte bağlam üretilebilir.
/// </summary>
public interface IStudentContextService
{
    Task<StudentContext> BuildAsync();
}
