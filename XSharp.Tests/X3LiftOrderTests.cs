using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Enemies.X3;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3LiftOrderTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ThePlacedDeckStaysBehindThePlayerAndItsMotor(bool slots)
    {
        using var stage = new PackagedStage(slots);
        stage.LoadX3(5, 0, levelTest: true);
        var game = stage.Game;
        var deck = game.Entities.OfType<VerticalLift>().First(lift => lift.SpawnOnCameraColumn);
        var motor = new VerticalLiftMotor();
        Assert.Equal((byte)6, deck.ReleasedQueue);
        Assert.Equal((byte)4, motor.ReleasedQueue);
        Assert.Equal(0, deck.GetSpawnPriority([motor, game.Player]));
        Assert.Equal(1, motor.GetSpawnPriority([deck, game.Player]));
        Assert.Null(new VerticalLift().ReleasedQueue);
    }

    [Fact]
    public void TheDeckSharesTheEnemyWalkAndItsMotorFollowsHostileShots()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX3(5, 0, levelTest: true);
        var deck = new VerticalLift { SpawnOnCameraColumn = true, CameraEventSlotAddress = 0x0D58 };
        var body = new Crablaster { CameraEventSlotAddress = 0x0D18 };
        var later = new Crablaster { CameraEventSlotAddress = 0x0D98 };
        Assert.Equal(1, deck.GetSpawnPriority([later, body]));
        deck.CameraEventSlotAddress = 0x0D18;
        body.CameraEventSlotAddress = 0x0D58;
        Assert.Equal(-1, deck.GetSpawnPriority([later, body]));
        var motor = new VerticalLiftMotor { CameraEventSlotAddress = 0x1858 };
        var next = new VerticalLiftMotor { CameraEventSlotAddress = 0x1878 };
        var projectile = new CrablasterShot { SlotAddress = 0x1358 };
        Assert.Equal(1, motor.GetSpawnPriority([next, projectile]));
        Assert.Equal(-1, projectile.GetSpawnPriority([next, motor]));
    }
}
