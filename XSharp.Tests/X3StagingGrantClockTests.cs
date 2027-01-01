using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3StagingGrantClockTests
{
    private const int Root = 0x40623;

    private static (byte[] Ram, byte[] Image) Request(bool restored = false, bool next = false)
    {
        byte[] ram = new byte[8192], image = new byte[0x48000];
        // One stage, one group, two six-byte entries. The second cursor is ten.
        Convert.FromHexString("02000400070000000000080000000000FF").CopyTo(image, Root);
        Convert.FromHexString("0300000000003F01").CopyTo(ram, 0x30);
        Convert.FromHexString("0100FCB174017F01").CopyTo(ram, 0x40);
        Convert.FromHexString("000030B7B502BF02").CopyTo(ram, 0x90);
        ram[0xC3] = 0xB1;
        ram[0x9CE] = 0xFF;
        if (restored || next)
        {
            ram[0x40] = 2;
            ram[0x41] = 1;
            Convert.FromHexString("2400000A0094B2087DB206").CopyTo(ram, 0x175);
            if (restored)
            {
                ram[0x90] = 2;
                ram[0xF5] = 1;
                ram[0x98] = 8;
                ram[0x17D] = 0x38;
                Convert.FromHexString("E40000000064B7").CopyTo(ram, 0x2B6);
            }
        }
        return (ram, image);
    }

    [Theory]
    [InlineData(false, false, 4082, 3804, 4, 7)]
    [InlineData(false, true, 3728, 3450, 10, 8)]
    [InlineData(true, false, 2928, 2600, 10, 8)]
    public void TheSecondYieldSavesWordIndexesBeforeClearingThePost(bool restored, bool next,
        int work, int clear, int cursor, int id)
    {
        var (ram, image) = Request(restored, next);
        ram[0x91] = 9;
        var prior = ram.ToArray();
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(0);
        var result = X3TaskReturnClock.GrantStaging(clock, ram, image);
        Assert.Equal((work, cursor, id), (result.CpuMasterCycles, result.Cursor, result.Request));
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(clear);
        Assert.Equal(expected.MasterCycles, result.PostClearedAt);
        expected.AdvanceCpuWork(work - clear);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.Equal(prior, ram);
    }

    [Theory]
    [InlineData(0x41, 2)]
    [InlineData(0x42, 0)]
    [InlineData(0x50, 1)]
    [InlineData(0x80, 1)]
    [InlineData(0x90, 3)]
    [InlineData(0x94, 0)]
    [InlineData(0x98, 7)]
    [InlineData(0xF5, 0)]
    [InlineData(0x175, 0x34)]
    [InlineData(0x178, 5)]
    [InlineData(0x178, 16)]
    [InlineData(0x17A, 0)]
    [InlineData(0x17D, 0)]
    [InlineData(0x2B6, 0x34)]
    [InlineData(0x2BB, 0)]
    public void OnlyTheLiveLoaderAndWorkerMayRun(int address, byte value)
    {
        var (ram, image) = Request(restored: true);
        ram[address] = value;
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(0);
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.GrantStaging(clock, ram, image));
        Assert.Equal(0L, clock.MasterCycles);
    }

    [Fact]
    public void APostBeforeOrDuringTheGrantDoesNotAdvanceTheClock()
    {
        var (ram, image) = Request();
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.GrantStaging(new(), ram, image));
        foreach (int work in new[] { 200, 950, 3000, 3890 })
        {
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(225 * 1364 - work);
            long start = clock.MasterCycles;
            Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.GrantStaging(clock, ram, image));
            Assert.Equal(start, clock.MasterCycles);
        }
    }

    [Fact]
    public void UnavailableSelectorsAndUnterminatedGroupsCannotGrantWork()
    {
        var (ram, image) = Request();
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(0);
        void Reject() => Assert.Throws<InvalidDataException>(() => X3TaskReturnClock.GrantStaging(clock, ram, image));
        Assert.Throws<InvalidDataException>(() => X3TaskReturnClock.GrantStaging(clock, ram, []));
        ram[0x1FAE] = 1;
        Reject();
        ram[0x1FAE] = 0;
        ram[0x1F18] = 1;
        Reject();
        ram[0x1F18] = 0;
        image[Root + 10] = 221;
        Reject();
        image[Root + 10] = 8;
        image[Root + 16] = 0;
        Reject();
        Assert.Equal(0L, clock.MasterCycles);
    }
}
