using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace StudyOS.App.Services;

/// <summary>
/// OS düzeyinde uyarı: pencerenin görev çubuğu butonu uyarana kadar yanıp
/// söner. Paketlenmemiş WPF uygulamalarında Windows toast bildirimi kayıtlı
/// bir AppUserModelID gerektirdiğinden güvenilir değildir; yanıp sönme her
/// kurulumda çalışır ve sessizce yutulur (araç çubuğu balonu kullanılmaz).
/// </summary>
public static class WindowFlasher
{
    private const uint FlashAll = 3;        // başlık + görev çubuğu butonu
    private const uint FlashTimerNoForeground = 12; // kullanıcı odaklanana kadar tekrarla

    [StructLayout(LayoutKind.Sequential)]
    private struct FlashWindowInfo
    {
        public uint Size;
        public IntPtr WindowHandle;
        public uint Flags;
        public uint Count;
        public uint Timeout;
    }

    [DllImport("user32.dll")]
    private static extern bool FlashWindowEx(ref FlashWindowInfo info);

    /// <summary>Görev çubuğu uyarısı üretir; başarısızlık false döner, uygulama etkilenmez.</summary>
    public static bool Flash(Window window)
    {
        try
        {
            var handle = new WindowInteropHelper(window).Handle;
            if (handle == IntPtr.Zero) return false;
            var info = new FlashWindowInfo
            {
                Size = (uint)Marshal.SizeOf<FlashWindowInfo>(),
                WindowHandle = handle,
                Flags = FlashAll | FlashTimerNoForeground,
                Count = 5,
                Timeout = 0
            };
            return FlashWindowEx(ref info);
        }
        catch
        {
            return false;
        }
    }
}
