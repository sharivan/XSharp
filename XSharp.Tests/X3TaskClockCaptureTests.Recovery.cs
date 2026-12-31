using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record RecoveryInput(bool Snapshot, bool FixedHeld, bool Camera, X3RecoveryPool[] Pools, int Other);

    private static int RecoveryWork(SweepInput pass, int before, bool camera, int nested)
    {
        if (pass.Recovery is not { } input) return nested;
        Assert.Empty(pass.Visits);
        Assert.Null(pass.Repeated);
        Assert.Equal(camera, input.Camera);
        Assert.InRange(input.Other, 0, before);
        Assert.Equal(input.Other, nested);
        int total = nested + X3RecoverySweepClock.CpuMasterCycles(
            input.Snapshot, input.FixedHeld, input.Camera, input.Pools);
        Assert.Equal(before, total);
        return total;
    }

    [Fact]
    public void RecoveryMayBeginAtTheLastSlotOrFinishBeforeTheCamera()
    {
        var pools = new X3RecoveryPool[8];
        pools[3] = new(1UL << 15, 0, 0, 0, 1);
        Assert.Equal(28292 + 40 + 54, X3RecoverySweepClock.CpuMasterCycles(true, false, true, pools));
        pools[3] = new(1, 0xFFFE, 0, 0, 1);
        Assert.Equal(28292 + 40 + 54 - 188, X3RecoverySweepClock.CpuMasterCycles(true, false, false, pools));
        pools[3] = new(1, 1, 0, 0, 1);
        Assert.Equal(28292 + 78 + 54 - 154 + 32, X3RecoverySweepClock.CpuMasterCycles(false, true, true, pools));
        pools[3] = pools[3] with { Switches = 0 };
        Assert.Throws<ArgumentException>(() => X3RecoverySweepClock.CpuMasterCycles(false, true, true, pools));
    }

    [Fact]
    public void RestrictedEffectsUseTheHeaderSignThenThePreviousSubmission()
    {
        var pools = new X3RecoveryPool[8];
        pools[5] = new(1, (1UL << 40) - 1, 6, 2, 0);
        Assert.Equal(28292 + 16 + 212 + 68 + 124, X3RecoverySweepClock.CpuMasterCycles(true, false, true, pools));
        pools[5] = pools[5] with { Visible = 1 };
        Assert.Throws<ArgumentException>(() => X3RecoverySweepClock.CpuMasterCycles(true, false, true, pools));
        pools[5] = new(1, 0, 2, 0, 0);
        Assert.Throws<ArgumentException>(() => X3RecoverySweepClock.CpuMasterCycles(true, false, true, pools));
        pools[5] = new(1UL << 40, 0, 0, 0, 0);
        Assert.Throws<ArgumentException>(() => X3RecoverySweepClock.CpuMasterCycles(true, false, true, pools));
    }
}
