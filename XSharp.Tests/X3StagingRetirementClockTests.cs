using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3StagingRetirementClockTests
{
    private static (SnesNtscCpuClock Clock, X3StagingSlice Slice, byte[] Ram) Finish(int offset = 0)
    {
        var worker = new X3StagingWorker([0, 1], 1);
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(220 * 1364 + offset);
        var finish = worker.Advance(clock);
        Assert.True(worker.Retired);
        byte[] ram = new byte[8192];
        Convert.FromHexString("0201000038013F01").CopyTo(ram, 0x30);
        Convert.FromHexString("0201FCB174017F01").CopyTo(ram, 0x40);
        Convert.FromHexString("000130B7B502BF02").CopyTo(ram, 0x90);
        ram[0xA0] = 0x60;
        ram[0x139] = 0x36;
        ram[0x13C] = 0x8E;
        ram[0x13D] = 0x99;
        ram[0xC3] = 0xB1;
        ram[0x9CB] = ram[0x9CF] = 0xFF;
        return (clock, finish, ram);
    }

    [Theory]
    [InlineData(0, 0x8106, 0x2FF, 88, 306938, 319836)]
    [InlineData(22, 0x8103, 0x2FF, 87, 306928, 319804)]
    [InlineData(54, 0x8106, 0x2FF, 87, 306938, 319836)]
    [InlineData(4910, 0x8100, 0x2BF, 0, 306922, 319834)]
    public void AnIdleBranchCanRepeatWithTheOldZeroAndTxsChangesTheInterruptStack(
        int offset, int pc, int stack, int empty, long arrival, long next)
    {
        var (clock, finish, ram) = Finish(offset);
        Assert.Equal(clock.MasterCycles, finish.RetiredAt);
        var result = X3TaskReturnClock.ResumeAfterStaging(clock, finish, ram, new(0x4280));
        var hit = result.NormalInterrupt;
        Assert.Equal((pc, stack, arrival), (hit.ResumePc, hit.StackPointer, hit.AcceptedAt));
        Assert.Null(hit.BlockedHandler);
        Assert.Equal(empty, result.EmptyPolls);
        Assert.Equal(0x13D, result.StackPointer);
        Assert.Equal(0, result.TaskCounter);
        Assert.Equal(0, result.NormalHandler.VideoCounter);
        Assert.Equal(new X3Pad(0x4280, 0, 0x4280), result.NormalHandler.First);
        Assert.Equal(next, clock.MasterCycles);
    }

    [Fact]
    public void AFinalLiteralCanStillVectorAndCannotStartTheIdleLoopEarly()
    {
        var (clock, _, ram) = Finish();
        var interrupted = new X3StagingWorker([0, 1], 1).Advance(new(scanline: 224, horizontalMasterCycles: 510));
        Assert.NotNull(interrupted.ResumeToRetire);
        Assert.Null(interrupted.RetiredAt);
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.ResumeAfterStaging(clock, interrupted, ram, default));
        var (late, retired, released) = Finish(5010);
        long before = late.MasterCycles;
        Assert.Throws<NotSupportedException>(() =>
            X3TaskReturnClock.ResumeAfterStaging(late, retired, released, default));
        Assert.Equal(before, late.MasterCycles);
    }

    [Theory]
    [InlineData(0x90, 3)]
    [InlineData(0x92, 0)]
    [InlineData(0x96, 0)]
    [InlineData(0xF5, 1)]
    [InlineData(0x9CE, 255)]
    public void UnreleasedDescriptorsAndStaleClocksCannotSupplyTheNextPost(int index, byte value)
    {
        var (clock, finish, ram) = Finish();
        long before = clock.MasterCycles;
        ram[index] = value;
        Assert.Throws<NotSupportedException>(() =>
            X3TaskReturnClock.ResumeAfterStaging(clock, finish, ram, default));
        Assert.Equal(before, clock.MasterCycles);
        clock.AdvanceCpuWork(2);
        Assert.Throws<ArgumentException>(() =>
            X3TaskReturnClock.ResumeAfterStaging(clock, finish, ram, default));
    }
}
