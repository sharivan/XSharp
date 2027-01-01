using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3HorizontalAirDashClockTests
{
    [Theory]
    [InlineData(true, 23484, 5114)]
    [InlineData(false, 23572, 5158)]
    public void DashChecksBothSidesThenInstallsTheFiringStrip(bool right, int gate, int action)
    {
        int reads = 0;
        foreach (sbyte side in new sbyte[] { 14, -14 })
            foreach (sbyte height in new sbyte[] { 8, -1, -18 })
                reads += new X3TerrainLookupClock(true, true, side, height).CpuMasterCycles;
        sbyte corner = (sbyte)(right ? 7 : -7);
        reads += new X3TerrainLookupClock(true, true, corner, 8).CpuMasterCycles;
        reads += new X3TerrainLookupClock(true, true, corner, -10).CpuMasterCycles;
        Assert.Equal(gate, 158 + X3PlayerActionClock.BeginAirDash(right) + reads);
        Assert.Equal(action, X3PlayerActionClock.HorizontalAirDash(right, false, true) +
            X3PlayerActionClock.AirDashStrip(right) + X3AnimationStart.BaseCycles +
            X3AnimationTick.MinimumCycles(0x9D8, false) + (right ? 374 : 380));
    }

    [Fact]
    public void RecoveryStopsBeforeTheTickOnEitherExit()
    {
        foreach (bool firing in new[] { false, true })
        {
            Assert.Equal(614, X3PlayerActionClock.HorizontalRecovery(false, true, true, firing));
            Assert.Equal(614, X3PlayerActionClock.HorizontalRecovery(false, true, false, firing));
            Assert.Equal(688, X3PlayerActionClock.HorizontalRecovery(false, false, true, firing));
            Assert.Equal(3264, X3PlayerActionClock.HorizontalRecovery(true, false, true, firing)
                + X3AnimationStart.BaseCycles);
            Assert.Equal(firing ? 724 : 664, X3PlayerActionClock.HorizontalRecovery(false, false, false, firing));
            Assert.Equal(firing ? 3300 : 3240, X3PlayerActionClock.HorizontalRecovery(true, false, false, firing)
                + X3AnimationStart.BaseCycles);
        }
    }

    [Fact]
    public void UnderflowKeepsTheMoveAndStopsBeforeTheArmTick()
    {
        foreach (bool right in new[] { false, true })
        {
            int turn = right ? 0 : 20;
            Assert.Equal(1198 + turn, X3PlayerActionClock.HorizontalAirDash(right, false, false));
            Assert.Equal(1258 + turn, X3PlayerActionClock.HorizontalAirDash(right, false, true));
            Assert.Equal(1988 + turn, X3PlayerActionClock.HorizontalAirDash(right, false, true) +
                X3MovementSparkClock.GroundRequest(0, null));
            Assert.Equal(1150 + turn, X3PlayerActionClock.HorizontalAirDash(right, true, true));
            Assert.Equal(1150 + turn, X3PlayerActionClock.HorizontalAirDash(right, true, false));
        }
        Assert.Equal(new X3SparkStep(false, false, false, 424),
            new X3MovementSparkClock(0x1858, 1, 2, 0).Advance(0x56));
    }
}
