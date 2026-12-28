using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3EventClockTests
{
    private static int[][] Read(string name) =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", $"x3-event-{name}.csv"))
            .Skip(1).Select(line => line.Split(',').Select(n => int.Parse(n, CultureInfo.InvariantCulture)).ToArray()).ToArray();

    private static readonly int[][] States = Read("states");

    internal static void Set(byte[] memory, int address, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(address), (ushort)value);

    private static byte[] Setup(int[] row)
    {
        var m = X3MeterClockTests.Setup([21, 22, 8, 14, 0x57, 2, 2]);
        Set(m, 0x13A, 0xCCCC); // No live meter return yet.
        Set(m, 0x1E7A, row[0]);
        Set(m, 0x1E5D, row[1]);
        Set(m, 0x1E7C, row[2]);
        Set(m, 0x1E60, row[3]);
        m[0x1FAE] = 5;
        foreach (var (slot, stride, count) in new[] { (0x1518, 48, 16), (0x1818, 32, 40), (0x1D18, 16, 16), (0xD18, 64, 15) })
            for (int n = 0; n < System.Math.Min(row[4], count); n++)
                Set(m, slot + n * stride, (n & 1) == 0 ? 0x100 : 1);
        switch (row[6])
        {
            case 1: m[0x1F4F] = 1; break;
            case 2: m[0xA56] = 1; break;
            case 3:
                m[0x1F5D] = 32;
                m[0x9DA] = 0x76;
                break;
        }
        return m;
    }

    internal static readonly X3EventMarker[] Catfish = LoadMarkers();

    private static X3EventMarker[] LoadMarkers()
    {
        using var package = ZipFile.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "Catfish.xlevel"));
        using var stream = package.GetEntry("events/native.json")!.Open();
        using var data = JsonDocument.Parse(stream);
        return data.RootElement.EnumerateArray().Select(r => new X3EventMarker(
            r.GetProperty("x").GetUInt16(), r.GetProperty("y").GetUInt16(), r.GetProperty("type").GetByte(),
            r.GetProperty("id").GetByte(), r.GetProperty("subtype").GetByte())).ToArray();
    }

    private static X3EventTaskResume Run(SnesNtscCpuClock clock, int[] row, byte[] memory)
    {
        var markers = (X3EventMarker[])Catfish.Clone();
        if (row[5] >= 0) markers[row[5]] = markers[row[5]] with { Linked = true };
        return X3TaskReturnClock.ResumeFromCameraEvents(clock, memory, markers, [], new(0x4100), new(0x4100));
    }

    internal static SnesNtscCpuClock BeforeVBlank(int available)
    {
        var clock = new SnesNtscCpuClock(180 * 1364, 0, 180);
        clock.AdvanceCpuWork(45 * (1364 - 40) + 6 - available);
        return clock;
    }

    [Fact]
    public void NativeDirectoryAndAllFourPoolsAgreeThroughMeterAndCommandEntry()
    {
        Assert.Equal(151, Catfish.Length);
        Assert.Equal(34, States.Length);
        var writes = Read("writes");
        Assert.Equal(15, writes.Length);
        for (int i = 0; i < States.Length; i++)
        {
            int[] row = States[i];
            var memory = Setup(row);
            var copy = memory.ToArray();
            var result = Run(BeforeVBlank(50000), row, memory);
            var e = result.Events;
            Assert.Equal(row[7..], new[] { e.CpuMasterCycles, e.Columns, e.Reads, e.Checks, e.Searches, e.Allocations.Count });
            Assert.Equal(writes.Where(w => w[0] == i).Select(w => new X3EventAllocation(w[1], w[2],
                (ushort)w[3], (ushort)w[4], (byte)w[5], (byte)w[6])), e.Allocations);
            Assert.Equal(1250, result.Meters.CpuMasterCycles);
            Assert.Equal(row[7] + 1250 + 4306, result.Sprites.CpuToFinalPoll);
            Assert.Null(result.Sprites.Task.DiscardedPost);
            Assert.Equal(copy, memory);
        }
    }

    [Fact]
    public void EventBranchesAndAllocationCallsKeepTheirOriginalInterruptStack()
    {
        var polls = Read("polls");
        Assert.Equal(280, polls.Length);
        foreach (int[] row in polls)
        {
            int[] state = States[row[0]];
            var result = Run(BeforeVBlank(row[1]), state, Setup(state));
            var hit = result.Sprites.Task.Acknowledgement.Interrupt!.Value;
            bool implied = row[6] != 0;
            Assert.True(hit.ResumePc == row[3] && hit.StackPointer == row[4] && hit.ReplacedIdle == implied,
                $"At {row[2]:X6} expected {row[3]:X6}/{row[4]:X4}/{implied}, got {hit.ResumePc:X6}/{hit.StackPointer:X4}/{hit.ReplacedIdle}");
            Assert.Equal(225 * 1364 + 6 + (implied ? 8 : row[5]), hit.AcceptedAt);
            Assert.NotNull(hit.BlockedHandler);
            Assert.Null(result.Sprites.InterruptedRecord);
            Assert.Equal(state[7], result.Events.CpuMasterCycles);
        }
    }

    [Fact]
    public void AQueuedPointerCanBeReusedBeforeTheSpritePass()
    {
        int[] row = States[3];
        var memory = Setup(row);
        memory[0xEB] = 1;
        Set(memory, 0x7C0, 0xD98);
        memory[0xDA2] = 0x7F;
        var result = Run(BeforeVBlank(50000), row, memory);
        Assert.Equal(new X3EventAllocation(0xD98, 0xFB3D, 2000, 1104, 6, 0), Assert.Single(result.Events.Allocations));
        Assert.Equal(2, result.Sprites.Records.Count);
        Assert.Equal(new X3SpriteCall(0x8DE2, 0x8F0B, 0xD98, 6), result.Sprites.Records[1]);
        Assert.Equal(0x7F, memory[0xDA2]);
    }

    // Synthetic queue grouping, common to both passes. The receipts
    // establish 14 candidates and two strips, not a device busy count.
    private static X3SpriteTaskResume Pair(int i, int available, int busy = 0)
    {
        var m = Setup(States[i]);
        m[0xE9] = 13;
        for (int n = 0; n < 13; n++)
            Set(m, 0x740 + n * 2, 0xD18 + 64 * n);
        Set(m, 0xA6, 0x110);
        return X3TaskReturnClock.ResumeFromCameraEvents(BeforeVBlank(available), m, Catfish,
            [64, 64, 64, 64], new(0x4100), new(0x4100), new(0, 0, busy)).Sprites;
    }

    [Fact]
    public void TheEmptyIncomingColumnAloneCosts1142Clocks()
    {
        var first = Pair(0, 50000);
        var second = Pair(1, 50000);
        Assert.Equal(14, first.Records.Count);
        Assert.Equal(first.Records, second.Records);
        Assert.Equal(32644, first.CpuToFinalPoll);
        Assert.Equal(1142, second.CpuToFinalPoll - first.CpuToFinalPoll);
        Assert.Equal(second.CpuToFinalPoll, Pair(2, 50000).CpuToFinalPoll);
    }

    [Fact]
    public void TheColumnCanLoseOneDisplayButCannotReachTheObservedCommandByItself()
    {
        // First even phase at which the earlier pass reaches the STZ.
        int budget = Pair(0, 50000).CpuToFinalPoll + 2638;
        var prior = Pair(0, budget - 2).Task;
        Assert.NotNull(prior.DiscardedPost);
        Assert.Equal(0x812E, prior.Acknowledgement.Interrupt!.Value.ResumePc);
        var first = Pair(0, budget).Task;
        Assert.Null(first.DiscardedPost);
        Assert.Equal(0x8131, first.NormalInterrupt.ResumePc);
        var second = Pair(1, budget).Task;
        Assert.NotNull(second.DiscardedPost);
        Assert.InRange(second.Acknowledgement.Interrupt!.Value.ResumePc, 0x8100, 0x81FF);
        Assert.Equal(first.NormalHandler.PayloadBytes, second.NormalHandler.PayloadBytes);
        // Last edge on RTL: 142 clocks for the poll and 36 before its
        // last read. The intervening 1,318 clocks are still unaccounted for.
        Assert.Equal(0x04DA7E, Pair(1, budget - 1316).Task.Acknowledgement.Interrupt!.Value.ResumePc);
        var rtl = Pair(1, budget - 1318).Task.Acknowledgement.Interrupt!.Value;
        Assert.Equal((0x038DF0, 0x134), (rtl.ResumePc, rtl.StackPointer));
        Assert.NotEqual(0x038DF0, Pair(1, budget, 16).Task.Acknowledgement.Interrupt!.Value.ResumePc);
        Assert.Equal(0x038DF0, Pair(1, budget, 17).Task.Acknowledgement.Interrupt!.Value.ResumePc);
    }

    [Theory]
    [InlineData(0x13C, 0)]
    [InlineData(0x1F5D, 32)]
    [InlineData(0xA13, 16)]
    [InlineData(0x1F1F, 1)]
    [InlineData(0xEB, 33)]
    public void RejectChangingTasksBeforeChargingTheScan(int address, byte value)
    {
        var memory = Setup(States[3]);
        memory[address] = value;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() => Run(clock, States[3], memory));
        Assert.Equal(0, clock.MasterCycles);
    }

    [Fact]
    public void RejectMalformedAndUnboundedDirectoriesBeforeAdvancing()
    {
        var memory = Setup(States[3]);
        var clock = new SnesNtscCpuClock();
        void Scan(X3EventMarker[] markers) =>
            X3TaskReturnClock.ResumeFromCameraEvents(clock, memory, markers, [], new(0));
        Assert.Throws<ArgumentException>(() => Scan([Catfish[62], Catfish[0]]));
        Assert.Throws<ArgumentException>(() => Scan([Catfish[63] with { X = 8192 }]));
        Assert.Throws<ArgumentException>(() => Scan([Catfish[63] with { Family = 4 }]));
        Assert.Throws<ArgumentException>(() => Scan(new X3EventMarker[307]));
        Assert.Throws<NotSupportedException>(() => Scan(Enumerable.Repeat(Catfish[63], 100).ToArray()));
        Assert.Equal(0, clock.MasterCycles);
    }
}
