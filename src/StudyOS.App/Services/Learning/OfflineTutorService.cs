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

    private static string BuildSummary(StudentContext context)
    {
        if (!context.HasData)
        {
            return " Henüz yeterli çalışma verin yok; ilk dersini başlattığında sana özel öneriler üreteceğim.";
        }

        var sb = new StringBuilder(" Özet:");
        if (context.PendingReviews > 0) sb.Append($" {context.PendingReviews} tekrar bekliyor;");
        if (context.OpenTasks > 0) sb.Append($" {context.OpenTasks} açık görev var;");
        if (context.UnmasteredCards > 0) sb.Append($" {context.UnmasteredCards} kart ustalaşmadı;");
        if (sb.ToString().EndsWith(';')) sb.Length--;
        sb.Append('.');
        return sb.ToString();
    }
}
