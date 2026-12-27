using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2TaskYieldInterruptTests
{
    [Theory]
    [InlineData(244, 0x817A)]
    [InlineData(206, 0x817C)]
    [InlineData(204, 0x817E)]
    [InlineData(182, 0x817E)]
    [InlineData(180, 0x8118)]
    [InlineData(158, 0x8119)]
    [InlineData(32, 0x810A)]
    public void TheInterruptReportsTheResumeAddressAfterTheSampledInstruction(int h, ushort pc)
    {
        var timing = Start(h);
        var preparation = new X2SpritePreparationClock(timing);
        preparation.ReturnToSlotOne(knownCleanup: true);
        var nmi = preparation.Interruption!.Value;
        Assert.Equal(pc, nmi.Continuation);
        Assert.Null(nmi.CameraColumn);
        Assert.Equal(1304, timing.Intrinsic);
        Assert.Equal(1, timing.Count);
        Assert.Equal(timing.LastEntry, nmi.Entry);
    }

    [Fact]
    public void OnlyTheValidatedCleanupCanResolveAnEarlierInterrupt()
    {
        var timing = Start(570);
        var preparation = new X2SpritePreparationClock(timing);
        preparation.ReturnToSlotOne(knownCleanup: true);
        Assert.Equal(1, timing.Count);
        Assert.Null(preparation.Interruption!.Value.Continuation);
        Assert.Equal(1304, timing.Intrinsic);
        Assert.False(timing.AwaitingSample);
        Assert.Throws<NotSupportedException>(() =>
            new X2SpritePreparationClock(Start(20)).ReturnToSlotOne(knownCleanup: true));
    }

    // Synthetic $D2AA starts. Line 224 adds one 40-clock refresh. From
    // $D2AA to the end of STA $34,X, SEP #$30 and BRA there are 1132,
    // 1154 and 1176 intrinsic clocks. The NMI is visible at line 225 H6.
    [Theory]
    [InlineData(244, 307010L, true)]  // TSC loses the idle, resume at $817A.
    [InlineData(206, 307008L, false)] // STA $34,X, resume at $817C.
    [InlineData(204, 307028L, false)] // SEP, resume at $817E.
    [InlineData(182, 307006L, false)] // Last acceptance on SEP.
    [InlineData(180, 307026L, false)] // BRA, resume at $8118.
    [InlineData(160, 307006L, false)]
    [InlineData(158, 307020L, true)]  // TXA, resume at $8119.
    [InlineData(32, 307006L, false)]  // BNE, resume at slot one's $810A.
    public void TaskZeroKeepsTheOldDisplayPostUntilTheScanAcknowledgesIt(
        int horizontal, long entry, bool idle)
    {
        var timing = Start(horizontal);
        new X2SpritePreparationClock(timing).ReturnToSlotOne();
        Assert.Equal(1304L, timing.Intrinsic);
        Assert.Equal(1, timing.Count);
        Assert.Equal(entry, timing.LastEntry);
        Assert.Equal(idle, timing.ReplacedIdle);
        Assert.False(timing.AwaitingSample);
    }

    [Fact]
    public void UninterruptedReturnPreservesAggregateWork()
    {
        var timing = Start(18);
        new X2SpritePreparationClock(timing).ReturnToSlotOne();
        Assert.Equal(1304L, timing.Intrinsic);
        Assert.Equal(306898L, timing.Clock.MasterCycles);
        Assert.Equal(0, timing.Count);
        Assert.False(timing.AwaitingSample);
    }

    [Theory]
    [InlineData(570)] // Earlier, in the aggregate cleanup.
    [InlineData(20)]  // A line edge on the final cycle belongs to slot one.
    public void UnmodeledBoundariesCannotLoseAnInterrupt(int horizontal)
    {
        var timing = Start(horizontal);
        Assert.Throws<NotSupportedException>(() => new X2SpritePreparationClock(timing).ReturnToSlotOne());
        Assert.Equal(0, timing.Count);
    }

    private static X2GraphicsInterruptTiming Start(int horizontal) =>
        new(new SnesNtscCpuClock(224 * 1364 + horizontal, horizontal, 224));
}
