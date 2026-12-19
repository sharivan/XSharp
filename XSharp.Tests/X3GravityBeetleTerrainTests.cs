using System.Runtime.CompilerServices;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Terrain = XSharp.Bosses.X3.GravityBeetleTerrain;

namespace XSharp.Tests;

public sealed class X3GravityBeetleTerrainTests
{
    [Fact]
    public void StageThreeEntryJumpAndDashUseDifferentFloorDistances()
    {
        var map = Arena("03");
        Assert.Equal(CollisionData.DOOR, map(6671, 400));
        Assert.Equal(CollisionData.SOLID, map(6671, 416));
        Assert.Equal(CollisionData.NONE, map(6672, 400));
        Assert.Equal(CollisionData.SOLID, map(6896, 400));
        Assert.Equal(CollisionData.NONE, map(6895, 447));
        Assert.Equal(CollisionData.SOLID, map(6895, 448));

        // Entry only starts probing after camera Y + 152.
        for (int tick = 62; tick <= 66; tick++)
        {
            int y = 224 + 3 * tick;
            var probe = Terrain.ResolveBody((6864, y), (0, 3), false, false, map);
            Assert.Equal(tick == 66, probe.Grounded);
            Assert.Equal(new Vector(6864, tick == 66 ? 423 : y), probe.Position);
        }

        Assert.False(Terrain.ResolveBody((6800, 423), (1, 3), false, true, map).Any);
        var landing = Terrain.ResolveBody(new Vector(6800.25, 424.75), (1, 3), false, true, map);
        Assert.True(landing.Grounded);
        Assert.Equal(new Vector(6800.25, 423.75), landing.Position);
        Assert.False(Terrain.ResolveBody((6800, 423), (4, 0), true, false, map).Any);
        var dash = Terrain.ResolveBody((6876, 423), (4, 0), true, false, map);
        Assert.Equal(1, dash.Flags);
        Assert.True(dash.Wall);
        Assert.Equal(new Vector(6873, 423), dash.Position);
        var door = Terrain.ResolveBody((6693, 400), (-4, 0), true, false, map);
        Assert.Equal(2, door.Flags);
        Assert.Equal(new Vector(6694, 400), door.Position);
    }

    [Fact]
    public void StageThreeCeilingSeparatesTheCarriedPlayerAndTheRisingField()
    {
        var map = Arena("03");
        Assert.Equal(CollisionData.NONE, map(6800, 288));
        Assert.Equal(CollisionData.SOLID, map(6800, 287));
        Vector position = (6800, 423);
        for (int tick = 1; tick <= 23; tick++)
        {
            Vector velocity = (0, -6 + tick / 16.0);
            var hit = Terrain.ResolveCarry(position + velocity, velocity, map);
            Assert.Equal(tick == 23, hit.Ceiling);
            position = hit.Position;
        }
        Assert.Equal(new Vector(6800, 306.25), position);
        Assert.False(Terrain.ResolveField((6800, 301), (0, -2), map).Any);
        var field = Terrain.ResolveField((6800, 299), (0, -2), map);
        Assert.Equal(8, field.Flags);
        Assert.Equal(new Vector(6800, 300), field.Position);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(12)]
    public void OrbCornersKeepBothFlagsAndCorrectTheSideBeforeTheVerticalProbe(int radius)
    {
        static CollisionData Map(int x, int y) =>
            x is < 6672 or >= 6896 || y is < 288 or >= 448 ? CollisionData.SOLID : CollisionData.NONE;
        var topLeft = Terrain.ResolveOrb((6671 + radius, 287 + radius), (-3, -3), radius, Map);
        Assert.Equal(2 | 8, topLeft.Flags);
        Assert.Equal(new Vector(6672 + radius, 288 + radius), topLeft.Position);

        var lowerRight = Terrain.ResolveOrb((6896 - radius, 444 - radius), (3, 3), radius, Map);
        Assert.Equal(1 | 4, lowerRight.Flags);
        Assert.Equal(new Vector(6895 - radius, 447 - radius), lowerRight.Position);
        var resting = Terrain.ResolveOrb(lowerRight.Position, (0, 0), radius, Map);
        Assert.Equal(4, resting.Flags);
        Assert.Equal(lowerRight.Position, resting.Position);
    }

    [Theory]
    [InlineData(false, 16)]
    [InlineData(true, 12)]
    public void SideInsetUsesTerrainHeightAndSkipsSubpixelOnlyMotion(bool dash, int offset)
    {
        CollisionData Map(int x, int y) => x == 160 && y == 100 - offset
            ? CollisionData.DOOR : CollisionData.NONE;
        var hit = Terrain.ResolveBody(new Vector(138.75, 100), (1, 0), dash, false, Map);
        Assert.Equal(1, hit.Flags);
        Assert.Equal(new Vector(137.75, 100), hit.Position);
        Assert.False(Terrain.ResolveBody(new Vector(138.75, 100), (0.5, 0), dash, false, Map).Any);
    }

    [Fact]
    public void OrbUsesTheOriginalRadiusForTheCollidingUpdate()
    {
        static CollisionData Map(int x, int y) => x >= 160 ? CollisionData.SOLID : CollisionData.NONE;
        Assert.False(Terrain.ResolveOrb((155, 100), (3, 0), 4, Map).Any);
        Assert.Equal(new Vector(155, 100), Terrain.ResolveOrb((158, 100), (3, 0), 4, Map).Position);
        Assert.Equal(new Vector(151, 100), Terrain.ResolveOrb((158, 100), (3, 0), 8, Map).Position);
        Assert.Equal(new Vector(147, 100), Terrain.ResolveOrb((158, 100), (3, 0), 12, Map).Position);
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
