namespace StudyOS.App.ViewModels;

/// <summary>
/// Açılışta kurulum sihirbazının sonucuna göre uygulamanın çıkıp çıkmayacağını belirler.
/// Yalnızca "profil yok + erteleme yok" durumunda ve kullanıcı pencereyi kapattığında çıkılır.
/// "Daha sonra" ertelemeyi kaydeder ve ana ekran uyarıyla açılır.
/// </summary>
public static class OnboardingFlowDecider
{
    public static bool ShouldExitAfterOnboarding(bool hasProfile, bool deferred, OnboardingResult result) =>
        !hasProfile && !deferred && result == OnboardingResult.Cancelled;
}
