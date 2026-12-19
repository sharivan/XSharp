using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BlizzardProjectileTerrainTests
{
    [Fact]
    public void CornerCorrectsLeadingEdgeBeforeTestingTheFloor()
    {
        static CollisionData Material(int x, int y) => x >= 32 || x == 23 && y >= 32
            ? CollisionData.SOLID : CollisionData.NONE;

        var contact = BlizzardProjectile.ResolveIceTerrain((25.5, 24.75), (3, 1), Material);
        Assert.Equal(new Vector(23.5, 23.75), contact.Position);
        Assert.True(contact.Floor && contact.RightWall);
        Assert.False(contact.LeftWall);
    }

    [Fact]
    public void CeilingCorrectsTheIntegerWordWithoutEmbedding()
    {
        static CollisionData Material(int x, int y) => y < 0 ? CollisionData.SOLID : CollisionData.NONE;

        var contact = BlizzardProjectile.ResolveIceTerrain((72.5, 7.25), (0, -0.125), Material);
        Assert.Equal(new Vector(72.5, 8.25), contact.Position);
        Assert.False(contact.Floor || contact.LeftWall || contact.RightWall);
    }

    [Fact]
    public void FractionalLateralMotionWaitsForAnIntegerCrossing()
    {
        static CollisionData Material(int x, int y) => x < 0 ? CollisionData.DOOR : CollisionData.NONE;

        var idle = BlizzardProjectile.ResolveIceTerrain((7.5, 40), (-0.125, 0), Material);
        Assert.False(idle.LeftWall);
        var moving = BlizzardProjectile.ResolveIceTerrain((7.5, 40), (-0.5, 0), Material);
        Assert.Equal(new Vector(8.5, 40), moving.Position);
        Assert.True(moving.LeftWall);
        Assert.False(moving.RightWall || moving.Floor);
    }
}
