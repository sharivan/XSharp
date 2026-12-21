using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class X3RideArmorShotTests
{
    [Fact]
    public void HawkVaporSkipsInitializationAndRetiresAfterTheMarker()
    {
        int[] expected = [-1, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 3, 3, 3, 4, 4, 4, 5, 5, 5, -1];
        Assert.Equal(expected, Enumerable.Range(0, expected.Length).Select(X3HawkVapor.Image));
    }

    [Theory]
    [InlineData(17, 13, 9, 5)]
    [InlineData(16, 12, 9, 5)]
    [InlineData(9, 9, 5, 3)]
    [InlineData(8, 8, 0, 0)]
    [InlineData(0, 13, 0, 5)]
    [InlineData(15, 0, 8, 0)]
    public void ContactUsesInclusiveOverlapOnEachAxis(int x, int y, int dx, int dy)
    {
        var shot = new Box((100, 200), (-9, -5), (9, 5));
        foreach (int sign in new[] { 1, -1 })
        {
            // The target origin need not be its hitbox center.
            var part = new Box((100 + sign * x - 3, 200 + sign * y + 2), (-5, -10), (11, 6));
            Assert.Equal(new Vector(100 + sign * dx, 200 + sign * dy), X3RideArmorShot.ContactPoint(shot, part));
        }
    }

    [Theory]
    [InlineData(RideArmorModels.Hawk, 1, 6, 2, 6)]
    [InlineData(RideArmorModels.Hawk, 0, 48, 2, 6)]
    [InlineData(RideArmorModels.Frog, 1, 2, -2, 4)]
    [InlineData(RideArmorModels.Frog, 0, 28, -2, 4)]
    public void BothLaunchersMirrorThePair(RideArmorModels model, int index, int x, int y, int speed)
    {
        foreach (int sign in new[] { -1, 1 })
        {
            var shot = new X3RideArmorShotControl();
            Assert.Equal(new Vector(sign * x, y), shot.Launch(model, index, sign));
            for (int i = 0; i < (shot.Hawk ? 300 : 19); i++)
            {
                Assert.False(shot.NeedsTarget);
                shot.Step(true, default, null);
                Assert.Equal(new Vector(sign * speed, 0), shot.Velocity);
            }
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void DryRocketsTurnEveryEightTicksAfterTheInitialDelay(int sign)
    {
        var shot = new X3RideArmorShotControl();
        shot.Launch(RideArmorModels.Frog, 0, sign);
        for (int tick = 1; tick <= 80; tick++)
        {
            shot.Step(false, default, null);
            var (x, y) = tick switch
            {
                < 24 => (1024, 0),
                < 32 => (457, 228),
                < 40 => (361, 361),
                < 48 => (228, 457),
                _ => (0, 512)
            };
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign * x), FixedSingle.FromSubpixels(y)), shot.Velocity);
        }
    }

    [Fact]
    public void WetAcquisitionUsesTheLowByteWindowAndTurnsPastTheTimeout()
    {
        var shot = new X3RideArmorShotControl();
        shot.Launch(RideArmorModels.Frog, 1, 1);
        for (int tick = 1; tick <= 310; tick++)
        {
            Assert.Equal(tick == 32, shot.NeedsTarget);
            shot.Step(true, (100, 100), tick == 32 ? new Vector(0, 100) : new Vector(100, 0));
            int sector = tick < 20 ? 4 : tick < 32 ? 4 - (tick - 16) / 4 : System.Math.Min(12, 2 + (tick - 32) / 4);
            Assert.Equal(sector, shot.Sector);
        }
        Assert.Equal(new Vector(-2, 0), shot.Velocity);
    }

    [Fact]
    public void FailedAcquisitionSkipsTheTurnAndTheWaterTransitionKeepsTheDelay()
    {
        var shot = new X3RideArmorShotControl();
        shot.Launch(RideArmorModels.Frog, 1, 1);
        for (int tick = 1; tick <= 32; tick++)
            shot.Step(tick > 15, default, null);
        Assert.Equal(1, shot.Sector);
        for (int tick = 33; tick <= 36; tick++)
            shot.Step(true, default, null);
        Assert.Equal(0, shot.Sector);
        Assert.Equal(new Vector(0, -2), shot.Velocity);
    }

    [Theory]
    [InlineData(12, 9)]
    [InlineData(255, 15)]
    public void RetainedAimSurvivesFailedLockAndUsesByteComparison(byte initialAim, int expected)
    {
        var shot = new X3RideArmorShotControl();
        shot.Launch(RideArmorModels.Frog, 1, 1, initialAim);
        for (int tick = 1; tick <= 40; tick++)
            shot.Step(true, default, null);
        Assert.Equal(initialAim, shot.TargetSector);
        Assert.Equal(expected, shot.Sector);
    }

    [Fact]
    public void ViewUsesTheIntegerCameraAndAnExclusiveUpperEdge()
    {
        static bool Inside(double x, double y) => X3RideArmorShotControl.InView((x, y), (100.75, 100.5), 256, 224);
        Assert.True(Inside(68, 68));
        Assert.True(Inside(387.75, 355.75));
        Assert.False(Inside(67.75, 68));
        Assert.False(Inside(68, 67.75));
        Assert.False(Inside(388, 68));
        Assert.False(Inside(68, 356));
        Assert.Equal(int.MaxValue, X3RideArmorShotControl.SlotOrder(0x0D19, 1));
        Assert.Equal(int.MaxValue, X3RideArmorShotControl.SlotOrder(0x10D8, 1));
    }

    [Fact]
    public void AdmissionPrecedesThePairAndNativeSlotsPrecedeUnmappedActors()
    {
        Assert.True(X3RideArmorShotControl.CanFire(5));
        Assert.False(X3RideArmorShotControl.CanFire(6));
        Assert.False(X3RideArmorShotControl.CanFire(7));
        Assert.True(X3RideArmorShotControl.SlotOrder(0xD18, 28) < X3RideArmorShotControl.SlotOrder(0xD58, 1));
        Assert.True(X3RideArmorShotControl.SlotOrder(0x1098, 22) < X3RideArmorShotControl.SlotOrder(0, 1));
    }
}
