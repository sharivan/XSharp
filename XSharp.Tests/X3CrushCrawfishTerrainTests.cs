using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Shot = XSharp.Bosses.X3.CrushCrawfishProjectile;
using Terrain = XSharp.Bosses.X3.CrushCrawfishTerrain;

namespace XSharp.Tests;

public sealed class X3CrushCrawfishTerrainTests
{
    [Theory]
    [InlineData("06", 6144, 1536, 6176, 1664, true)]
    [InlineData("12", 2816, 1024, 2944, 1152, false)]
    public void EntryFacesFromEventBeforePlacementAndLandsOnMove66(
        string stage, int left, int top, int eventX, int eventY, bool facingRight)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        var body = new CrushCrawfishControl((eventX, eventY));
        int probes = 0;
        var input = new CrushCrawfishInput((left, top), (left + 64, top + 168))
        {
            Gauntlet = stage == "12",
            SelectedForRematch = true,
            PlayerGrounded = true,
            Terrain = (p, v) =>
            {
                probes++;
                return Terrain.ResolveBody(p, v, map);
            }
        };
        body.Advance(input);
        body.Advance(input);
        Assert.Equal(facingRight, body.FacingRight);
        Assert.Equal(new Vector(left + 192, top - 32), body.Origin);
        for (int i = 1; i <= 65; i++)
        {
            body.Advance(input);
            Assert.Equal(2, body.Step);
            Assert.Equal(new Vector(left + 192, top - 32 + 3 * i), body.Origin);
            Assert.Equal(System.Math.Max(0, i - 61), probes);
        }

        body.Advance(input);
        Assert.Equal(5, probes);
        Assert.Equal(4, body.Step);
        Assert.Equal(0, body.Selector);
        Assert.Equal(new Vector(left + 192, top + 167), body.Origin);
        Assert.Equal(new Vector(0, 3), body.Velocity);
        body.Advance(input);
        Assert.Equal(6, body.Step);
        Assert.Equal(4, body.Selector);
    }

    [Theory]
    [InlineData("06", 6144, 1536, 16, CollisionData.DOOR)]
    [InlineData("12", 2816, 1024, 32, CollisionData.SOLID)]
    public void RoomBoundariesCorrectBothAxesWithoutLosingFractions(
        string stage, int left, int top, int ceiling, CollisionData entrance)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        int floor = top + 192;
        Assert.Equal(entrance, map(left + 15, top + 103));
        Assert.Equal(CollisionData.SOLID, map(left + 15, floor - 25));
        Assert.Equal(CollisionData.NONE, map(left + 192, floor - 1));
        Assert.Equal(CollisionData.SOLID, map(left + 192, floor));

        var dash = Terrain.ResolveBody((left + 49, floor - 25), (-3, 0), map);
        Assert.Equal(2 | 4, dash.Flags);
        Assert.Equal(new Vector(left + 50, floor - 25), dash.Position);
        var reverse = Terrain.ResolveBody(new Vector(left + 207.25, floor - 24.5), (5, 0), map);
        Assert.Equal(1 | 4, reverse.Flags);
        Assert.Equal(new Vector(left + 205.25, floor - 24.5), reverse.Position);

        var claw = Terrain.ResolveProjectile((left + 128, top + ceiling + 17), (2, -3), Shot.Claw, map);
        Assert.Equal(8, claw.Flags);
        Assert.Equal(new Vector(left + 128, top + ceiling + 18), claw.Position);
    }

    [Theory]
    [InlineData(Shot.Claw, 22, 18, 15, 4)]
    [InlineData(Shot.Volley, 8, 8, 4, 0)]
    [InlineData(Shot.Contact, 18, 18, 15, 4)]
    public void ProjectileDescriptorsSelectSideSamplesAndFloorLookahead(
        Shot kind, int radiusX, int radiusY, int spread, int lookahead)
    {
        var map = X3BossTerrainFixture.Arena("06");
        int edge = 6160 + radiusX;
        Assert.False(Terrain.ResolveProjectile((edge, 1640), (-4, 0), kind, map).Any);
        var door = Terrain.ResolveProjectile((edge - 1, 1640), (-4, 0), kind, map);
        Assert.Equal(2, door.Flags);
        Assert.Equal(new Vector(edge, 1640), door.Position);

        int y = 1728 - radiusY - lookahead;
        Assert.False(Terrain.ResolveProjectile((6256, y - 1), (0, 1), kind, map).Any);
        var floor = Terrain.ResolveProjectile((6256, y), (0, 1), kind, map);
        Assert.Equal(4, floor.Flags);
        Assert.Equal(new Vector(6256, 1727 - radiusY), floor.Position);

        static CollisionData Point(int x, int y) => x == 160 && y == 96 ? CollisionData.SOLID : CollisionData.NONE;
        Assert.True(Terrain.ResolveProjectile((160 - radiusX, 96 + spread), (4, 0), kind, Point).Wall);
        Assert.False(Terrain.ResolveProjectile((160 - radiusX, 97 + spread), (4, 0), kind, Point).Any);
    }
}
