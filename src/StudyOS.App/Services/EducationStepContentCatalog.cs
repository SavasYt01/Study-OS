using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Ayrı ders adımı metinlerinin katalogu. Mevcut konu, soru, alıştırma ve
/// kullanıcı ilerleme kayıtlarına dokunmaz; yalnızca eksik adım metinleri tohumlanır.
/// </summary>
public static class EducationStepContentCatalog
{
    public static readonly string[] StepKeys =
    [
        "intro", "concept", "explanation", "example", "mistakes",
        "practice", "quiz", "result", "status", "review"
    ];

    public static readonly IReadOnlyList<TopicStepContentSeed> StepContents =
    [
        new("tyt-mat-01", "intro", "Konuya giriş", """
            Hedefler:
            • Sayı kümelerini ayırt edersin; işlem önceliğini uygularsın; rasyonel ifadeleri sadeleştirirsin.

            Ön koşul: Çarpım tablosu ve bölme işlemi.

            Bu derste önce sayı kümelerini, sonra işlem sırasını ve kesirlerle işlemleri göreceksin.
            """, 1),
        new("tyt-mat-01", "concept", "Temel kavramlar", """
            Sayı kümeleri iç içe geçer: doğal sayılar ⊂ tam sayılar ⊂ rasyonel sayılar.

            Rasyonel sayılar a/b biçiminde yazılabilen sayılardır; b ≠ 0 olmalıdır.

            İrrasyonel sayılar rasyonel olmayan gerçek sayılardır. Örnek: √2 irrasyoneldir; √9 = 3 olduğu için rasyoneldir.

            Kavram haritası: sayı → rasyonel/irrasyonel; işlem → öncelik ve kesir işlemleri.
            """, 2),
        new("tyt-mat-01", "explanation", "Konu anlatımı", """
            İşlem önceliği: parantez → üs → çarpma/bölme → toplama/çıkarma. Aynı öncelikte işlemler soldan sağa yapılır.

            Kesirleri toplarken paydalar eşitlenir; önce ortak payda bulunur, sonra paylar toplanır.

            Bir kesrin paydası sıfır olamaz.
            """, 3),
        new("tyt-mat-01", "example", "Çözümlü örnekler", """
            Örnek 1: 3/4 + 1/6
            • Ortak payda 12.
            • 3/4 = 9/12, 1/6 = 2/12.
            • Sonuç: 9/12 + 2/12 = 11/12.

            Örnek 2: (2/3) ÷ (4/9)
            • Bölme, ikinci kesrin tersiyle çarpmaya dönüştürülür.
            • 2/3 × 9/4 = 18/12 = 3/2.

            Örnek 3: 18 ÷ 3 × 2
            • Çarpma ve bölme aynı önceliktedir; soldan sağa gidilir.
            • 18 ÷ 3 = 6; 6 × 2 = 12.
            """, 4),
        new("tyt-mat-01", "mistakes", "Sık yapılan hatalar", """
            • Ortak payda bulmadan kesirleri toplamak — Neden: paydalar farklı olduğunda paylar doğrudan toplanamaz; doğrusu: önce ortak payda bulmak.
            • İşlem önceliğini göz ardı etmek — Neden: çarpma/bölme, toplama/çıkarmadan önce yapılır; doğrusu: öncelik sırasını ve soldan sağa kuralını uygulamak.
            • 0/0 ifadesini tanımlı sanmak — Neden: payda sıfır olamaz; doğrusu: ifadeyi tanımsız kabul etmek ve sayısal sonuç yazmamak.
            """, 5),
        new("tyt-mat-01", "practice", "Alıştırma", """
            Alıştırma: -2 × (3 - 5) + 4 değerini bulunuz.

            İpucu: Parantezi önce hesaplayın.

            Cevabını yazdıktan sonra deterministik kontrol ve çözüm gösterilir.
            """, 6),
        new("tyt-mat-01", "quiz", "Mini test", """
            Mini test: Mevcut dört soruyu cevapla. Her cevaptan sonra açıklama gösterilir.

            Sorular ve seçenekler konu içeriğindeki soru kayıtlarından yüklenir.
            """, 7),
        new("tyt-mat-01", "result", "Oturum sonucu", """
            Oturum sonucunda doğru/yanlış cevapların ve alıştırma durumunun özeti gösterilir.

            Geri bildirim yalnızca gerçek cevap kayıtlarına dayanır.
            """, 8),
        new("tyt-mat-01", "status", "Durum güncelleme", """
            Konu durumunu gerçek ilerleme kayıtlarına işle ve kişisel notunu buradan kaydet.

            Uydurma XP veya ustalık puanı eklenmez.
            """, 9),
        new("tyt-mat-01", "review", "Sonraki tekrar", """
            Sonraki tekrar tarihi, mevcut SRS/tekrar servisinin gerçek sonuçtan hesapladığı değerdir; sabit tarih uydurulmaz.

            Tekrar kuyruğu yalnızca mevcut kayıtlara dayanır.
            """, 10)
    ];
}
