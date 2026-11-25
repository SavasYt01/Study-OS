# Katkıda Bulunma

Study OS, Windows odaklı kişisel bir eğitim uygulamasıdır. Katkılar küçük, doğrulanabilir ve mevcut mimariye uyumlu olmalıdır.

## Geliştirme ilkeleri

- **Gerçeği yansıt.** README, CHANGELOG ve ROADMAP'de tamamlanmayan özellikleri tamamlanmış gibi yazma.
- **Kullanıcı verisini koru.** SQLite migration'ları eklemeli olmalı; mevcut veriyi silen/bozan DROP/DELETE/ALTER yazma.
- **Üretim DB'sine dokunma.** Testler yalnızca geçici veritabanlarında çalışmalı.
- **Güvenlik.** API anahtarları, token'lar, kişisel veritabanları, `secrets.json`, `.env` veya kullanıcı dosyalarını commitleme.
- **MVVM sınırları.** XAML code-behind içine iş mantığı koyma; ViewModel doğrudan SQL çalıştırmasın.
- **Paylaşılan kaynaklar.** UserControl'lerin ihtiyaç duyduğu StaticResource'ları `App.xaml` içinde tanımla.

## Yerel kurulum

```powershell
git clone https://github.com/SavasYt01/Study-OS.git
cd Study-OS
dotnet restore .\StudyOS.sln
dotnet build .\StudyOS.sln --no-restore
dotnet test .\StudyOS.sln --no-restore
dotnet run --project .\src\StudyOS.App\StudyOS.App.csproj --no-build
```

> Depo özeldir; klonlamak için repo sahibinin yetkisi gerekir. WPF hedefi `net10.0-windows` olduğu için geliştirme ve CI Windows gerektirir. `.github/workflows/dotnet-windows.yml` aynı restore/build/test adımlarını `windows-latest` üzerinde tanımlar; SDK `10.0.404` pininden sonra kimlikli canlı çalışma doğrulanmadığı için güncel CI sonucu “başarılı” sayılmaz.

## Değişiklik akışı

1. Küçük bir kapsam seç (tek modül / tek hata / tek doküman).
2. Kod veya doküman değişikliğini yap.
3. Gerçek komutlarla doğrula:
   - `dotnet build .\StudyOS.sln --no-restore`
   - `dotnet test .\StudyOS.sln --no-restore`
4. UI değiştiyse ekran görüntüsünü `docs/images/` altına ekle ve README'de güncelle.
5. Gerçek sonucu `CHANGELOG.md` veya ilgili dokümana yaz.

## Commit mesajları

Anlaşılır ve kısa mesajlar kullan:

- `docs: add professional README and repo metadata`
- `fix: prevent nullable numeric field FK errors`
- `feat: add exam subject breakdown view`

## Pull request / issue notları

- Değişikliğin neyi çözdüğünü ve hangi komutlarla doğruladığını yaz.
- Ekran görüntüsü gerekiyorsa ekle.
- Kişisel veri, yerel DB yolu, token veya gizli bilgi içeren çıktı paylaşma.
