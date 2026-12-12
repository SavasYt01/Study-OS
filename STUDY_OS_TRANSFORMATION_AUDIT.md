# STUDY OS — DÖNÜŞÜM DENETİM RAPORU (ULTIMATE LEARNING PLATFORM)

**Denetim tarihi:** 2026-12-12
**Denetlenen commit:** `f88deaf` (main, origin/main ile senkron, çalışma alanı temiz)
**Test durumu (bu denetimde yeniden koşuldu):** 487/487 başarılı
**Build:** Debug + Release, 0 hata 0 uyarı
**Şema:** SQLite v22 (`learning_sessions`, `mastery_evidence`, `daily_missions` dahil)

> Bu rapor prompt'un Faz 0 çıktısıdır. Kod DEĞİŞTİRİLMEMİŞTİR. Uygulanabilir
> faz planı ve dosya etkileri rapor sonundadır. Onay bekleniyor.

---

## 1. TEMEL BULGU: Prompt'un önemli bölümü zaten uygulanmış

Önceki "STUDY OS 2.0" dönüşümü (Faz 0-8, commit `f88deaf`) yeni prompt'un
istediklerinin **yaklaşık yarısını** zaten gerçekleştirdi. Bu yüzden plan,
"yeni sistem yazma" değil "mevcut motorların üzerine inşa etme" şeklinde
olmalıdır. Aynı işi yapan ikinci bir paralel motor oluşturulmayacaktır.

### Zaten çalışan ve korunacak parçalar

| Prompt'taki istek | Mevcut karşılık | Dosya |
|---|---|---|
| Öğrenme motoru, mastery, oturum | ✅ Kanıt tabanlı 7 durumlu mastery, 14 gün pencere, 21 gün gerileme | `Services/Learning/LessonSessionService.cs` |
| Cevap değerlendirme | ✅ Sayısal tolerans ("0,5"="1/2"), metin normalizasyonu | `Services/Learning/AnswerEvaluationService.cs` |
| "Bugün ne öğrenmeliyim?" önerisi | ✅ Öncelik zinciri: vadesi gelen tekrar → zayıf konu → yarım ders → yeni konu | `Services/Learning/RecommendationService.cs` |
| Yanlış cevap analizi + kademeli ipucu | ✅ 1. yanlışta yöneltme, 2.'de otomatik ipucu, 3.'te çözüm önerisi | `Services/Learning/TeachingFeedbackService.cs` |
| Dashboard "Bugün öğrenmeye başla" | ✅ Hero butonu + öneri gerekçesi + tek tıkla ders | `Views/DashboardView.xaml`, `MainViewModel` |
| Günlük görevler (boğmayan) | ✅ `daily_missions`, hedefe ulaşınca otomatik tamamlanır, ceza yok | `Services/Learning/RecommendationService.cs` (MissionService) |
| PDF içe aktarma + çalışma alanı | ✅ Kütüphane, yer imi, mürekkep, vurgu, yanlış defterine bölge gönderme | `PdfWorkspaceViewModel`, `PdfDocumentService` |
| PDF/nottan materyal üretimi | ✅ Notlar ekranından çıkarımsal özet + kelime kartları + Markdown (etiketli) | `StudyMaterialGenerator.cs` |
| Konu-tipe özgü öğretim | ✅ Matematik/İngilizce/C# stratejileri | `SubjectStrategy.cs` |
| Kitap keşfi (Open Library) | ✅ Doğrulanmış (2026-12-12), önbellekli, offline mesajlı | `Services/Integration/OpenLibraryService.cs` |
| YouTube video ↔ ders ilişkilendirme | ✅ URL ayrıştırma + video/playlist ekleme + izleme durumu (elle) | `CourseCenterService.cs` + `YouTubeUrlParser.cs` |
| Offline öğretmen (Mod 1) | ✅ Kural tabanlı yanıtlar + sohbet geçmişi (`ai_interactions`) | `AiTutorViewModel.cs` |
| Activity ≠ learning ayrımı | ✅ Video açma ≠ tamamlama ayrımı; kanıt tabanlı ilerleme | `LearningProgressPolicy.cs` |
| Cezalandırmayan seri/XP | ✅ XP gerçek etkinliklerden; seri silme yok | `AchievementService.cs` |
| Rota özeti (beceri haritası özeti) | ✅ "x/y öğrenildi · n çalışılıyor · m tekrar gerekli" | `LearningHubViewModel.RefreshTrackSummary` |
| ÖSYM/OGM harici kaynak kataloğu | ✅ (bağlantı düzeyinde, doğrulama durumu etiketli) | `EducationContentCatalog.cs` |

