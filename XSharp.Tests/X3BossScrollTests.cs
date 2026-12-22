using System;
using System.IO;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BossScrollTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [SourceFact]
    public void EntryAndCombatReadTheForegroundBeforeUpdatingTheSubmissionFlag()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        // Both contact passes load +$0E and skip a hidden actor before $02:D636 updates it.
        Assert.Equal(0xF00EA5, rom.Number(0x04CB3A, 3));
        Assert.Equal(0xF00EA5, rom.Number(0x04CB82, 3));
        foreach (var (placement, entry, threshold, weapon, player, combat) in new[]
        {
            (0x399CF9, 0x399D35, 0x399E8D, 0x399E03, 0x399E1D, 0x399E6E), // BlastHornet
            (0x03C92F, 0x03C95F, 0x03C989, 0x03CA0D, 0x03CA2E, 0x03CA53), // BlizzardBuffalo
            (0x13F307, 0x13F34B, 0x13F378, 0x13F3F7, 0x13F405, 0x13F47A), // GravityBeetle
            (0x13E556, 0x13E59A, 0x13E5C1, 0x13E64E, 0x13E65A, 0x13E6BC), // ToxicSeahorse
            (0x13EB16, 0x13EB48, 0x13EB6F, 0x13EBF9, 0x13EC0E, 0x13EC73), // VoltCatfish
            (0x03D10C, 0x03D141, 0x03D168, 0x03D1EF, 0x03D20B, 0x03D26B), // CrushCrawfish
            (0x3FE6BE, 0x3FE6EB, 0x3FE71A, 0x3FE7A7, 0x3FE7C2, 0x3FE7E7), // TunnelRhino
            (0x13DD65, 0x13DD98, 0x13DDBF, 0x13DE4D, 0x13DE60, 0x13DEB4), // NeonTiger
        })
        {
            bool buffalo = placement == 0x03C92F;
            Assert.Equal(0x1E5D6D, rom.Number(placement, 3));
            Assert.Equal(buffalo ? 0x1E61AD : 0x1E606D, rom.Number(placement + (buffalo ? -10 : 9), 3));
            Assert.Equal(buffalo ? 0x1E5DAD : 0x1E60AD, rom.Number(threshold, 3));
            Assert.Equal(buffalo ? 192 : placement == 0x399CF9 ? 88 : 152, rom.Number(threshold + 4, 2));
            Assert.Equal(0x04CB74, rom.Number(weapon + 1, 3));
            Assert.Equal(0x04CB31, rom.Number(player + 1, 3));
            Assert.True(weapon < player && player < combat);
            foreach (int submit in new[] { entry, combat })
            {
                Assert.Equal(0x02D636, rom.Number(submit + 1, 3));
                Assert.Equal(0x04B94A, rom.Number(submit + 5, 3));
            }
        }
        Assert.Equal(0x04CB31, rom.Number(0x399E34, 3)); // Hornet's second contact branch
        Assert.Equal(0x1E5DAD, rom.Number(0x13EEE6, 3)); // Catfish aims at the foreground center
    }
}
