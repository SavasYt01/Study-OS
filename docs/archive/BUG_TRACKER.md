# BUG TRACKER — StudyOS

Kural: `durum` alanı şu üç değerden birini alır: **doğrulandı** (gerçekten oluştuğu kanıtlandı), **düzeltildi** (düzeltme + test), **raporlandı** (doğrulandı, bilinçli olarak düzeltilmedi).

## Düzeltilen

| ID | Öncelik | Kategori | Dosya | Açıklama | Repro | Durum |
|---|---|---|---|---|---|---|
| B01 | P1 | Threading | `ViewModels/ModuleViewModel.cs` | `ConfigureAwait(false)` nedeniyle `Items.Clear/Add` worker thread'de; bağlı sayfa açıkken `InvalidOperationException` | Herhangi bir modül sayfası açıkken listeyi yenile | ✅ düzeltildi (ConfigureAwait kaldırıldı, UI context korunuyor) |
| B02 | P1 | Mantık | `Services/VocabularyService.cs` | 3 çeldiricilik havuzda adım-3 döngüsü aynı seçeneği 3 kez ekliyordu | 3 farklı fiil formu içeren küçük havuzda V2/V3 quiz | ✅ düzeltildi (benzersizlik guard'ı + regresyon testi) |
| B03 | P1 | Veri | `ViewModels/ModuleViewModel.cs` | `learning_review_items.due_at`'a yerel saat yazılıyordu (kolon UTC standardı) | Yanlış defteri kartını modül formundan düzenle; tekrar vadesi ~3 saat kayar | ✅ düzeltildi (ToUtcText dönüşümü) |
| B04 | P2 | Mantık | `Services/PlannerService.cs` | Onaylanan erteleme önceliği `'normal'`e sıfırlıyordu | Yüksek öncelikli görevi ertele → öneri → uygula | ✅ düzeltildi (`OldPriority` korunur) |
| B05 | P2 | SRS | `Services/VocabularyService.cs` | Yeniden kuyruğa alınan ustalaşmış kartın interval'ı sıfırlanmıyordu | Ustalaşmış kelimeyi yeniden ekleyip doğru cevapla | ✅ düzeltildi (`review_interval_days = 1` + test) |
| B06 | P2 | Async | `ViewModels/MindGymViewModel.cs` | Fire-and-forget + catch'siz `LogMinutesAsync` → unobserved exception, sessiz puan kaybı | DB erişim hatası sırasında antrenman oturumu bitir | ✅ düzeltildi (catch + ErrorMessage + log) |
| B07 | P2 | UI/Async | `Views/PdfWorkspaceView.xaml.cs` | `async void` fare handler'ları exception'ı yutuyor, `_isDragging` takılı kalabiliyordu | Not ekleme/kalem çizimi sırasında DB hatası | ✅ düzeltildi (try/catch → VM ErrorMessage) |
| B08 | P2 | Async | `ViewModels/FocusViewModel.cs` | 250ms tick reentrancy korumasız | Yavaş diskte odak fazı geçişi | ✅ düzeltildi (`_tickInFlight` guard) |
| B09 | P3 | UI | `Views/MindGymView.xaml.cs` | Sayfaya geri dönüşte aktif N-Back timer'ı başmıyordu | N-Back ortasında başka sayfaya git → geri dön | ✅ düzeltildi (başlangıç IsActive kontrolü) |
| B10 | P3 | Performans | `ViewModels/MainViewModel.cs` | SoftwareLab playback sayfa değişince arka planda devam ediyordu | Oynatma sırasında sayfa değiştir | ✅ düzeltildi (navigasyonda `StopPlayback()`) |
| B11 | P3 | Performans | `ViewModels/DashboardViewModel.cs` | Oturum bittikten sonra saniyelik timer çalışmayı sürdürüyordu | Oturumu başka ekrandan bitir | ✅ düzeltildi (`OnHasActiveSessionChanged` → Stop) |
| B12 | P3 | UI | `ViewModels/DashboardViewModel.cs` | Karşılama/tarih gece yarısı güncellenmiyordu | Uygulamayı gece yarısı açık bırak | ✅ düzeltildi (`LoadAsync`'te `RefreshGreeting()`) |
| B13 | P3 | Memory | `MainWindow.xaml.cs` | Eski DataContext aboneliği düşmüyordu | Onboarding sonrası yeni MainViewModel | ✅ düzeltildi (OldValue unsubscribe) |
| B14 | P3 | Stil | `Services/WrongQuestionService.cs` | `_ =` async sanılan senkron çağrılar | — | ✅ düzeltildi |
| D01 | P3 | Dead code | `Theme.xaml`, `CourseCenterService.cs` | 3 kullanılmayan Theme key + 3 kullanılmayan public metot | — | ✅ silindi (grep kanıtlı) |

## Doğrulandı, çözüm durumu güncellendi (BUG_RESOLUTION aşaması — detay: BUG_RESOLUTION_REPORT.md)

| ID | Öncelik | Kategori | Dosya | Açıklama | Çözüm durumu |
|---|---|---|---|---|---|
| B15 | P2 | Veri | `Services/BackupService.cs` | Zip restore'da ek dosyalar DB'den sonra kopyalanıyordu | ✅ **düzeltildi** — sıra tersine çevrildi (ekler önce, DB en son) + `ZipRestore_DbFailure_KeepsOriginalDatabaseIntact` testi |
| B16 | P2 | Veri | `Services/WrongQuestionService.cs` | CreateAsync temizliği detail satırlarını silmiyor | ⬜ **yanlış pozitif** — DB yazıları tek transaction + `ON DELETE CASCADE` doğrulandı; `B16_CreateAsync_AttachmentFailure_LeavesNoOrphanRows` testi |
| B17 | P2 | Veri | `DashboardViewModel.cs`, `ModuleViewModel.cs` | `completed_at` UTC/yerel karışımı | ⬜ **tutarlı bulundu** — okuyucular (`date(...,'localtime')`) UTC yazımıyla uyumlu; kural `DatabaseSchema.cs`'de belgelendi, migration gereksiz |
| B18 | P2 | Mantık | `ViewModels/DashboardViewModel.cs` | Durum oku+yaz transaction'sız | ✅ **düzeltildi** — Toggle işlemi tek `ExecuteInTransactionAsync` içinde |
| B19 | P2 | SRS | `WrongQuestionService.cs`, `VocabularyService.cs` | Merdiven dışı elle aralık tekrar sayısını sıfırlıyor | ✅ **davranış sabitlendi** — tasarım kararı belgelendi; `B19_ManualInterval_PreservesReviewProgressOnSuccess` testi |
| B20 | P2 | Performans | `AiTutorView.xaml` vb. | Sanallaştırılmayan ItemsControl'ler | ✅ **düzeltildi** — AiTutor History sanallaştırılmış ListBox; Analytics/Achievements sabit küçük gridler olduğu için korunudu |
| B21 | P3 | Migration | `DatabaseMigrationService.cs` | Yinelenen ders adı migration'ı bloklayabilir | ⬜ **test edildi, güvenli** — v1 + kopya ders: veri korunur, migration tamamlanır (`B21_..._PreservesData`) |
| B22 | P3 | UX | `ViewModels/AnalyticsViewModel.cs` | Ustalık metrik adı hesaplamayla uyumsuz | ✅ **düzeltildi** — etiket "Ustalık (katalog geneli)" |
| B23 | P3 | UX | `ViewModels/PlannerViewModel.cs` | Liste dışı görevde boş düzenleme formu | ✅ **düzeltildi** — anlaşılır ErrorMessage |
| B24 | P3 | Performans | `App.xaml.cs` | Seed işleri pencere açılmadan sıralı çalışıyor | ⬜ **raporlandı** — ölçüm bu ortamda yapılamadı; migration pencereden önce zorunlu, seed idempotent; ölçümsüz değişiklik reddedildi |
| B25 | P3 | UI/Perf | `ViewModels/MainViewModel.cs` | Bazı sayfalar her navigasyonda yeniden oluşturuluyor | ✅ **düzeltildi** — 7 sayfa cache'lendi; ModuleView bilinçli hariç (5 modül aynı View sınıfını paylaşıyor) |

**Açık kayıt sayısı: 0 düzeltme bekleyen · 4 yanlış pozitif/doğrulandı-güvenli (B16, B17, B21) · 1 bilinçli raporlandı (B24).**

Not: Uydurma/kanıtsız bulgu kaydedilmedi. Her P2 bulgusunun "repro" girdisi yukarıdaki raporlarda dosya:satır referanslıdır.
