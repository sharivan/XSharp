using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Move = XSharp.Bosses.X2.AgileFlyerAction;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private AgileFlyer PrepareAgileVolley(byte row = 0)
    {
        var boss = SelectAgileAction(0xAA);
        Assert.Equal((Move.Volley, 0), (boss.Control.Action, boss.Control.Step));
        TickAgile(boss, 3);
        Assert.Equal(0, boss.Control.Handshake);
        TickAgile(boss);
        Assert.Equal(1, boss.Control.Handshake);
        Assert.Equal(0xDD8, boss.Satellite!.NativeSlot);
        Assert.Equal(AgileSatellitePhase.Waiting, boss.Satellite.Phase);
        Assert.False(boss.Satellite.Visible);
        NextAgileDraw(row);
        return boss;
    }

    [Theory]
    [InlineData(0, 3024, 3168, 4, 3104, 20)]
    [InlineData(1, 3032, 3184, 4, 3120, 22)]
    [InlineData(2, 3040, 3200, 4, 3120, 20)]
    [InlineData(3, 3048, 3216, 4, 3136, 22)]
    [InlineData(4, 3384, 3168, -4, 3296, 22)]
    [InlineData(5, 3376, 3184, -4, 3280, 24)]
    [InlineData(6, 3368, 3200, -4, 3280, 22)]
    [InlineData(7, 3360, 3216, -4, 3264, 24)]
    public void AgileFlyerPublishesOnlyAtExactXBeforeTheSatelliteVisit(
        byte row, int x, int y, int vx, int end, int visits)
    {
        var boss = PrepareAgileVolley(row);
        TickAgile(boss);
        var shots = engine.Entities.OfType<AgileFlyerShot>().OrderBy(s => s.NativeSlot).ToArray();
        Assert.Equal(6, shots.Length);
        Assert.Equal(AgileFlyerControl.VolleyRoutes(row).ToArray(), shots.Select(s => s.Route));
        var publisher = Assert.Single(shots.Where(s => s.Route >= 128));
        Assert.Same(shots[5], publisher);
        Assert.Equal(128 + row, publisher.Route);
        Assert.Equal(0x1458, publisher.NativeSlot);
        TickAgile(boss);
        Assert.Equal(new Vector(x, y), publisher.Origin);
        Assert.Equal(new Vector(vx, 0), publisher.Velocity);
        TickAgile(boss, visits - 1);
        Assert.Equal(1, boss.Control.Handshake);
        Assert.True(publisher.Visible);
        Assert.Equal(15, publisher.Pose);
        TickAgile(boss);
        Assert.Equal(0, boss.Control.Handshake);
        Assert.Equal((end, y, vx), (boss.Control.PublishedX, boss.Control.PublishedY, boss.Control.PublishedSpeed));
        var satellite = boss.Satellite!;
        Assert.Equal(AgileSatellitePhase.Flying, satellite.Phase);
        Assert.Equal(new Vector(end + 2 * vx, y), satellite.Origin);
        Assert.True(publisher.Alive && !publisher.MarkedToRemove);
        TickAgile(boss);
        Assert.True(publisher.MarkedToRemove || !publisher.Alive);
        Assert.True(satellite.Visible);
        Assert.Equal(0, satellite.ScaleFrame);
        for (int i = 0; i < 150 && boss.Control.Action == Move.Volley; i++) TickAgile(boss);
        Assert.Equal((-1, Move.Drift), (boss.Control.Handshake, boss.Control.Action));
    }

    [Fact]
    public void AgileFlyerSatelliteChangesScaleEveryThirdVisitThenOpensItsOwnReceiver()
    {
        var boss = PrepareAgileVolley();
        TickAgile(boss, 22);
        var task = boss.Satellite!;
        Assert.Equal(new Vector(3112, 3168), task.Origin);
        TickAgile(boss, 23);
        Assert.Equal((7, 0), (task.ScaleFrame, task.FlightStep));
        TickAgile(boss);
        Assert.Equal((8, 2, 3189), (task.ScaleFrame, task.FlightStep, task.Origin.X.Floor()));
        TickAgile(boss, 3);
        Assert.Equal((8, 4), (task.ScaleFrame, task.FlightStep));
        Assert.True(boss.CameraShakeActive);
        TickAgile(boss, 9);
        Assert.Equal((11, 6), (task.ScaleFrame, task.FlightStep));
        new AgileAttack(0) { Alive = true }.Hurt(task, 99);
        Assert.Equal(1, task.Health.Floor());
        new AgileAttack(1) { Alive = true }.Hurt(task, 1);
        TickAgile(boss);
        Assert.Equal((45, AgileSatellitePhase.Breaking), (task.BurstTimer, task.Phase));
        Assert.Equal(32, boss.Health.Floor());
        TickAgile(boss);
        Assert.Single(engine.Entities.OfType<AgileFlyerBurst>());
        TickAgile(boss, 44);
        Assert.Equal((0, AgileSatellitePhase.Release), (task.BurstTimer, task.Phase));
        Assert.Equal(0, boss.Control.Handshake);
        TickAgile(boss);
        Assert.Equal(-1, boss.Control.Handshake);
        Assert.True(task.MarkedToRemove || !task.Alive);
    }

    [Fact]
    public void AgileFlyerFullProjectilePoolNeverPromotesAnUnmarkedPublisher()
    {
        var boss = PrepareAgileVolley();
        var shots = SnesObjectPoolController.GetOrCreate(engine, 0x1318, 64, 8).Pool;
        for (int i = 0; i < 3; i++) Assert.True(shots.TryAllocate(7000 + i, out _));
        TickAgile(boss);
        Assert.Equal(5, engine.Entities.OfType<AgileFlyerShot>().Count());
        Assert.All(engine.Entities.OfType<AgileFlyerShot>(), s => Assert.True(s.Route < 128));
        TickAgile(boss, 130);
        Assert.Equal(5, shots.FreeCount);
        Assert.Equal((1, Move.Volley, 4), (boss.Control.Handshake, boss.Control.Action, boss.Control.Step));
        Assert.Equal(AgileSatellitePhase.Waiting, boss.Satellite!.Phase);
        boss.Kill();
        Assert.True(boss.Satellite.MarkedToRemove || !boss.Satellite.Alive);
    }

    [Fact]
    public void AgileFlyerFullActorPoolCancelsTheVolleyBeforeAnyProjectileAllocation()
    {
        var boss = SelectAgileAction(0xAA);
        var actors = SnesObjectPoolController.GetOrCreate(engine, 0xD18, 64, 15).Pool;
        for (int i = 0; i < 12; i++) Assert.True(actors.TryAllocate(6100 + i, out _));
        TickAgile(boss);
        Assert.Equal(Move.Drift, boss.Control.Action);
        Assert.Null(boss.Satellite);
        Assert.Empty(engine.Entities.OfType<AgileFlyerShot>());
        Assert.Empty(engine.Entities.OfType<AgileFlyerSatellite>().Where(s => !s.MarkedToRemove));
        boss.Kill();
        Assert.Equal(3, actors.FreeCount);
    }

    [Theory]
    [InlineData(false, 3092, 3098, 3101.5, 3178.5)]
    [InlineData(true, 3308, 3302, 3298.5, 3221.5)]
    public void AgileFlyerLowerSplitTurnsOnSupportAndReleasesAfterTheRealGap(
        bool mirrored, int source, int start, double next, double end)
    {
        var boss = SelectAgileAction(0);
        Assert.True(AgileFlyerShot.Launch(boss, 4, new Vector(source, 3115), mirrored));
        engine.CompleteGameplaySpawns();
        var shot = Assert.Single(engine.Entities.OfType<AgileFlyerShot>());
        if (shot.Age == 0) StepCrystalRoom(shot);
        Assert.Equal(new Vector(start, 3115), shot.Origin);
        StepCrystalRoom(shot, 38);
        Assert.False(shot.Grounded);
        Assert.Equal(new Vector(start, 3248), shot.Origin);
        StepCrystalRoom(shot);
        Assert.True(shot.Grounded);
        Assert.Equal(new Vector(start, 3254.5), shot.Origin);
        StepCrystalRoom(shot);
        Assert.Equal(new Vector(next, 3254.5), shot.Origin);
        StepCrystalRoom(shot, 22);
        Assert.Equal(new Vector(end, 3254.5), shot.Origin);
        Assert.True(shot.Alive && !shot.MarkedToRemove);
        StepCrystalRoom(shot);
        Assert.True(shot.MarkedToRemove || !shot.Alive);
    }
}
