# Study OS – araştırma doğrulaması ve seçilen özellikler

Son doğrulama: **2026-11-23**. Yöntem: GitHub REST API üzerinden depo varlığı, açıklama, lisans tanımlayıcısı, yıldız sayısı, `fork`/`archived` durumu ve son `pushed_at` değeri okundu. Yıldız sayısı popülerlik göstergesidir, kalite kanıtı değildir. Kaynak kod kopyalanmadı; yalnızca fikir düzeyinde değerlendirme yapıldı.

Study OS deposu özeldir: kimliksiz GitHub isteği `404` döner. Yerel `git remote` ve geçerli push geçmişi deponun var olduğunu gösterir; erişim kısıtı beklenen davranıştır. Depo içeriği bu makinedeki yerel klasörden denetlenir.

## Doğrulanan depolar

| Depo | Bulgu | Lisans | Son güncelleme | Study OS için değer | Karar |
|---|---|---|---|---|---|
| `yagiz1453/yks-deneme-analiz-ai` | Gerçek; Python/Flask + OpenCV + LLM, TYT/AYT deneme analizi ve optik okuma | **GPL-3.0** | 2026-01-09 | Soru bazlı yanlış analizi, konu eşleştirme, hata nedeni sınıflandırma fikri | **Fikir alınır, kod kopyalanmaz.** GPL-3.0, MIT lisanslı Study OS içine kaynak taşımaya uygun değil. Optik okuma ilk sürüme alınmaz. |
| `chlorine3539/yksresults` | Gerçek; Rust terminal arayüzü, TYT/AYT deneme sonucu takibi | **MIT** | 2026-11-18 | Net hesabı, dönemsel deneme karşılaştırma, sade kayıt modeli | **Fikir alınır.** Dil ve platform farklı; mevcut deneme modülü zaten var, eksik olan konu bazlı analiz ve grafikler. |
| `nilbuild/developer-roadmap` (kanonik `developer-roadmap`) | Gerçek ve çok aktif; etkileşimli yazılım yol haritaları | `NOASSERTION` | 2026-11-22 | Ön koşul/sonraki adım grafiği, aşamalı rota sunumu | **Yalnızca desen.** Lisans net olmadığı için içerik veya kod kopyalanmaz; Study OS rotası özgün Türkçe yazılır. |
| `EbookFoundation/free-programming-books` | Gerçek; ücretsiz kitap/kaynak listesi | **CC-BY-4.0** | 2026-11-21 | Kaynak kataloğu için doğrulanabilir kitap bağlantıları | **Atıfla kullanılabilir.** Toplu içe aktarma yok; her bağlantı ayrı doğrulanır ve atıf/LicenseType kaydedilir. |
| `sanskarIN/LangSteps` | Gerçek; çok dilli, adım adım öğrenme | `NOASSERTION` | 2026-11-12 | Dil başına seviye/adım yapısı | **Yalnızca desen.** Lisans belirsiz; kod kopyalanmaz. |
| `lucasbellesi/learn-programming-languages-with-examples` | Gerçek; örnek + açıklama + alıştırma | **MIT** | 2026-11-21 | “Kod → satır satır açıklama → alıştırma” düzeni | **Fikir alınır.** Mevcut C# içerik şablonuyla zaten uyumlu; yeni kod kopyasına gerek yok. |
| `MoienTajik/AspNetCore-Developer-Roadmap` | Gerçek; .NET/ASP.NET Core yol haritası | Lisans bildirilmemiş | 2026-01-29 | C# rotasının ileri adımları (WPF, MVVM sonrası) | **Planlandı.** İçerik kopyalanmaz; ileri .NET konuları özgün yazılır. |
| `florinpop17/app-ideas` | Gerçek; seviyeye göre proje fikirleri | **MIT** | 2025-10-11 | C# temeli biten kullanıcıya küçük proje görevleri | **Uygulanacak.** Proje metinleri Türkçe ve özgün yazılır; gereksinim/adım/değerlendirme alanları alınır. |
| `silvioprog/englitune` | Gerçek; İngilizce, aralıklı tekrar ve sesli pratik | **MIT** | 2026-02-16 | Ortak SRS motoru ve kelime kartı alanları | **Fikir alınır.** Sahte mikrofon/konuşma tanıma eklenmez; dinleme yalnızca doğrulanmış dış kaynak bağlantısı olabilir. |
| `furkanyasinengin/word-puzzle` | Gerçek; TR/EN kelime oyunu, SRS, çevrimdışı SQLite | Lisans bildirilmemiş | 2026-02-01 | Kelime kartı + SRS + çevrimdışı birleşimi | **Yalnızca desen.** Kod kopyalanmaz; mevcut `flashcards` tablosu genişletilir. |

