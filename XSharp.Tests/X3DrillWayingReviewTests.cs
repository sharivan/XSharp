using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    public void DrillWayingProbesNativeRecordsWithoutHoldingTheOtherThree(int free)
    {
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots(free);
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        if (free == 3)
        {
            Assert.Empty(engine.Entities.OfType<DrillWayingPart>());
            StepDrillWaying(body);
            Assert.True(body.MarkedToRemove);
            Assert.Equal(3, pool.FreeCount);
            return;
        }
        Assert.Equal(3, pool.FreeCount);
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        Assert.Equal(-96, hub.ControllerPriority);
        Assert.Equal(new Vector(100.25, 95.75), hub.Origin);
        Assert.Equal(new Vector(100, 108), body.Origin);
        Assert.Equal(15, (int) hub.Health);
        body.Kill();
        Assert.True(hub.MarkedToRemove);
        Assert.Equal(4, pool.FreeCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void DrillWayingRequestsBitAndShaftSeparatelyAfterTheHandshake(int free)
    {
        Floor();
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots(4);
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        for (int i = 0; i < 3 - free; i++)
            Assert.True(pool.TryAllocate(2100 + i, out _));
        StepDrillWaying(body);
        Assert.Equal(free + 1, engine.Entities.OfType<DrillWayingPart>().Count());
        Assert.Equal(0, pool.FreeCount);
        CompleteSpawns();
        pool.Release(2100, (0, 0));
        StepDrillWaying(body, 28);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
        Assert.Equal(free + 1, engine.Entities.OfType<DrillWayingPart>().Count());
        if (free > 0)
        {
            var bit = Assert.Single(engine.Entities.OfType<DrillWayingPart>(), p => p.Role == DrillWayingPart.Kind.Bit);
            Assert.Equal(-95 + 3 - free, bit.ControllerPriority);
            Assert.Equal(new Vector(100.25, 67.75), bit.Origin);
            Assert.Equal(new Vector(100.25, 83.75), hub.Origin);
            // Script 03 advances 27 times in 28 updates (one pause).
            Assert.Equal(2, bit.CurrentAnimation.CurrentFrame);
        }
        else
            Assert.Equal(new Vector(100.25, 95.75), hub.Origin);
        if (free == 2)
        {
            var shaft = Assert.Single(engine.Entities.OfType<DrillWayingPart>(), p => p.Role == DrillWayingPart.Kind.Shaft);
            Assert.Equal(-93, shaft.ControllerPriority);
            Assert.Equal(new Vector(100.25, 36.75), shaft.Origin);
            Assert.Equal(CollisionData.SOLID, shaft.CollisionData);
        }
        body.Kill();
        Assert.Equal(2 + free, pool.FreeCount);
    }

    [Fact]
    public void DrillWayingIntegerLinkPreservesEachRecordsIndependentFractions()
    {
        Floor();
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots(4);
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        pool.Release(2000, (0.5, 0.125));
        pool.Release(2001, (0.875, 0.5));
        StepDrillWaying(body);
        var bit = ActivateDrillPart(DrillWayingPart.Kind.Bit);
        var shaft = ActivateDrillPart(DrillWayingPart.Kind.Shaft);
        Assert.Equal(new Vector(100.5, 95.125), bit.Origin);
        Assert.Equal(new Vector(100.875, 36.5), shaft.Origin);
        StepDrillWaying(body, 28);
        Assert.Equal(new Vector(100.5, 67.125), bit.Origin);
        Assert.Equal(new Vector(100.25, 83.75), hub.Origin);
        Assert.Equal(3, pool.FreeCount);
    }

    [Fact]
    public void DrillWayingReturnClampsOnlyTheIntegerCoordinateAndLeavesTheStoredSpeed()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 64), CollisionData.SOLID);
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots(4);
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        StepDrillWaying(body);
        CompleteSpawns();
        StepDrillWaying(body, 33 + 48);
        Assert.Equal(1, pool.FreeCount);
        StepDrillWaying(body);
        Assert.Equal(2, pool.FreeCount);
        Assert.Equal(new Vector(100.25, 79.75), hub.Origin);
        StepDrillWaying(body, 47 + 40);
        Assert.Equal(new Vector(100.25, 94.75), hub.Origin);
        StepDrillWaying(body, 2);
        Assert.Equal(new Vector(100.25, 95.125), hub.Origin);
        Assert.Equal(new Vector(0, 0.375), hub.Velocity);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        body.Kill();
        Assert.Equal(4, pool.FreeCount);
    }

    private static void StepDrillWaying(DrillWaying body, int ticks = 1)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
    }

    private DrillWayingPart ActivateDrillPart(DrillWayingPart.Kind kind)
    {
        var part = Assert.Single(engine.Entities.OfType<DrillWayingPart>(), p => p.Role == kind);
        Assert.True(part.Spawning);
        part.CreateResources();
        part.NotifySpawn();
        part.PostSpawn();
        return part;
    }

    [Theory]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public void DrillWayingProbesFourFreeSlotsButInitiallyAllocatesOnlyTheHub(int occupied, bool fits)
    {
        Prepare(typeof(DrillWaying));
        for (int i = 0; i < occupied; i++)
        {
            EnemyShot slot = engine.Entities.Create<EnemyShot>();
            slot.Spawn();
        }
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        Assert.False(body.UsesGenericController);
        Assert.Equal(fits ? 1 : 0, engine.Entities.OfType<DrillWayingPart>().Count());
        StepDrillWaying(body);
        Assert.Equal(!fits, body.MarkedToRemove);
        Assert.Equal(occupied, engine.Entities.OfType<EnemyShot>().Count());
    }

    private (DrillWaying Body, DrillWayingPart Hub, DrillWayingPart Bit, DrillWayingPart Shaft) StartDrillWaying()
    {
        Prepare(typeof(DrillWaying));
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        Assert.Equal(new Vector(100, 108), body.Origin);
        Assert.Equal(new Vector(100, 95), hub.Origin);
        Assert.Equal(body.Health, hub.Health);
        Assert.Equal(body.ContactDamage, hub.ContactDamage);
        Assert.True(hub.ExcludeFromShieldScan);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        StepDrillWaying(body);
        var bit = ActivateDrillPart(DrillWayingPart.Kind.Bit);
        var shaft = ActivateDrillPart(DrillWayingPart.Kind.Shaft);
        Assert.Equal(hub.Origin, bit.Origin);
        Assert.Equal(hub.Origin - (0, 59), shaft.Origin);
        Assert.Equal(2, bit.CurrentAnimation.CurrentFrame);
        Assert.Equal(32, shaft.CurrentAnimation.CurrentFrame);
        return (body, hub, bit, shaft);
    }

    [Fact]
    public void DrillWayingDrillsPastTheFirstSolidProbeThenVibratesAndRetracts()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 64), CollisionData.SOLID);
        var (body, hub, bit, shaft) = StartDrillWaying();
        StepDrillWaying(body);
        Assert.Equal(3, bit.CurrentAnimation.CurrentFrame);
        Assert.Equal(95, bit.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.Equal(4, bit.CurrentAnimation.CurrentFrame);
        Assert.Equal(93, bit.Origin.Y.Floor());
        StepDrillWaying(body, 20);
        Assert.Equal(81, bit.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.Equal(79, bit.Origin.Y.Floor());
        StepDrillWaying(body, 2);
        Assert.Equal(95, hub.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.Equal(75, bit.Origin.Y.Floor());
        Assert.Equal(91, hub.Origin.Y.Floor());
        StepDrillWaying(body, 7);
        Assert.Equal(61, bit.Origin.Y.Floor());
        Assert.Equal(77, hub.Origin.Y.Floor());
        Assert.Equal(16, shaft.CurrentAnimation.CurrentFrame);
        StepDrillWaying(body, 47);
        Assert.False(bit.MarkedToRemove);
        Assert.Equal(79, hub.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.True(bit.MarkedToRemove);
        StepDrillWaying(body);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(96)), hub.Velocity);
        StepDrillWaying(body, 47);
        Assert.Equal(new Vector(100, 79), hub.Origin);
        StepDrillWaying(body);
        Assert.Equal((FixedSingle) 79 + FixedSingle.FromSubpixels(96), hub.Origin.Y);
        StepDrillWaying(body, 41);
        Assert.Equal(94, hub.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.Equal(new Vector(100, 95), hub.Origin);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        StepDrillWaying(body, 12);
        Assert.Equal(new Vector(100, 95), hub.Origin);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void DrillWayingKeepsMovingAtFourPixelsUntilTheCeilingProbeHits()
    {
        Floor();
        var (body, hub, bit, _) = StartDrillWaying();
        StepDrillWaying(body, 28);
        Assert.Equal(new Vector(100, 67), bit.Origin);
        Assert.Equal(bit.Origin + (0, 16), hub.Origin);
        Assert.Equal(Vector.NULL_VECTOR, hub.Velocity);
    }

    [Fact]
    public void DrillWayingBrokenHubStartsTimedFlickerAndRemovesAllParts()
    {
        var (body, hub, bit, shaft) = StartDrillWaying();
        hub.Break();
        StepDrillWaying(body);
        Assert.True(bit.MarkedToRemove);
        Assert.Equal(0, body.ContactDamage.Floor());
        StepDrillWaying(body);
        Assert.True(body.Visible);
        StepDrillWaying(body);
        Assert.False(body.Visible);
        Assert.False(hub.Visible);
        Assert.False(shaft.Visible);
        StepDrillWaying(body, 93);
        Assert.False(body.MarkedToRemove);
        StepDrillWaying(body);
        Assert.True(body.MarkedToRemove);
        Assert.True(hub.MarkedToRemove);
        Assert.True(shaft.MarkedToRemove);
    }
}
