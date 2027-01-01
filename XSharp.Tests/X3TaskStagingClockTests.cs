using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3TaskStagingClockTests
{
    private static (SnesNtscCpuClock Clock, X3StagingSlice Slice, byte[] Memory) Start(int h = 596, int bytes = 9)
    {
        var worker = new X3StagingWorker([0, 1, 2, 3, 4, 5, 6, 7, 8, 0, 9], bytes);
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(224 * 1364 + h);
        var slice = worker.Advance(clock);
        byte[] ram = new byte[8192];
        Convert.FromHexString("0201000038013F01").CopyTo(ram, 0x30);
        ram[0x40] = 2;
        ram[0x41] = 1;
        ram[0x90] = 3;
        ram[0x96] = 0xBF;
        ram[0x97] = 2;
        ram[0xA0] = 0x60;
        ram[0xA9] = 0x40;
        ram[0xC3] = 0xB1;
        ram[0xF5] = 1;
        ram[0x139] = 0x36;
        ram[0x13C] = 0x8E;
        ram[0x13D] = 0x99;
        ram[0x9CB] = ram[0x9CF] = 0xFF;
        return (clock, slice, ram);
    }

    [Theory]
    [InlineData(596, 986)]
    [InlineData(510, 4698)]
    [InlineData(522, 4714)]
    public void APostedWorkerResumesTheSavedPlayerBeforeTheWaitingLoader(int h, int afterRti)
    {
        var (clock, slice, ram) = Start(h);
        var result = X3TaskReturnClock.ResumeFromStaging(clock, slice, ram, new(0x4180, 0x3000));
        Assert.Equal((afterRti, 0x13D, (byte)0), (result.RtiToPlayer, result.StackPointer, result.TaskCounter));
        var nmi = result.NormalHandler;
        Assert.Equal((7538, 1, 544, (byte)0),
            (nmi.CpuMasterCycles, nmi.DmaTransfers, nmi.PayloadBytes, nmi.VideoCounter));
        Assert.Equal(new X3Pad(0x4180, 0x4000, 0x180), nmi.First);
        Assert.Equal(new X3Pad(0x3000, 0, 0x3000), nmi.Second);
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.ResumeFromStaging(clock, slice, ram, default));
    }

    [Theory]
    [InlineData(0x30, 3)]
    [InlineData(0x31, 2)]
    [InlineData(0x34, 0x37)]
    [InlineData(0x139, 0x26)]
    [InlineData(0x13C, 0x8B)]
    [InlineData(0x90, 1)]
    [InlineData(0x96, 0x7F)]
    [InlineData(0xA0, 0x10)]
    [InlineData(0xF5, 0)]
    [InlineData(0x9CE, 0xFF)]
    [InlineData(0x8D1, 1)]
    [InlineData(0x9D3, 2)]
    public void RejectUnprovenInterruptsBeforeChargingTheHandler(int address, byte value)
    {
        var (clock, slice, ram) = Start();
        ram[address] = value;
        long start = clock.MasterCycles;
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromStaging(clock, slice, ram, default));
        Assert.Equal(start, clock.MasterCycles);
    }

    [Fact]
    public void RetirementAndStaleTileCursorsCannotSupplyAMissingPoll()
    {
        var (clock, slice, ram) = Start(510, 1);
        Assert.NotNull(slice.ResumeToRetire);
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromStaging(clock, slice, ram, default));
        (clock, slice, ram) = Start();
        ram[0xA6] = 136;
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.ResumeFromStaging(clock, slice, ram, default));
        Assert.Equal(slice.Interrupt!.Value.AcceptedAt, clock.MasterCycles);
    }
}