### Gerçek eksikler (bu dönüşümün asıl işi)

1. **YouTube Data API entegrasyonu YOK.** Video ekleme yalnızca elle URL ile.
   Otomatik arama, süre/tarih metadata, oynatma listesi keşfi yok.
2. **OGM Materyal ve ÖSYM sağlayıcıları YOK.** Mevcut katalog yalnızca
   doğrulama durumu etiketli **bağlantı listesi**; içerik keşfi/ilişkilendirme yok.
3. **Wikimedia entegrasyonu YOK** (Tarih/Coğrafya/Fen için açık içerik).
4. **PDF metin çıkarma YOK.** `PdfDocumentService` yalnızca **görüntüleyici**
   (render + crop). Metin çıkarma, başlıklar/kavramlar/formüller analizi yok;
   csproj'ta PDF metin kütüphanesi yok (sadece CommunityToolkit + Sqlite).
   Materyal üretimi yalnızca **not** metniyle çalışıyor, PDF'lerle değil.
5. **AI sağlayıcı mimarisi YOK.** Yerel öğretmen kural tabanlı (dürüst ama
   sınırlı); Ollama/harici sağlayıcı adapter'ı, anahtar yönetimi, kota takibi yok.
6. **Ayarlar merkezi sınırlı.** Mevcut ayarlar profil + yedek + dışa aktarma
   odaklı; AI/kaynak/bildirim/öğrenme tercihi kategorileri yok.
7. **Görsel öğrenme haritası YOK** (rota özeti metin; düğüm-haritası görseli yok).
8. **Ders ekranı 3 alanlı düzen YOK.** Mevcut ders akışı tek kolon scroll
   adımları; solda aşamalar/ortada içerik/sağda öğretmen paneli düzeni yok.
9. **Aktivite takibi kısmi.** Soru süresi, video ilerleme yüzdesi, PDF okuma
   konumu gibi ayrıntılar saklanmıyor (yanlış defteri + oturum + kanıt var).
10. **Akıllı test oluşturucu YOK** (konu/zorluk/yanlış-odaklı test derleme yok;
    mini test konu içi üç soruluk).

---

## 2. API DOĞRULAMA SONUÇLARI (kısım 13/22 gereği)

| Kaynak | Durum | Anahtar | Ücret | Doğrulama |
|---|---|---|---|---|
| Open Library `/search.json` | ✅ Çalışır, mevcut entegrasyon var | Gerektirmez | Ücretsiz | 2026-12-12 (önceki tur) |
| YouTube Data API v3 | ✅ Belgelenmiş | **Kullanıcı anahtarı gerekir** (Google Cloud) | Ücretsiz; günlük **10.000 kota birimi** (arama 100 birim → ~100 arama/gün); kota uzatması ücretli değil, form | 2026-12-12 (bu denetimde web ile doğrulandı) |
| OGM Materyal | ⚠️ **Belgelenmiş herkese açık API YOK** | — | — | Site kaynağı incelenmeli; prompt da varsayım yapmamayı emrediyor |
| ÖSYM | ⚠️ API yok; yalnızca yayımlanmış PDF/duyuru sayfaları | — | — | Statik bağlantı kataloğu ile sınırlı |
| Wikimedia REST API | ✅ Belgelenmiş, ücretsiz, anahtar yok; CC BY-SA → **kaynak zorunlu** | Gerektirmez | Ücretsiz | Belgelerde standart |
| OpenStax | ✅ CC BY lisanslı ders kitapları; içerik bağlantılanır, kopyalanmaz | Gerektirmez | Ücretsiz | Yayımcı lisans sayfası |
| Microsoft Learn | ✅ Ücretsiz dokümantasyon | Gerektirmez | Ücretsiz | Önceki katalogda doğrulanmış |
| Yerel AI (Ollama) | ✅ Uç nokta `http://localhost:11434`; RAM/CPU bağımlı → **isteğe bağlı**, algılama + kapatma zorunlu | Gerektirmez | Ücretsiz | Uygulama içinde algılanacak |

