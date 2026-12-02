using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeatherSelectionTests
{
    [Theory]
    [InlineData(0, 0, 0, 0, 0, 0)]
    [InlineData(576, 3, 0, 0, 0, 0)]
    [InlineData(577, 6, 2, 2, 2, 2)]
    [InlineData(1312, 6, 2, 2, 2, 2)]
    [InlineData(1313, 9, 8, 8, 8, 8)]
    [InlineData(1984, 9, 8, 8, 8, 8)]
    [InlineData(1985, 12, 0, 0, 0, 0)]
    [InlineData(2848, 12, 0, 0, 0, 0)]
    [InlineData(2849, 15, 0, 2, 8, 8)]
    [InlineData(3840, 15, 0, 2, 8, 8)]
    [InlineData(3841, 18, 8, 8, 8, 8)]
    [InlineData(4160, 18, 8, 8, 8, 8)]
    [InlineData(4161, 21, 2, 2, 8, 8)]
    [InlineData(4992, 21, 2, 2, 8, 8)]
    [InlineData(4993, 24, 0, 0, 0, 0)]
    [InlineData(8192, 24, 0, 0, 0, 0)]
    public void RegionBoundariesRetainThePrecedingBandAndConsumeOneDraw(int x, int region, int a, int b, int c, int d)
    {
        int[] choices = [a, b, c, d];
        for (int low = 0; low < 4; low++)
        {
            int calls = 0;
            Assert.True(X2WeatherSelection.TrySelect(x, 100, () => { calls++; return (ushort) (0xFED0 | low); }, out byte candidate, out byte actualRegion));
            Assert.Equal(1, calls);
            Assert.Equal(region, actualRegion);
            Assert.Equal(choices[low], candidate);
        }
    }

    [Theory]
    [InlineData(1024)]
    [InlineData(2048)]
    public void LowerAreaDisablesTheSelectionWithoutAdvancingRandom(int y)
    {
        Assert.True(X2WeatherSelection.TrySelect(5417, y, () => throw new Exception("Unexpected draw."), out byte candidate, out byte region));
        Assert.Equal(0, candidate);
        Assert.Equal(byte.MaxValue, region);
    }

    [Fact]
    public void TableSentinelReportsUndefinedOutputWithoutInventingAChoiceOrDraw()
    {
        Assert.False(X2WeatherSelection.TrySelect(8193, 100, () => throw new Exception("Unexpected draw."), out _, out _));
    }

    [Fact]
    public void GlobalAndWeatherPhasesMatchTheFirst553OriginalSeedsWithoutReseeding()
    {
        var rng = new RNG(24449);
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-weather-selection.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Take(553).ToArray();
        Assert.Equal(553, rows.Length);
        foreach (var row in rows)
        {
            rng.NextValue(); // Native global update; the selector owns the second draw later in the update.
            Assert.Equal(row[4], rng.Value);
            Assert.True(X2WeatherSelection.TrySelect(row[2], row[3], rng.NextValue, out byte candidate, out byte region));
            Assert.Equal(row[5], rng.Value);
            Assert.Equal(row[6], region);
            Assert.Equal(row[7], candidate);
        }
    }

    [WeatherRomFact]
    public void TablesAndRngCallMatchTheVerifiedOriginalRom()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        void Check(int address, string hex)
        {
            int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
            byte[] expected = Convert.FromHexString(hex);
            Assert.Equal(expected, rom[offset..(offset + expected.Length)]);
        }
        Check(0x07FF24, "E2208C00002242CB082903186D0000A8B938E98D0000");
        Check(0x06E91B, "000000400204200508C00700200B18000F08401014801300002000FFFF00");
        Check(0x06E938, "00000000020202020808080802000202000808080202080800020808");
    }

    private sealed class WeatherRomFactAttribute : FactAttribute
    {
        public WeatherRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to verify the original X2 weather selection instructions.";
        }
    }
}
