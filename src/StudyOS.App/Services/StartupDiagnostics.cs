using System.IO;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Başlatma hatalarını mümkünse app_errors tablosuna yazar.</summary>
public static class StartupDiagnostics
{
    public static async Task<bool> TryLogAsync(DatabaseContext context, string stage, Exception exception)
    {
        try
        {
            if (!File.Exists(context.DatabasePath))
            {
                return false;
            }
            var repository = new EntityRepository(context);
            await repository.LogErrorAsync(
                $"Başlatma ({stage}): {exception.GetType().Name}: {exception.Message}", "AppStartup");
            return true;
        }
        catch
        {
            // Migration henüz tamamlanmadıysa app_errors yok; ikincil hata gizlenmez ama
            // kullanıcıya ana hata gösterilir.
            return false;
        }
    }
}
