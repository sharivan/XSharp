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

    private sealed class PrivateMoviesAttribute : FactAttribute
    {
        public PrivateMoviesAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES to the private trilogy recordings.";
        }
    }

    [PrivateMovies]
    public void OtherX3FetchesKeepTheirMasterCounterWithoutInferringTheSavedBranch()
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
            Assert.Null(start.InitialX2Port);
        }
    }
}
