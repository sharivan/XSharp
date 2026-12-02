using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Objects.Common;
using XSharp.Objects.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public class RideArmorSourceTests
{
    [SourceRomFact("XSHARP_TEST_ROM_X1")]
    public void RideArmorSourceSpansAnimationsAndDynamicPlayerTilesMatchThePinnedRom()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/X1/ride-armor-source.json")));
        Assert.Equal(doc.RootElement.GetProperty("RomSha1").GetString(), rom.Sha1);
        foreach (var span in doc.RootElement.GetProperty("Spans").EnumerateArray())
        {
            byte[] data = rom.Read(Convert.ToInt32(span.GetProperty("Address").GetString(), 16), span.GetProperty("Length").GetInt32());
            Assert.Equal(span.GetProperty("Bytes").GetBytesFromBase64(), data);
            Assert.Equal(span.GetProperty("Sha256").GetString(), Convert.ToHexString(SHA256.HashData(data)));
        }
        foreach (var span in doc.RootElement.GetProperty("CombatAndDestructionReview").GetProperty("Spans").EnumerateArray())
        {
            byte[] data = rom.Read(Convert.ToInt32(span.GetProperty("Address").GetString(), 16), span.GetProperty("Length").GetInt32());
            Assert.Equal(span.GetProperty("BytesBase64").GetBytesFromBase64(), data);
            Assert.Equal(span.GetProperty("Sha256").GetString(), Convert.ToHexString(SHA256.HashData(data)));
        }
        foreach (Type type in new[] { typeof(RideArmor), typeof(RideArmor).Assembly.GetType("XSharp.Objects.X1.RideArmorRider")! })
        {
            var metadata = OriginalObjectAnimationData.Load(type);
            Assert.Equal(rom.Sha1, metadata.RomSha1);
            foreach (var segment in metadata.Segments)
                Assert.Equal(rom.Read(segment.Address, segment.Bytes.Length), segment.Bytes);
        }
        foreach (var definition in new[] { XSharp.Enemies.X1.ArmorSoldier.Data, XSharp.Enemies.X1.ArmorSoldierPilot.Data, XSharp.Enemies.X1.ArmorSoldierExplosion.Data })
            foreach (var segment in definition.Art.OriginalAnimation.Segments)
                Assert.Equal(rom.Read(segment.Address, segment.Bytes.Length), segment.Bytes);
        // The head's raw streaming data must not regress to compressed graphics ID 00.
        var tiles = X1DynamicSpriteTiles.ForFrame(rom, 0x85A8A5, 0);
        var decoded = GraphicsDecoder.Tiles4Bpp(rom.Read(0x8CD960, 0x1A0));
        Assert.Equal(decoded[0], tiles[0]);
        Assert.Equal(GraphicsDecoder.Tiles4Bpp(rom.Read(0x8CDB00, 0x1A0))[0], tiles[16]);
        // Rider punch frames 4/5 have no DMA descriptor. They retain frame 3's
        // uploaded hand/head data; rebuilding them from idle disconnects the hand.
        var punchTiles = X1DynamicSpriteTiles.ForFrame(rom, 0x85A8A5, 3);
        foreach (int frame in new[] { 4, 5 })
        {
            var retained = X1DynamicSpriteTiles.ForFrame(rom, 0x85A8A5, frame);
            for (int tile = 0; tile < retained.Length; tile++)
                Assert.Equal(punchTiles[tile], retained[tile]);
        }
        Assert.NotEqual(tiles[0], punchTiles[0]);
    }
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute(string variable)
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variable)))
                Skip = $"Set {variable} to the documented X1 USA ROM to verify source bytes.";
        }
    }
}
