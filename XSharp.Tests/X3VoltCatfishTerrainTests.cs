using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Shot = XSharp.Bosses.X3.VoltCatfishProjectile;
using Terrain = XSharp.Bosses.X3.VoltCatfishTerrain;

namespace XSharp.Tests;

public sealed class X3VoltCatfishTerrainTests
{
    [Theory]
    [InlineData("05", 3328, 2816, 2992, 62)]
    [InlineData("12", 3072, 1024, 1216, 66)]
    public void DropChecksTheCameraThresholdBeforeProbingTheRoomFloor(
        string stage, int left, int top, int floor, int landingTick)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        int x = left + 208;
        Assert.Equal(CollisionData.NONE, map(x, floor - 1));
        Assert.Equal(CollisionData.SOLID, map(x, floor));
        var body = new VoltCatfishControl();
        var input = new VoltCatfishInput((left, top), left + 64)
        {
            Rematch = stage == "12",
            Terrain = (p, v, airborne) => Terrain.ResolveBody(p, v, airborne, map)
        };
        body.Step(input);
        body.Step(input);
        for (int i = 1; i < landingTick; i++)
            body.Step(input);
        Assert.Equal(VoltCatfishPhase.Drop, body.Phase);
        Assert.Equal(new Vector(x, top - 32 + (landingTick - 1) * 3), body.Origin);
        Assert.Equal(4, body.Animation);
        body.Step(input);
        Assert.Equal(VoltCatfishPhase.Landing, body.Phase);
        Assert.Equal(new Vector(x, floor - 25), body.Origin);
        Assert.Equal(new Vector(0, 3), body.Velocity);
        Assert.Equal(7, body.Animation);
    }

    [Theory]
    [InlineData("05", 3328, 2816, 2992, CollisionData.DOOR)]
    [InlineData("12", 3072, 1024, 1216, CollisionData.SOLID)]
    public void BodyKeepsBothCornerFlagsAndFollowsTheCentralCeilingBlock(
        string stage, int left, int top, int floor, CollisionData entrance)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        Assert.Equal(entrance, map(left + 15, floor - 25));
        Assert.Equal(CollisionData.SOLID, map(left + 240, floor - 25));
        var dash = Terrain.ResolveBody((left + 39, floor - 25), (-3, 0), false, map);
        Assert.Equal(2 | 4, dash.Flags);
        Assert.Equal(new Vector(left + 40, floor - 25), dash.Position);

        var corner = Terrain.ResolveBody(new Vector(left + 216.25, floor - 23.5), (2, 4), true, map);
        Assert.True(corner.Wall);
        Assert.True(corner.Grounded);
        Assert.Equal(1 | 4, corner.Flags);
        Assert.Equal(new Vector(left + 215.25, floor - 24.5), corner.Position);
        Assert.False(Terrain.ResolveBody((left + 128, floor - 25), (0, 2), true, map).Any);

        var center = Terrain.ResolveBody((left + 128, top + 55), (0, -3), true, map);
        Assert.True(center.Ceiling);
        Assert.Equal(new Vector(left + 128, top + 56), center.Position);
        Assert.False(Terrain.ResolveBody((left + 64, top + 55), (0, -3), true, map).Any);
    }

    [Theory]
    [InlineData(Shot.Single)]
    [InlineData(Shot.FirstVolley)]
    [InlineData(Shot.SecondVolley)]
    public void OutgoingShotsUseSixPixelRadiiAndInsetSideSamples(Shot kind)
    {
        var map = X3BossTerrainFixture.Arena("05");
        Assert.False(Terrain.ResolveProjectile((3350, 2960), (-3, 0), kind, map).Any);
        var door = Terrain.ResolveProjectile((3349, 2960), (-3, 0), kind, map);
        Assert.Equal(2, door.Flags);
        Assert.Equal(new Vector(3350, 2960), door.Position);
        var floor = Terrain.ResolveProjectile((3400, 2982), (0, 1), kind, map);
        Assert.Equal(4, floor.Flags);
        Assert.Equal(new Vector(3400, 2985), floor.Position);
        var ceiling = Terrain.ResolveProjectile((3456, 2853), (0, -3), kind, map);
        Assert.Equal(8, ceiling.Flags);
        Assert.Equal(new Vector(3456, 2854), ceiling.Position);

        static CollisionData Point(int x, int y) => x == 160 && y == 98 ? CollisionData.SOLID : CollisionData.NONE;
        Assert.True(Terrain.ResolveProjectile((154, 100), (3, 0), kind, Point).Wall);
        Assert.False(Terrain.ResolveProjectile((154, 101), (3, 0), kind, Point).Any);
    }

    [Theory]
    [InlineData(Shot.Finisher)]
    [InlineData(Shot.Pulse)]
    [InlineData(Shot.ChargePair)]
    public void OtherFormsSkipTerrain(Shot kind)
    {
        Vector p = (100, 80);
        var hit = Terrain.ResolveProjectile(p, (0, 1), kind, (_, _) => throw new InvalidOperationException());
        Assert.Equal(p, hit.Position);
        Assert.False(hit.Any);
    }

    [Fact]
    public void PullHonorsEitherPlayerSideAndWrapsOnlyTheLowPositionByte()
    {
        Assert.False(Terrain.PullBlocked(false, false));
        Assert.True(Terrain.PullBlocked(true, false));
        Assert.True(Terrain.PullBlocked(false, true));
        Assert.True(Terrain.PullBlocked(true, true));

        Vector first = new(3328.25, 2960.75);
        Vector last = new(3583.25, 2960.75);
        Assert.Equal(last, Terrain.ApplyPull(first, -1));
        Assert.Equal(first, Terrain.ApplyPull(last, 1));
        Assert.Equal(first + (1, 0), Terrain.ApplyPull(first, 1));
        Assert.Equal(first, Terrain.ApplyPull(first, 0));
    }
}
