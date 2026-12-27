using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PortReceiverTimingTests
{
    [Fact]
    public void TwoByteBlockExposesOnlyThePhysicalBusTimesAndFraming()
    {
        var host = new Clocked(0x8000, [2]);
        var initial = host.Current;
        Assert.Equal(X2PortTransferPoll.Ready, initial.Poll);
        Assert.Equal(default(X2PortWrites), initial.Writes);
        Assert.Equal(528, initial.SampleAt);
        Assert.Equal(534L, initial.HighSampleAt);
        Assert.True(host.TryAdvancePort(_ => new X2PortVisibility(528, 534)));

        var header = host.Current;
        Assert.Equal(X2PortTransferPoll.Header, header.Poll);
        Assert.Equal((byte) 0xCC, header.Token);
        Assert.Equal(2, header.BlockLength);
        Assert.Equal(new X2PortWrites(1324, 1250, 1166, 1080), header.Writes);
        Assert.Equal(1350, header.SampleAt);
        Assert.Null(header.HighSampleAt);
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(26)));

        var first = host.Current;
        Assert.Equal(X2PortTransferPoll.Data, first.Poll);
        Assert.Equal(0, first.ByteIndex);
        Assert.Equal((byte) 0, first.Token);
        Assert.Equal(new X2PortWrites(1586, 1592, null, null), first.Writes);
        Assert.Equal(1800, first.SampleAt); // Prefetch precedes this comparison.
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(214)));

        var final = host.Current;
        Assert.Equal(1, final.ByteIndex);
        Assert.Equal((byte) 1, final.Token);
        Assert.Equal(new X2PortWrites(1886, 1892, null, null), final.Writes);
        Assert.Equal(2010, final.SampleAt); // No prefetch. Refresh follows the word store.
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(84 + 40)));

        var terminal = host.Current;
        Assert.Equal(1, terminal.BlockIndex);
        Assert.Equal(0, terminal.BlockLength);
        Assert.Equal((byte) 5, terminal.Token);
        Assert.Equal(new X2PortWrites(2732, 2658, 2574, 2488), terminal.Writes);
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(26)));
        Assert.Null(host.PortComparison);
        Assert.Equal(2914, host.Clock.MasterCycles); // 2834 intrinsic + two refreshes.
        Assert.Throws<InvalidOperationException>(() => host.TryAdvancePort(_ => null));
    }

    [Fact]
    public void MissingVisibilityStopsAndTheReadyWordRequiresBothMatchingStrobes()
    {
        var host = new Clocked(0x8000, [1], horizontal: 4);
        var check = host.Current;
        Assert.Equal(532, check.SampleAt);
        Assert.Equal(578L, check.HighSampleAt); // The refresh begins between these reads.
        Assert.False(host.TryAdvancePort(_ => null));
        Assert.Throws<InvalidOperationException>(() => check.AfterWrite(0, 0));
        Assert.Throws<ArgumentException>(() => host.TryAdvancePort(_ => new X2PortVisibility(0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => host.TryAdvancePort(_ => new X2PortVisibility(-1, 0)));
        Assert.Equal(check, host.Current);
        Assert.Equal(506, host.Clock.MasterCycles);

        // A ready high byte cannot repair the earlier failed low read.
        Assert.True(host.TryAdvancePort(_ => new X2PortVisibility(533, 534)));
        Assert.Equal(X2PortTransferPoll.Ready, host.Current.Poll);
        Assert.Equal(680L, host.Current.Writes.Port0);
        Assert.Equal(1, host.Current.Retries);
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(72, 79)));
        Assert.Equal(860L, host.Current.Writes.Port0); // $83BB resubmits the mode.
        Assert.Equal(2, host.Current.Retries);
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(72, 78)));
        Assert.Equal(X2PortTransferPoll.Header, host.Current.Poll);
        Assert.Equal(0, host.Current.Retries);
    }

    [Fact]
    public void FailedHeaderAndDataPollsKeepTheirOriginalWriteAndDoNotRepeatThePrefetch()
    {
        var host = new Clocked(0xFFFA, [2]);
        host.AdvancePort(true);
        var header = host.Current;
        Assert.Throws<ArgumentException>(() => host.TryAdvancePort(r => r.AfterWrite(0, 0)));
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(27)));
        Assert.Equal(header.Writes, host.Current.Writes);
        Assert.Equal(header.SampleAt + 52, host.Current.SampleAt);
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(27)));
        var first = host.Current;
        // The prefetched byte crosses the bank and a refresh falls inside CMP.
        Assert.Equal(214L + 56 + 40, first.SampleAt - first.Writes.Port0!.Value);
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(311)));
        Assert.Equal(first.Writes, host.Current.Writes);
        Assert.Equal(first.ByteIndex, host.Current.ByteIndex);
        Assert.Equal(1, host.Current.Retries);
        Assert.True(host.TryAdvancePort(r => r.AfterWrite(311)));
        Assert.Equal(1, host.Current.ByteIndex);
        Assert.Equal(0, host.Current.Retries);
    }

    [Fact]
    public void AHeaderCrossingAfterTheHighDestinationDefersOnlyTheLaterWrites()
    {
        var host = new Clocked(0xFFFC, [1]);
        host.AdvancePort(true);
        Assert.Equal(new X2PortWrites(1380, 1306, 1222, 1080), host.Current.Writes);
        host.AdvancePort(true);
        Assert.Equal(84L, host.Current.SampleAt - host.Current.Writes.Port0!.Value);
    }

    [Theory]
    [InlineData(253, 4)]
    [InlineData(254, 1)]
    [InlineData(256, 3)]
    [InlineData(257, 4)]
    public void EachNewBlockHasItsOwnSequenceAndAHeaderTokenDerivedFromTheLastEcho(int length, int token)
    {
        var host = new Clocked(0x8100, [(ushort) length, 1]);
        host.AdvancePort(true);
        host.AdvancePort(true);
        for (int i = 0; i < length; i++)
        {
            Assert.Equal(i, host.Current.ByteIndex);
            Assert.Equal(unchecked((byte) i), host.Current.Token);
            host.AdvancePort(true);
        }
        Assert.Equal(1, host.Current.BlockIndex);
        Assert.Equal((byte) token, host.Current.Token);
        host.AdvancePort(true);
        Assert.Equal((byte) 0, host.Current.Token);
        Assert.Equal(0, host.Current.ByteIndex);
    }

    [Fact]
    public void ADisplayCrossingCannotSeparateTheTwoBusWritesOfOneSta()
    {
        const int edge = 225 * 1364;
        var host = new Clocked(0x8000, [2], line: 223, horizontal: 1138);
        host.AdvancePort(true);
        host.AdvancePort(true);
        Assert.Equal(1, host.Interrupts);
        Assert.Equal(new X2PortWrites(edge - 4, edge + 2, null, null), host.Current.Writes);
        Assert.True(host.Current.SampleAt > edge + 2380);
    }

    [Fact]
    public void OpeningRequestsCarryARealShadowRetryThroughTheFiveSelectors()
    {
        static X2OpeningListRequest List(byte selector) =>
            new(selector, new(0x018000, 7), new byte[] { 64, 42, 24, 1 }, 4);

        var clock = new SnesNtscCpuClock(225 * 1364, 0, 225);
        X2OpeningWorkClock.NormalNmi(clock, [], []);
        var opening = new X2OpeningScheduler(List, clock, new RNG(), default, 0);
        for (int n = 0; n < 32 && opening.Boundary == X2OpeningBoundary.Field; n++)
            opening.AdvanceField(Keys.NONE);
        Assert.Equal(X2OpeningBoundary.PointCommand, opening.Boundary);
        opening.StartPortRequest();
        List<byte> selectors = [];
        int interrupts = opening.Nmis;
        for (int n = 0; n < 15000 && opening.Boundary != X2OpeningBoundary.PointCommand; n++)
        {
            if (opening.Boundary == X2OpeningBoundary.Field)
            {
                Assert.Null(opening.PortComparison);
                opening.AdvanceField(Keys.START);
                continue;
            }
            Assert.True(opening.TryAdvancePort(check =>
            {
                if (check.Poll == X2PortTransferPoll.Shadow && check.Retries == 0)
                {
                    selectors.Add(check.Selector);
                    return new X2PortVisibility(check.SampleAt + 2);
                }
                // Synthetic latches only. No receiving-device speed is assumed.
                return new X2PortVisibility(0, check.HighSampleAt.HasValue ? 0L : null);
            }));
        }
        Assert.Equal(new byte[] { 0x4D, 0x50, 0x53, 0x56, 0x25 }, selectors);
        Assert.Equal(X2OpeningBoundary.PointCommand, opening.Boundary);
        Assert.True(opening.Nmis > interrupts);
    }

    private sealed class Clocked : IX2PortTransferOwner
    {
        private readonly X2PortTransferWork work;
        public SnesNtscCpuClock Clock { get; }
        public int Interrupts { get; private set; }
        public X2PortComparison? PortComparison => work.Boundary == X2PortTransferPoll.Completed
            ? null : work.CompareAt(Clock);
        public X2PortComparison Current => PortComparison!.Value;

        public Clocked(ushort header, ushort[] blocks, int line = 0, int horizontal = 0)
        {
            Clock = new(line * 1364 + horizontal, horizontal, line);
            work = new(0, header, blocks);
            Run(work.EntryMasterCycles);
        }

        public void AdvancePort(bool acknowledged) => Run(work.Advance(acknowledged));

        private void Run(int cycles)
        {
            while (!work.RunUntilVBlank(Clock, ref cycles))
            {
                X2OpeningWorkClock.BusyNmi(Clock);
                Interrupts++;
            }
        }
    }
}
