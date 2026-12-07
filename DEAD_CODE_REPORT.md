# DEAD CODE REPORT — Study OS (2026-12-08)

**Güncelleme tarihi:** 2026-12-08 (Dead code temizleme sonrası)  
**Yöntem:** Tüm Service/Models/ViewModels/Converters sembolleri için repo çapında grep (src + tests + XAML), csproj paket kullanım araması. WPF XAML/Reflection üzerinden kullanım olasılığı her aday için hesaba katıldı.

## 1. Kesin adaylar ve temizlenen kodlar

| Öğe | Dosya | Kanıt | Durum |
|---|---|---|---|
| `HabitCompletion` record | `src/StudyOS.App/Models/HabitModels.cs:82` | src+tests+XAML'de tek geçiş tanım satırı; servis Dictionary tabanlı, bu record hiç kullanılmadı | ✅ **Silindi** |
| `AttachmentStorageService.AbsolutePath()` | `src/StudyOS.App/Services/AttachmentStorageService.cs:148` | Tüm repo'da çağrı yok; servisin diğer üyeleri canlı | ✅ **Silindi** |

### Düzeltilen Dead Code Detayları

#### DC-001: `HabitCompletion` Record
- **Önceki konum:** `src/StudyOS.App/Models/HabitModels.cs:82`
- **Silinebilirlik nedeni:** Record tanımı hariç hiçbir yerde kullanılmıyordu. `HabitWithStats` ve `HabitStats` servisleri `Habit` record'unu kullanıyor ama `HabitCompletion` hiyerarşisine dahil değil.
- **Silme etkisi:** Hiçbir etki — veritabanı şeması ve servisler bu record'u kullanmıyordu.
- **Test durumu:** Testler bu record'u gerektirmiyor; 360/360 test geçti.

#### DC-002: `AbsolutePath()` Metodu
- **Önceki konum:** `src/StudyOS.App/Services/AttachmentStorageService.cs:148`
- **Silinebilirlik nedeni:** Metodun tanımı hariç hiçbir yerde çağrılmıyordu. Servis, `RootDirectory` property'sini `TryResolveExisting`, `Delete`, `DeleteErrorFolder`, `ListRelativeFiles` metodlarında kullanıyor ama `AbsolutePath`'e ihtiyaç duymuyor.
- **Silme etkisi:** Hiçbir etki — çağrılan hiçbir yer yok.
- **Test durumu:** `AttachmentStorageTests` bu metodu test etmiyor.

## 2. Şüpheli / bilinçli tutulması muhtemel

| Öğe | Dosya | Not |
|---|---|---|
| `AttachmentStorageService.RootDirectory` | `AttachmentStorageService.cs:27` | Dışarıda okunmuyor; ctor enjeksiyonunun public API'si olabilir; risk az, kapalı tutuldu |
| Theme.xaml token'ları | `Resources/Theme.xaml` | Kullanım dışı görünen: `AccentStrongColor`, `RingGradientBrush`, `RingTrackBrush`, `SubjectTealBrush`. **Uyarı:** `Spacing*` token'ları `DesignTokenTests.cs:64` envanterinde — silinirse test kırılır, bilinçli tasarım envanteri |
| ~36 Theme anahtarı | Theme.xaml | XAML'de geçmiyor gibi görünse de Theme.xaml içi stil/brush tanımları tüketiyor (ör. `AccentColor` → `AccentBrush`) — **dead değil** |

## 3. Temiz çıkan alanlar

- **Converters (8/9 aktif):** tümü XAML/testlerde bağlı (tek istisna yukarıda).
- **Interface'ler (6):** `IDeleteConfirmation`, `IOnboardingService`, `IStudentProfileRepository`, `IPdfDocumentRenderer` vb. — implementasyon + DI tüketici var.
- **Controls (11):** tamamı kullanılıyor; `ConfirmDialog` statik `Show(...)` ile çağrılıyor (XAML'de görünmez ama canlı).
- **NuGet (2 paket):** CommunityToolkit.Mvvm (`[RelayCommand]`/`[ObservableProperty]`), Microsoft.Data.Sqlite (Data katmanı) — gereksiz paket yok.
- **TFM/sürüm:** App ve Tests aynı `net10.0-windows10.0.19041.0`; `global.json` SDK 10.0.404 + `rollForward: latestPatch` tutarlı.
- **ViewModel public metotları:** "dead" görünen tüm metotlar `[RelayCommand]` kaynak üretimi — üretilen `XxxCommand` XAML'de bağlı; dead değil.

## 4. Önerilen temizlik sırası (tamamlandı)

1. ✅ `HabitCompletion` record sil (P2, kesin) — **2026-12-08'de silindi**
2. ✅ `AttachmentStorageService.AbsolutePath()` sil (P2, kesin) — **2026-12-08'de silindi**
3. `RootDirectory` property — kullanım senaryosu sorulduktan sonra karar.
4. `BoolToStringConverter` — regresyon testleriyle birlikte silme ya da gerçek bir kullanıma bağlama kararı.
5. Theme.xaml'deki 4 kullanılmayan brush/color — `SubjectTealBrush` güvenli; diğer 3'ün Theme içi tüketimi tekrar doğrulanarak sil.

**Toplam tahmini kazanç:** 2 kesin silme (record + metot), 1 converter + 4 theme token (şüpheli). Proje genel olarak dead-code açısından temiz.

## 5. Doğrulama

```
dotnet clean → dotnet build -c Release → 0 Uyarı, 0 Hata
dotnet test -c Release → Başarısız: 0, Başarılı: 360, Toplam: 360
```

Silme sonrası testler tüm mevcut regresyonları geçti — `HabitCompletion` ve `AbsolutePath` hiç test edilmediği için regresyon riski yoktu.
