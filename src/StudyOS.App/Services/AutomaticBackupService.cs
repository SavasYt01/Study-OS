namespace StudyOS.App.Services;

/// <summary>
/// Uygulama açıkken günlük otomatik tam yedek alır. Başlangıçta hemen kontrol
/// yapar; sonrasında saatlik kontroller tarihin değişip değişmediğine bakar.
/// Uygulama kapalıyken yedek alınamaz.
/// </summary>
public sealed class AutomaticBackupService : IDisposable
{
    private readonly BackupService _backup;
    private readonly IErrorReporter? _errors;
    private readonly AttachmentStorageService _attachments;
    private readonly Func<DateTime> _now;
    private readonly TimeSpan _checkInterval;
    private readonly CancellationTokenSource _cts = new();
    private readonly SemaphoreSlim _runLock = new(1, 1);
    private Timer? _timer;
    private int _started;
    private int _disposed;

    public AutomaticBackupService(
        BackupService backup,
        IErrorReporter? errors = null,
        AttachmentStorageService? attachments = null,
        Func<DateTime>? now = null,
        TimeSpan? checkInterval = null)
    {
        _backup = backup ?? throw new ArgumentNullException(nameof(backup));
        _errors = errors;
        _attachments = attachments ?? new AttachmentStorageService();
        _now = now ?? (() => DateTime.Now);
        _checkInterval = checkInterval ?? TimeSpan.FromHours(1);
        if (_checkInterval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(checkInterval));
        }
    }

    /// <summary>Zamanlayıcıyı bir kez başlatır; çağrılar arasında mükerrer yedek üretmez.</summary>
    public void Start()
    {
        if (Volatile.Read(ref _disposed) == 1) return;
        if (Interlocked.Exchange(ref _started, 1) == 1) return;
        _timer = new Timer(_ => _ = RunSafelyAsync(), null, TimeSpan.Zero, _checkInterval);
    }

    /// <summary>Testler ve kontrollü çağrılar için günlük kontrolü doğrudan çalıştırır.</summary>
    public async Task<string?> RunIfDueAsync(CancellationToken cancellationToken = default)
    {
        if (!await _runLock.WaitAsync(0, cancellationToken))
        {
            return null;
        }

        try
        {
            return await _backup.RunAutomaticIfDueAsync(
                _now(), attachments: _attachments, cancellationToken: cancellationToken);
        }
        finally
        {
            _runLock.Release();
        }
    }

    private async Task RunSafelyAsync()
    {
        try
        {
            await RunIfDueAsync(_cts.Token);
        }
        catch (OperationCanceledException) when (_cts.IsCancellationRequested)
        {
            // Uygulama kapanışı sırasında devam eden yedek iptal edilir.
        }
        catch (Exception ex)
        {
            if (_errors is null) return;
            try
            {
                await _errors.ReportAsync(ex, "automatic_backup");
            }
            catch
            {
                // Hata kaydı da başarısız olsa arka plan zamanlayıcısı çökmesin.
            }
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1) return;
        _timer?.Dispose();
        _cts.Cancel();
        // Çalışan callback hâlâ token kullanabileceği için CTS ve kilit
        // process exit sırasında bırakılır; timer ve iptal işlemi durdurulur.
    }
}
