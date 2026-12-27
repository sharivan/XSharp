using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapPortTransferTests
{
    [Theory]
    [InlineData(X2BootstrapService.Transfer00, 2803, 2, 0, 843902)]
    [InlineData(X2BootstrapService.Transfer01, 7054, 1, 0, 2121018)]
    [InlineData(X2BootstrapService.Transfer02, 24244, 3, 1, 7279610)]
    [InlineData(X2BootstrapService.Selector11, 356, 1, 0, 111618)]
    public void ImmediateResponsesGiveOnlyTheCpuLowerBound(X2BootstrapService service, int opaqueBytes,
        int blocks, int crossings, int clocks)
    {
        var work = X2PortTransferWork.ForBootstrapService(service);
        int sum = work.EntryMasterCycles;
        int headers = 0, acknowledgements = 0;
        while (work.Boundary != X2PortTransferPoll.Completed)
        {
            if (work.Boundary == X2PortTransferPoll.Header)
                headers++;
            if (work.Boundary == X2PortTransferPoll.Data)
                acknowledgements++;
            sum += work.Advance(acknowledged: true);
        }
        Assert.Equal(blocks + 1, headers);
        Assert.Equal(opaqueBytes, acknowledgements);
        Assert.Equal(opaqueBytes, work.BytesSent);
        Assert.Equal(crossings, work.BankCrossings);
        Assert.Equal(clocks, sum);
        Assert.Equal(clocks, work.IntrinsicMasterCycles);
        Assert.Throws<InvalidOperationException>(() => work.Advance(true));
    }

    [Fact]
    public void EveryRetryLeavesTheTransferCursorAndSequenceAlone()
    {
        var work = new X2PortTransferWork(1, 0xFFF9, [2]);
        Assert.Equal(2940, work.EntryMasterCycles);
        Assert.Equal(X2PortTransferPoll.Shadow, work.Boundary);
        Assert.Equal(52, work.Advance(false));
        Assert.Equal(146, work.Advance(true));
        Assert.Equal(X2PortTransferPoll.Ready, work.Boundary);
        Assert.Equal(180, work.Advance(false));
        Assert.Equal(782, work.Advance(true));
        Assert.Equal(X2PortTransferPoll.Header, work.Boundary);
        Assert.Equal(0xFFFD, work.SourceAddress);
        Assert.Equal(52, work.Advance(false));
        Assert.Equal(450, work.Advance(true));
        Assert.Equal(X2PortTransferPoll.Data, work.Boundary);
        Assert.Equal(1, work.BytesSent);
        Assert.Equal(0xFFFF, work.SourceAddress); // The next byte is prefetched before comparison.
        Assert.Equal(52, work.Advance(false));
        Assert.Equal(52, work.Advance(false));
        Assert.Equal(1, work.BytesSent);
        Assert.Equal(0xFFFF, work.SourceAddress);
        Assert.Equal(170, work.Advance(true));
        Assert.Equal(2, work.BytesSent);
        Assert.Equal(804, work.Advance(true)); // Final echo, token and header crossing the bank.
        Assert.Equal(0x8003, work.SourceAddress);
        Assert.Equal(1, work.BankCrossings);
        Assert.Equal(X2PortTransferPoll.Header, work.Boundary);
        Assert.Equal(182, work.Advance(true));
        Assert.Equal(X2PortTransferPoll.Completed, work.Boundary);
    }

    [Theory]
    [InlineData(1, 2534)]
    [InlineData(2, 2834)]
    [InlineData(253, 78172)] // $8402 repeats ADC to avoid a zero token.
    [InlineData(254, 78434)]
    public void SelectorZeroSkipsTheShadowAndAddsOneExtraBranchOnlyAtTokenWrap(int size, int clocks)
    {
        var work = new X2PortTransferWork(0, 0x8000, [(ushort) size]);
        Assert.Equal(X2PortTransferPoll.Ready, work.Boundary);
        Assert.Equal(502, work.EntryMasterCycles);
        while (work.Boundary != X2PortTransferPoll.Completed)
            work.Advance(true);
        Assert.Equal(clocks, work.IntrinsicMasterCycles);
    }

    [Fact]
    public void AFinalPrefetchAcrossTheBankCostsOneExtraCursorAdvance()
    {
        var work = new X2PortTransferWork(0, 0xFFFA, [2]);
        work.Advance(true);
        Assert.Equal(506, work.Advance(true));
        Assert.Equal(1, work.BankCrossings);
        Assert.Equal(0x8000, work.SourceAddress);
        Assert.Equal(170, work.Advance(true));
        Assert.Equal(748, work.Advance(true));
        Assert.Equal(182, work.Advance(true));
        Assert.Equal(2834 + 56, work.IntrinsicMasterCycles);
    }

    [Fact]
    public void SelectorCostSeparatesIndexedCrossingsFromTheTransferItself()
    {
        Assert.Equal(198, X2PortSelectorWork.StartNonzeroHead(0x11, 0x24));
        Assert.Equal(220, X2PortSelectorWork.Visit(0x24, terminal: true));
        Assert.Equal(198 + 196, X2PortSelectorWork.StartNonzeroHead(0x1E, 0x78, longWrapper: true));
        Assert.Equal(148, X2PortSelectorWork.Visit(0x77, terminal: false));
        Assert.Equal(154, X2PortSelectorWork.Visit(0x78, terminal: false));
        Assert.Equal(226, X2PortSelectorWork.Visit(0x78, terminal: true));
        Assert.Equal(204, X2PortSelectorWork.StartNonzeroHead(0x25, 0xA2));
        Assert.Equal(210, X2PortSelectorWork.StartNonzeroHead(0x89, 0x79));
        Assert.Equal(64, X2PortSelectorWork.AfterDependent);
        Assert.Equal(108, X2PortSelectorWork.AfterLongWrapper);
    }

    [Fact]
    public void MalformedMetadataAndUnrelatedServicesAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new X2PortTransferWork(0, 0x7FFF, []));
        Assert.Throws<ArgumentException>(() => new X2PortTransferWork(1, 0x8000, [2, 0, 1]));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X2PortTransferWork.ForBootstrapService(X2BootstrapService.Diagnostic));
    }
}
