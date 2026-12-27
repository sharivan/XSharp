using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2StageEntryPortTests
{
    [Fact]
    public void TheNormalStageFiveSelectorWaitsAtEveryComparisonIncludingTheLastHeader()
    {
        var port = new X2StageEntryPort();
        int work = port.EntryMasterCycles;
        int bytes = 0;
        List<byte> selectors = [];
        for (int i = 0; port.Poll != X2PortTransferPoll.Completed; i++)
        {
            Assert.True(i < 20000);
            var before = port.Poll;
            if (before == X2PortTransferPoll.Shadow)
                selectors.Add(port.Selector);
            if (before == X2PortTransferPoll.Data)
                bytes++;
            if (i < 4)
            {
                Assert.Equal(before == X2PortTransferPoll.Ready ? 180 : 52, port.Advance(false));
                Assert.Equal(before, port.Poll);
            }
            work += port.Advance(true);
        }
        Assert.Equal(new byte[] { 0x4E, 0x50, 0x51, 0x55, 0x5B, 0x13 }, selectors);
        Assert.Equal(17820, bytes);
        // CPU-only lower bound. Failed polls above are checked separately.
        Assert.Equal(5383298, work);
        Assert.Throws<InvalidOperationException>(() => port.Advance(true));
    }
}
