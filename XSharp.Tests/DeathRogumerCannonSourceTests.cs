using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class DeathRogumerCannonSourceTests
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
    public void ReviewedStateProjectileAndSharedTablesMatchThePinnedSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var d = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/death-rogumer-cannon-source.json")));
        Assert.Equal(d.RootElement.GetProperty("romSha1").GetString(), rom.Sha1);
        foreach (var s in d.RootElement.GetProperty("spans").EnumerateArray())
            Assert.Equal(s.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(rom.Read(
                Convert.ToInt32(s.GetProperty("address").GetString(), 16), s.GetProperty("length").GetInt32()))));
        foreach (var s in DeathRogumerCannon.Data.Art.OriginalAnimation.Segments)
            Assert.Equal(rom.Read(s.Address, s.Bytes.Length), s.Bytes);
        Assert.Equal(0x83A652, rom.Number(0x80F854, 3));
        Assert.Equal(new byte[] { 0, 0, 16, 14, 0, 0, 0, 8, 5, 0 }, rom.Read(0x86D3E8, 10));
        Assert.True(DeathRogumerCannon.Data.HasNativeAnimation);
        Assert.False(new DeathRogumerCannon().UsesGenericController);
    }
}
