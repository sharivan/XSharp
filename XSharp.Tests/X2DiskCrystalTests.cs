using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2DiskCrystalKeepsTheShieldThroughTheCaptureRequestAndQueuesReleaseOnTheNextVisit(bool returning)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(DiskBoy08));
        PrepareFacingSprite<X2CrystalHunterWeapon>(BaseEngine.CrystalHunterSheet, "Original", 16);
        var player = Target();
        player.Origin = (-200, 100);
        var body = (DiskBoy08)Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        TickDisk();
        TickDisk();
        var shield = Assert.Single(engine.Entities.OfType<DiskBoyShield>());
        if (returning)
        {
            DiskDamageProbe(3).Hit(shield);
            TickDisk();
        }
        var shot = engine.Entities.Create<X2CrystalHunterWeapon>(new
        {
            PlayerOwner = player, InitialDirection = Direction.RIGHT, Origin = body.Origin
        }).Target;
        shot.SpawnInSlot(SnesObjectPoolController.X2PlayerWeapons(engine));
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.CanHit(body));
        TickRecoveryActor(body);
        Assert.True(body.IsCrystallized);
        TickRecoveryActor(shield);
        Assert.False(shield.MarkedToRemove);
        Assert.True(shield.Visible);
        var last = shield.Origin;

        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(shot);
        TickRecoveryActor(shield);
        Assert.False(shield.MarkedToRemove);
        Assert.False(shield.Visible);
        Assert.True(shield.Motion.Finished);
        Assert.Equal(last, shield.Origin);
        TickRecoveryActor(shield);
        Assert.True(shield.MarkedToRemove);
        Assert.True(body.IsCrystallized);
    }

    [Theory]
    [InlineData(-17, false)]
    [InlineData(-16, true)]
    [InlineData(239, true)]
    [InlineData(240, false)]
    public void X2DiskCrystalShieldUsesTheTightDrawWindowWithoutReleasingTheActor(int y, bool visible)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(DiskBoy08));
        Target().Origin = (-200, 100);
        var body = (DiskBoy08)Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        TickDisk();
        TickDisk();
        var shield = Assert.Single(engine.Entities.OfType<DiskBoyShield>());
        var camera = engine.Camera;
        int delta = shield.Origin.Y.Floor() - camera.Top.Floor() - y;
        camera.SetOrigin(camera.Origin.X, camera.Origin.Y + delta, false);
        TickRecoveryActor(shield);
        Assert.Equal(y, shield.Origin.Y.Floor() - camera.Top.Floor());
        Assert.True(body.OriginalState.ShieldVisible);
        Assert.Equal(visible, shield.Visible);
        Assert.False(shield.MarkedToRemove);
        Assert.False(shield.Motion.Finished);
    }
}
