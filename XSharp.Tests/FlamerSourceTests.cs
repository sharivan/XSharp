using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class FlamerSourceTests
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
    public void ReviewedBodyLinksScriptsDamageAndDropTablesMatchThePinnedOriginal()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/flamer-source.json")));
        Assert.Equal(doc.RootElement.GetProperty("romSha1").GetString(), rom.Sha1);
        foreach (var span in doc.RootElement.GetProperty("spans").EnumerateArray())
            Assert.Equal(span.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(rom.Read(
                Convert.ToInt32(span.GetProperty("address").GetString(), 16), span.GetProperty("length").GetInt32()))));
        foreach (var segment in Flamer.Data.Art.OriginalAnimation.Segments)
            Assert.Equal(rom.Read(segment.Address, segment.Bytes.Length), segment.Bytes);
        Assert.Equal(0x86EFD7, 0x86EF37 + rom.Number(0x86EF3D, 2));
        Assert.Equal(AmenhopperRuntime.DamageTable.ToArray(), rom.Read(0x86EFD7, 30));
        Assert.Equal(AmenhopperDrops.FlamerWeights.ToArray(), rom.Read(0x86BB9F, 8));
        Assert.Equal(new byte[] { 3, 0, 12, 11, 0, 0, 5, 5 }, rom.Read(0x86D14E, 8));
        Assert.True(Flamer.Data.HasNativeAnimation);
        Assert.False(new Flamer().UsesGenericController);
    }
}
