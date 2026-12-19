using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Body = XSharp.Bosses.X3.BlastHornetControl;

namespace XSharp.Tests;

public sealed class X3BlastHornetProjectileHostTests
{
    [Fact]
    public void SeveralRetirementsInOnePassAreConsumedOnceAcrossASave()
    {
        var group = new BlastHornetProjectiles();
        group.ObserveTracker(expired: false, locked: true);
        group.ReturnBee(1);
        group.ReturnBee(1);
        Assert.False(group.BeesReturned);
        var loaded = BossSnapshot.Restore(group);
        loaded.ReturnBee(1);
        Assert.True(loaded.BeesReturned);
        Assert.False(loaded.TrackerExpired);
        var input = new Body.Input((7936, 2048), (8048, 2192), LogicCounter: 7, Damage: 2);
        var first = loaded.Prepare(input, 3);
        Assert.Equal(input with { ReturnedBees = 3, FreeShots = 3, TrackerFinished = true }, first);
        Assert.Equal(0, loaded.Prepare(input, 2).ReturnedBees);
        loaded.ObserveTracker(expired: true, locked: false);
        Assert.True(loaded.TrackerLocked && loaded.TrackerExpired);
    }

    [Fact]
    public void ZeroCountTrackerStillStartsANewSwarmWithoutAnInventedTimeout()
    {
        var group = new BlastHornetProjectiles();
        group.ObserveTracker(true, true);
        group.ReturnBee(3);
        group.Launch(null!, new Body.ShotBatch(Body.ShotKind.Tracker, (10, 20), 1, 0, 0));
        var first = group.Prepare(default, 0);
        Assert.False(group.BeesReturned || group.TrackerLocked || group.TrackerExpired);
        Assert.False(first.TrackerFinished || first.VolleyActive);
        Assert.Equal((0, 0), (first.FreeShots, first.ReturnedBees));
        Assert.Equal(8, group.Prepare(default, 8).FreeShots);
    }

    [Fact]
    public void SwarmCoversTheWindupAndWaitButExcludesTheNextDelay()
    {
        Assert.False(BlastHornetProjectiles.SwarmActive(Body.Phase.TrackerDelay));
        Assert.True(BlastHornetProjectiles.SwarmActive(Body.Phase.TrackerWindup));
        Assert.True(BlastHornetProjectiles.SwarmActive(Body.Phase.Dispatch));
        Assert.True(BlastHornetProjectiles.SwarmActive(Body.Phase.WaitForBees));
        Assert.False(BlastHornetProjectiles.SwarmActive(Body.Phase.Defeat));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(-2, true)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public void OnlyTheThreeLeadingEdgeProbesAttachToASide(int offset, bool expected)
    {
        CollisionData Map(int x, int y) => x >= 32 && y == 40 + offset
            ? CollisionData.DOOR : CollisionData.NONE;
        var hit = BlastHornetProjectile.ResolveVolleyTerrain((27.75, 40.5), (2, 0), Map);
        Assert.Equal(expected, hit.Contact);
        Assert.Equal(new Vector(expected ? 25.75 : 27.75, 40.5), hit.Position);
    }

    [Fact]
    public void CeilingAndFloorContactsPreserveTheFractionAndUseTheCorrectedX()
    {
        static CollisionData Ceiling(int x, int y) => y < 0 ? CollisionData.SOLID : CollisionData.NONE;
        var head = BlastHornetProjectile.ResolveVolleyTerrain((20.25, 5.5), (0, -0.25), Ceiling);
        Assert.True(head.Contact);
        Assert.Equal(new Vector(20.25, 6.5), head.Position);

        static CollisionData Corner(int x, int y) => x >= 32 || x == 25 && y >= 32
            ? CollisionData.SOLID : CollisionData.NONE;
        var both = BlastHornetProjectile.ResolveVolleyTerrain((27.75, 26.5), (2, 1), Corner);
        Assert.True(both.Contact);
        Assert.Equal(new Vector(25.75, 25.5), both.Position);
    }
}
