using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void DrillChannelsCannotOpenADeviceWhenTheLogicalVolumeChanges()
    {
        using var channel = SilentDrillChannel();
        Assert.NotNull(channel.Stream);
        Assert.True(channel.ConsoleMuted);
        Assert.Equal(0f, channel.Volume);
        channel.Volume = 1;
        Assert.Equal(1f, channel.Volume);
        Assert.Equal(0f, channel.MasterVolume);
        Assert.True(channel.ConsoleMuted);
        Assert.False(channel.Playing || channel.OutputPending);
    }

    // $04:CF3D..CF60. The receiver that survives closes the weapon
    // slot. A lethal hit changes its routine without setting that gate.
    [Theory]
    [InlineData(false, 12, 12, 10, 12)]
    [InlineData(false, 2, 12, 0, 10)]
    [InlineData(false, 12, 2, 10, 2)]
    [InlineData(false, 2, 2, 0, 0)]
    [InlineData(false, 3, 2, 1, 2)]
    [InlineData(true, 12, 12, 6, 12)]
    [InlineData(true, 2, 12, 0, 6)]
    [InlineData(true, 12, 2, 6, 2)]
    [InlineData(true, 2, 2, 0, 0)]
    [InlineData(true, 6, 12, 0, 6)]
    [InlineData(true, 7, 12, 1, 12)]
    [InlineData(true, 6, 6, 0, 0)]
    public void X3DrillAcceptsTwoOrderedReceiversOnlyAfterALethalFirstDebit(
        bool charged, int hp, int other, int expected, int second)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var (body, shot) = PrepareCrablasterContact(charged);
        var neighbor = SpawnCrablaster(shot.Origin);
        body.Health = hp;
        neighbor.Health = other;
        Assert.True(shot.CanHit(body));
        shot.Hit(body);
        Assert.Equal(expected, body.Health.Floor());
        if (shot.CanHit(neighbor)) shot.Hit(neighbor);
        Assert.Equal(second, neighbor.Health.Floor());
        if (charged) return;
        Assert.Equal(7, shot.OrdinaryState.Contacts);
        Assert.Equal(expected == 0 && second == 0 ? 0 : 1, shot.OrdinaryState.Disabled);
    }

    [Fact]
    public void AChargedContactKeepsItsGateUntilTheLatePassThenOnlyTheReceiverWaits()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var (body, shot) = PrepareCrablasterContact(true);
        var player = Assert.IsType<Probe>(engine.Player);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.PushKeys(Keys.SHOT);
        var second = SpawnCrablaster(shot.Origin);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var now = engine.FrameCounter;
        clock.SetValue(engine, ++now);
        shot.Hit(body);
        Assert.False(shot.CanHit(second));
        AdvanceSparkActor(shot);
        second.Origin = shot.Origin;
        Assert.True(shot.CanHit(second));
        body.Origin = shot.Origin;
        for (int visit = 1; visit <= 16; visit++)
        {
            clock.SetValue(engine, ++now);
            AdvanceSparkActor(body);
            Assert.Equal(16 - visit, body.DrillTicks);
            Assert.Equal(6, body.Health.Floor());
        }
        clock.SetValue(engine, ++now);
        AdvanceSparkActor(body);
        Assert.Equal(0, body.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TwoOrdinaryHitsSpendOneDrillingContactAndReturnOnTheThirtiethVisit(bool secondDestroyed)
    {
        var weapon = new X3TornadoFangControl();
        weapon.Begin(new Vector(128, 100), true);
        weapon.DrillContact(receiverDestroyed: true);
        Assert.True(weapon.CanDamage);
        weapon.DrillContact(receiverDestroyed: secondDestroyed);
        Assert.Equal(secondDestroyed, weapon.CanDamage);
        for (int visit = 1; visit <= 30; visit++)
        {
            weapon.Step(0, 0);
            Assert.Equal(6, weapon.Snapshot.Contacts);
            Assert.Equal(visit == 30, weapon.CanDamage);
            if (visit == 1) Assert.Equal(15, weapon.Snapshot.Disabled);
            if (visit == 16) Assert.Equal(7, weapon.Snapshot.Disabled);
            if (visit == 29) Assert.Equal(1, weapon.Snapshot.Disabled);
        }
    }

    [Theory]
    [InlineData(10, 2)]
    [InlineData(12, 17)]
    public void AChargedDrillReadsTheBodyGateAfterTheShellBreak(int health, int nextContact)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var (body, drill) = PrepareCrablasterContact(true);
        var player = Assert.IsType<Probe>(engine.Player);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.PushKeys(Keys.SHOT);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        player.Origin = (20, 20);
        body.Health = health;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        clock.SetValue(engine, engine.FrameCounter + 1);
        AdvanceSparkActor(body);
        Assert.Equal(health - 6, body.Health.Floor());
        AdvanceSparkActor(drill);
        // Keep the held tip fixed while the receiver visits its hurt
        // routine. The first unprotected actor visit owns the next scan.
        body.Origin = drill.Origin;
        for (int t = 1; t <= nextContact; t++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            AdvanceSparkActor(body);
            Assert.Equal(t == nextContact ? 0 : health - 6, body.Health.Floor());
            if (t == 1) Assert.Equal(health == 10 ? 0 : 15, body.DrillTicks);
        }
    }

    [Fact]
    public void AReflectedChargedDrillLeavesItsMountAndKeepsTheSlotClosed()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var (body, shot) = PrepareCrablasterContact(true);
        var player = Assert.IsType<Probe>(engine.Player);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.PushKeys(Keys.SHOT);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        var origin = shot.Origin;
        var sign = shot.ChargedState.Right ? 1 : -1;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        shot.Reflect();
        Assert.False(shot.CanHit(body));
        for (int t = 0; t < 17; t++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            AdvanceSparkActor(shot);
            Assert.False(shot.ChargedState.Attached);
            Assert.False(shot.HoldsFiringPose(player));
            Assert.True(shot.ChargedState.Alive);
            if (t == 0) Assert.Equal(origin + (3 * sign, -2.75), shot.Origin);
            body.Origin = shot.Origin;
            Assert.False(shot.CanHit(body));
        }
    }

    [Fact]
    public void SkippingTheWeaponPassKeepsTheShotGateEvenAfterTheBodyCanResume()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var (body, shot) = PrepareCrablasterContact(true);
        var player = Assert.IsType<Probe>(engine.Player);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.PushKeys(Keys.SHOT);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        clock.SetValue(engine, engine.FrameCounter + 1);
        shot.Hit(body);
        player.Origin = (20, 20);
        Assert.Equal(6, body.Health.Floor());
        for (int t = 1; t <= 17; t++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            AdvanceSparkActor(body);
            Assert.False(shot.CanHit(body));
        }
        Assert.Equal(0, body.DrillTicks);
        Assert.Equal(6, body.Health.Floor());
        AdvanceSparkActor(shot);
        body.Origin = shot.Origin;
        Assert.True(shot.CanHit(body));
    }
}
