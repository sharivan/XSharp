using System.IO.Compression;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PendingPortBlockTests
{
    private const long Origin = 2228483912;
    private static X2PortState Registers => new(5771, 0x7435, 0x7B, 139112168);
    private static byte[] Memory()
    {
        byte[] ram = new byte[8192];
        ram[0] = 0x53;
        ram[2] = 0xF9;
        ram[0x12] = 11;
        ram[0x9CE] = 255;
        return ram;
    }

    [Fact]
    public void TheSavedDebtStraddlesTheFirstReplyAndWritesWinAtEqualTime()
    {
        Assert.Equal(2, Registers.CpuDebt(Origin));
        var receiver = new X2ActivePortReceiver(Registers, Origin, 2);
        X2PortComparison cmp = new(0x53, X2PortTransferPoll.Data, 2, 5896, 124, 124, 0, default, Origin + 746, null);
        Assert.False(receiver.Compare(cmp));
        Assert.Equal(Origin + 747, receiver.VisibleAt);
        Assert.True(receiver.Compare(cmp with { Retries = 1, SampleAt = Origin + 748 }));
        long first = 3 + 7 * X2PortState.CpuRate;
        long period = 16 * X2PortState.CpuRate;
        Assert.Equal(first, X2ActivePortReceiver.NextRead(3, first - 1));
        Assert.Equal(first, X2ActivePortReceiver.NextRead(3, first));
        Assert.Equal(first + period, X2ActivePortReceiver.NextRead(3, first + 1));
        Assert.Equal(first + period, X2ActivePortReceiver.NextRead(3, first + period));
    }

    [Fact]
    public void DisagreementWithTheInterruptedOperationIsNotAColdStart()
    {
        var ram = Memory();
        foreach (var state in new[]
        {
            Registers with { Echo = 124 }, Registers with { Cursor = 0x7434 }, Registers with { Remaining = 0 },
            Registers with { ReceiverClock = 139112169 }, Registers with { ReceiverClock = -1 }
        })
            Assert.Null(X2PendingPortBlock.Resume(Origin, state, ram));
        Assert.Null(X2PendingPortBlock.Resume(Origin + 2, Registers, ram));
        foreach (int address in new[] { 0, 2, 0x12, 0x9CE })
        {
            ram[address] ^= 1;
            Assert.Null(X2PendingPortBlock.Resume(Origin, Registers, ram));
            ram[address] ^= 1;
        }
    }

    [Fact]
    public void AllPollsAndInterruptReturnsComeFromTheTwoSavedClocks()
    {
        var block = X2PendingPortBlock.Resume(Origin, Registers, Memory());
        Assert.NotNull(block);
        Check(block);
    }

    [Fact]
    public void OmittingOnlyTheUnchargedReceiverIntervalChangesTheSeventhStore()
    {
        static List<int> Attempts(int receiverDebt)
        {
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(Origin);
            var source = new X2PortTransferWork(0x53, 0xF3A2, [4, 6, 5896]);
            var cpu = X2PortInterruptClock.ResumeLastBlock(clock, source, Registers)!;
            var receiver = new X2ActivePortReceiver(Registers, Origin, receiverDebt);
            List<int> counts = [];
            while (counts.Count < Registers.Remaining)
            {
                if (cpu.AwaitingNmi) cpu.ResumeInterrupt();
                var comparison = cpu.Comparison;
                bool ready = receiver.Compare(comparison);
                if (ready) counts.Add(checked((int)comparison.Retries + 1));
                cpu.Advance(ready);
            }
            return counts;
        }

        var correct = Attempts(2);
        var late = Attempts(0);
        Assert.Equal(correct.Take(6), late.Take(6));
        Assert.Equal((12, 13), (correct[6], late[6]));
        Assert.Equal(474, correct.Zip(late).Count(t => t.First != t.Second));
    }

    private sealed class MovieTheoryAttribute : TheoryAttribute
    {
        public MovieTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES to the private trilogy recordings.";
        }
    }

    [MovieTheory]
    [InlineData("Moth Stage (begin with neons)")]
    [InlineData("Moth Stage (begin with burner)")]
    public void ResumeWithoutPlayingOrReadingLaterInputs(string name)
    {
        using var archive = ZipFile.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, name + ".bk2"));
        var state = BizHawkStart.TryRead("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C",
            archive.GetEntry("Core.bin.zst")!);
        Assert.NotNull(state);
        Assert.Equal(Registers, state.InitialX2Port);
        var block = X2PendingPortBlock.Resume(state);
        Assert.NotNull(block);
        Check(block);
    }

    private static void Check(X2PendingPortBlock block)
    {
        List<ushort> returns = [];
        List<int> attempts = [];
        int header = 0;
        void Observe(X2PortComparison comparison, bool acknowledged)
        {
            if (!acknowledged) return;
            int count = checked((int)comparison.Retries + 1);
            if (comparison.Poll == X2PortTransferPoll.Data) attempts.Add(count);
            else header = count;
        }
        while (!block.Complete)
        {
            returns.Add(block.ReturnAddress);
            Assert.InRange(returns.Count, 1, 20);
            block.Advance(Observe);
            if (returns.Count == 1) Assert.Equal(Origin + 114, block.LastVector);
        }
        Assert.Equal(16, block.Interrupts);
        Assert.Equal(0x83DF, returns[0]);
        Assert.Equal(7, returns.Count(pc => pc == 0x83EB));
        Assert.Equal(8, returns.Count(pc => pc == 0x83EE));
        Assert.Equal(5772, attempts.Count);
        Assert.Equal(15, attempts[^1]);
        attempts.RemoveAt(attempts.Count - 1);
        Assert.Equal(29, header);
        Assert.Equal(71669, attempts.Sum());
        Assert.Equal(12, attempts[6]);
        Assert.Equal(new[] { 1, 0, 0, 0, 3, 1, 7, 3, 1, 1, 9, 3235, 2504, 6 },
            Enumerable.Range(1, 14).Select(n => attempts.Count(v => n == v)));
        Assert.Equal(0, block.WordsRemaining);
        Assert.Equal(1, block.BankCrossings);
        Assert.Equal(5247820, block.CpuWork - 42);
        Assert.Equal(Origin + 5406380, block.ReturnInstruction);
        Assert.Equal(Origin + 5406380 + 42, block.Clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => block.Advance());
    }
}
