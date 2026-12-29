using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using StudyOS.App;
using Xunit;

namespace StudyOS.Tests;

[Collection("WPF")]
public sealed class WindowChromeRegressionTests
{
    private const int GwlStyle = -16;
    private const int WsCaption = 0x00C00000;
    private const int WsSysMenu = 0x00080000;
    private const int WsMinimizeBox = 0x00020000;
    private const int WsMaximizeBox = 0x00010000;

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [Fact]
    public void MainWindow_DefaultSize_FitsWorkAreaSoTitleBarRemainsVisible()
    {
        WpfTestRuntime.Run(() =>
        {
            var window = new MainWindow();
            try
            {
                window.Show();
                window.UpdateLayout();
                var workArea = SystemParameters.WorkArea;

                Assert.True(window.Top >= workArea.Top,
                    $"Pencere üstü ekran dışında: Top={window.Top}, WorkArea.Top={workArea.Top}");
                Assert.True(window.Top + window.ActualHeight <= workArea.Bottom + 1,
                    $"Pencere altı çalışma alanını aşıyor: Bottom={window.Top + window.ActualHeight}, WorkArea.Bottom={workArea.Bottom}");
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void MainWindow_HasNativeCaptionAndWindowButtons()
    {
        WpfTestRuntime.Run(() =>
        {
            var window = new MainWindow
            {
                Width = 1200,
                Height = 800,
                WindowState = WindowState.Normal
            };
            try
            {
                window.Show();
                window.UpdateLayout();
                var handle = new WindowInteropHelper(window).Handle;
                Assert.NotEqual(IntPtr.Zero, handle);

                var style = GetWindowLong(handle, GwlStyle);
                Assert.True((style & WsCaption) == WsCaption, $"WS_CAPTION yok. Style=0x{style:X8}");
                Assert.True((style & WsSysMenu) == WsSysMenu, $"WS_SYSMENU yok. Style=0x{style:X8}");
                Assert.True((style & WsMinimizeBox) == WsMinimizeBox, $"WS_MINIMIZEBOX yok. Style=0x{style:X8}");
                Assert.True((style & WsMaximizeBox) == WsMaximizeBox, $"WS_MAXIMIZEBOX yok. Style=0x{style:X8}");
            }
            finally
            {
                window.Close();
            }
        });
    }
}
