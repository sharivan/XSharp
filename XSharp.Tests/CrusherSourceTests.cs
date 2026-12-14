using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class CrusherSourceTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned source.";
        }
    }
    [SourceRomFact]
    public void AllReviewedRoutinesTablesAndAnimationSegmentsMatchThePinnedRom()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var d = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/crusher-source.json")));
        Assert.Equal(d.RootElement.GetProperty("romSha1").GetString(), rom.Sha1);
        foreach (var s in d.RootElement.GetProperty("spans").EnumerateArray())
            Assert.Equal(s.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(rom.Read(
                Convert.ToInt32(s.GetProperty("address").GetString(), 16), s.GetProperty("length").GetInt32()))));
        foreach (var s in Crusher.Data.Art.OriginalAnimation.Segments)
            Assert.Equal(rom.Read(s.Address, s.Bytes.Length), s.Bytes);
        Assert.Equal(0x82859B, rom.Number(0x80F822, 3));
        Assert.Equal(0x82ED9E, rom.Number(0x80F4A8, 3));
        Assert.Equal(0x81F3F0, rom.Number(0x80F4AD, 3));
        Assert.Equal(new byte[] { 30, 32, 3, 4 }, rom.Read(0x86DD21, 4));
        Assert.Equal(AmenhopperDrops.CrusherWeights.ToArray(), rom.Read(0x86BBB7, 8));
        Assert.Equal(new byte[] { 0xA9, 0x26, 0x22, 0xA2, 0x88, 0x80 }, rom.Read(0x828AA7, 6));
        Assert.Equal(new byte[] { 0x5D, 0x86, 0x6A, 0x86, 0x1D, 0x87, 0x7B, 0x86, 0x86, 0x86 }, rom.Read(0x828653, 10));
        Assert.Equal(new byte[] { 0x91, 0x86, 0xB2, 0x86, 0xD5, 0x86 }, rom.Read(0x82868B, 6));
        Assert.True(Crusher.Data.HasNativeAnimation);
        Assert.False(new Crusher().UsesGenericController);
    }
}
