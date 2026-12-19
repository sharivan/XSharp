using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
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
