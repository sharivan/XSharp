using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class SnesDmaTimingTests
{
    [Theory]
    [InlineData(0x008000, false, 8)]
    [InlineData(0x008000, true, 8)]
    [InlineData(0x808000, false, 8)]
    [InlineData(0x808000, true, 6)]
    [InlineData(0xC00000, true, 6)]
    [InlineData(0x7E2000, true, 8)]
    [InlineData(0x000000, false, 8)]
    [InlineData(0x007F5E, false, 8)]
    [InlineData(0x002100, false, 6)]
    [InlineData(0x004218, false, 6)]
    [InlineData(0x004300, false, 6)]
    [InlineData(0x004016, false, 12)]
    [InlineData(0x804016, true, 12)]
    [InlineData(0x802100, true, 6)]
    public void BusAddressAndFastRomSelectTheNominalCpuAccessTime(int address, bool fast, int expected)
    {
        Assert.Equal(expected, SnesCpuBusTiming.GetAccessMasterCycles(address, fast));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0x1000000)]
    public void InvalidBusAddressesAreRejected(int address)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SnesCpuBusTiming.GetAccessMasterCycles(address));
    }

    [Fact]
    public void EmptyDmaMaskHasNoSetupOrResumeWork()
    {
        Assert.Equal(new SnesDmaWork(0, 0, 0), SnesDmaTiming.GetWork(0, 8, []));
    }

    [Fact]
    public void OamTransferSeparatesSetupDataAndResumeAlignment()
    {
        Assert.Equal(new SnesDmaWork(8, 4368, 8), SnesDmaTiming.GetWork(0, 8, [544]));
        Assert.Equal(4384, SnesDmaTiming.GetWork(0, 8, [544]).TotalMasterCycles);
        Assert.Equal(new SnesDmaWork(6, 4368, 2), SnesDmaTiming.GetWork(2, 8, [544]));
        Assert.Equal(4376, SnesDmaTiming.GetWork(2, 8, [544]).TotalMasterCycles);
    }

    [Fact]
    public void InternalSixClockCycleUsesItsOwnResumeAlignment()
    {
        Assert.Equal(new SnesDmaWork(4, 4112, 6), SnesDmaTiming.GetWork(4, 6, [512]));
        Assert.Equal(4122, SnesDmaTiming.GetWork(4, 6, [512]).TotalMasterCycles);
        Assert.Equal(4116, SnesDmaTiming.GetWork(6, 6, [512]).TotalMasterCycles);
    }

    [Fact]
    public void StartupIsSharedAndEveryEnabledChannelPaysItsOwnSetup()
    {
        Assert.Equal(new SnesDmaWork(8, 48, 8), SnesDmaTiming.GetWork(0, 8, [1, 2]));
        Assert.Equal(64, SnesDmaTiming.GetWork(0, 8, [1, 2]).TotalMasterCycles);
    }

    [Fact]
    public void ZeroSizeRegisterTransfers65536BytesAndEightChannelsDoNotOverflow()
    {
        Assert.Equal(524320, SnesDmaTiming.GetWork(0, 8, [0]).TotalMasterCycles);
        Assert.Equal(4194392, SnesDmaTiming.GetWork(0, 8, new ushort[8]).TotalMasterCycles);
    }

    [Theory]
    [InlineData(-1, 8)]
    [InlineData(1, 8)]
    [InlineData(8, 8)]
    [InlineData(0, 0)]
    [InlineData(0, 7)]
    [InlineData(0, 16)]
    public void InvalidCpuClockContextsAreRejected(int phase, int cycle)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SnesDmaTiming.GetWork(phase, cycle, [1]));
    }

    [Fact]
    public void MoreThanEightDmaChannelsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SnesDmaTiming.GetWork(0, 8, new ushort[9]));
    }
}
