using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (CrablasterShot Left, CrablasterShot Right) SpawnCrablasterFrostVolley()
    {
        // Frost Shield, X3 USA, 290. Translate by (1760, 1024). The rotor
        // holds $1318. Both vacant arc slots retain +04=$6B and +07=$09.
        Prepare(typeof(Crablaster));
        engine.Camera.SetOrigin((129, 128), false);
        var body = (Crablaster)Spawn(typeof(Crablaster));
        body.Origin = (192.90234375, 144.08984375);
        var pool = EnableX3ProjectileSlots();
        var memory = new byte[8192];
        memory[0x1358 + 4] = memory[0x1398 + 4] = 0x6B;
        memory[0x1358 + 7] = memory[0x1398 + 7] = 0x09;
        pool.RestoreVacantRecords(memory);
        Assert.True(pool.TryAllocate(2000, out _));
        AdvanceCrablaster(body, 48);
        var sparks = engine.Entities.OfType<CrablasterShot>();
        return (Assert.Single(sparks, s => s.Side == -1), Assert.Single(sparks, s => s.Side == 1));
    }

    [Fact]
    public void CrablasterFrostVolleySubmitsBothSparksOnlyAfterTheFirstMove()
    {
        var (left, right) = SpawnCrablasterFrostVolley();
        Assert.Equal(0x1358, left.SlotAddress);
        Assert.Equal(0x1398, right.SlotAddress);
        Assert.False(left.Visible);
        Assert.False(right.Visible);
        CompleteSpawns();
        foreach (var shot in new[] { left, right })
        {
            // 291, +0E=$00. $04:F058 initializes selector 03 and returns.
            AdvanceCrablaster(shot, 1);
            Assert.Equal(new Vector(192.41796875 + shot.Side * 16, 134.03515625), shot.Origin);
            Assert.Equal(new Vector(shot.Side * 1.41015625, -1.41015625), shot.Velocity);
            Assert.Equal(11, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(2, shot.AnimationTicks);
            Assert.False(shot.Visible);

            // 292, +0E=$81. The flight handler moves before submission.
            AdvanceCrablaster(shot, 1);
            Assert.Equal(new Vector(shot.Side < 0 ? 175.0078125 : 209.828125, 132.625), shot.Origin);
            Assert.Equal(11, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(1, shot.AnimationTicks);
            Assert.True(shot.Visible);
        }
    }

    [Fact]
    public void CrablasterFrostVolleyKeepsFlyingBeyondTheSubmissionWindow()
    {
        var (_, right) = SpawnCrablasterFrostVolley();
        CompleteSpawns();
        // 372. Routine 00 and 72 moves, excluding the pause at 350..358.
        // The previous scroll is 1782. The spark's integer X is 287 pixels to its right.
        engine.Camera.SetOrigin((150, 128), false);
        AdvanceCrablaster(right, 73);
        Assert.Equal(new Vector(309.94921875, 32.50390625), right.Origin);
        Assert.True(right.Visible);
        Assert.Equal(11, right.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, right.AnimationTicks);

        // 373. The previous scroll is 1779. The new relative X is 292.
        engine.Camera.SetOrigin((147, 128), false);
        AdvanceCrablaster(right, 1);
        Assert.Equal(new Vector(311.359375, 31.09375), right.Origin);
        Assert.False(right.Visible);
        Assert.Equal(1, right.AnimationTicks);
        AdvanceCrablaster(right, 1);
        Assert.Equal(new Vector(312.76953125, 29.68359375), right.Origin);
        Assert.Equal(12, right.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, right.AnimationTicks);
        Assert.False(right.Visible);
        Assert.False(right.MarkedToRemove);
        Assert.Equal(0x1398, right.CameraEventSlotAddress);
    }
}
