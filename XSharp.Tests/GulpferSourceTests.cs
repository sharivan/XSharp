using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using XSharp.Gameplay.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class GulpferSourceTests
{
    [SourceRomFact]
    public void RuntimeBodyBubbleProgramsAndLogicalJumpMappingMatchThePinnedSource()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        foreach(var animation in new[]{NativeAnimationExtractor.Extract(rom,0x2A,8),NativeAnimationExtractor.Extract(rom,0x2B,2)})
            foreach(var segment in animation.Segments)
                for(int i=0;i<segment.Bytes.Length;i++)Assert.Equal(segment.Bytes[i],X1GulpferData.Read(segment.Address+i,true));
        Assert.Equal(new byte[]{0xA5,0x3B,0x89,0x80},rom.Read(0x818339,4));
        Assert.Equal(new byte[]{0xAF,0xC1,0xFF,0x7E},rom.Read(0x80E5F7,4));
        var shape=rom.Read(0x86CB2E,24);
        for(int i=0;i<shape.Length;i++)Assert.Equal(shape[i],X1GulpferData.Read(0x86CB2E+i,true));
    }
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned source.";
        }
    }
    [SourceRomFact]
    public void PreparedCaptureScriptsAndDataMatchThePinnedSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/gulpfer-source.json")));
        Assert.Equal(source.RootElement.GetProperty("romSha1").GetString(), rom.Sha1);
        foreach (var span in source.RootElement.GetProperty("spans").EnumerateArray())
            Assert.Equal(span.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(rom.Read(
                Convert.ToInt32(span.GetProperty("address").GetString(), 16), span.GetProperty("length").GetInt32()))));
        foreach (var segment in Gulpfer.Data.Art.OriginalAnimation.Segments)
            Assert.Equal(rom.Read(segment.Address, segment.Bytes.Length), segment.Bytes);
        var expected = NativeAnimationExtractor.Extract(rom, 0x2A, 8);
        Assert.Equal(expected.Table, Gulpfer.Data.Art.OriginalAnimation.Table);
        foreach (var segment in expected.Segments)
            for (int i = 0; i < segment.Bytes.Length; i++)
                Assert.Equal(segment.Bytes[i], Gulpfer.Data.Art.OriginalAnimation.Read(segment.Address + i, true));
        Assert.Equal(30, Gulpfer.Data.Art.Frames.Length);
        foreach (var frame in SpriteExtractor.Frames(rom, 42).Frames.Take(2))
            Assert.Equal(frame.Parts.SelectMany(p => new[] { p.X, p.Y, p.Size }),
                Gulpfer.Data.Art.X1Pieces[frame.Index]);
        Assert.Equal(new byte[] { 0xA9, 0x23, 0x22, 0xA2, 0x88, 0x80 }, rom.Read(0x82A374, 6));
        Assert.Equal(new byte[] { 0xA9, 0x23, 0x22, 0xA2, 0x88, 0x80 }, rom.Read(0x82A6FF, 6));
    }
}
