using System.Runtime.CompilerServices;
using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BlizzardBuffaloTerrainTests
{
    [Theory]
    [InlineData("02", 6080, 911, 5938, 6349, CollisionData.DOOR)]
    [InlineData("12", 3520, 1183, 3378, 3789, CollisionData.SOLID)]
    public void ChargesCrossTheTwoSceneArenaAndStopOnlyOnTheFirstOverlappingStep(
        string stage, int start, int y, int left, int right, CollisionData leftWall)
    {
        var map = Arena(stage);
        Assert.Equal(leftWall, map(left - 35, y));
        Assert.Equal(CollisionData.NONE, map(left - 34, y));
        Assert.Equal(CollisionData.NONE, map(right + 34, y));
        Assert.Equal(CollisionData.SOLID, map(right + 35, y));
        Assert.Equal(CollisionData.NONE, map(start, y + 32));
        Assert.Equal(CollisionData.SOLID, map(start, y + 33));

        CheckRun(start, -3, 48, left);
        CheckRun(left, 3, 138, right);

        void CheckRun(int origin, int speed, int firstContact, int stop)
        {
            var position = new Vector(origin, y);
            for (int step = 1; step <= firstContact; step++)
            {
                var hit = BlizzardBuffaloTerrain.Resolve(position + (speed, 0), (speed, 0), map);
                Assert.Equal(step == firstContact, hit.SideContact);
                Assert.Equal(new Vector(step == firstContact ? stop : origin + speed * step, y), hit.Position);
                position = hit.Position;
            }
            var away = BlizzardBuffaloTerrain.Resolve(position - (speed, 0), (-speed, 0), map);
            Assert.False(away.SideContact);
            Assert.Equal(position - (speed, 0), away.Position);
        }
    }

    [Theory]
    [InlineData(-4, 0)]
    [InlineData(-4, -24)]
    [InlineData(4, 24)]
    public void StaggerChecksTheMovingSideAndResolvesTheFloorAtCorrectedX(int step, int sideY)
    {
        // Only the specified side sample and the corrected right foot can touch material.
        int proposedX = step < 0 ? 96 : 126;
        int side = step < 0 ? 62 : 160;
        int correctedX = step < 0 ? 98 : 125;
        CollisionData Map(int x, int y)
        {
            if (x == side && y == 92 + sideY) return CollisionData.SOLID;
            if (x == correctedX + 34 && y == 128) return CollisionData.SOLID;
            return CollisionData.NONE;
        }

        var hit = BlizzardBuffaloTerrain.Resolve(new Vector(proposedX + 0.25, 92.75), (step, 0), Map);
        Assert.True(hit.SideContact);
        Assert.Equal(new Vector(correctedX + 0.25, 95.75), hit.Position);
    }

    [Theory]
    [InlineData(91, 91)]
    [InlineData(92, 95)]
    [InlineData(95, 95)]
    [InlineData(96, 95)]
    public void FourPixelLookaheadSnapsOnlyTheIntegerYAndNeverReportsAWall(int y, int expected)
    {
        static CollisionData Map(int x, int py) => py >= 128 ? CollisionData.SOLID : CollisionData.NONE;
        var hit = BlizzardBuffaloTerrain.Resolve(new Vector(100.5, y + 0.25), (-3, 0), Map);
        Assert.False(hit.SideContact);
        Assert.Equal(new Vector(100.5, expected + 0.25), hit.Position);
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
