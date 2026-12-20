using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.WheelGatorArenaTerrain;

namespace XSharp.Tests;

public sealed class X2WheelGatorArenaTests
{
    [Fact]
    public void WaveSupportsOnlyBelowUnsignedBoundaryAndTracksBothPixelsOfEverySample()
    {
        var arena = new WheelGatorControl.Arena();
        arena.Advance();
        Assert.False(Supports(0, 1280 + 188));
        Assert.True(Supports(0, 1280 + 189));
        Assert.False(Supports(0, 1280 + 236));
        for (int tick = 0; tick < 610; tick++)
        {
            arena.Advance(tick == 0);
            for (int x = 3840; x < 4096; x += 2)
            {
                byte sample = arena.Sample(x);
                Assert.Equal(sample, arena.Sample(x + 1));
                int surface = 1280 + Surface(sample);
                Assert.False(Supports(sample, surface - 20));
                Assert.True(Supports(sample, surface - 19));
                Assert.Equal(surface - 16, arena.AdjustPlayerY(x, surface - 19, false));
                Assert.Equal(surface - 19, arena.AdjustPlayerY(x, surface - 19, true));
            }
        }
    }

    [Fact]
    public void DrillNeverWritesOutsideItsSideOrOverAnExistingSpike()
    {
        Assert.Equal(-1, WallReplacement(8, 240, 15, true, CollisionData.SOLID));
        Assert.Equal(-1, WallReplacement(8, 240, 192, true, CollisionData.SOLID));
        Assert.Equal(-1, WallReplacement(8, 16, 96, false, CollisionData.SOLID));
        Assert.Equal(-1, WallReplacement(8, 239, 96, true, CollisionData.SOLID));
        Assert.Equal(-1, WallReplacement(8, 240, 96, false, CollisionData.SOLID));
        Assert.Equal(-1, WallReplacement(8, 0, 96, false, CollisionData.NON_LETHAL_SPIKE));
        Assert.Equal(-1, WallReplacement(8, 0, 96, false, CollisionData.NONE));
        Assert.Equal(-1, WallReplacement(7, 0, 96, false, CollisionData.SOLID));
        Assert.Equal(0x35, WallReplacement(8, 15, 96, false, CollisionData.DOOR));
        Assert.Equal(0x30, WallReplacement(8, 255, 191, true, CollisionData.SOLID));
    }

    [Theory]
    [InlineData(8, 142, 3968)]
    [InlineData(12, 20, 896)]
    public void ArenaPairAndEveryDrillReplacementExistInPackage(int stage, int eventIndex, int centerX)
    {
        var data = ReadPackage(stage).Entries;
        var events = data["events/native.json"];
        for (int slot = 0; slot < 2; slot++)
        {
            var placement = events[eventIndex + slot];
            Assert.Equal(slot == 0 ? 0x45 : 0x3C, placement.GetProperty("id").GetInt32());
            Assert.Equal(centerX, placement.GetProperty("x").GetInt32());
            Assert.Equal(1384, placement.GetProperty("y").GetInt32());
        }
        int scene = data["layouts/layouts.json"][0].GetProperty("scenes")[5][centerX / 256].GetInt32();
        var blocks = data["scenes/scenes.json"][scene].GetProperty("blocks");
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        for (int row = 1; row <= 11; row++)
            foreach (int col in new[] { 0, 15 })
            {
                int block = blocks[row / 2][col / 2].GetInt32();
                int map = data["blocks/blocks.json"][block].GetProperty("maps")[row % 2][col % 2].GetInt32();
                var material = (CollisionData)maps[map].GetProperty("collision").GetInt32();
                int id = WallReplacement(stage, col * 16, row * 16, col == 15, material);
                Assert.InRange(id, 0, maps.GetArrayLength() - 1);
                var expected = stage == 8 && col == 0 && row is 4 or 5
                    ? CollisionData.SOLID : CollisionData.NON_LETHAL_SPIKE;
                Assert.Equal(expected, (CollisionData)maps[id].GetProperty("collision").GetInt32());
            }
    }

    private static LevelPackage ReadPackage(int stage, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!, "..",
            "XSharp.LevelSandbox", "Assets", "Levels", "X2", $"{stage:D2}.xlevel"));
        return LevelPackage.Read(stream);
    }

    [SourceFact]
    public void BothWallTablesMatchReviewedUsaImage()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        int address = 0x06D3EC;
        foreach (int stage in new[] { 8, 12 })
            for (int row = 1; row <= 11; row++)
                foreach (int side in new[] { 0, 1 })
                {
                    Assert.Equal(rom.Number(address, 2),
                        WallReplacement(stage, side * 240, row * 16, side != 0, CollisionData.SOLID));
                    address += 2;
                }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 image.";
        }
    }
}
