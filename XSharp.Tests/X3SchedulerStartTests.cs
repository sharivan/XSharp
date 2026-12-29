using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public sealed class X3SchedulerStartTests
{
    private const int Page = 4096, Status = 0x10C, Dirty = Status + 0xC568, Data = Dirty + 0xC568;
    private const int Cpu = Data + 4096, Thread = Data + 8192;
    private const long Master = 6686982128, Secondary = 979999368;

    private static byte[] Waiting(int pending = 2)
    {
        var state = new byte[Data + 6 * Page + 149];
        foreach (int i in new[] { 0x22D, 0x5AE, 0xA674, 0xA680, 0xA68C, 0xA698 })
        {
            state[Status + i] = i <= 0x5AE ? (byte)2 : (byte)5;
            state[Dirty + i] = 1;
        }
        void Write(int at, long value) => BinaryPrimitives.WriteInt64LittleEndian(state.AsSpan(at), value);
        Write(Data + 0x100, X2PortState.ReceiverRate);
        Write(Data + 0x108, Secondary + (pending - 2) * X2PortState.ReceiverRate);
        Write(Cpu + 0x438, X2PortState.CpuRate);
        Write(Cpu + 0x3F8, 0x8107);
        Write(Cpu + 0x3FC, 0xABCD00230045);
        Write(Cpu + 0x418, 0x8106);
        Write(Cpu + 0x404, 0x02FF);
        new byte[] { 6, 0, 1, 1, 0, 1, 1, 0, 0, 0 }.CopyTo(state, Cpu + 0x408);
        Write(Thread + 0xEC8, 0x36F00000000 + 0x10EBB8);
        Write(Thread + 0xF28, 0x36F00000000 + 0x11EB17);
        return state;
    }

    [Fact]
    public void TheTakenWaitNeedsTheTrailingFetchAndVerifiedClockDebt()
    {
        var state = Waiting();
        Assert.Equal(new X3SchedulerWait(16, 0x45, 0x23, 0xABCD),
            BsnesCx4Waterbox.PendingX3Branch(state, Master));
        Assert.Equal(14, BsnesCx4Waterbox.PendingX3Branch(Waiting(4), Master)?.Clocks);
        Assert.Null(BsnesCx4Waterbox.PendingX3Branch(Waiting(0), Master));
        Assert.Null(BsnesCx4Waterbox.PendingX3Branch(Waiting(6), Master));
        Assert.Null(BsnesCx4Waterbox.PendingX3Branch(state, -1));
        foreach (int offset in new[] { Status + 0x5AE, Dirty + 0x5AE, Dirty + 0x22D, Dirty + 0xA674,
            Status + 0xA680, Dirty + 0xA686, Dirty + 0xA68C, Dirty + 0xA698, Dirty + 0xA6A4,
            Data + 0x100, Data + 0x108, Cpu + 0x3F8, Cpu + 0x418, Cpu + 0x404, Cpu + 0x406,
            Cpu + 0x408, Cpu + 0x40A, Cpu + 0x411, Cpu + 0x438, Thread + 0xEC8, Thread + 0xF28 })
        {
            state[offset] ^= 1;
            Assert.Null(BsnesCx4Waterbox.PendingX3Branch(state, Master));
            state[offset] ^= 1;
        }
        foreach (int length in new[] { 0, Data - 1, Data + 149, state.Length - Page, state.Length - 1 })
            Assert.Null(BsnesCx4Waterbox.PendingX3Branch(state.AsSpan(0, length), Master));
    }

    private const int Device = Cpu, LoadCpu = Cpu + Page, LoadThread = Thread + Page;

    private static byte[] Reading(int operand, int debt)
    {
        var original = Waiting(debt);
        byte[] state = new byte[original.Length + Page];
        original.AsSpan(0, Cpu).CopyTo(state);
        original.AsSpan(Cpu).CopyTo(state.AsSpan(LoadCpu));
        state[Status + 0x5AD] = 2;
        state[Dirty + 0x5AD] = 1;
        void Write(int at, long value) => BinaryPrimitives.WriteInt64LittleEndian(state.AsSpan(at), value);
        const long host = 0x36F00000000;
        Write(LoadCpu + 0x3F8, 0x8104 + operand);
        Write(LoadCpu + 0x3FC, 0xABCD00230100);
        Write(LoadCpu + 0x418, 0x8103 + operand);
        Write(Device + 0x970, 20_000_000);
        Write(Device + 0x978, -(Master + 4 - debt) * 20_000_000 % X2PortState.CpuRate);
        Write(LoadThread + (operand == 0 ? 0xEC8 : 0xED8), host + 0x10E977);
        Write(LoadThread + (operand == 0 ? 0xEF8 : 0xF08),
            host + (operand == 0 ? 0x35681 : operand == 1 ? 0x313B4 : 0x313D4));
        return state;
    }

    [Theory]
    [InlineData(0, 2, 30)]
    [InlineData(0, 4, 28)]
    [InlineData(1, 2, 22)]
    [InlineData(1, 4, 20)]
    [InlineData(2, 2, 14)]
    public void TheAbsoluteReadAccountsForEveryRemainingBusByte(int operand, int debt, int remaining)
    {
        var state = Reading(operand, debt);
        Assert.Null(BsnesCx4Waterbox.PendingX3Branch(state, Master));
        Assert.Equal(new X3SchedulerWait(remaining, 0x100, 0x23, 0xABCD),
            BsnesCx4Waterbox.PendingX3Load(state, Master, 0));
        Assert.Null(BsnesCx4Waterbox.PendingX3Load(state, Master, 0xFF));
        foreach (int at in new[] { Status + 0x5AD, Dirty + 0x5AD, Device + 0x970, Device + 0x978,
            LoadCpu + 0x3F8, LoadCpu + 0x3FA, LoadCpu + 0x418, LoadCpu + 0x41A, LoadCpu + 0x404,
            LoadCpu + 0x408, LoadCpu + 0x40A, LoadCpu + 0x411, LoadThread + 0xF28,
            LoadThread + (operand == 0 ? 0xEC8 : 0xED8), LoadThread + (operand == 0 ? 0xEF8 : 0xF08) })
        {
            state[at] ^= 1;
            Assert.Null(BsnesCx4Waterbox.PendingX3Load(state, Master, 0));
            state[at] ^= 1;
        }
    }

    [Fact]
    public void AReadBeforeTheInterruptSamplingEdgeDoesNotClaimAnImmediateVector()
    {
        // Twelve remaining clocks put the final-cycle check at H=4, before H=6.
        Assert.Null(BsnesCx4Waterbox.PendingX3Load(Reading(2, 4), Master, 0));
        Assert.Null(BsnesCx4Waterbox.PendingX3Load(Waiting(), Master, 0));
        Assert.Null(BsnesCx4Waterbox.PendingX3Load(Reading(0, 0), Master, 0));
        Assert.Null(BsnesCx4Waterbox.PendingX3Load(Reading(0, 6), Master, 0));
    }

    private static (byte[] State, byte[] Ram) Decoding(int debt)
    {
        var state = Reading(0, debt);
        void Write(int at, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(at), value);
        Write(LoadCpu + 0x3F8, 0xB807);
        Write(LoadCpu + 0x418, 0xB806);
        Write(LoadCpu + 0x404, 0x02BE);
        new byte[] { 0x7F, 0, 0, 1, 0, 0, 1, 0, 0, 0 }.CopyTo(state, LoadCpu + 0x408);
        var ram = new byte[8192];
        ram[0xA0] = 0x60;
        ram[0xF5] = 1;
        ram[0x2BF] = 6;
        return (state, ram);
    }

    [Theory]
    [InlineData(2, 22)]
    [InlineData(4, 20)]
    public void SavedDecoderJumpFinishesBeforeTheFirstVector(int debt, int expected)
    {
        var (state, ram) = Decoding(debt);
        Assert.Null(BsnesCx4Waterbox.PendingX3Branch(state, Master));
        Assert.Null(BsnesCx4Waterbox.PendingX3Load(state, Master, 0));
        var want = new X3SchedulerWait(expected, 0x100, 0x23, 0xABCD);
        Assert.Equal(want, BsnesCx4Waterbox.PendingX3Jump(state, Master, ram));
        ram[0x98] = 0x24;
        Assert.Equal(want, BsnesCx4Waterbox.PendingX3Jump(state, Master, ram));
        foreach (int at in new[] { 0x99, 0xA0, 0xF5, 0x2BF, 0x9CE })
        {
            ram[at] ^= 1;
            Assert.Null(BsnesCx4Waterbox.PendingX3Jump(state, Master, ram));
            ram[at] ^= 1;
        }
        Assert.Null(BsnesCx4Waterbox.PendingX3Jump(state, Master, ram.AsSpan(0, 0x9CE)));
        foreach (int at in new[] { LoadCpu + 0x3F8, LoadCpu + 0x418, LoadCpu + 0x408, LoadCpu + 0x404,
            LoadCpu + 0x410, LoadThread + 0xEC8, LoadThread + 0xEF8, LoadThread + 0xF28,
            Status + 0x5AD, Dirty + 0x5AD, Device + 0x970, Device + 0x978, Data + 0x108 })
        {
            state[at] ^= 1;
            Assert.Null(BsnesCx4Waterbox.PendingX3Jump(state, Master, ram));
            state[at] ^= 1;
        }
    }

    private sealed class PrivateMoviesAttribute : FactAttribute
    {
        public PrivateMoviesAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES to the private trilogy recordings.";
        }
    }

    [PrivateMovies]
    public void TheSavedFetchAndFirstVectorRemainDistinctAcrossAllSixStarts()
    {
        foreach (string name in new[] { "Frost Shield", "Catfish Stage (begin)", "Catfish Stage (climbing to body armor)",
                     "Catfish Stage (heart tank)", "Catfish Stage (neons to heart tank)", "Tornado Fang" })
        {
            string path = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, name + ".bk2");
            using var archive = ZipFile.OpenRead(path);
            var start = BizHawkStart.TryRead("BSNESv115+", "B226F7EC59283B05C1E276E2F433893F45027CAC",
                archive.GetEntry("Core.bin.zst")!);
            Assert.NotNull(start);
            Assert.NotNull(start.InitialMasterCycles);
            Assert.Equal(name == "Frost Shield" ? 16 : (int?)null, start.InitialX3Wait?.Clocks);
            // First instruction of the vector is 94 clocks after
            // completing the interrupted load. Begin starts in a worker.
            int? first = name switch
            {
                "Catfish Stage (heart tank)" or "Catfish Stage (climbing to body armor)" => 108,
                "Catfish Stage (neons to heart tank)" => 122,
                "Tornado Fang" => 116,
                _ => null
            };
            Assert.Equal(first, start.InitialX3Load?.Clocks + 94);
            if (first.HasValue)
                Assert.Equal(new X3SchedulerWait(first.Value - 94, 0x100, 0xFF, 0), start.InitialX3Load);
            if (name == "Catfish Stage (begin)")
            {
                Assert.Equal(new X3SchedulerWait(22, 0x350, 0xCC9, 0xB4E9), start.InitialX3Jump);
                Assert.Equal(116, start.InitialX3Jump?.Clocks + 94);
            }
            else
                Assert.Null(start.InitialX3Jump);
            Assert.Null(start.InitialX2Port);
        }
    }
}