**Sonuç:** Anahtar gerektiren tek entegrasyon YouTube olacak (kullanıcı
ayarlarından girer, kaynak koda/GitHub'a asla yazılmaz). Geri kalan her şey
anahtarsız; çekirdek öğrenme deneyimi tamamen çevrimdışı çalışır.

---

## 3. TEKNİK RİSKLER

1. **PDF metin çıkarma yeni bağımlılık gerektirir** (örn. PdfPig — MIT lisansı,
   net uyumlu). Türkçe karakter + taranmış (görüntü) PDF riski: metin
   çıkarılamayan PDF'lerde açık "çıkarılamadı" durumu gösterilecek, OCR bu
   turda yapılmayacak.
2. **YouTube kotası** arama başına 100 birim → arama önbelleği zorunlu; anahtar
   yoksa/dolarsa elle URL ekleme mevcut davranış olarak korunur.
3. **OGM Materyal:** otomatik keşif yerine "kullanıcı bağlantı ekler +
   metadata sınırlı okunur" güvenli yol; toplu kazıma yapılmayacaktır
   (kullanım koşulları + telif).
4. **Yerel AI:** 16 GB RAM varsayımıyla küçük model; algılama yoksa özellik
   görünmez; uygulama asla bloklanmaz.
5. **Şema:** yeni tablolar (ai_provider_config, content_source/items, user
   preference) **eklemeli** migration v23; geriye dönük uyum + yedek öncesi
   uygulama + migration testleri mevcut desende sürdürülür.

---

## 4. DOSYA ETKİLENİMİ VE FAZ PLANI (uygulanabilir)

### FAZ 1 — Ders ekranı 2.0 + öğrenme haritası görseli (kod değişikliği başlar)
- `Views/LearningHubView.xaml` → 3 alanlı düzen (sol: aşamalar/materiyal,
  orta: içerik, sağ: öğretmen-ipucu paneli; kompakt kırılımda daralır), odak modu.
- `Views/LearningHubView.xaml` → rotayı düğüm grafiğiyle gösteren harita kartı
  (ItemsControl + Canvas, hafif animasyon).
- `ViewModels/LearningHubViewModel.cs` → harita görünüm modeli.
- Test: düzen asla içeriği kaybetmez; harita düğümleri gerçek konu durumlarından.

### FAZ 2 — İçerik keşif merkezi + sağlayıcılar
- `Services/Integration/YouTubeService.cs` (YENİ): anahtar varsa arama
  (10 birim kota maliyeti yerine search.list=100 birim; sonuç 20/cache 24 sa),
  anahtar yoksa elle URL yolu (mevcut `YouTubeUrlParser` korunur).
- `Services/Integration/OgmMaterialProvider.cs` (YENİ): kullanıcı bağlantı
  ekler; izin verilen tekil sayfadan başlık/tanıtıcı metadata okunur; toplu
  kazıma YOK; son kontrol tarihi saklanır.
- `Services/Integration/OsymProvider.cs` (YENİ): yayımlanmış doküman bağlantı
  kataloğu (yıl + sınav türü + resmî etiketi).
- `Services/Integration/WikimediaService.cs` (YENİ): özet + kaynak + CC BY-SA etiketi.
- `Views/CourseCenterView.xaml` → keşif sekmesi (Sana önerilenler / Videolar /
  PDF'ler / Testler / Kaydettiklerim).
- Test: önbellek, kota taşması, offline, yinelenen kaynak, bozuk bağlantı.

### FAZ 3 — PDF metin çıkarma + analiz
- `StudyOS.App.csproj` → PdfPig (MIT) bağımlılığı (tek yeni paket).
- `Services/PdfTextExtractionService.cs` (YENİ): sayfa sayfa metin; çıkarılamayan
  PDF için açık durum.
- `Services/Learning/PdfMaterialAnalyzer.cs` (YENİ): başlık/bölüm sezgisi
  (numaralı satırlar), anahtar terim (mevcut `StudyMaterialGenerator` altyapısı
  yeniden kullanılır — **ikinci üretici yazılmaz**), formül aday satırları;
  çıktı "üretilmiş — doğrulanmamış" etiketli.
- `PdfWorkspaceViewModel` → "Bu PDF'den materyal üret" paneli.
- Test: metin çıkarma, boş/taranmış PDF, üretim etiketi, sayfa referansı.

### FAZ 4 — AI Öğretmen 2.0 (katmanlı, mevcut motor üstüne)
- `Services/Learning/StudentContextService.cs` (YENİ): yapılandırılmış öğrenme
  bağlamı (mastery + hatalar + yarım dersler) — sohbet geçmişine güvenmez.
- `Services/Learning/AiProviderManager.cs` (YENİ): Mod1 offline (mevcut kural
  motoru) / Mod2 Ollama algılama (`/api/tags`, localhost, isteğe bağlı) /
  Mod3 harici (kullanıcı anahtarı; DPAPI ile şifreli saklama, log YASAK).
- `AiTutorViewModel` → sağlayıcı seçimi, kaynak gösterimi, "bilmiyorum" dürüstlüğü;
  öğrenme verisi dışarı yalnızca açık izinle.
- Ayarlar → AI bölümü.
- Test: sağlayıcı yokluğu, hatalı anahtar, timeout, offline öğretmen davranışı.

### FAZ 5 — Takip + analitik derinleştirme
- Soru çözüm süresi (`question_attempts` + sütun), video ilerleme, PDF konum
  kaydı (mevcut yer imi altyapısı).
- Analytics'e "akıllı özet" (gerçek veri; veri yetersizse açıkça söyler).

### FAZ 6 — Ayarlar merkezi
- `SettingsViewModel/View` → kategoriler (Genel/Görünüm/Öğrenme/AI/Kaynaklar/
  Bildirim/Gizlilik/Sistem); her ayar gerçek davranış değiştirir.

### FAZ 7 — Polisaj
- UI tutarlılık turu, performans (büyük liste virtualization zaten kısmen var),
  dokümantasyon, tam regresyon, sürüm güncelleme.

Her faz sonunda: değişen dosyalar + test çıktısı + bilinen eksikler + diff.

---

## 5. KABUL KRİTERLERİNE KARŞI MEVCUT DURUM

| # | Kriter | Durum |
|---|---|---|
| 1 | Tek tıkla derse başlama | ✅ Mevcut |
| 2 | Kaldığı yerden devam | ✅ Oturum kaydı var |
| 3 | Seviyeye uygun açıklama | ◐ Kural tabanlı; AI katmanı Faz 4 |
| 4 | Yanlış analizi | ✅ Temel; derinleştirilecek |
| 5 | Yeni ücretsiz kaynak keşfi | ✗ **Faz 2 işi** |
| 6 | YouTube ↔ ders | ◐ Elle var; API Faz 2 |
| 7 | PDF'ten materyal | ✗ **Faz 3 işi** (notlardan zaten var) |
| 8 | Kaynak/doğruluk etiketi | ✅ Katalog + üretim etiketi |
| 9 | Etkinlik kaydı | ◐ Faz 5 derinleştirir |
| 10 | Gerçek veriye dayalı analitik | ✅ Temel; Faz 5 geliştirir |
| 11 | Ayarlar gerçek davranış | ◐ Faz 6 genişletir |
| 12-15 | Offline / veri koruma / test | ✅ |
| 16-17 | Tutarlı UI / net başlangıç | ◐ Faz 1 + 7 |

---

## 6. ONAY İÇİN KARAR NOKTALARI

1. **PDF metin kütüphanesi:** PdfPig (MIT) eklenmesi kabul mü? (Tek yeni paket.)
2. **YouTube anahtarı:** Kullanıcı kendi Google Cloud anahtarını girecek; anahtar
   yoksa arama özelliği görünmez, elle URL devam eder — kabul mü?
3. **OGM Materyal:** Belgelenmiş API olmadığından "bağlantı + sınırlı metadata +
   elle PDF içe aktarma" yolu öneriyorum; otomatik toplu keşif yapılmayacak — kabul mü?
4. **Yerel AI (Ollama):** İsteğe bağlı algılama olarak Faz 4'te eklenecek; model
   indirme ve çalıştırma tamamen kullanıcı onayına bağlı — kabul mü?
5. **Faz sırası:** 1 → 2 → 3 → 4 → 5 → 6 → 7 öneriyorum (önce görsel ders
   deneyimi, sonra içerik keşfi). Prompt'un Faz 1-7 sıralamasıyla uyumlu.
