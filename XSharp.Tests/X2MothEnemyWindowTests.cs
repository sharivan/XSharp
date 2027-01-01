using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(typeof(DiskBoy08))]
    [InlineData(typeof(HangedReploid))]
    [InlineData(typeof(GarakutaRobot))]
    public void X2MothEnemyWindowInitializationDoesNotSubmitAnImage(Type type)
    {
        PrepareX2CameraPool(true);
        Prepare(type);
        Target().Origin = (-200, 100);
        var enemy = Spawn(type);
        CompleteDiskSpawns();
        TickRecoveryActor(enemy);
        Assert.False(enemy.Visible);
        TickRecoveryActor(enemy);
        Assert.True(enemy.Visible);
    }

    [Theory]
    [InlineData(typeof(DiskBoy08))]
    [InlineData(typeof(HangedReploid))]
    [InlineData(typeof(GarakutaRobot))]
    public void X2MothEnemyWindowCullsOnlyTheDrawAndRestoresItOnReentry(Type type)
    {
        PrepareX2CameraPool(true);
        Prepare(type);
        Target().Origin = (-200, 100);
        var enemy = Spawn(type);
        CompleteDiskSpawns();
        TickRecoveryActor(enemy);
        TickRecoveryActor(enemy);
        Assert.True(enemy.Visible);
        var camera = engine.Camera;
        camera.SetOrigin(camera.Origin.X + 144, camera.Origin.Y, false);
        TickRecoveryActor(enemy);
        Assert.InRange(enemy.Origin.X.Floor() - camera.Left.Floor(), -64, -33);
        Assert.False(enemy.Visible);
        Assert.False(enemy.MarkedToRemove);
        camera.SetOrigin(camera.Origin.X - 144, camera.Origin.Y, false);
        TickRecoveryActor(enemy);
        Assert.True(enemy.Visible);
    }

    [Fact]
    public void X2MothEnemyWindowTheCapturedBodySelectsItsCrystalPoseBeforeTheCameraTest()
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(DiskBoy08));
        PrepareFacingSprite<X2CrystalHunterWeapon>(BaseEngine.CrystalHunterSheet, "Original", 16);
        var player = Target();
        player.Origin = (-200, 100);
        var body = (DiskBoy08)Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        TickDisk();
        TickDisk();
        var shot = engine.Entities.Create<X2CrystalHunterWeapon>(new
        {
            PlayerOwner = player, InitialDirection = Direction.RIGHT, Origin = body.Origin
        }).Target;
        shot.SpawnInSlot(SnesObjectPoolController.X2PlayerWeapons(engine));
        shot.NotifySpawn();
        shot.PostSpawn();
        TickRecoveryActor(body);
        Assert.True(body.IsCrystallized);
        Assert.True(body.Visible);
        var step = body.NativeControl.Motion.Step;
        var camera = engine.Camera;
        camera.SetOrigin(camera.Origin.X + 144, camera.Origin.Y, false);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(shot);
        Assert.Equal(0, body.NativeControl.Motion.State);
        Assert.Equal(step, body.NativeControl.Motion.Step);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        camera.SetOrigin(camera.Origin.X - 144, camera.Origin.Y, false);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(shot);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        Assert.True(body.Visible);
    }
}
