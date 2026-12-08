# STUDY OS — UI/UX RECONNAISSANCE REPORT

**Mod:** SALT OKUNUR keşif. Hiçbir dosya değiştirilmedi.
**Yöntem:** XAML/C# kaynak analizi + daha önce tamamlanan Full Audit bulguları.
**Doğrulama sınırı:** Uygulamayı çalıştırıp ekran görüntüsü alma denendi; Windows
ön plan kilidi nedeniyle güvenilir pencere görüntüsü alınamadı. Bölüm I'de bu
sınırlar açıkça listelenmiştir. Görsel kararlar bu raporda kod temelli çıkarımdır.

---

## A. Current UI Profile — Mevcut Görsel Kimlik

Koyu, kart tabanlı, orta yoğunlukta bir "modern masaüstü" kimliği. Genel tone
**lacivert-mor**: saf siyah değil, çok koyu gece mavisi zemin üzerinde mor accent.

- **Karakter:** Minimal ama bilgi yoğun; her ekran 2-4 kart bölümüne ayrılır.
- **İkon dili:** Segoe Fluent Icons / MDL2 (tek satırlı glyph'ler, renkli soft kutular içinde).
- **Yüzey hiyerarşisi:** zemin → kart → raised kart → hover; border'lar çok soft.

### Renk envanteri (Theme.xaml gerçek değerleri)

| Rol | Token | Değer |
|---|---|---|
| Uygulama zemini | AppBackgroundColor | `#0B0D17` |
| Sidebar | SidebarColor | `#0E1120` |
| Kart yüzeyi | SurfaceColor | `#141929` |
| Yükseltilmiş yüzey | SurfaceRaisedColor | `#1B2136` |
| Hover | SurfaceHoverColor | `#232A44` |
| Border (güçlü) | BorderColor | `#2A3152` |
| Border (soft) | BorderSoftColor | `#1F2640` |
| Ana metin | TextPrimaryColor | `#EEF0FA` |
| İkincil metin | TextSecondaryColor | `#A3A9C7` |
| Sönük metin | TextMutedColor | `#8A90B2` |
| Accent | AccentColor | `#8B7CFF` |
| Accent (güçlü) | AccentStrongColor | `#7C5CFF` |
| İkincil accent | AccentSecondaryColor | `#22D3EE` |
| Success / Warning / Danger | — | `#34D399` / `#FBBF24` / `#F87171` |
| Input zemini | InputBackgroundBrush | `#0F1324` |
| Soft tonlar | AccentSoft/SuccessSoft/... | %22 opaklık versiyonları |

Not: Prompt'taki "#191919/#1F1F1F" hedefiyle karşılaştırıldığında mevcut palet
daha **mavi-kaymalı**; kırmızı/yellow/full-soft ailesi zaten tutarlı.

### Tipografi

- Metin fontu: sistem varsayılıyor (Segoe UI); ikonlar `Segoe Fluent Icons, Segoe MDL2 Assets`.
- Ölçek (px): Display 26 · H1 22 · Title 20 · H2 18 · Subtitle 15 · Body 13 ·
  BodyCompact 12.5 · Label 12 · Small 11.5 · Meta 11 · Caption 10.5 · Metric 24/30/28.
- 16 kademeli ölçek **fakat alt uçta sıkışma var** (11 / 11.5 / 12 / 12.5 / 10.5 birbirine çok yakın).

### Şekil ve boşluk

- Yarıçap: Small 8 · Medium 12 · Large 16 · XLarge 20 · Pill 999; button/input şablonlarında **sabit 10-11** değerleri de var (token dışı).
- Boşluk ölçeği: 4/8/12/16/24/32 + Thickness varyantları (Bottom/Top/Right8/12, Page 32,22 / Compact 18,16).
- Button stilleri: Primary (Accent zemin), Secondary (yüzey zemin), ikisi de radius 11 şablonlu.

---

## B. Navigation Map

**MainWindow.xaml** düzeni: sol sabit sidebar + sağda header + içerik alanı.

- Sidebar: `#0E1120`, katlanabilir (`IsSidebarCollapsed` + `EffectiveSidebarCollapsed`,
  `LayoutState.IsCompact` tetikleyicisiyle otomatik); üstte logo/hero, ortada
  **5 grup**, altta Odak kısayolu (tık'la navigasyon, MouseBinding) + Ayarlar + katla düğmesi.
- Gruplar (MainViewModel `RebuildMenuSections`):
  - **Önerilen** (profil kapsamına göre ilk 6; kapsam yoksa gizli)
  - **Çalışma:** dashboard, planner, subjects, learning, topic-map, questions, wrongbook, exams
  - **İçerik:** course-center (yeni), learning-hub, resource-catalog
  - **Gelişim:** analytics, achievements, focus, ai
  - **Diğer:** english, coding, library
- Aktif sayfa göstergesi: nav şablonunda **3px sol indikatör çubuğu** (radius 2, 18px yükseklik) + aktif arka plan (`ActiveNavConverter`).
- Sayfa geçişi: `NavigateCommand(key)` — `CurrentPage` her seferinde `new View{DataContext}` veya saklanan VM; **VM'ler çoğunlukla singleton, View'lar yeniden yaratılıyor**.
- Başlık: `CurrentPageTitle` header'da; header ile içerik arasında ayrık kartlar yok, tek yüzey.

### Ekran ↔ dosya eşlemesi (19 navigasyon hedefi)

| Anahtar | View | ViewModel |
|---|---|---|
| dashboard | DashboardView | DashboardViewModel |
| planner | PlannerView | PlannerViewModel |
| subjects/learning/topic-map/questions/exams | ModuleView (generic) | ModuleViewModel (ModuleCatalog tanımı) |
| wrongbook | WrongBookView | WrongBookViewModel |
| course-center | CourseCenterView | CourseCenterViewModel |
| learning-hub | LearningHubView | LearningHubViewModel |
| resource-catalog | ResourceCatalogView | ResourceCatalogViewModel |
| analytics | AnalyticsView | AnalyticsViewModel |
| achievements | AchievementsView | AchievementsViewModel |
| focus | FocusView | FocusViewModel |
| ai | AiTutorView | AiTutorViewModel |
| english | EnglishHubView | EnglishHubViewModel |
| coding | SoftwareLearningView | SoftwareLabViewModel |
| library | PdfWorkspaceView | PdfWorkspaceViewModel |
| settings | SettingsView | SettingsViewModel |

---

## C. Design System Inventory

### Ortak kontroller (hepsi gerçek ve kullanılıyor — Controls/)

| Kontrol | Yapı | Not |
|---|---|---|
| PageHeader | Başlık + açıklama + sağ aksiyon slotu | Tüm sayfalarda kullanılmıyor; bazı ekranlar kendi başlığını yazıyor |
| SectionCard | Kart + başlık + içerik | En yaygın bileşen |
| StatCard | Metrik değer + etiket + ikon | Dashboard/Analytics ağırlıklı |
| EmptyState | İkon + metin (+ aksiyon) | Uyumlu; bazı yerlerde inline caption ile ezilmiş |
| InlineError | Hata satırı + glyph | Audit'te glyph'i düzeltildi |
| Skeleton | Yükleme iskeleti | Sınırlı kullanım |
| Toolbar | Yatay aksiyon çubuğu | Filtralı ekranlarda |
| Pill | Durum rozeti (radius 999) | Sık; renk varyantları manuel |
| ConfirmDialog | Silme onayı | ModuleView üzerinden |

### Token disiplini

- İyi: renk/font/spacing %90+ token üzerinden.
- Sızıntılar: şablon içi **sabit 10/11 radius**, bazı yerel `CornerRadius="6"`,
  tekil Margin'ler, `CourseCenterView`'da yeni eklenen `SurfaceBrush` satır arka planları
  (raised yerine surface kullanımı) — audit zaten "token dışı tek seferlik değerler"
  kuralını belgeliyor (Theme.xaml yorumu: "bir seferlik değerler bilinçli olarak yerel kalır").

### Responsive yaklaşım

- `LayoutState.Current` singleton + `BreakpointColumnsConverter` (genişliğe göre Grid sütun sayısı).
- Her büyük view'da `DataTrigger IsCompact` ile sidebar kartı üstten akar, kart grid'i tek kolona düşer.
- Compact'ta `CompactHiddenTextStyle/BorderStyle` ile ikincil metin gizleniyor.

---

## D. Page-by-Page Analysis (özet + öne çıkan bulgular)

> 19 ekranın tam satır satır analizi önceki FULL_AUDIT + bu taramayla birleşti; burada
> ekran başına **en belirleyici** bulgular. (Tam metin UI_UX_AUDIT.md ile birlikte okunmalı.)

**Dashboard** — Hoş geld kartı + istatistik + koç özeti + odak kısayolu. Güçlü:
net hiyerarşi. Zayıf: kart yoğunluğu ekran genişliğine göre 2↔3 sütun arasında
zıplıyor; koç özeti kartı audit öncesi hiç görünmüyordu (düzeltildi).

**Planner** — Takvim listesi + görev formu + süre dengesi. Zayıf: form satırları
uzun; audit'te süre dengesi görünmezlik hatası düzeltildi (BUG-002).

**ModuleView (subjects/learning/topic-map/questions/exams)** — Tablo-driven generic
ekran: filtre + liste + form + arşiv. Güçlü: tutarlılık. Zayıf: 5 modül tek şablon,
kart değil **satır tablosu** estetiği; ekranlar birbirine benziyor ve "katalog" hissi veriyor.

**CourseCenter (yeni)** — Sol ders kartları + sağ kartlar (konular, video, PDF,
görev, test). Yeni olduğu için en güncel stil; diğer ekranlarla kart ölçüsü farkı var.

**LearningHub** — Sol track listesi + sağ konu detayı + adım adım öğrenme. Uzun
StackPanel; 1366'da dikey scroll uzun.

**ResourceCatalog** — 8 filtre + liste. Yoğun toolbar; filtre satırı dar ekranda sarıyor.

**WrongBook** — Yanlış listesi + SRS kuyruğu + tekrar akışı. Görsel ağırlık listede.

**Analytics** — 4 sekme (Faz 7); sekme geçişinde içerik uzunluğu dalgalanıyor.

**Focus** — Büyük sayaç + oda görselleştirmesi. En "hero" ekran; 58 değerli tekil sayaç stili.

**English/Software/Library** — Hub'lar; Library'de PDF render + araç çubuğu.

**Settings/Onboarding** — Onboarding penceresi ayrı; adım göstergesi audit'te düzeltildi.

**Dialogs** — ConfirmDialog tek stilli; MessageBox (sistem) hâlâ bazı hatalarda kullanılıyor — iki farklı hata dili.

---

## E. Responsive & Layout Analysis

- Kompakt eşik: `LayoutState.IsCompact` (≈<1100 DIP) — 1000×650'de sidebar otomatik katlanıyor; kart gridleri tek kolon.
- 1366×768: tasarımın asıl hedefi; scroll uzunlukları LearningHub/Analytics'te belirgin.
- 1920×1080: içerik `MaxWidth`'siz tam genişliğe yayılan ekranlarda (Dashboard, Analytics) aşırı uzayan satırlar; CourseCenter'da `MaxWidth=980` var ama bu **tutarlı değil** (diğer ekranlarda yok).
- DPI: WPF standart; `FontSize*` token'lı olduğundan risk düşük. Kod analiziyle doğrulandı, piksel testi yapılamadı.

---

## F. Interaction & UX Analysis (temel akışlar)

- **Görev oluşturma:** Planner'a git → form doldur → kaydet (2-3 tıklama) — makul.
- **Konuya video ekleme:** Ders Merkezi → ders → konu seç → URL yaz → Ekle (3 tıklama) — iyi.
- **Yanlış → tekrar:** WrongBook tek ekranda kuyruk + işlem — güçlü.
- **Kararsızlık noktası:** 5 generic modül ekranı (subjects/learning/topic-map/questions/exams) birbirine benzediğinden kullanıcı hangi ekranda ne yapacağını karıştırabiliyor.
- **Feedback:** async işlemlerde IsBusy/IsIdle + Skeleton var; bazı komutlar tamamlanınca yalnızca sessiz liste yeniliyor (toast/inline onay yok).
- **Sayfa geçişi:** View her seferinde yeniden yaratılıyor → geçiş animasyonu yok (bilinçli minimalizm olabilir; animasyon eklenecekse TransitionContentControl gerekir).

---

## G. UI Problems & Improvement Opportunities (ön liste — düzeltme YOK)

| ID | Ekran | Tür | Önem | Özet |
|---|---|---|---|---|
| UI-P01 | Genel | Tipografi | Orta | 10.5–12.5 arası 5 kademe; alt ölçek sıkışık, hiyerarşi bulanık |
| UI-P02 | Genel | Tutarlılık | Orta | Sabit 10/11 radius'lar token dışı; kart içi yarıçaplar ekranlar arası değişiyor |
| UI-P03 | Dashboard/Analytics | Genişlik | Orta | MaxWidth yok → 1920'de satırlar aşırı uzuyor (CourseCenter'ın 980'i istisna) |
| UI-P04 | 5 generic modül | Bilgi mimarisi | Yüksek | Tablo estetiği kart estetiğiyle karışıyor; en "eski" görünen yüzey |
| UI-P05 | Hata iletişimi | Tutarlılık | Orta | InlineError + MessageBox karışık; iki hata dili |
| UI-P06 | Ekran geçişleri | Geri bildirim | Düşük | Geçiş animasyonu yok; ani görüntü değişimi |
| UI-P07 | Toolbar'lar | Yoğunluk | Orta | 8 filtreli satırlar dar ekranda sarıyor, gruplama yok |
| UI-P08 | EmptyState | Tutarlılık | Düşük | Bazı listeler inline caption kullanıyor, EmptyState kontrolünü değil |
| UI-P09 | Sidebar | Bilgi | Düşük | 19 öğe + 5 grup; "Önerilen" kapalıyken liste uzun |
| UI-P10 | Kart içi boşluk | Hizalama | Düşük | Margin değeri varyasyonu (6/8/10/12 karışık satır padding'leri) |

Doğrulanmış (audit'te düzeltilmiş) eski sorunlar tekrar listelenmedi.

---

## H. Recommended Design Direction (öneri — uygulanmadı)

**Yaklaşım 1 — "Premium Polish" (önerilen):** Mevcut palet/kimlik korunur.
Kart ölçüleri ve radius'lar tamamen token'a bağlanır, MaxWidth standardı (≈1000-1100)
tüm sayfalara, tipografi alt ölçeği 4 kademeyle sadeleşir (Caption/Label/Body/Subtitle),
MessageBox'lar InlineError/ConfirmDialog'a taşınır, 5 generic modüle kart-tabanlı
liste şablonu. Risk: düşük; kimlik korunur.

**Yaklaşım 2 — "Modern Desktop":** Daha yumuşak gölgeler, geniş padding, Mica-benzeri
derinlik, hareketli geçişler. Risk: WPF'te gölge/animasyon maliyeti, low-end hedefle çelişir.

**Yaklaşım 3 — "Eğitim Platformu":** Daha yoğun bilgi, kalıcı ikinci kolon, kompakt
satırlar. Risk: 1366 hedefiyle çelişir; öğrenci için yorucu.

**Korunmasını önerdiklerim:** koyu lacivert-mor palet, sidebar grup düzeni,
kart-tabanlı bölümleme, Segoe ikon dili, token mimarisi, animasyon azlığı (performans).

---

## I. Verification Limitations

- **Ekran görüntüsü alınamadı:** uygulama penceresi ön plana alınamadı (Windows
  foreground lock); tüm-masaüstü yakalama denemeleri kullanıcı gizliliği nedeniyle
  iptal edildi ve dosyalar silindi. **Hiçbir ekran piksel düzeyinde görülmedi.**
- DPI varyantları, gerçek kaydırma davranışı, hover/focus durumları yalnızca kod çıkarımıdır.
- Buna rağmen: tüm XAML dosyaları + token sistemi + audit'in 13 doğrulanmış UI hatası
  bu raporun kanıt tabanını oluşturur (UI_UX_AUDIT.md ile çapraz okuyun).
