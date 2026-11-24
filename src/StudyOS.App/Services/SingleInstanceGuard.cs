namespace StudyOS.App.Services;

/// <summary>
/// Aynı Windows oturumunda ikinci Study OS örneğinin migration/seed çalıştırmasını
/// engeller. Mutex bırakılmışsa (önceki süreç çöktüyse) kilit sahiplenilir.
/// </summary>
public sealed class SingleInstanceGuard : IDisposable
{
    private readonly Mutex _mutex;
    private bool _disposed;

    private SingleInstanceGuard(Mutex mutex) => _mutex = mutex;

    public static SingleInstanceGuard? TryAcquire(string? name = null)
    {
        var mutexName = name ?? @"Local\StudyOS.SingleInstance";
        Mutex? mutex;
        bool createdNew;
        try
        {
            mutex = new Mutex(true, mutexName, out createdNew);
        }
        catch (AbandonedMutexException ex)
        {
            mutex = ex.Mutex ?? new Mutex(false, mutexName);
            createdNew = true;
        }

        if (mutex is null || !createdNew)
        {
            mutex?.Dispose();
            return null;
        }
        return new SingleInstanceGuard(mutex);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        try
        {
            _mutex.ReleaseMutex();
        }
        catch (AbandonedMutexException)
        {
            // Sahiplik zaten sistem tarafından geri alındı.
        }
        catch (ApplicationException)
        {
            // Bu örnek artık mutex'e sahip değil; kapatmayı engellemeyelim.
        }
        finally
        {
            _mutex.Dispose();
        }
    }
}
