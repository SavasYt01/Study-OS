using System.Text;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Çevrimdışı kural tabanlı öğretmen motoru. Ağ isteği ve API anahtarı
/// kullanmaz; StudentContext verisiyle kişiselleştirilmiş kısa yanıtlar üretir.
/// Sağlayıcı yokluğunda her zaman çalışacak Mod 1 budur.
/// </summary>
public sealed class OfflineTutorService
{
    public Task<string> AnswerAsync(string question, StudentContext context)
    {
        var lower = question.ToLowerInvariant().Replace("i\u0307", "i");

        // Günlük özet / haftalık rapor: gerçek kayıtlardan kısa değerlendirme.
        if (lower.Contains("günlük özet") || lower.Contains("gunluk ozet") ||
            lower.Contains("bugün ne yaptım") || lower.Contains("bugun ne yaptim"))
        {
            return Task.FromResult(BuildDailySummary(context));
        }

        if (lower.Contains("haftalık") || lower.Contains("haftalik") ||
            lower.Contains("haftayı değerlendir") || lower.Contains("haftayi degerlendir"))
        {
            return Task.FromResult(BuildWeeklyReview(context));
        }

        if (lower.Contains("ingilizce") || lower.Contains("ıngılızce") ||
            lower.Contains("kelime") || lower.Contains("english"))
        {
            return Task.FromResult(context.UnmasteredCards == 0
                ? "İngilizce ekranından seviyene uygun kelime kartları ekle. Kartlar aralıklı tekrar takvimine girer."
                : $"Ustalaşılmamış {context.UnmasteredCards} kelime kartın var. Günde küçük bir grup hâlinde tekrar et; kartı 'ustalaşıldı' olarak güncellediğinde sonraki tarih otomatik ilerler.");
        }

        if (lower.Contains("tekrar") || lower.Contains("yanlış"))
        {
            if (context.PendingReviews == 0)
            {
                return Task.FromResult("Tekrar kuyruğunda açık kayıt yok. Yanlış cevap ve ustalaşılmamış kelime kartları tek kuyrukta planlanır; doğru tekrarlarda aralık otomatik uzar.");
            }

            var reasonPart = context.MistakeReasons.Count == 0
                ? string.Empty
                : $" En sık hata nedenin: {string.Join(", ", context.MistakeReasons.Take(2))}.";
            return Task.FromResult($"Tekrar kuyruğunda {context.PendingReviews} açık kayıt var. Önce en eski tekrar tarihli olanları çöz; doğru cevapta aralık tek SRS kuralıyla uzar.{reasonPart}");
        }

        if (lower.Contains("doğrula") || lower.Contains("dogrula") ||
            lower.Contains("doğrulama") || lower.Contains("öğrendim mi") ||
            lower.Contains("ogrendim mi"))
        {
            return Task.FromResult(context.VerificationReady == 0
                ? "Doğrulamaya hazır konu yok. Bir konu Yetkin seviyesine ulaştığında ders ekranındaki 'Doğrula' düğmesi ayrı bir kanıt kaydeder ve konuyu Öğrenildi durumuna taşır."
                : $"Doğrulamaya hazır {context.VerificationReady} konun var. Ders ekranında 'Doğrula' düğmesini kullan; doğrulama ayrı bir kanıt kaydeder ve konuyu Öğrenildi durumuna taşır.");
        }

        if (lower.Contains("matematik") || lower.Contains("tyt") || lower.Contains("ayt") ||
            lower.Contains("yazılım") || lower.Contains("c#"))
        {
            var weakPart = context.WeakTopics.Count == 0
                ? string.Empty
                : $" Geliştirmen gereken konular: {string.Join(", ", context.WeakTopics.Take(3))}.";
            return Task.FromResult(context.ContentTopics == 0
                ? "Bu alan için henüz içerik konusu yok. İçerik Merkezi'nden ilk konuyu aç; durum ve ilerlemeyi orada takip et."
                : $"{context.ContentTopics} içerik konun var.{weakPart} Zayıf olduğun konuyu çalışıp ilerleme durumunu güncelle, ardından o konuya kısa bir görev bağla.");
        }

        if (lower.Contains("plan") || lower.Contains("görev") || lower.Contains("çalışma"))
        {
            return Task.FromResult(context.OpenTasks == 0
                ? "Açık görev yok. Çalışma Planım ekranından tarih ve süreli bir görev ekleyerek başla."
                : $"{context.OpenTasks} açık görevin var. Günlük hedef süreni aşmayacak şekilde en erken tarihli olanı seç; küçük ve bitirilebilir bloklar daha sürdürülebilir.");
        }

        if (lower.Contains("ai") || lower.Contains("yapay") || lower.Contains("internet"))
        {
            return Task.FromResult("Bu ekran çevrimdışı çalışır: kural tabanlı öneriler yalnızca yerel verilerini kullanır. API anahtarı kaynak koda yazılmaz; isteğe bağlı yerel (Ollama) veya harici sağlayıcı Ayarlar → Yapay Zekâ bölümünden açılabilir.");
        }

        var summary = BuildSummary(context);
        return Task.FromResult(
            "Yerel öğretmen şu konularda yardımcı olabilir: tekrar, çalışma planı, İngilizce kelime kartları, TYT/AYT konuları ve yazılım rotası." +
            summary);
    }

