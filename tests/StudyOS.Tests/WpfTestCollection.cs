using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// WPF, process-wide Application ve LayoutState kullandığı için diğer
/// test koleksiyonlarıyla paralel çalıştırılmaz.
/// </summary>
[CollectionDefinition("WPF", DisableParallelization = true)]
public sealed class WpfTestCollection;
