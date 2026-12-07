using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public sealed class AttachmentStorageTests : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "StudyOS_AttachmentTests_" + Guid.NewGuid().ToString("N"));
    private readonly string _sourceDir = Path.Combine(
        Path.GetTempPath(), "StudyOS_AttachmentSources_" + Guid.NewGuid().ToString("N"));

    public AttachmentStorageTests()
    {
        Directory.CreateDirectory(_root);
        Directory.CreateDirectory(_sourceDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
        if (Directory.Exists(_sourceDir)) Directory.Delete(_sourceDir, recursive: true);
    }

    [Fact]
    public async Task SaveAsync_ValidatesPngAndJpegMagicBytes_AndStoresRelativePath()
    {
        var storage = new AttachmentStorageService(_root);
        var pngSource = WriteSamplePng(Path.Combine(_sourceDir, "soru.png"));
        var jpegSource = WriteSampleJpeg(Path.Combine(_sourceDir, "cozum.jpeg"));

        var pngRel = await storage.SaveAsync(42, pngSource);
        var jpegRel = await storage.SaveAsync(42, jpegSource);

        Assert.StartsWith("42/", pngRel, StringComparison.Ordinal);
        Assert.EndsWith(".png", pngRel, StringComparison.Ordinal);
        Assert.StartsWith("42/", jpegRel, StringComparison.Ordinal);
        Assert.EndsWith(".jpg", jpegRel, StringComparison.Ordinal);
        Assert.True(storage.Exists(pngRel));
        Assert.True(storage.Exists(jpegRel));
        Assert.Equal(
            new[] { jpegRel, pngRel }.OrderBy(x => x, StringComparer.Ordinal).ToArray(),
            storage.ListRelativeFiles().OrderBy(x => x, StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public async Task SaveAsync_RejectsSpoofedExtension_InvalidExtension_AndOversizedFile()
    {
        var storage = new AttachmentStorageService(_root);
        var fakePng = Path.Combine(_sourceDir, "fake.png");
        await File.WriteAllBytesAsync(fakePng, "not a png"u8.ToArray());
        var textFile = Path.Combine(_sourceDir, "notes.txt");
        await File.WriteAllTextAsync(textFile, "hello");
        var emptyPng = Path.Combine(_sourceDir, "empty.png");
        await File.WriteAllBytesAsync(emptyPng, []);

        await Assert.ThrowsAsync<InvalidOperationException>(() => storage.SaveAsync(1, fakePng));
        await Assert.ThrowsAsync<InvalidOperationException>(() => storage.SaveAsync(1, textFile));
        await Assert.ThrowsAsync<InvalidOperationException>(() => storage.SaveAsync(1, emptyPng));

        var huge = Path.Combine(_sourceDir, "huge.png");
        using (var stream = new FileStream(huge, FileMode.Create, FileAccess.Write))
        {
            stream.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
            stream.SetLength(AttachmentStorageService.MaxFileSizeBytes + 1);
        }
        await Assert.ThrowsAsync<InvalidOperationException>(() => storage.SaveAsync(1, huge));
    }

    [Fact]
    public void TryResolveExisting_RejectsPathTraversal_AndHandlesMissingFilesSafely()
    {
        var storage = new AttachmentStorageService(_root);
        var outside = Path.Combine(Path.GetDirectoryName(_root)!, "outside.png");
        File.WriteAllBytes(outside, [0x89, 0x50, 0x4E, 0x47]);
        try
        {
            Assert.Null(storage.TryResolveExisting("../outside.png"));
            Assert.Null(storage.TryResolveExisting("42/missing.png"));
            Assert.False(storage.Exists("42/missing.png"));
        }
        finally
        {
            if (File.Exists(outside)) File.Delete(outside);
        }
    }

    [Fact]
    public async Task DeleteAndDeleteErrorFolder_RemoveFilesWithoutThrowingWhenMissing()
    {
        var storage = new AttachmentStorageService(_root);
        var pngSource = WriteSamplePng(Path.Combine(_sourceDir, "q.png"));
        var rel1 = await storage.SaveAsync(7, pngSource);
        var rel2 = await storage.SaveAsync(7, pngSource);

        storage.Delete(rel1);
        Assert.False(storage.Exists(rel1));
        Assert.True(storage.Exists(rel2));

        storage.DeleteErrorFolder(7);
        Assert.False(storage.Exists(rel2));
        storage.DeleteErrorFolder(999);
    }

    internal static string WriteSamplePng(string path)
    {
        var bitmap = BitmapSource.Create(
            2, 2, 96, 96, PixelFormats.Bgra32, null, new byte[16], 8);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        encoder.Save(stream);
        return path;
    }

    internal static string WriteSampleJpeg(string path)
    {
        var bitmap = BitmapSource.Create(
            2, 2, 96, 96, PixelFormats.Bgra32, null, new byte[16], 8);
        var encoder = new JpegBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        encoder.Save(stream);
        return path;
    }
}
