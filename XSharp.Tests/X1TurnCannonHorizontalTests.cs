using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private TurnCannonShot PrepareHorizontalCannonShot(int address, Vector cameraRelative)
    {
        StartX1CannonVolley(8, 31, false);
        engine.CompleteGameplaySpawns();
        var shot = Assert.Single(engine.Entities.OfType<TurnCannonShot>(), s => s.CameraEventSlotAddress == address);
        engine.Camera.SetOrigin((192, 176), false);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.Player.CheckTouchingEntities = false;
        shot.Origin = cameraRelative + new Vector(engine.Camera.Left.Floor(), engine.Camera.Top.Floor());
        return shot;
    }

    [Theory]
    [InlineData(0x1428, -30, 100, true)]  // -32 included.
    [InlineData(0x1428, -31, 100, false)]
    [InlineData(0x1468, 285, 100, true)]  // +287 included.
    [InlineData(0x1468, 286, 100, false)]
    [InlineData(0x1428, 100, -16, true)]
    [InlineData(0x1428, 100, -17, false)]
    [InlineData(0x1468, 100, 239, true)]
    [InlineData(0x1468, 100, 240, false)]
    public void X1TurnCannonHorizontalRetiresAtPresentationBoundsOnlyAfterMoving(
        int address, int x, int y, bool survives)
    {
        var shot = PrepareHorizontalCannonShot(address, (x + 0.75, y + 0.5));
        var launch = shot.Origin;
        var step = new Vector(address == 0x1428 ? -2 : 2, 0);
        Assert.Equal(step, shot.Velocity);
        DispatchCannonShot(shot);
        Assert.Equal(launch, shot.Origin);
        Assert.False(shot.MarkedToRemove);

        DispatchCannonShot(shot);
        Assert.Equal(launch + step, shot.Origin);
        Assert.Equal(!survives, shot.MarkedToRemove);
        Assert.Equal(survives ? address : 0, shot.CameraEventSlotAddress);
        if (survives) return;
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8);
        var r = bank.Pool.VacantRecord((address - 0x1428) / 64).ToArray();
        Assert.Equal(95, r[0x39]);
        Assert.Equal(7, r[0x13]);
        Assert.Equal(launch.X.Floor(), ReadX1Residue(r, 0x22));
        Assert.Equal(launch.Y.Floor(), ReadX1Residue(r, 0x24));
    }

    [Fact]
    public void X1TurnCannonHorizontalExpiresBeforeTheNinetySixthMove()
    {
        // $1428, Kuwanger after Iceless. Translate the launch by (1280, 80).
        // Frozen observations do not spend a dispatch or an animation tick.
        var shot = PrepareHorizontalCannonShot(0x1428, (163.75, 226.40625));
        var launch = shot.Origin;
        DispatchCannonShot(shot);
        for (int i = 1; i <= 95; i++)
        {
            DispatchCannonShot(shot);
            Assert.False(shot.MarkedToRemove);
            Assert.Equal(launch - new Vector(i * 2, 0), shot.Origin);
        }
        var last = shot.Origin;
        DispatchCannonShot(shot);
        Assert.Equal(last, shot.Origin);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(0, shot.CameraEventSlotAddress);
        var r = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool.VacantRecord(0).ToArray();
        Assert.Equal(0, r[0x39]);
        Assert.Equal(1, r[0x13]);
        Assert.Equal(0xDD4D, ReadX1Residue(r, 0x14));
        Assert.Equal(0x868D, ReadX1Residue(r, 0x16));
        Assert.Equal(last.X.Floor(), ReadX1Residue(r, 0x22));
        Assert.Equal(last.Y.Floor(), ReadX1Residue(r, 0x24));
    }

    [Fact]
    public void X1TurnCannonHorizontalWrapsTheEightTickScriptAtTheFirstRejectedStep()
    {
        // $1468 uses integer X +288 as its first rejected location.
        var shot = PrepareHorizontalCannonShot(0x1468, (144.5625, 137.3125));
        var launch = shot.Origin;
        DispatchCannonShot(shot);
        for (int i = 0; i < 71; i++)
            DispatchCannonShot(shot);
        Assert.Equal(launch + new Vector(142, 0), shot.Origin);
        Assert.False(shot.MarkedToRemove);
        DispatchCannonShot(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(launch + new Vector(144, 0), shot.Origin);
        var r = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool.VacantRecord(1).ToArray();
        Assert.Equal(24, r[0x39]);
        Assert.Equal(8, r[0x13]);
        Assert.Equal(0xDD4D, ReadX1Residue(r, 0x14));
        Assert.Equal(launch.X.Floor() + 142, ReadX1Residue(r, 0x22));
    }
}
