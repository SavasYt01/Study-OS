# Study OS - Katkıda Bulunma

## Hedef

Windows için kişisel eğitim platformu - TYT/AYT hazırlığı, ders yönetimi, soru çözümü ve öğrenme analizi.

## Teknoloji Stack

- C# + WPF + .NET 10
- SQLite yerel veritabanı
- MVVM (CommunityToolkit.Mvvm)
- xUnit testleri

## Kurulum

```powershell
git clone https://github.com/SavasYt01/Study-OS.git
cd Study-OS

dotnet restore
dotnet build -c Release
dotnet test -c Release
```

## Çalışma Akışı

1. İlgili roadmap bölümünü oku
2. Kodu yaz: şema → migration → model → servis → ViewModel → View → test
3. `dotnet build -c Release` — 0 hata/0 uyarı
4. `dotnet test -c Release` — hepsi yeşil
5. UI'ı 1366×768 boyutunda kontrol et
6. Commit/push yalnızca açık istekle

## Kural

- Sadece açık talimatla commit/push
- Production DB'ye dokunma
- Migration geçmişini değiştirmeme
- Yerel testler kullan (TempDatabase)