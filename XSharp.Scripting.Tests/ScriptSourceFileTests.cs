using System.Text;
using Xunit;

namespace XSharp.Scripting.Tests;

public sealed class ScriptSourceFileTests
{
    [Fact]
    public void ReadsUtf8FilesWithBomWithoutClosingTheOwnersStream()
    {
        const string text = "-- ação\nfunction Value() return 7 end";
        using var source = new MemoryStream([.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text)]);
        Assert.Equal(text, ScriptSourceFile.Read(source, text.Length));
        Assert.True(source.CanRead);
    }

    [Fact]
    public void BoundedReadsRejectOversizedFilesAndInvalidUtf8()
    {
        using var source = new MemoryStream(Encoding.UTF8.GetBytes("abc"));
        Assert.Throws<ScriptException>(() => ScriptSourceFile.Read(source, 2));
        using var invalid = new MemoryStream([0xFF]);
        Assert.Throws<DecoderFallbackException>(() => ScriptSourceFile.Read(invalid, 16));
    }
}
