using System.Speech.Synthesis;

namespace StudyOS.App.Services;

/// <summary>
/// Faz 7 — çevrimdışı sesli okuma (TTS). Windows ile birlikte gelen yerel
/// SAPI seslerini kullanır; ağ ve API anahtarı gerektirmez. Ses motoru
/// yoksa IsAvailable=false döner ve arayüz bunu açıkça bildirir; uygulama
/// ses olmadan da tam çalışır.
/// </summary>
public sealed class TtsService : IDisposable
{
    private readonly object _gate = new();
    private SpeechSynthesizer? _synthesizer;

    public bool IsAvailable { get; private set; } = true;
    public string? LastError { get; private set; }

    /// <summary>Metni sesli okumaya başlar. Zaman uyumsuz konuşur; çağrıyı bloklamaz.</summary>
    public bool Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        lock (_gate)
        {
            try
            {
                _synthesizer ??= new SpeechSynthesizer();
                _synthesizer.SpeakAsyncCancelAll();
                _synthesizer.SpeakAsync(new Prompt(text.Trim()));
                IsAvailable = true;
                LastError = null;
                return true;
            }
            catch (Exception exception)
            {
                IsAvailable = false;
                LastError = exception.Message;
                return false;
            }
        }
    }

    public void Stop()
    {
        lock (_gate)
        {
            try { _synthesizer?.SpeakAsyncCancelAll(); } catch { /* ses motoru yok: yok sayılır */ }
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            try { _synthesizer?.Dispose(); }
            catch { /* yukarıdaki gibi */ }
            _synthesizer = null;
        }
    }
}