    /// <summary>Günlük özet; yalnızca gerçek kayıtlardan üretilir, veri yoksa bunu söyler.</summary>
    private static string BuildDailySummary(StudentContext context)
    {
        if (!context.HasData)
        {
            return "Bugün için kayıtlı çalışma verisi yok: bekleyen tekrar, açık görev veya ustalaşmamış kart kaydı bulunmuyor. İlk dersini başlattığında günlük özet gerçek verilerle dolacak.";
        }

        var sb = new StringBuilder("Bugünkü durum:");
        sb.Append($" {context.PendingReviews} bekleyen tekrar");
        sb.Append($", {context.OpenTasks} açık görev");
        sb.Append($", {context.UnmasteredCards} ustalaşmamış kart");
        if (context.WeakTopics.Count > 0)
        {
            sb.Append($". Tekrar gerektiren konular: {string.Join(", ", context.WeakTopics.Take(2))}");
        }
        sb.Append(". Öneri: önce bekleyen tekrarları çöz, sonra yeni konuya geç.");
        return sb.ToString();
    }

    /// <summary>Haftalık değerlendirme; haftalık plan kayıtları gerçek veridir, uydurulmaz.</summary>
    private static string BuildWeeklyReview(StudentContext context)
    {
        if (!context.HasWeeklyPlan)
        {
            var baseNote = "Bu hafta için planlı çalışma bloğu yok. Çalışma Planım ekranından haftalık blokları oluştur veya günlük AI önerisini uygula.";
            return context.PendingReviews > 0
                ? baseNote + $" Tekrar kuyruğunda {context.PendingReviews} açık kayıt var; planlamaya buradan başlayabilirsin."
                : baseNote;
        }

        var sb = new StringBuilder("Haftalık değerlendirme:");
        sb.Append($" {context.WeeklyDoneBlocks}/{context.WeeklyTotalBlocks} blok tamamlandı");
        sb.Append($", planlanan {context.WeeklyPlannedMinutes} dk");
        sb.Append($", kaydedilen {context.WeeklyRecordedMinutes} dk.");

        if (context.WeeklyPlannedMinutes > 0)
        {
            var ratio = context.WeeklyRecordedMinutes * 100 / context.WeeklyPlannedMinutes;
            if (ratio < 50)
            {
                sb.Append($" Kaydedilen süre planlananın %{ratio}'ı; blokları daha kısa tutmak (15-25 dk) programı gerçekçi yapabilir.");
            }
            else if (ratio >= 90)
            {
                sb.Append($" Planlanan sürenin %{ratio}'ini gerçekleştirdin; mevcut blok uzunlukları sana uygun.");
            }
        }

        if (context.PendingReviews > 0)
        {
            sb.Append($" {context.PendingReviews} tekrar bekliyor; haftaya girmeden kapatmayı hedefle.");
        }
        return sb.ToString();
    }

    private static string BuildSummary(StudentContext context)
    {
        if (!context.HasData)
        {
            return " Henüz yeterli çalışma verin yok; ilk dersini başlattığında sana özel öneriler üreteceğim.";
        }

        var sb = new StringBuilder(" Özet:");
        if (context.PendingReviews > 0) sb.Append($" {context.PendingReviews} tekrar bekliyor;");
        if (context.OpenTasks > 0) sb.Append($" {context.OpenTasks} açık görev var;");
        if (context.UnmasteredCards > 0) sb.Append($" {context.UnmasteredCards} kartta henüz ustalaşmadın;");
        if (sb.ToString().EndsWith(';')) sb.Length--;
        sb.Append('.');
        return sb.ToString();
    }
}
