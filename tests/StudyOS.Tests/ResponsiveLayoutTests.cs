using System.Globalization;
using System.IO;
using StudyOS.App.Converters;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class ResponsiveLayoutTests : IDisposable
{
    public ResponsiveLayoutTests() => LayoutState.Current.Update(LayoutState.DefaultWidth);

    public void Dispose() => LayoutState.Current.Update(LayoutState.DefaultWidth);

    [Theory]
    [InlineData(1000, LayoutBreakpoint.Compact)]
    [InlineData(1179.9, LayoutBreakpoint.Compact)]
    [InlineData(1180, LayoutBreakpoint.Regular)]
    [InlineData(1366, LayoutBreakpoint.Regular)]
    [InlineData(1499.9, LayoutBreakpoint.Regular)]
    [InlineData(1500, LayoutBreakpoint.Wide)]
    [InlineData(1920, LayoutBreakpoint.Wide)]
    public void Classify_UsesDocumentedThresholds(double width, LayoutBreakpoint expected) =>
        Assert.Equal(expected, LayoutState.Classify(width));

    [Fact]
    public void Update_OnlyRaisesEventsWhenBandChanges()
    {
        LayoutState.Current.Update(1100);
        var raised = 0;
        void Handler(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => raised++;
        LayoutState.Current.PropertyChanged += Handler;

        try
        {
            LayoutState.Current.Update(1150);
            Assert.Equal(0, raised);

            LayoutState.Current.Update(1400);
            Assert.Equal(4, raised);
        }
        finally
        {
            LayoutState.Current.PropertyChanged -= Handler;
        }
    }

    [Fact]
    public void Update_IgnoresInvalidWidths()
    {
        LayoutState.Current.Update(LayoutState.DefaultWidth);
        var raised = 0;
        void Handler(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => raised++;
        LayoutState.Current.PropertyChanged += Handler;

        try
        {
            LayoutState.Current.Update(double.NaN);
            LayoutState.Current.Update(double.PositiveInfinity);
            LayoutState.Current.Update(0);
            LayoutState.Current.Update(-100);

            Assert.Equal(0, raised);
            Assert.Equal(LayoutState.DefaultWidth, LayoutState.Current.Width);
        }
        finally
        {
            LayoutState.Current.PropertyChanged -= Handler;
        }
    }

    [Theory]
    [InlineData(LayoutBreakpoint.Wide, "4,4,2", 4)]
    [InlineData(LayoutBreakpoint.Regular, "4,4,2", 4)]
    [InlineData(LayoutBreakpoint.Compact, "4,4,2", 2)]
    [InlineData(LayoutBreakpoint.Wide, "3,2,1", 3)]
    [InlineData(LayoutBreakpoint.Regular, "3,2,1", 2)]
    [InlineData(LayoutBreakpoint.Compact, "3,2,1", 1)]
    [InlineData(LayoutBreakpoint.Compact, "7", 7)]
    public void BreakpointColumns_MapsBreakpointToColumnCount(
        LayoutBreakpoint breakpoint, string parameter, int expected)
    {
        var converter = new BreakpointColumnsConverter();

        var value = converter.Convert(breakpoint, typeof(int), parameter, CultureInfo.InvariantCulture);

        Assert.Equal(expected, value);
    }

    [Fact]
    public void BreakpointColumns_InvalidParameterFallsBackToOneColumn()
    {
        var converter = new BreakpointColumnsConverter();

        Assert.Equal(1, converter.Convert(LayoutBreakpoint.Regular, typeof(int), "", CultureInfo.InvariantCulture));
        Assert.Equal(1, converter.Convert(LayoutBreakpoint.Regular, typeof(int), "abc", CultureInfo.InvariantCulture));
        Assert.Equal(1, converter.Convert(LayoutBreakpoint.Regular, typeof(int), "0", CultureInfo.InvariantCulture));
    }

    [Fact]
    public async Task CompactWindow_ForcesSidebarIntoIconMode()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new StudentProfileRepository(temp.Context);
        var viewModel = new MainViewModel(repository, temp.Context, new BackupService(temp.Context));

        LayoutState.Current.Update(1100);
        Assert.True(viewModel.IsCompactLayout);
        Assert.True(viewModel.EffectiveSidebarCollapsed);
        Assert.False(viewModel.ShowFocusShortcut);

        LayoutState.Current.Update(1400);
        Assert.False(viewModel.IsCompactLayout);
        Assert.False(viewModel.EffectiveSidebarCollapsed);
        Assert.True(viewModel.ShowFocusShortcut);

        viewModel.ToggleSidebarCommand.Execute(null);
        Assert.True(viewModel.EffectiveSidebarCollapsed);
    }

    [Fact]
    public void Theme_DefinesResponsiveLayoutPrimitives()
    {
        var theme = File.ReadAllText(TestPaths.AppFile("Resources", "Theme.xaml"));

        Assert.Contains("BreakpointColumnsConverter", theme, StringComparison.Ordinal);
        Assert.Contains("x:Key=\"BreakpointColumns\"", theme, StringComparison.Ordinal);
        Assert.Contains("CompactHiddenTextStyle", theme, StringComparison.Ordinal);
        Assert.Contains("CompactHiddenBorderStyle", theme, StringComparison.Ordinal);
        Assert.Contains("LayoutState.Current", theme, StringComparison.Ordinal);
    }

    [Fact]
    public void WindowChrome_ReflowsSidebarWithCompactBreakpoint()
    {
        var window = File.ReadAllText(TestPaths.AppFile("MainWindow.xaml"));

        Assert.Contains("EffectiveSidebarCollapsed", window, StringComparison.Ordinal);
        Assert.Contains("LayoutState.Current", window, StringComparison.Ordinal);
        Assert.DoesNotContain(
            "DataContext.IsSidebarCollapsed, RelativeSource={RelativeSource AncestorType=Window}",
            window,
            StringComparison.Ordinal);

        // Navigasyon şablonu dar modda metinleri gizlemek için mutlaka
        // EffectiveSidebarCollapsed kullanmalı; ham IsSidebarCollapsed dar
        // modda menü etiketlerini içeriğe taşır.
        const string navStartToken = "<DataTemplate x:Key=\"NavItemTemplate\">";
        var navStart = window.IndexOf(navStartToken, StringComparison.Ordinal);
        Assert.True(navStart >= 0, "NavItemTemplate bulunamadı.");
        var navEnd = window.IndexOf("</DataTemplate>", navStart, StringComparison.Ordinal);
        Assert.True(navEnd > navStart, "NavItemTemplate kapanışı bulunamadı.");
        var navTemplate = window[navStart..navEnd];

        Assert.Contains("EffectiveSidebarCollapsed", navTemplate, StringComparison.Ordinal);
        Assert.DoesNotContain("IsSidebarCollapsed", navTemplate, StringComparison.Ordinal);
    }
}
