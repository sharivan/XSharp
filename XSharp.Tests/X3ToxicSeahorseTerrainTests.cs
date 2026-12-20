using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Terrain = XSharp.Bosses.X3.ToxicSeahorseTerrain;

namespace XSharp.Tests;

public sealed class X3ToxicSeahorseTerrainTests
{
    [Theory]
    [InlineData("04", 6144)]
    [InlineData("12", 2816)]
    public void EntranceProbesAheadButJumpAndAirborneStaggerMustReachTheFloor(string stage, int page)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        int x = page + 200;
        Assert.Equal(CollisionData.NONE, map(x, 1215));
        Assert.Equal(CollisionData.SOLID, map(x, 1216));
        // $13:E5BB uses +3 from camera Y minus 32. First probe is below camera Y plus 152.
        for (int tick = 62; tick <= 65; tick++)
        {
            int y = 992 + 3 * tick;
            var hit = Terrain.ResolveBody((x, y), (0, 3), false, map);
            Assert.Equal(tick == 65 ? 4 : 0, hit.Flags);
            Assert.Equal(new Vector(x, tick == 65 ? 1190 : y), hit.Position);
        }
        var before = Terrain.ResolveBody((x, 1190.75), (0, 2), true, map);
        Assert.Equal(new Terrain.Contact((x, 1190.75)), before);
        var landed = Terrain.ResolveBody((x, 1191.75), (0, 1), true, map);
        Assert.Equal(new Terrain.Contact((x, 1190.75), 4), landed);
    }

    [Theory]
    [InlineData("04", 6144)]
    [InlineData("12", 2816)]
    public void BodyCorrectsBothAxesWithoutLosingFractionsInEitherRoom(string stage, int page)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        // Floor and left wall (a door on stage 04). The actor handles the floor flag first.
        var left = Terrain.ResolveBody((page + 45.25, 1192.75), (-1, 3), true, map);
        Assert.Equal(new Terrain.Contact((page + 46.25, 1190.75), 2 | 4), left);
        var right = Terrain.ResolveBody((page + 210.5, 1084.25), (1, -2), true, map);
        Assert.Equal(new Terrain.Contact((page + 209.5, 1085.25), 1 | 8), right);
        var clear = Terrain.ResolveBody((page + 209.5, 1085.25), (0, -1), true, map);
        Assert.Equal(new Terrain.Contact(right.Position), clear);
    }

    [Fact]
    public void MovingSideUsesTheOffsetCenterAndBothInsetsBeforeTheCorrectedFloorPass()
    {
        var samples = new List<(int X, int Y)>();
        CollisionData Map(int x, int y)
        {
            samples.Add((x, y));
            return (x, y) == (160, 121) ? CollisionData.SOLID : CollisionData.NONE;
        }

        var hit = Terrain.ResolveBody((130.75, 100), (1, 1), true, Map);
        Assert.Equal(new Terrain.Contact((129.75, 100), 1), hit);
        Assert.Equal(new[] { (160, 98), (160, 75), (160, 121), (129, 125), (99, 125), (159, 125) }, samples);
        samples.Clear();
        hit = Terrain.ResolveBody((130.75, 100), (0.5, 1), true, Map);
        Assert.Equal(new Terrain.Contact((130.75, 100)), hit);
        Assert.Equal(new[] { (130, 125), (100, 125), (160, 125) }, samples);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to verify terrain probe descriptors.";
        }
    }

    [SourceFact]
    public void OriginalBodyUsesTheOffsetDescriptorAndSharedTerrainDispatcher()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        int terrain = (0x060000 | rom.Number(0x13E571, 2)) + 5;
        Assert.Equal(0x06ECE5, terrain);
        Assert.Equal(new[] { 0, 0xFE, 30, 27, 4 }, Enumerable.Range(0, 5).Select(i => rom.Number(terrain + i)));
        Assert.Equal(0x04C0F7, rom.Number(0x13E5CE, 3));
        Assert.Equal(0x04C0F7, rom.Number(0x13E719, 3));
        Assert.Equal(0x04C0F7, rom.Number(0x13E97C, 3));
        Assert.Equal(0xC1E5, rom.Number(0x04C10F, 2));
        Assert.Equal(0xC126, rom.Number(0x04C112, 2));
    }
}