## Eşleşme bulunamayanlar

| Ad | Sonuç |
|---|---|
| Rabi / OpenDeer | GitHub aramasında 0 sonuç. Doğrulanmış proje olarak kullanılmayacak. |
| StudyCoach OS | GitHub aramasında 0 sonuç. Doğrulanmış proje olarak kullanılmayacak. |
| Langner | İngilizce öğrenme deposu olarak 0 sonuç. Doğrulanmış proje olarak kullanılmayacak. |
| YKS Günlüğüm | Yalnızca `TFerit/calisma-gunlugum` benzeri bir depo bulundu; verilen adla kesin eşleşme yok. Referans alınmayacak. |

## Seçilen özellikler ve gerekçe

Öncelik sırası, “tek bir konuyu baştan sona kusursuz öğretme” ilkesine göre belirlendi. Hepsi eklemeli olmalı; mevcut kullanıcı verisi korunmalı. Bu kararlar alındığında taban v4'tü; Aşama 12 sonrası güncel şema v5'tir ve ilk üç madde kısmen/ana akış olarak uygulanmıştır.

1. **Ortak aralıklı tekrar (SRS) motoru** — İngilizce kelimeler, yazılım kavramları, matematik formülleri ve yanlış sorular için tek bir servis. Kaynak: Anki yaklaşımı, `englitune`, `word-puzzle`. Yeni eklemeli tablo + birim testleri; mevcut `flashcards` verisi migration ile taşınır, silinmez.
2. **Hata nedeni analizi** — Yanlış defterinde `Bilgi eksikliği / İşlem hatası / Dikkat hatası / Soruyu yanlış anlama / Zaman yönetimi / Formül unutma` kategorileri; yanlış soru tekrar çözülmeden “öğrenildi” sayılmaz. Kaynak: `yks-deneme-analiz-ai`, `yksresults`. Doc: yanlışların konu bazında toplanması zaten mevcut altyapıya uyuyor.
3. **Yapılandırılmış ön koşul grafiği** — İçerik rotalarındaki metin tabanlı ön koşullar, `topic_id` ilişkisine dönüştürülür; kullanıcı temel konuyu bitirmeden ileri konuyu “öğrenildi” işaretleyemez. Kaynak: `developer-roadmap`, `LangSteps`.
4. **C# mini proje görevleri** — Her görevde gereksinimler, adımlar, beklenen çıktı ve değerlendirme ölçütleri; kod çalıştırma yok. Kaynak: `app-ideas`, `lucasbellesi`.
5. **Kaynak kataloğu doğrulaması ve genişletmesi** — Exercism, Microsoft Learn `tr-tr`, Anki, CC-BY-4.0 kitap listesi; her kaynak için lisans, atıf ve son doğrulama tarihi. Kaynak: `free-programming-books` + mevcut `CONTENT_SOURCES.md`.
6. **Deneme analizinde konu bazlı grafikler** — Önce manuel cevap girişi ve net hesabı üzerine haftalık/aylık değişim; az veri varsa kesin yargı gösterilmez. Optik okuma yalnızca ayrı servis olarak araştırılır, ana uygulamaya zorlanmaz.

## Bilinçli olarak dışlananlar

- GPL-3.0 veya lisansı belirsiz depolardan kaynak kodu Study OS'a taşımak.
- Telifli kitap, soru bankası, video veya ücretli platform içeriğini gömmek.
- Ana süreçte kullanıcı kodunu çalıştırmak; güvenlik sınırları tanımlanmadan kod laboratuvarı eklemek.
- Sahte mikrofon/konuşma tanıma, sahte terminal, doğrulanmamış kaynağa “ücretsiz” etiketi.
- Bir butonla sahte %100 ilerleme üretmek; ilerleme, gerçek etkileşimlerden türetilmeli.
