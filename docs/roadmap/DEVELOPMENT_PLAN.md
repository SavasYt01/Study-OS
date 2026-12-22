# Study OS — Geliştirme Yol Haritası (2026-12-21)

- **Başlangıç commit'i:** `eb517dc` · **Başlangıç şeması:** v38 · **Başlangıç testi:** 849/849 Release yeşil
- **Durum (2026-12-21):** Faz 0 + Faz 1 + Faz 2 tamamlandı — şema **v39**, **868/868** Release testi yeşil
- **Teknoloji:** .NET 10 / WPF / SQLite / MVVM
- **Strateji:** Yeni özellikten önce mevcut sistemi sağlamlaştırmak. **Bir fazın kabul kriterleri tamamlanmadan sonraki faza geçilmez.**

## Faz sırası

1. **Faz 0 — Başlangıç denetimi ve güvence (P0):** HEAD/çalışma ağacı, Debug+Release build, 849 test tabanı, migration testleri, Sorbil eşzamanlı kayıt regresyonu, geri dönüş noktası. Geliştirme ayrı branch'ta yürütülür; kullanıcı verisine dokunulmaz.
2. **Faz 1 — Kritik teknik sorunlar (P0/P1):**
   - **P1-01 PDF çalışma alanı performansı:** hash + PdfPig metin çıkarımı arka plana, asenkron iş akışı, CancellationToken, sayfa bazlı ilerleme, iptalde yarım taslak yok, 300 sayfa sınırı, aynı anda tek analiz.
   - **P1-02 Sorbil etkinliklerinde DB seviyesinde tekillik (v39):** `provider_id + external_event_id` için koşullu UNIQUE indeks; migration öncesi mükerrer denetimi (çakışma varsa **veri silinmeden migration durur**); UNIQUE çakışmasında mevcut kayıt kimliği iade edilir; aynı gün ayrı çalışmalar ayrı kalır.
   - **P1-03 AppServices merkezileştirmesi:** servisler tek manuel kompozisyon kökünden; gereksiz `new` kaldırılır; yaşam süreleri net; tam DI konteyneri zorunlu değil.
   - **P1-04 Hata yönetimi:** sessiz `catch` denetimi, merkezi raporlama, iptal ≠ hata, AI fallback doğruluğu, log maskeleme. Bilinçli fallback'ler korunur.
3. **Faz 2 — Öğrenme motoru (P1):** P2-01 SRS birleştirme (ortak ReviewQueue/ReviewProjection; dört tablo verisi korunur, toplu silme/yazma yok), P2-02 gerçek öğrenme geçmişi (açılan uygulama = başarı sayılmaz), P2-03 akıllı plan (gerçek geçmişten, gerçekleşmeyen blok tamam sayılmaz).
4. **Faz 3 — Eğitim içerik kalitesi (P1/P2):** P3-01 TYT/AYT kalite standardı + eksik branşlar (Felsefe, Din Kültürü, AYT), P3-02 İngilizce A1/A2 altı beceri (STT gelmeden sesli değerlendirme iddiası yok), P3-03 C# yolu iyileştirme; Python/JS/Godot sonrası; sandbox'sız kod çalıştırma açılmaz (P20-04 ayrı güvenlik değerlendirmesi).
   - **Durum (2026-12-21):** P3-01 eksik branşlar (3'er konu) ve P3-03 Python başlangıcı (3 konu) eklendi; kalite kapısı testleri yeşil (873/873). Tam müfredat kapsamı ve İngilizce sesli değerlendirme eksik.
5. **Faz 4 — AI öğretmen (P2):** öğrenme geçmişi + konu bazlı hafıza + misconception takibi + seviyeye göre anlatım + deterministik quiz/mastery çekirdeği; çevrimdışı mod LLM gibi gösterilmez; sağlayıcı değişse hafıza korunur.
   - **Durum (2026-12-22):** Denetim `docs/audits/AI_TUTOR_AUDIT.md`; P4-01 oturum izolasyonu ve P4-02 deterministik retry implement edildi; `Phase4TutorRetryTests` + tam suite 874/874. P4-03..P4-06 bekliyor.
6. **Faz 5 — Kaynak ekosistemi (P2):** 41 kaynak tekil doğrulama, PDF özet/kart/test iyileştirme, OCR mimarisi ayrı, YouTube altyazı resmî/izinli yöntem, Anki CSV/TSV; Sorbil için resmî API/izin olmadan scraping yok.
7. **Faz 6 — Kod mimarisi ve arayüz (P2/P3):** büyük dosyaların modülerleştirilmesi (EducationContentCatalog, DatabaseSchema, büyük XAML/ViewModel'ler), ortak kontroller, boş/yükleniyor/hata standartları, klavye erişilebilirliği, DPI denetimi. Tasarım sistemi korunur.
8. **Faz 7 — Dokümantasyon ve sürüm (P2):** tek sürüm kaynağı (csproj 0.9.0 vs CHANGELOG v0.13.0), SDK uyumu (global.json/CI/README), test sayısının belgelerde tek biçimde tutulması, PHASE_STATUS kanıtları.
9. **Faz 8 — Son kalite kontrolü ve dağıtım (P1):** Debug+Release build, tüm testler, migration/restore, onboarding, PDF, İngilizce, TYT/AYT, yazılım, AI fallback, veri kaybı/mükerrer senaryoları, gerçek Windows ve temiz makine paketi denemesi.

## Değişmez kurallar

1. Önce kodu incele, sonra değiştir; ilgisiz büyük refactor tek seferde yapma.
2. Çalışan özellikleri kaldırma; migration'lar eklemeli ve veri koruyucu.
3. Her hata için tekrar üretilebilir test ekle.
4. Build + test + regresyon doğrulanmadan commit yok; commit/push kullanıcı onayıyla.
5. Gereksiz NuGet yok, ücretli API zorunluluğu yok.
6. Gerçek AI olmayan özellik AI olarak etiketlenmez; kullanıcı onayı gerektiren içerik otomatik müfredata girmez.
7. Güvenlik/veri bütünlüğü pahasına hız kazanılmaz.

## Tamamlanma ölçütü

Stabilite (kritik UI donması/veri hatası yok) · Veritabanı (güvenilir migration/tekillik/yedek) · Öğrenme motoru (tutarlı geçmiş ve tekrar kuyruğu) · TYT/AYT (kaliteli, açıklamalı, genişletilebilir) · İngilizce (altı beceri) · Yazılım (proje tabanlı) · AI öğretmen (geçmişe dayalı) · Kaynaklar (izinli, kaynak izi) · Arayüz (hızlı, modüler, erişilebilir) · Yayın (tekrarlanabilir, test edilmiş Release).
