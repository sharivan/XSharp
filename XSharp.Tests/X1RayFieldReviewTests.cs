using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private RayField SpawnReviewedRayField(int variant)
    {
        Prepare(typeof(RayField));
        var beamType = typeof(RayField).Assembly.GetType("XSharp.Enemies.X1.RayFieldBeam")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[beamType.AssemblyQualifiedName!] =
            new PrecacheAction(beamType) { Called = true };
        RayField field = engine.Entities.Create<RayField>();
        field.Origin = new Vector(100, 100);
        field.Subtype = (ushort) variant;
        field.Spawn();
        field.CreateResources();
        field.NotifySpawn();
        field.PostSpawn();
        return field;
    }

    private static void TickRayFieldActor(ContentEnemy actor, int ticks)
    {
        for (int i = 0; i < ticks; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    private ContentEnemy StartRayFieldBeam(RayField field)
    {
        TickRayFieldActor(field, 33);
        var beam = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != field);
        Assert.Equal("RayFieldBeam", beam.GetType().Name);
        beam.NotifySpawn();
        beam.PostSpawn();
        Assert.Equal(field.Origin, beam.Origin);
        Assert.Equal(0, (int) beam.ContactDamage);
        return beam;
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(16, 20)]
    public void RayFieldStartsChargeAndCooldownCountersAfterTheTransition(int variant, int delay)
    {
        var field = SpawnReviewedRayField(variant);
        TickRayFieldActor(field, delay + 31);
        Assert.Single(engine.Entities.OfType<ContentEnemy>());
        TickRayFieldActor(field, 1);
        var first = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != field);
        Assert.Equal(6, field.CurrentAnimation.CurrentFrame);
        Assert.Equal(Vector.NULL_VECTOR, field.Velocity);

        // Both transition jumps land on RTS, before the next counter decrement.
        TickRayFieldActor(field, 50 + delay + 31);
        Assert.DoesNotContain(engine.Entities.OfType<ContentEnemy>(), e => e != field && e != first);
        TickRayFieldActor(field, 1);
        Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != field && e != first);
    }

    [Theory]
    [InlineData(0, 0, 30, true)]
    [InlineData(0, 30, 0, false)]
    [InlineData(2, 30, 0, true)]
    [InlineData(4, 30, 30, false)]
    [InlineData(4, 30, 0, true)]
    [InlineData(6, 30, 0, false)]
    [InlineData(6, 0, 30, true)]
    public void RayFieldFirstActiveUpdateChecksOnlyTheNativeStrips(int variant, int dx, int dy, bool trips)
    {
        var field = SpawnReviewedRayField(variant);
        var beam = StartRayFieldBeam(field);
        if (variant == 6)
            Assert.Equal(6, (int) beam.Hitbox.Width);
        var player = Target();
        player.Origin = beam.Origin;
        TickRayFieldActor(beam, 8);
        Assert.False(beam.MarkedToRemove);
        player.Origin = beam.Origin + (dx, dy);
        TickRayFieldActor(beam, 1);
        Assert.Equal(trips, beam.MarkedToRemove);
    }

    [Theory]
    [InlineData(48, true)]
    [InlineData(49, false)]
    public void RayFieldTripsOnLastProbeButExpiresBeforeProbingAgain(int previousProbes, bool trips)
    {
        var field = SpawnReviewedRayField(0);
        var beam = StartRayFieldBeam(field);
        var player = Target();
        player.Origin = beam.Origin + (100, 0);
        TickRayFieldActor(beam, 8 + previousProbes);
        Assert.False(beam.MarkedToRemove);
        player.Origin = beam.Origin;
        TickRayFieldActor(beam, 1);
        Assert.True(beam.MarkedToRemove);

        // Only a trip resets the parent and starts its one-shot 60-tick charge.
        TickRayFieldActor(field, 60);
        Assert.DoesNotContain(engine.Entities.OfType<ContentEnemy>(), e => e != field && e != beam);
        TickRayFieldActor(field, 1);
        Assert.Equal(trips, engine.Entities.OfType<ContentEnemy>().Any(e => e != field && e != beam));
    }
}
