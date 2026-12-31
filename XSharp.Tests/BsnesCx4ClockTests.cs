using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class BsnesCx4ClockTests
{
    [Theory]
    [InlineData(0, false, 0, 0)]
    [InlineData(306900, false, 225, 0)]
    [InlineData(357367, false, 261, 1363)]
    [InlineData(357368, true, 0, 0)]
    [InlineData(664268, true, 225, 0)]
    [InlineData(357368 + 240 * 1364 + 1359, true, 240, 1359)]
    [InlineData(357368 + 240 * 1364 + 1360, true, 241, 0)]
    [InlineData(714731, true, 261, 1363)]
    [InlineData(714732, false, 0, 0)]
    [InlineData(2398056718L, false, 95, 1278)]
    [InlineData(6691283446L, true, 234, 650)]
    public void AbsoluteClockDoesNotNeedLaterCallbacks(long master, bool odd, int line, int h)
    {
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(master);
        Assert.Equal((master, odd, line, h), (clock.MasterCycles, clock.OddField,
            clock.Scanline, clock.HorizontalMasterCycles));
    }

    [Fact]
    public void RecoveredPhasePreservesRefreshStallsAcrossFields()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SnesNtscCpuClock.FromNonInterlacedPowerOn(-1));
        var actual = new SnesNtscCpuClock();
        for (int i = 1; i <= 2048; i++)
        {
            var copy = SnesNtscCpuClock.FromNonInterlacedPowerOn(actual.MasterCycles);
            Assert.Equal(actual.AdvanceCpuWork(2 * i), copy.AdvanceCpuWork(2 * i));
            Assert.Equal((actual.OddField, actual.Scanline, actual.HorizontalMasterCycles, actual.RefreshPosition),
                (copy.OddField, copy.Scanline, copy.HorizontalMasterCycles, copy.RefreshPosition));
        }
    }

    private const int Status = 0x10C, Dirty = Status + 0xC568, Data = Dirty + 0xC568;
    private const int CounterPage = 0x5CE;
    private static byte[] Fixture(int before, long master)
    {
        var state = new byte[Data + 4096 * (before + 1) + 149];
        "ActivatedWaterboxHost_v1"u8.CopyTo(state);
        "ElfLoader"u8.CopyTo(state.AsSpan(0x9F));
        Convert.FromHexString("36CD8A051EE1E5160A43EB1340D3AD41B26D029E264C85FC91DF92A8D5A54863").CopyTo(state, 0xA8);
        "ActivatedMemoryBlock"u8.CopyTo(state.AsSpan(0xC8));
        Convert.FromHexString("BE48BFEF3DBB29E4CE0DA7B64FFBBB5C39E8B8CA21134BC01626B96E15BFC7C6").CopyTo(state, 0xDC);
        BinaryPrimitives.WriteInt64LittleEndian(state.AsSpan(0xFC), 0x36F00000000);
        BinaryPrimitives.WriteInt64LittleEndian(state.AsSpan(0x104), 0xC568000);
        "GuestThreadSet"u8.CopyTo(state.AsSpan(^149));
        "GuestThreadSet"u8.CopyTo(state.AsSpan(^71));
        state[Dirty + 0x210] = 1;
        state.AsSpan(Dirty + 0x500, before).Fill(1);
        state[Status + CounterPage] = 2;
        state[Dirty + CounterPage] = 1;
        var clock = state.AsSpan(Data + 4096 * before + 0x498);
        BinaryPrimitives.WriteInt64LittleEndian(clock, master);
        BinaryPrimitives.WriteUInt32LittleEndian(clock[12..], unchecked((uint)master));
        return state;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(54)]
    [InlineData(57)]
    public void DirtyPagesMoveTheClockWithoutChangingItsValue(int before)
    {
        const long master = 13124215884L;
        byte[] state = Fixture(before, master);
        Assert.Equal(master, BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X2));
        Assert.Null(BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X1));
        Assert.Null(BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X3));
        Assert.Null(BsnesCx4Waterbox.MasterCycles(state.AsSpan(0, state.Length - 1), OriginalGame.X2));
        foreach (var offset in new[] { 0xA8, 0xDC, 0x104, Status + CounterPage, Dirty + CounterPage,
            Dirty + 0x490, Data + 4096 * before + 0x498 + 12, state.Length - 71 })
        {
            state[offset] ^= 2;
            Assert.Null(BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X2));
            state[offset] ^= 2;
        }
        Assert.Null(BsnesCx4Waterbox.MasterCycles(Fixture(before, master+2), OriginalGame.X2));
        Assert.Null(BsnesCx4Waterbox.MasterCycles(Fixture(before, master-2), OriginalGame.X2));
    }

    private sealed class PrivateMoviesAttribute : FactAttribute
    {
        public PrivateMoviesAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES to the private trilogy recordings.";
        }
    }

    [Fact]
    public void APartialPortContextDoesNotInvalidateTheIndependentCpuCounter()
    {
        const long master = 2228483912;
        byte[] state = Fixture(2, master);
        state.AsSpan(Dirty + 0x500, 2).Clear();
        foreach (int index in new[] { 0x22D, 0x5AE })
        {
            state[Status + index] = 2;
            state[Dirty + index] = 1;
        }
        var receiver = state.AsSpan(Data);
        var cpu = state.AsSpan(Data + 4096);
        BinaryPrimitives.WriteUInt16LittleEndian(cpu[0x3F8..], 0x83FA);
        BinaryPrimitives.WriteUInt16LittleEndian(cpu[0x418..], 0x83F9);
        BinaryPrimitives.WriteUInt16LittleEndian(cpu[0x404..], 0x135);
        BinaryPrimitives.WriteUInt16LittleEndian(cpu[0x3FE..], 5771);
        BinaryPrimitives.WriteUInt16LittleEndian(cpu[0x400..], 0x7435);
        BinaryPrimitives.WriteUInt16LittleEndian(receiver[0xE8..], 0x0720);
        BinaryPrimitives.WriteInt64LittleEndian(cpu[0x438..], X2PortState.CpuRate);
        BinaryPrimitives.WriteInt64LittleEndian(receiver[0x100..], X2PortState.ReceiverRate);
        BinaryPrimitives.WriteInt64LittleEndian(receiver[0x108..], 139112168);
        receiver[0xEB] = receiver[0x164] = 123;
        receiver[0x158] = 124;
        Assert.Equal(new X2PortState(5771, 0x7435, 123, 139112168), BsnesCx4Waterbox.PendingPort(state, master));
        foreach (int offset in new[] { Status + 0x22D, Status + 0x5AE, Data + 0xE8, Data + 0xEB,
            Data + 0x160, Data + 0x164, Data + 0x158, Data + 0x100, Data + 0x108, Data + 0x13F8,
            Data + 0x1418, Data + 0x1404, Data + 0x1438 })
        {
            state[offset] ^= 1;
            Assert.Null(BsnesCx4Waterbox.PendingPort(state, master));
            Assert.Equal(master, BsnesCx4Waterbox.MasterCycles(state, OriginalGame.X2));
            state[offset] ^= 1;
        }
    }

    [PrivateMovies]
    public void AllCx4SavestatesStartAtVblankWithoutReadingSuccessorFrames()
    {
        var folder = Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!;
        foreach (var (name, game, master, odd) in new (string, OriginalGame, long, bool)[]
        {
            ("Basic Movements", OriginalGame.X2, 2584063080, false),
            ("Gap Jumps", OriginalGame.X2, 3987081996, false),
            ("Gator Capsule", OriginalGame.X2, 7909888580, true),
            ("Moth Stage (begin with burner)", OriginalGame.X2, 2228483912, true),
            ("Moth Stage (begin with neons)", OriginalGame.X2, 2228483912, true),
            ("Moth Stage (capsule)", OriginalGame.X2, 2892112572, false),
            ("Moth Stage (reaching the capsule)", OriginalGame.X2, 2513304612, false),
            ("Moth Stage (slope jumps)", OriginalGame.X2, 3502136336, true),
            ("Sea Canthller", OriginalGame.X2, 5333279720, true),
            ("Stag Final Climb", OriginalGame.X2, 13124215884, false),
            ("Catfish Stage (begin)", OriginalGame.X3, 4028536452, false),
            ("Catfish Stage (climbing to body armor)", OriginalGame.X3, 4971982692, false),
            ("Catfish Stage (heart tank)", OriginalGame.X3, 4800089648, true),
            ("Catfish Stage (neons to heart tank)", OriginalGame.X3, 4512410016, false),
            ("Frost Shield", OriginalGame.X3, 6686982128, true),
            ("Tornado Fang", OriginalGame.X3, 5638112916, false)
        })
        {
            using var archive = ZipFile.OpenRead(Path.Combine(folder, name + ".bk2"));
            string hash = game == OriginalGame.X2 ? "637079014421563283CDED6AEAA0604597B2E33C" :
                "B226F7EC59283B05C1E276E2F433893F45027CAC";
            var start = BizHawkStart.TryRead("BSNESv115+", hash, archive.GetEntry("Core.bin.zst")!);
            Assert.NotNull(start);
            Assert.Equal(master, start.InitialMasterCycles);
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(start.InitialMasterCycles ?? -1);
            Assert.Equal((odd, 225, 0), (clock.OddField, clock.Scanline, clock.HorizontalMasterCycles));
        }
    }

    private const string Historical = "XSHARP_TEST_X2_INTERRUPT";
    private const string Neons = "XSHARP_TEST_X2_NEONS_SCHEDULER";
    private const string Burner = "XSHARP_TEST_X2_BURNER_SCHEDULER";

    private sealed class PrivateScheduleAttribute : FactAttribute
    {
        public PrivateScheduleAttribute(string variable)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable(variable)))
                Skip = $"Set {variable} to the corresponding private scheduler.csv.";
        }
    }

    // The December 29 file has a different callback census. Keep this
    // separate so no modern recording can satisfy the old count by accident.
    [PrivateSchedule(Historical)]
    public void EveryInterruptCallbackHasAnIndependentBeamCoordinate() =>
        CheckSchedule(Historical, 2833);

    [PrivateSchedule(Neons)]
    public void NeonsReturnsFromBothInterruptsInTheOriginalBeamOrder() =>
        CheckSchedule(Neons, 2631, "b5d1e5e0bd6f9110cbc67f2834226edd9ff6e744605f51b03fc63744d283837e");

    [PrivateSchedule(Burner)]
    public void BurnerUsesTheSameBeamButAdmitsTwoMoreUpdates() =>
        CheckSchedule(Burner, 2561, "0cdc0cdd0ec5ad216fae0f5b0f53176459de4ac4a3bce5bfb7b782f3bbf00ae2");

    private static void CheckSchedule(string variable, int expected, string? fingerprint = null)
    {
        using var rows = File.ReadLines(Environment.GetEnvironmentVariable(variable)!).GetEnumerator();
        Assert.True(rows.MoveNext());
        var columns = rows.Current.Split(',');
        int time = Array.IndexOf(columns, "cycles"), h = Array.IndexOf(columns, "h"), v = Array.IndexOf(columns, "v");
        int frame = Array.IndexOf(columns, "frame"), kind = Array.IndexOf(columns, "event");
        Assert.All(new[] { frame, kind, time, h, v }, column => Assert.True(column >= 0));
        using var events = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int count = 0, players = 0;
        long prior = -1;
        while (rows.MoveNext())
        {
            var row = rows.Current.Split(',');
            long cycles = long.Parse(row[time], System.Globalization.CultureInfo.InvariantCulture);
            Assert.True(cycles >= prior);
            prior = cycles;
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(cycles);
            Assert.Equal((int.Parse(row[v]), int.Parse(row[h])), (clock.Scanline, clock.HorizontalDot));
            if (row[kind] == "player") players++;
            // The observer's instruction count and first previous PC depend on
            // the attachment time. These five fields agree across both windows.
            events.AppendData(Encoding.ASCII.GetBytes($"{row[frame]},{row[kind]},{row[time]},{row[h]},{row[v]}\n"));
            count++;
        }
        Assert.Equal(expected, count);
        if (fingerprint == null) return;
        Assert.Equal(variable == Neons ? 18 : 20, players);
        Assert.Equal(fingerprint, Convert.ToHexStringLower(events.GetHashAndReset()));
    }
}
