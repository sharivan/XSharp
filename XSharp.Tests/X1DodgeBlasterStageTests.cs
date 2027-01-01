using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1DodgeBlasterStageTests
{
    private static DodgeBlaster Enter(PackagedStage stage)
    {
        stage.LoadX1(7, 0);
        var game = stage.Game;
        var player = game.Player;
        for (int i = 0; i < 500 && (!player.Alive || player.PlayerSpawning || player.InputLocked); i++)
            stage.Tick();
        for (int i = 0; i < 120; i++) stage.Tick();
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (1280, 336);
        player.NoClip = player.Invincible = true;
        player.Origin = (1420, 480);
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
        var gun = Assert.Single(game.Entities.OfType<DodgeBlaster>(), e => e.Alive);
        Assert.Equal(new Vector(1490, 416), gun.Origin);
        return gun;
    }

    [Theory]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(10)]
    public void DodgeBlasterAttachesAtEveryOriginalWallMarker(int stageId)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX1(stageId, 0);
        var game = stage.Game;
        (int x, int y, int attached)[] markers = stageId switch
        {
            7 => [(52, 5359, 45), (108, 5261, 114), (208, 5469, 210), (1320, 224, 1325), (1496, 416, 1490)],
            9 => [(3910, 451, 3917), (3910, 695, 3917), (4024, 443, 4018), (4024, 564, 4018), (4024, 971, 4018)],
            _ => [(3480, 696, 3485), (3480, 1088, 3485), (3544, 880, 3538)]
        };
        foreach (var (x, y, attached) in markers)
        {
            bool right = x is 52 or 1320 or 3910 or 3480;
            var gun = game.Entities.Create<DodgeBlaster>(new { Origin = new Vector(x, y), StartFacingRight = right }).Target;
            gun.Spawn();
            game.CompleteGameplaySpawns();
            Assert.True(gun.Alive && !gun.MarkedToRemove);
            Assert.Equal(new Vector(attached, y), gun.Origin);
            Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, gun.Direction);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DodgeBlasterAtRightLadderDescendsThenRetargetsBetweenTheTwoFloors(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var gun = Enter(stage);
        var player = stage.Game.Player;
        player.Origin = (1420, 530);
        for (int t = 1; t < 260; t++)
        {
            if (t == 110) player.Origin = (1420, 350);
            stage.Tick();
            var y = t switch
            {
                <= 100 => 416 + (t - 1) / 2.0,
                <= 109 => 465 + (1 - t % 2) / 2.0,
                <= 243 => 465 - (t - 109) / 2.0,
                _ => 398 + (1 - t % 2) / 2.0
            };
            Assert.Equal(new Vector(1490, (FixedSingle)y), gun.Origin);
        }
    }

    [Fact]
    public void DodgeBlasterDoesNotDodgeAnOldFiringPoseWhenXMovesIntoRange()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var gun = Enter(stage);
        var player = stage.Game.Player;
        for (int t = 1; t < 30; t++) stage.Tick();
        stage.Tick(Keys.SHOT);
        Assert.True(player.Shooting);
        player.Origin = (1420, 446);
        stage.Tick();
        Assert.True(player.Shooting);
        Assert.Equal(new Vector(1490, 431), gun.Origin);
    }

    [Fact]
    public void DodgeBlasterAtRightLadderAvoidsANearShotForSixteenUpdates()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var gun = Enter(stage);
        var player = stage.Game.Player;
        for (int t = 1; t <= 48; t++)
        {
            if (t == 30) player.Origin = (1420, 446);
            stage.Tick(t == 31 ? Keys.SHOT : Keys.NONE);
            double y = t <= 30 ? 416 + (t - 1) / 2.0 : t == 48 ? 399 : 430.5 - 2 * (t - 31);
            Assert.Equal(new Vector(1490, (FixedSingle)y), gun.Origin);
        }
    }
}
