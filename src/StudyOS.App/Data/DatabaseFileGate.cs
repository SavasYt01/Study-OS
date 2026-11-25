using System.Collections.Concurrent;
using System.IO;

namespace StudyOS.App.Data;

/// <summary>
/// Aktif veritabanı dosyası üzerinde dosya değiştirme işlemleri yapılmadan önce
/// uygulama içindeki bağlantıların kapandığını doğrular. Pooling kapalı olduğu
/// için SqliteConnection.ClearAllPools() bu bağlantıları kapatmaz; bu sayaç
/// DatabaseContext tarafından yönetilir.
///
/// Sayaç sıfır beklerken yeni bağlantıların girmesini de engeller: değiştirme
/// işlemi dosya başına özel kilidi (SemaphoreSlim) tutar, Enter/EnterAsync
/// yalnızca sayacı artırmak için kısa süre o kilidi bekler. Böylece quiescence
/// ile File.Replace arasına yeni bağlantı giremez.
/// </summary>
public static class DatabaseFileGate
{
    private static readonly ConcurrentDictionary<string, int> ActiveConnections =
        new(StringComparer.OrdinalIgnoreCase);

    private static readonly ConcurrentDictionary<string, SemaphoreSlim> ExclusiveLocks =
        new(StringComparer.OrdinalIgnoreCase);

    public static void Enter(string databasePath)
    {
        var key = Normalize(databasePath);
        var gate = ExclusiveLocks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
        gate.Wait();
        try
        {
            ActiveConnections.AddOrUpdate(key, 1, (_, count) => count + 1);
        }
        finally
        {
            gate.Release();
        }
    }

    public static async Task EnterAsync(string databasePath, CancellationToken cancellationToken = default)
    {
        var key = Normalize(databasePath);
        var gate = ExclusiveLocks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ActiveConnections.AddOrUpdate(key, 1, (_, count) => count + 1);
        }
        finally
        {
            gate.Release();
        }
    }

    /// <summary>
    /// Dosya değiştirecek tarafın aldığı özel kilit. Kilidi almadan önce
    /// beklenir; kilit tutulurken yeni bağlantılar engellenir. Çağıran, dosya
    /// değişimi bittikten sonra dönen IDisposable'ı mutlaka dispose etmelidir.
    /// </summary>
    public static async Task<IDisposable> EnterExclusiveAsync(
        string databasePath,
        CancellationToken cancellationToken = default,
        int timeoutMilliseconds = 5000)
    {
        var key = Normalize(databasePath);
        var gate = ExclusiveLocks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await WaitForQuiescenceAsync(key, cancellationToken, timeoutMilliseconds)
                .ConfigureAwait(false);
            return new ExclusiveLease(gate);
        }
        catch
        {
            // Zaman aşımı/iptal/hata kilidi sızdırmasın; aksi halde tüm
            // bağlantılar kalıcı olarak bloke olur.
            gate.Release();
            throw;
        }
    }

    public static void Exit(string databasePath)
    {
        var key = Normalize(databasePath);
        ActiveConnections.AddOrUpdate(key, 0, (_, count) => Math.Max(0, count - 1));
    }

    public static async Task WaitForQuiescenceAsync(
        string databasePath, CancellationToken cancellationToken = default, int timeoutMilliseconds = 5000)
    {
        var key = Normalize(databasePath);
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMilliseconds);
        while (ActiveConnections.TryGetValue(key, out var count) && count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (DateTime.UtcNow >= deadline)
            {
                throw new InvalidOperationException(
                    $"Veritabanı dosyası değiştirilemedi: {count} açık bağlantı hâlâ aktif. " +
                    "İşlem iptal edildi; mevcut dosya korundu.");
            }

            await Task.Delay(25, cancellationToken);
        }
    }

    private static string Normalize(string databasePath) =>
        Path.GetFullPath(databasePath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

    private sealed class ExclusiveLease : IDisposable
    {
        private readonly SemaphoreSlim _gate;
        private int _disposed;

        public ExclusiveLease(SemaphoreSlim gate) => _gate = gate;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                _gate.Release();
            }
        }
    }
}
