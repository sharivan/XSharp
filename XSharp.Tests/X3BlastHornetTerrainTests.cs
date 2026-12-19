using System.Runtime.CompilerServices;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Terrain = XSharp.Bosses.X3.BlastHornetTerrain;

namespace XSharp.Tests;

public sealed class X3BlastHornetTerrainTests
{
    [Theory]
    [InlineData("01", 7936, 2048, 2224, CollisionData.DOOR)]
    [InlineData("12", 3840, 1024, 1216, CollisionData.SOLID)]
    public void BothPackagedRoomsStopTheDiveAtTheFirstOccupiedPixel(
        string stage, int left, int top, int floor, CollisionData lowerLeft)
    {
        var map = Arena(stage);
        int center = left + 128, y = floor - 40;
        int minX = left + 16 + 14, maxX = left + 239 - 14;
        Assert.Equal(lowerLeft, map(left + 15, y));
        Assert.Equal(CollisionData.NONE, map(left + 16, y));
        Assert.Equal(CollisionData.NONE, map(left + 239, y));
        Assert.Equal(CollisionData.SOLID, map(left + 240, y));
        Assert.Equal(CollisionData.NONE, map(center, floor - 1));
        Assert.Equal(CollisionData.SOLID, map(center, floor));

        Assert.Null(Terrain.Resolve((minX, y), (-4, 0), false, map));
        Assert.Null(Terrain.Resolve((maxX, y), (4, 0), false, map));
        Assert.Equal(new Vector(minX, y), Terrain.Resolve((minX - 2, y), (-4, 0), false, map));
        Assert.Equal(new Vector(maxX, y), Terrain.Resolve((maxX + 3, y), (4, 0), false, map));
        Assert.Null(Terrain.Resolve((minX - 2, y), (-4, 0), true, map));
        Assert.Null(Terrain.Resolve((center, top + 40), (0, -4), false, map));
        Assert.Equal(new Vector(center, top + 40), Terrain.Resolve((center, top + 39), (0, -4), false, map));
        Assert.Null(Terrain.Resolve((center, top + 39), (0, -4), true, map));
        Assert.Null(Terrain.Resolve((center, floor - 25), (0, 4), false, map));
        Assert.Equal(new Vector(center, floor - 25), Terrain.Resolve((center, floor - 24), (0, 4), false, map));

        // Defeat accelerates by one quarter pixel per dispatch. The last fractional byte survives impact.
        Assert.Null(Terrain.Resolve(new Vector(center, floor - 24.25), (0, 0.25), true, map));
        Assert.Equal(new Vector(center, floor - 24.75),
            Terrain.Resolve(new Vector(center, floor - 23.75), (0, 0.5), true, map));

        // The Gravity Well release moves only Y. A saved flight descriptor has its foot at +12.
        var fall = Terrain.Probe((center, floor - 13), (0, 8), true, false, false, map);
        Assert.False(fall.Any);
        fall = Terrain.Probe((center, floor - 5), (0, 8), true, false, false, map);
        Assert.True(fall.Floor);
        Assert.Equal(new Vector(center, floor - 13), fall.Position);
    }

    [Theory]
    [InlineData(-20)]
    [InlineData(0)]
    [InlineData(20)]
    public void WallCorrectionPrecedesTheOuterFootAndPreservesFractions(int sideY)
    {
        CollisionData Map(int x, int y) =>
            (x == 160 && y == 104 + sideY) || (x == 159 && y == 128)
                ? CollisionData.SOLID : CollisionData.NONE;

        var hit = Terrain.Probe(new Vector(146.25, 104.75), (4, 4), false, false, false, Map);
        Assert.True(hit.Side);
        Assert.True(hit.Floor);
        Assert.False(hit.Ceiling);
        Assert.Equal(new Vector(145.25, 103.75), hit.Position);
    }

    [Fact]
    public void HorizontalProbeNeedsIntegerMotionAndTheFirstFloorContactHasNoLookahead()
    {
        static CollisionData Wall(int x, int y) => x >= 160 ? CollisionData.SOLID : CollisionData.NONE;
        Assert.Null(Terrain.Resolve(new Vector(146.75, 100), (0.5, 0), false,
            (x, y) => y == 100 ? Wall(x, y) : CollisionData.NONE));

        static CollisionData Floor(int x, int y) => y >= 128 ? CollisionData.SOLID : CollisionData.NONE;
        Assert.Null(Terrain.Resolve((100, 103), (0, 4), true, Floor));
        var shortOfFloor = Terrain.Probe((100, 99), (0, 4), false, false, true, Floor);
        Assert.False(shortOfFloor.Any);
        var snapped = Terrain.Probe((100, 100), (0, 4), false, false, true, Floor);
        Assert.True(snapped.Floor);
        Assert.Equal(new Vector(100, 103), snapped.Position);
        var resting = Terrain.Probe((100, 103), (0, 0), false, false, true, Floor);
        Assert.True(resting.Floor);
        Assert.Equal(new Vector(100, 103), resting.Position);
    }

    [Theory]
    [InlineData(false, 120)]
    [InlineData(true, 116)]
    public void RetainedFlightDescriptorMirrorsItsOuterFoot(bool facingRight, int outerX)
    {
        CollisionData Map(int x, int y) => x == outerX && y == 128 ? CollisionData.DOOR : CollisionData.NONE;
        var hit = Terrain.Probe((100, 116), (0, 8), true, facingRight, false, Map);
        Assert.True(hit.Floor);
        Assert.Equal(new Vector(100, 115), hit.Position);
        Assert.False(Terrain.Probe((100, 116), (0, 8), true, !facingRight, false, Map).Any);
    }

    private static Func<int, int, CollisionData> Arena(string stage, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!,
            "..", "XSharp.LevelSandbox", "Assets", "Levels", "X3", stage + ".xlevel"));
        var entries = LevelPackage.Read(stream).Entries;
        var layout = entries["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = entries["scenes/scenes.json"];
        var blocks = entries["blocks/blocks.json"];
        var maps = entries["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return (CollisionData)maps[map].GetProperty("collision").GetByte();
        };
    }
}
