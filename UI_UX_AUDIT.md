# UI/UX AUDIT — Study OS (2026-12-08)

> **Önemli sınırlama:** Bu denetim statik XAML analizi + `WpfViewLoadTests` (XAML yükleme) ile yapıldı. Gerçek çalışma zamanı görsel doğrulaması (farklı pencere boyutları, %125/%150 DPI, hover/focus durumları, ekran görüntüsü) bu ortamda yapılamadı — bu, aşağıdaki bulguların çalışma zamanında teyidi için kullanıcının uygulamayı açıp kontrol etmesi gerekir. Statik analizle kesin olduğu doğrulanan düzeltmeler işaretlendi.

## Düzeltilen bulgular

| Konum | Sorun | Durum |
|---|---|---|
| `EnglishHubView.xaml:495` | "Aktif Kart" paneli hiç görünmüyordu (BUG-001, P1) | ✅ düzeltildi - `HasCurrentCard` property'si eklendi |
| `PlannerView.xaml:95` | "Süre dengesi" satırı hiç görünmüyordu (BUG-002, P1) | ✅ düzeltildi - `HasDurationComparison` property'si eklendi |
| `FocusView.xaml`, `ResourceCatalogView.xaml` | `Run.Text` TwoWay → salt-okunur record'lara binding hatası (BUG-009, P2) | ✅ Mode=OneWay eklendi |
| `InlineError.xaml` | Varsayılan glyph asla görünmüyordu (BUG-011, P3) | ✅ Visibility binding kaldırıldı |
| `OnboardingWindow.xaml:36` | İlerleme çubuğu son adımda dolmuyordu (BUG-012, P3) | ✅ Maximum=5 yapıldı |
| `AnalyticsView.xaml` (YKS formu) | Eklenen ders satırı silinemiyordu (BUG-008, P2) | ✅ "Kaldır" butonu eklendi |

## Raporlanan bulgular (düzeltme kararı kullanıcıda)

| Konum | Sorun | Öncelik | Açıklama |
|---|---|---|---|
| Analytics/Focus/English/Software/Pdf sekme butonları | Aktif sekme görsel göstergesi yok; kullanıcı hangi sekmede olduğunu anlayamıyor | P3 | Tutarlı UX kararı gerektirir — 5 dosyada da değişiklik gerekir |
| `EnglishHubView.xaml:268-270` | Düzensiz fiiler tablosu sabit `Width="260"/"180"` — dar pencerede 3. sütun sıkışıyor (TextWrapping var) | P3 | Kullanıcı deneyimi değerlendirmesi gerekir |
| `WrongBookView.xaml:183` | Liste `MaxHeight=560` sabit — yüksek pencerede boşluk kalıyor | P3 | Responsive tasarım değişikliği gerekir |
| `PlannerView.xaml:46` | İç ScrollViewer işlevsiz (dış ScrollViewer mevcut) — gereksiz ölçüm turu | P3 | Performans etkisi düşük |
| `ResourceCatalogView.xaml:124-127` | `ScrollViewer > StackPanel > ItemsControl` — sanallaştırma yok (katalog büyürse tüm kartlar render edilir) | P3 | Katalog küçükken etkisiz |
| `MainWindow.xaml` | `MinWidth=1000` — istenen 1000 DIP altı test edilemedi (çalışma zamanı doğrulaması yok) | ⏳ | Kullanıcı doğrulaması gerekiyor |

## Doğrulanmış temiz alanlar (statik)

- Tüm `StaticResource`/`DynamicResource` anahtarları tanımlı (otomatik diff, 0 eksik).
- Binding path'leri ViewModel karşılıklarıyla uyumlu (P1/P2 istisnaları düzeltildi; get-only record'lara `Mode=OneWay` eklendi).
- Grid.Row/Column zincirleri ve tab pattern'i (AktifTab visibility) tutarlı; overlap bulunamadı.
- Liste ağırlıklı ekranlarda (WrongBook, EnglishHub kelimeler/fiiller) `VirtualizingStackPanel` + Recycling mevcut.
- `LayoutState` compact-layout tetikleyicileri (Dashboard, Focus, LearningHub, Planner) doğru Grid setter'larıyla kurulu.
- Code-behind'ler boş/yalnızca UI mekaniği; `OpenFileDialog` code-behind'ta — kabul edilebilir MVVM uzlaşısı.

## Önerilen çalışma zamanı kontrol listesi (kullanıcı için)

1. Uygulamayı 1000/1280/1366/1600/1920 genişlikte aç; İngilizce Çalışma sekmesinde **aktif kart panelinin göründüğünü** (BUG-001 düzeltmesi) ve Planner'da görev seçince **süre dengesi satırının** çıktığını doğrula (BUG-002).
2. YKS sekmesinde deneme kırılımı satırı ekle → "Kaldır" butonuyla sil (BUG-008).
3. %125 ve %150 DPI'da Ana pencere + Onboarding aç.
4. Onboarding'i son adıma kadar ilerlet → çubuk dolu bitmeli (BUG-012).
5. Tab butonlarına tıkla → aktif sekme göstergesinin yokluğunun rahatsız edip etmediğine karar ver (BUG-021).
