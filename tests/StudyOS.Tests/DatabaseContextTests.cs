using System;
using System.IO;
using StudyOS.App.Data;
using Xunit;

namespace StudyOS.Tests;

public sealed class DatabaseContextTests
{
    [Fact]
    public void ConnectionString_UsesPrivateCacheInsteadOfSharedCache()
    {
        var context = new DatabaseContext(
            Path.Combine(Path.GetTempPath(), "studyos-connection-string-" + Guid.NewGuid().ToString("N") + ".db"));

        var connectionString = context.BuildConnectionString();

        Assert.False(connectionString.Contains("Cache=Shared", StringComparison.OrdinalIgnoreCase));
        Assert.True(connectionString.Contains("Cache=Private", StringComparison.OrdinalIgnoreCase));
    }
}
