using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Refleczer AimRefleczer()
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(Refleczer));
        var beam = typeof(RefleczerBeam);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[beam.AssemblyQualifiedName!] =
            new PrecacheAction(beam) { Called = true };
        var trail = typeof(RefleczerTrail);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[trail.AssemblyQualifiedName!] =
            new PrecacheAction(trail) { Called = true };
        Target().Origin = (224, 212);
        var placement = Refleczer.Data.PlacementParameters(4, (156, 100));
        var actor = engine.Entities.Create<Refleczer>(placement).Target;
        actor.Spawn();
        engine.CompleteGameplaySpawns();
        return actor;
    }

    [Fact]
    public void RefleczerTrailsStartOnTheSecondMovingVisitAndStayAtTheLaunchPoint()
    {
        var actor = AimRefleczer();
        AdvanceRefleczer(actor, 50);
        engine.CompleteGameplaySpawns();
        var beam = Assert.Single(engine.Entities.OfType<RefleczerBeam>());
        AdvanceRefleczer(beam, 13);
        Assert.Empty(engine.Entities.OfType<RefleczerTrail>());
        AdvanceRefleczer(beam, 1);
        var trail = Assert.Single(engine.Entities.OfType<RefleczerTrail>());
        Assert.Equal(1, beam.Outstanding);
        engine.CompleteGameplaySpawns();
        var origin = beam.PixelOrigin;
        Assert.Equal(origin, trail.Origin);
        Assert.False(trail.CheckTouchingEntities);
        Assert.Equal(beam.Direction, trail.Direction);
        Assert.Equal(beam.UpsideDown, trail.UpsideDown);
        Assert.Equal(16, trail.CurrentAnimation.CurrentFrame);
        for (int visit = 1; visit <= 9; visit++)
        {
            trail.PreThink(); trail.DoFrame(); trail.PostThink();
            Assert.Equal(origin, trail.Origin);
            Assert.Equal(16 + visit / 3, trail.CurrentAnimation.CurrentFrame);
            Assert.False(trail.MarkedToRemove);
        }
        trail.PreThink(); trail.DoFrame(); trail.PostThink();
        Assert.True(trail.MarkedToRemove);
        Assert.Equal(0, beam.Outstanding);
    }

    [Fact]
    public void RefleczerCannotBypassTheEightHostileProjectileSlots()
    {
        var actor = AimRefleczer();
        IX2ProjectileSlotSource slots = X2EnemyFactories.EnsureDispatcher(engine);
        for (int i = 0; i < 8; i++) Assert.True(slots.ReserveProjectile(new Scriver { Index = 500 + i }, out _));
        AdvanceRefleczer(actor, 50);
        Assert.Empty(engine.Entities.OfType<RefleczerBeam>());
    }

    [Fact]
    public void RefleczerRetriesAfterEffectPressureWithoutConsumingATrail()
    {
        var actor = AimRefleczer();
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(effects.TryAllocate(700 + i, out _));
        AdvanceRefleczer(actor, 50);
        engine.CompleteGameplaySpawns();
        var beam = Assert.Single(engine.Entities.OfType<RefleczerBeam>());
        AdvanceRefleczer(beam, 14);
        Assert.Empty(engine.Entities.OfType<RefleczerTrail>());
        Assert.Equal(0, beam.Outstanding);
        effects.Release(700, (15.5, 16.25));
        AdvanceRefleczer(beam, 1);
        Assert.Empty(engine.Entities.OfType<RefleczerTrail>());
        AdvanceRefleczer(beam, 1);
        var trail = Assert.Single(engine.Entities.OfType<RefleczerTrail>());
        Assert.Equal(beam.PixelOrigin + (0.5, 0.25), trail.Origin);
        Assert.Equal(1, beam.Outstanding);
        Assert.False(effects.HasFree);
    }

    [Fact]
    public void RefleczerCapsPendingTrailsAtSixAndReleasesTheSavedBeamSlotAfterReuse()
    {
        var actor = AimRefleczer();
        AdvanceRefleczer(actor, 50);
        engine.CompleteGameplaySpawns();
        var first = Assert.Single(engine.Entities.OfType<RefleczerBeam>());
        AdvanceRefleczer(first, 26);
        engine.CompleteGameplaySpawns();
        var trails = engine.Entities.OfType<RefleczerTrail>().ToArray();
        Assert.Equal(6, trails.Length);
        Assert.Equal(6, first.Outstanding);
        first.Kill();
        AdvanceRefleczer(actor, 108);
        engine.CompleteGameplaySpawns();
        var next = Assert.Single(engine.Entities.OfType<RefleczerBeam>(), a => a != first);
        Assert.Equal(first.Slot.Address, next.Slot.Address);
        Assert.Equal(6, next.Outstanding);
        AdvanceRefleczer(next, 14);
        Assert.Equal(6, engine.Entities.OfType<RefleczerTrail>().Count());
        var trail = trails[0];
        for (int i = 0; i < 10; i++)
        {
            trail.PreThink();
            trail.DoFrame();
            trail.PostThink();
        }
        Assert.Equal(5, next.Outstanding);
        AdvanceRefleczer(next, 2);
        Assert.Equal(6, next.Outstanding);
    }

    [Fact]
    public void RefleczerAddressCallbackOnlyChangesOneRetainedByteInItsOwnPool()
    {
        var pool = new ContentObjectSlotPool(0x1318, 64, 8, true);
        Assert.True(pool.TryAllocate(1, out var first));
        Assert.True(pool.TryAllocate(2, out _));
        pool.WriteRetainedByte(1, 0x35, 1);
        pool.WriteRetainedByte(2, 0x35, 2);
        pool.Release(1, Vector.NULL_VECTOR);
        pool.DecrementRetainedCounter(first.Address, 0x35);
        Assert.Equal(0, pool.VacantRecord(0)[0x35]);
        Assert.True(pool.TryAllocate(3, out _));
        pool.DecrementRetainedCounter(first.Address, 0x35);
        Assert.Equal(255, pool.ReadRetainedByte(3, 0x35));
        Assert.Equal(2, pool.ReadRetainedByte(2, 0x35));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.DecrementRetainedCounter(0x1317, 0x35));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.DecrementRetainedCounter(0x1319, 0x35));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.DecrementRetainedCounter(0x1518, 0x35));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.DecrementRetainedCounter(0x1318, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.DecrementRetainedCounter(0x1318, 64));
        Assert.Equal(6, pool.FreeCount);
    }
}
