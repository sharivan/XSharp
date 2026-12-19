using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Posture = XSharp.Bosses.X2.OverdriveOstrichControl.Posture;

namespace XSharp.Tests;

public sealed class X2OverdriveTerrainTests
{
    [Fact]
    public void DesertRunFollowsAllTwelveSlopesAndTheFlatCrest()
    {
        var map = Arena("07");
        // Native integer X, top of the map cell, material, absolute surface Y.
        Check(map, 6184, 960, 1, 972);
        Check(map, 6200, 960, 2, 964);
        Check(map, 6216, 960, 0x3B, 960);
        Check(map, 6280, 944, 5, 958);
        Check(map, 6296, 944, 6, 954);
        Check(map, 6312, 944, 7, 950);
        Check(map, 6328, 944, 8, 946);
        Check(map, 6472, 928, 4, 932);
        Check(map, 6488, 928, 3, 940);
        Check(map, 6984, 960, 12, 962);
        Check(map, 7000, 960, 11, 966);
        Check(map, 7016, 960, 10, 970);
        Check(map, 7032, 960, 9, 974);
    }

    [Fact]
    public void RematchRunFollowsBothFacesOfTheValley()
    {
        var map = Arena("12");
        Check(map, 1544, 1952, 10, 1962);
        Check(map, 1560, 1952, 9, 1966);
        Check(map, 1576, 1968, 12, 1970);
        Check(map, 1592, 1968, 11, 1974);
        Check(map, 1640, 1984, 4, 1988);
        Check(map, 1656, 1984, 3, 1996);
        Check(map, 1704, 2016, 0x3B, 2016);
        Check(map, 1768, 2000, 1, 2012);
        Check(map, 1784, 2000, 2, 2004);
    }

    private static void Check(Func<int, int, CollisionData> map, int x, int tileTop, int material, int surface)
    {
        Assert.Equal((CollisionData)material, map(x, tileTop));
        var rest = new Vector(x + 0.25, surface - 35 + 0.75);
        // At -3 the first probe touches the surface. At rest, heights 14 enter
        // a 39/3A base cell and must resolve the slope one cell above.
        foreach (int dy in new[] { -3, 0 })
        {
            var result = OverdriveTerrain.Resolve(rest + (0, dy), (0, 1), Posture.Running, true, false, map);
            Assert.True(result.Grounded);
            Assert.False(result.Blocked);
            Assert.Equal(rest, result.Position);
        }
    }

    [Theory]
    [InlineData(Posture.Standing, 61)]
    [InlineData(Posture.Airborne, 70)]
    public void HopRetainsShortProbeEvenAfterCrossingRestoresStandingBox(Posture shape, int rest)
    {
        static CollisionData Floor(int x, int y) => y >= 96 ? CollisionData.SOLID : CollisionData.NONE;
        var position = new Vector(100.25, rest + 0.5);
        var falling = OverdriveTerrain.Resolve(position, (0, 1), shape, false, true, Floor);
        Assert.False(falling.Grounded);
        Assert.Equal(position, falling.Position);
        var landed = OverdriveTerrain.Resolve(position + (0, 1), (0, 1), shape, false, true, Floor);
        Assert.True(landed.Grounded);
        Assert.Equal(position, landed.Position);
        var normal = OverdriveTerrain.Resolve(position - (0, 3), (0, 1), shape, false, false, Floor);
        Assert.True(normal.Grounded);
        Assert.Equal(position, normal.Position);
    }

    [Theory]
    [InlineData(false, CollisionData.SOLID, true)]
    [InlineData(true, CollisionData.SOLID, false)]
    [InlineData(false, CollisionData.SLOPE_0_4, false)]
    public void OuterFootFollowsFacingAndIgnoresSlopes(bool right, CollisionData block, bool grounded)
    {
        // X=97 places the right foot at 115 facing left and 109 facing right.
        CollisionData Map(int x, int y) => x >= 112 && y >= 96 ? block : CollisionData.NONE;
        var result = OverdriveTerrain.Resolve((97, 60), (0, 1), Posture.Standing, right, false, Map);
        Assert.Equal(grounded, result.Grounded);
        Assert.Equal(new Vector(97, grounded ? 61 : 60), result.Position);
    }

    [Fact]
    public void RecoilProbesTheLeadingSideAgainstActualMotionBeforeCheckingTheFloor()
    {
        // Facing right while moving left. Only the lower side probe reaches the wall.
        static CollisionData Map(int x, int y) =>
            x < 96 && y is >= 64 and < 80 ? CollisionData.SOLID : CollisionData.NONE;
        var position = new Vector(113.25, 48.75);
        var result = OverdriveTerrain.Resolve(position, (-1, 1), Posture.Standing, true, false, Map);
        Assert.True(result.Blocked);
        Assert.False(result.Grounded);
        Assert.Equal(new Vector(114.25, 48.75), result.Position);
        var still = OverdriveTerrain.Resolve(position, (0, 1), Posture.Standing, true, false, Map);
        Assert.False(still.Blocked);
        Assert.Equal(position, still.Position);
    }

    [Fact]
    public void RisingHeadHitsTheCeilingWithoutLanding()
    {
        static CollisionData Map(int x, int y) => y < 32 ? CollisionData.SOLID : CollisionData.NONE;
        var result = OverdriveTerrain.Resolve((100, 56), (0, -2), Posture.Standing, false, true, Map);
        Assert.False(result.Grounded);
        Assert.Equal(new Vector(100, 58), result.Position);
    }

    // Read the same local level packages used by Sandbox. No graphics or engine singleton.
    private static Func<int, int, CollisionData> Arena(string stage, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!,
            "..", "XSharp.LevelSandbox", "Assets", "Levels", "X2", stage + ".xlevel"));
        var data = LevelPackage.Read(stream).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return (CollisionData)maps[map].GetProperty("collision").GetByte();
        };
    }
}
