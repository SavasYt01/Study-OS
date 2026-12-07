# PERFORMANCE AUDIT — Study OS (2026-12-08)

> Ölçüm yöntemi sınırlı: kod kanıtı + yapısal analiz. Derin profiling (memory snapshot, başlatma süresi ölçümü, tracing) yapılmadı — bu rapor ölçümsüz iddia içermez; her madde kod kanıtıyla etiketlendi.

## Ölçümlenebilen ve doğrulanan alanlar

| Alan | Sonuç |
|---|---|
| `dotnet build -c Release` | 0 uyarı / 0 hata; tek WPF projesi + test projesi; çözüm derlemesi ~20 sn |
| `dotnet test -c Release` | 360 test / ~19 sn — her test izole TempDatabase (SQLite dosya çakışması yok) |
| `dotnet clean` sonrası derleme | Tek seferde temiz (bir stale `obj/` kaynaklı geçici BG1002 görüldü, clean ile giderildi — kod hatası değil) |

## Kod kanıtlı bulgular (iyileştirme kararı kullanıcıda)

| ID | Konum | Bulgu | Etki değerlendirmesi |
|---|---|---|---|
| PERF-001 | `ResourceCatalogView.xaml:124` | Katalog listesi sanallaştırmasız (StackPanel items host) | Katalog küçükken ölçülebilir etki yok; binlerce kayıtta önemli. P3 |
| PERF-002 | `DashboardViewModel._sessionTimer` | 1 sn'lik timer, oturum yokken durur ama kullanıcı diğer sayfadayken çalışmayı sürdürür; VM tek örneklidir (sızıntı değil) | Saniyede bir küçük string güncellemesi; düşük maliyet. P3 |
| PERF-003 | `MainViewModel.cs:320-352` | Bazı sayfa geçişlerinde View yeniden oluşturulur (VM'ler tekil; DataTemplate kullanan sayfalarla tutarsız) | Geçiş sırasında layout maliyeti; ölçülemedi. Davranış değişikliği riskli. P3 |
| PERF-004 | `AnalyticsViewModel.LoadAsync` | Sayfa açılışında + her "Yenile"de ~15 sorgu (tamamı tek bağlantı üzerinde, tümü indeksli kolonlarda COUNT) | Mevcut veri hacminde sorun değil. Bilgi amaçlı |
| PERF-005 | `ExamAnalyticsViewModel` sekme geçişi | Her sekmeye her geçişte tam yeniden yükleme (`SwitchTab` → LoadCommand) | Veri tutarlılığı için bilinçli (stale gösterim engellenir); maliyet düşük sorgular. Bilinçli tasarım |

## Doğrulanmış temiz alanlar

- **Fire-and-forget yok**; `.Result`/`.Wait()` UI thread'de yok (yalnızca `DatabaseFileGate`'te bilinçli senkron gate).
- **Thread.Sleep yok**; tüm uzun işlemler async servis katmanında.
- **Timer lifecycle** doğru: Focus (250 ms, oturum bitince Stop), SoftwareLab (750 ms, deneme bitince Stop), Dashboard (oturum koşullu).
- **Event abonelik sızıntısı yok**: `TodayTasks` öğelerinin `PropertyChanged` abonelikleri yeniden yüklemeden önce `-=` ile sökülüyor (DashboardViewModel.LoadAsync).
- **ObservableCollection güncellemeleri** UI thread'de; arka plan işleri (`MaterialStudyService.GenerateFromText`, PDF render) `Task.Run` ile taşıyor.
- **PDF render** LRU önbellekli (8 sayfa) ve arka planda; görseller DB'ye gömülmüyor.
- **SQLite**: WAL + foreign key; bağlantılar `await using` ile dispose; `DatabaseFileGate` eş zamanlı yazma çatışmasını kilitliyor.
- **NuGet yüzeyi minimal** (2 paket) — başlatma/ağırlık yükü düşük.

## Kapsam dışı

- Başlatma süresi ölçümü (gerçek makinede stop-watch gerektirir), %125/%150 DPI render maliyeti, büyük veri hacmi simülasyonu (10k+ görev/soru) — kullanıcı istemezse yapılmadı.
