using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PortAdmissionTests
{
    private const long Master = 2228483912;
    private static X2PortState Registers => new(5771, 0x7435, 0x7B, 139112168);

    private static byte[] Memory()
    {
        byte[] ram = new byte[8192];
        ram[0] = 0x53;
        ram[2] = 0xF9;
        ram[0x11] = 0x80;
        ram[0x12] = 11;
        ram[0x9CE] = 0xFF;
        ReadOnlySpan<byte> returns = [0x97, 0x84, 41, 0x74, 0x84, 0x12, 0x3D, 0x96];
        returns.CopyTo(ram.AsSpan(0x136));
        return ram;
    }

    [Fact]
    public void DifferentStacksAndBusySlotsDoNotUseTheShortReturn()
    {
        var ram = Memory();
        foreach (int index in new[] { 0x11, 0x136, 0x138, 0x139, 0x13B, 0x13D, 0x40, 0xE0, 0xA0, 0xA1, 0xA3 })
        {
            ram[index] ^= 1;
            Assert.Null(X2PortAdmission.Resume(Master, Registers, 7313, ram));
            ram[index] ^= 1;
        }
        foreach (int pulse in new[] { -1, 0, 16385 })
            Assert.Null(X2PortAdmission.Resume(Master, Registers, pulse, ram));
    }

    [Fact]
    public void IdleComparisonRetriesWhenTheModeChangesBetweenLoadAndCompare()
    {
        const long c = X2PortState.CpuRate;
        Assert.Equal(137 * c, X2PortModeReceiver.ReadMode(0, 137 * c, 300));
        Assert.Equal(161 * c, X2PortModeReceiver.ReadMode(0, 137 * c + 1, 300));
        Assert.Equal(161 * c, X2PortModeReceiver.ReadMode(0, 145 * c, 300));
        Assert.Equal(229 * c, X2PortModeReceiver.ReadMode(0, 145 * c + 1, 300));
        Assert.Throws<NotSupportedException>(() => X2PortModeReceiver.ReadMode(0, 137 * c, 90));
        Assert.Equal(80 * c, X2PortModeReceiver.FirstHeader(0, 7 * c));
        Assert.Equal(100 * c, X2PortModeReceiver.FirstHeader(0, 7 * c + 1));
    }

    [Fact]
    public void ControlBytesSurviveDirtyPageMovementButNotStaleEchoOrTimerFlags()
    {
        const int status = 0x10C, dirty = status + 0xC568, data = dirty + 0xC568;
        var state = new byte[data + 4096 * 5 + 149];
        foreach (int i in new[] { 0x20, 0x22D, 0x477, 0x5BE, 0x5CE })
        {
            state[status + i] = 2;
            state[dirty + i] = 1;
        }
        int address = data + 4096 + 0xE0, memory = data + 4 * 4096 + 0x628;
        var smp = state.AsSpan(address);
        smp[13] = 202;
        smp[0x85] = 0xBB;
        smp[0x86] = state[data + 3 * 4096 + 0x46A] = 1;
        BinaryPrimitives.WriteUInt32LittleEndian(smp[0x7C..], 0x01000100);
        ReadOnlySpan<byte> timer = [111, 0, 35, 1, 0, 1, 64];
        timer.CopyTo(smp[0x8C..]);
        ReadOnlySpan<byte> stack = [0x7B, 4, 0xF9, 0xFC, 2];
        stack.CopyTo(state.AsSpan(memory + 257 + 202));
        Assert.Equal(7313, BsnesCx4Waterbox.FirstReceiverPulse(state));
        foreach (int offset in new[] { address + 13, address + 0x85, address + 0x86,
            address + 0x7C, address + 0x8D, address + 0x91, address + 0x92,
            memory + 0xC3, memory + 257 + 202, memory + 259 + 202, memory + 261 + 202, status + 0x5BE })
        {
            state[offset] ^= 1;
            Assert.Null(BsnesCx4Waterbox.FirstReceiverPulse(state));
            state[offset] ^= 1;
        }
    }

    [Fact]
    public void ControlStateAndBothClocksSufficeWithoutPrivateData()
    {
        var admission = X2PortAdmission.Resume(Master, Registers, 7313, Memory());
        Assert.NotNull(admission);
        Check(admission);
    }

    [Fact]
    public void ReadyContinuesOnTheSavedClockWithoutAnImage()
    {
        var ram = Memory();
        ram[0x9CB] = byte.MaxValue;
        var incoming = X2PortAdmission.Resume(Master, Registers, 7313, ram);
        Assert.NotNull(incoming);
        while (!incoming.Admitted) incoming.Advance();
        var ready = new X2ReadyAdmission(incoming, 512, 0xA0, 26);
        Assert.Equal(byte.MaxValue, ready.TaskCounter);
        Assert.Equal(23, incoming.InitialPostRelease);
        Assert.Equal(incoming.InitialPostRelease, ready.InitialPostRelease);
        Assert.Equal(24, ready.FirstPost);
        for (int i = 0; i < 166; ++i)
        {
            ready.Advance([]);
            Assert.Equal((byte)i, ready.TaskCounter);
        }
        Assert.True(ready.PlayerRequested);
        Assert.Same(incoming.Clock, ready.Clock);
        Assert.Equal(501306L, ready.RetryCycles);
        Assert.Equal(2295681110L, ready.Admission);
        Assert.Equal(2295684706L, ready.ControllerEntry);
        Assert.Equal(2295685302L, ready.Clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => ready.Advance([]));
    }

    private sealed class WithMoviesAttribute : TheoryAttribute
    {
        public WithMoviesAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES to the private recordings.";
        }
    }

    private sealed class WithImageAttribute : FactAttribute
    {
        public WithImageAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA image.";
        }
    }

    [WithImage]
    public void CheckDirectoryWithOnlySelectorPointersAndBlockCounts()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(image)));
        Assert.Equal(0xFF5A, BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(6 * 32768 + 0x88 + 42)));
        void Selection(byte id, int bank, int pointer, params int[] lengths)
        {
            int entry = 9 * 32768 + 3 * id;
            Assert.Equal(bank, image[entry + 2] + 9);
            Assert.Equal(pointer, BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(entry)) | 0x8000);
            int at = bank * 32768 + (pointer & 0x7FFF);
            foreach (int length in lengths)
            {
                Assert.Equal(length, BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(at)));
                at += length + 4;
            }
            Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(at)));
        }
        Selection(0x53, 11, 0xF3A2, 4, 6, 5896);
        Selection(0x5A, 12, 0xB51D, 12, 548);
        Selection(0x12, 10, 0x87F4, 1934);
    }

    [WithMovies]
    [InlineData("Moth Stage (begin with neons)")]
    [InlineData("Moth Stage (begin with burner)")]
    public void BothEntrancesReachTheFirstUnblockedAdmissionFromTheInitialState(string name)
    {
        using var movie = ZipFile.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, name + ".bk2"));
        var state = BizHawkStart.TryRead("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C",
            movie.GetEntry("Core.bin.zst")!);
        Assert.NotNull(state);
        Assert.Equal(7313, state.InitialX2ReceiverPulse);
        var admission = X2PortAdmission.Resume(state);
        Assert.NotNull(admission);
        Check(admission);
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X2_TASKS")]
    [InlineData("Moth Stage (begin with neons)")]
    [InlineData("Moth Stage (begin with burner)")]
    public void EveryBlockedTransferInterruptReachesThePostGate(string name)
    {
        var stage = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_TASKS")!, name);
        using var movie = ZipFile.OpenRead(Path.Combine(stage, "recording.bk2"));
        var start = BizHawkStart.TryRead("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C",
            movie.GetEntry("Core.bin.zst")!);
        Assert.NotNull(start);
        var incoming = X2PortAdmission.Resume(start);
        Assert.NotNull(incoming);
        List<(int Display, int Site, long Tick, int Return)> expected = [];
        while (!incoming.Admitted)
        {
            int interrupted = incoming.ReturnAddress;
            incoming.Advance();
            if (incoming.Admitted) break;
            int display = incoming.Interrupts;
            expected.Add((display, 0x7E2000, incoming.LastVector, interrupted));
            expected.Add((display, 0x7E2027, incoming.LastBlocked.Gate, 0));
            expected.Add((display, 0x7E2034, incoming.LastBlocked.Post, 0));
            expected.Add((display, 0x7E2042, incoming.LastBlocked.Return, interrupted));
            if (incoming.ClearPost is long cleared)
                expected.Add((display, 0x812B, cleared, 0));
        }

        var observed = File.ReadLines(Path.Combine(stage, "tasks.csv")).Skip(1)
            .Select(line => line.Split(','))
            .Select(f => (Display: int.Parse(f[0]), Site: int.Parse(f[1]), Tick: long.Parse(f[2]), Return: int.Parse(f[13])))
            .TakeWhile(row => row.Display < incoming.Interrupts)
            .Where(row => row.Site is 0x7E2000 or 0x7E2027 or 0x7E2034 or 0x7E2042 or 0x812B or 0x8105)
            .Select(row => (row.Display, row.Site, row.Tick, row.Site is 0x7E2000 or 0x7E2042 ? row.Return : 0))
            .ToList();
        Assert.Equal(93, observed.Count);
        Assert.Equal(observed, expected);
    }

    private static void Check(X2PortAdmission admission)
    {
        List<int> modes = [], headers = [], drains = [];
        List<long> actual = [], high = [], boundaries = [];
        List<ushort> returns = [];
        int words = 0, polls = 0;
        void Compare(X2PortComparison cmp, bool ok, long visible, long highRewrite)
        {
            if (!ok) return;
            int attempts = checked((int)cmp.Retries + 1);
            switch (cmp.Poll)
            {
                case X2PortTransferPoll.Ready:
                    modes.Add(attempts);
                    high.Add(highRewrite - cmp.HighSampleAt!.Value);
                    break;
                case X2PortTransferPoll.Header:
                    headers.Add(attempts);
                    if (cmp.BlockIndex == 0)
                    {
                        long at = cmp.Writes.Port0!.Value;
                        boundaries.Add((visible - at + 1) & ~1L);
                        actual.Add(cmp.SampleAt - at);
                    }
                    break;
                case X2PortTransferPoll.Data:
                    if (cmp.ByteIndex + 1 == cmp.BlockLength) drains.Add(attempts);
                    else { polls += attempts; words++; }
                    break;
            }
        }
        while (!admission.Admitted)
        {
            returns.Add(admission.ReturnAddress);
            Assert.InRange(returns.Count, 1, 32);
            admission.Advance(Compare);
        }
        Assert.Equal(new[] { 468, 438 }, modes);
        Assert.Equal(new long[] { 54, 48 }, high);
        Assert.Equal(new long[] { 770, 934 }, boundaries);
        Assert.Equal(new long[] { 794, 950 }, actual);
        Assert.Equal(new[] { 29, 15, 18, 29, 18, 28 }, headers);
        Assert.Equal(new[] { 15, 14, 16, 15 }, drains);
        Assert.Equal((8265, 102606), (words + drains.Count - 1, polls));
        Assert.Equal(24, admission.Interrupts);
        Assert.Equal(0x8103, returns[^1]);
        Assert.Single(returns, pc => pc == 0x83CA);
        Assert.DoesNotContain((ushort)0, returns);
        Assert.Equal(Master + 8231784 - 12368 + 118, admission.LastVector);
        Assert.Equal(Master + 8231784, admission.Clock.MasterCycles);
        Assert.Equal(7990384, admission.UsableCycles);
        Assert.Throws<InvalidOperationException>(() => admission.Advance());
    }
}
