using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GraphicsTriggerWorkPlannerTests
{
    [Fact]
    public void FirstVisitChoosesASideWithoutPostingAndCrossingsUseBothNibbles()
    {
        var trigger = new X2GraphicsTrigger(0x15, 0x56, 0, 0, 100, 100, true);
        X2GraphicsTriggerVisit Visit(ushort x) =>
            X2GraphicsTriggerWorkPlanner.Visit(trigger, new(2, x, 100, 0, 0), [], []);
        var first = Visit(99);
        Assert.Equal(2, first.Side);
        Assert.Null(first.CameraScratch);
        Assert.Equal(trigger with { Routine = 2, Side = 2 }, first.Retain(trigger));
        Assert.Null(first.LoadSet);
        trigger = trigger with { Routine = 2, Side = first.Side };
        var forward = Visit(100);
        Assert.Equal((byte?) 6, forward.LoadSet);
        Assert.Equal(2346, forward.IntrinsicMasterCycles);
        trigger = trigger with { Side = forward.Side };
        Assert.Null(Visit(101).LoadSet);
        Assert.Equal((byte?) 5, Visit(99).LoadSet);
        trigger = trigger with { Packed = 0x66 };
        Assert.Equal((byte?) 6, Visit(99).LoadSet);
        Assert.Null(Visit(100).LoadSet);
        trigger = trigger with { X = 320 };
        Assert.True(Visit(320).Retired);
    }

    [Fact]
    public void ActiveCameraLockCountsBoundWritesAndHandlesRetirementSeparately()
    {
        byte[] data = new byte[0x8000];
        void Put(int offset, params byte[] values) => values.CopyTo(data, offset);
        Put(0x6BE9, 0, 0x81);
        Put(0x100, 0, 0x82);
        Put(0x200, 120, 0, 100, 0, 90, 0, 60, 0, 1, 2, 0);
        var trigger = new X2GraphicsTrigger(0, 0, 2, 0, 0, 0, true);
        X2GraphicsTriggerVisit Visit(ushort x, ushort camera) =>
            X2GraphicsTriggerWorkPlanner.Visit(trigger, new(0, x, 60, camera, 0), data, []);
        var inside = Visit(100, 0);
        Assert.Equal(2, inside.BoundWrites);
        Assert.Equal(((ushort) 0x8200, (ushort) 320, (ushort) 0xFFC0), inside.CameraScratch!.Value);
        Assert.Equal(trigger with { X = 0x4082, Y = 0xFFC0 }, inside.Retain(trigger));
        var first = trigger with { Routine = 0, X = 100, Y = 60 };
        var shifted = X2GraphicsTriggerWorkPlanner.Visit(first, new(0, 100, 60, 0, 64), data, []);
        Assert.Equal(trigger with { X = 0x8082, Y = 0 }, shifted.Retain(first));
        var horizontal = Visit(120, 185);
        Assert.Equal(((ushort) 0x8200, (ushort) 505, (ushort) 121), horizontal.CameraScratch!.Value);
        Assert.Throws<InvalidOperationException>(() => horizontal.Retain(trigger));
        var vertical = X2GraphicsTriggerWorkPlanner.Visit(trigger, new(0, 100, 60, 0, 155), data, []);
        Assert.True(vertical.Retired);
        Assert.Equal(((ushort) 0x8200, (ushort) 475, (ushort) 91), vertical.CameraScratch!.Value);
        Assert.Equal(0, Visit(120, 0).BoundWrites);
        Assert.False(Visit(120, 184).Retired);
        Assert.True(Visit(120, 185).Retired);
        Assert.Equal(3254, X2GraphicsTriggerWorkPlanner.ScanNormal([]));
        Assert.Equal(3254 + 218 + inside.IntrinsicMasterCycles, X2GraphicsTriggerWorkPlanner.ScanNormal([inside]));
    }

    [SourceFact]
    public void LiveSlotsAndPositionsReproduceAllGraphicsRequestsAndBothMeasuredDispatchIntervals()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        using var stream = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        Assert.Equal("3DFE1ABA99C90586329A32C0422C949CD2B7FD7D45F0442892B4042B6F0936A8",
            Convert.ToHexString(SHA256.HashData(stream)));
        stream.Position = 0;
        byte[] prior = new byte[X2SceneMemory.BytesPerFrame], current = new byte[prior.Length];
        static ushort Read(byte[] bytes, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(offset));
        stream.ReadExactly(prior);
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        var registrations = File.ReadLines(Path.Combine(directory, "object-graphics-load-gap.csv")).Skip(1)
            .Select(line => line.Split(',')).Where(row => row[0] == "set").Select(row => int.Parse(row[1])).ToList();
        int locks = 0, splitters = 0, objects = 0, palettes = 0, timings = 0;
        var measurements = new (int Frame, long Start, int H, int V, bool Odd, long End, long Returned)[]
        {
            (1833, 4641943762, 846, 85, true, 4641951418, 4641952254),
            (2184, 4767371672, 112, 80, false, 4767381046, 4767381882)
        }.ToDictionary(c => c.Frame);
        foreach (string line in File.ReadLines(Path.Combine(directory, "player-graphics-transfers-gap.csv")).Skip(1))
        {
            int index = int.Parse(line.Split(',')[0]);
            stream.Position = index * current.Length;
            stream.ReadExactly(current);
            var view = new X2TriggerView(current[0x1FAD], Read(current, 0x9DD), Read(current, 0x9E0),
                Read(current, 0x1E5D), Read(current, 0x1E60));
            var visits = new List<X2GraphicsTriggerVisit>();
            for (int slot = 0x1D18; slot < 0x1E18; slot += 16)
            {
                if (prior[slot] == 0) continue;
                var trigger = new X2GraphicsTrigger(prior[slot + 10], prior[slot + 11], prior[slot + 1],
                    prior[slot + 2], Read(prior, slot + 5), Read(prior, slot + 8), Read(prior, slot + 12) != 0);
                var result = X2GraphicsTriggerWorkPlanner.Visit(trigger, view, rom.AsSpan(2 * 0x8000, 0x8000),
                    rom.AsSpan(6 * 0x8000, 0x8000));
                visits.Add(result);
                bool retained = current[slot] != 0 && current[slot + 10] == trigger.Id && current[slot + 11] == trigger.Packed;
                Assert.Equal(!result.Retired, retained);
                if (trigger.Id == 0)
                {
                    locks++;
                    if (retained)
                    {
                        Assert.Equal((Read(current, slot + 4), Read(current, slot + 6), Read(current, slot + 8)),
                            result.CameraScratch!.Value);
                        var next = result.Retain(trigger);
                        Assert.Equal((Read(current, slot + 5), Read(current, slot + 8)), (next.X, next.Y));
                    }
                }
                else
                {
                    splitters++;
                    if (retained) Assert.Equal(current[slot + 2], result.Side);
                }
                if (result.LoadSet is byte load)
                {
                    Assert.Equal(index, registrations[objects++]);
                    Assert.Equal(current[0x1F18], load);
                }
                if (result.Palette is byte palette)
                {
                    palettes++;
                    Assert.Equal(current[0x1F1A], palette);
                }
            }
            if (measurements.TryGetValue(index, out var row))
            {
                var clock = new SnesNtscCpuClock(row.Start, row.H, row.V, row.Odd);
                clock.AdvanceCpuWork(X2GraphicsTriggerWorkPlanner.ScanNormal(visits.ToArray()));
                Assert.Equal(row.End, clock.MasterCycles);
                clock.AdvanceCpuWork(X2GraphicsTriggerWorkPlanner.EmptyAuxiliaryMasterCycles);
                Assert.Equal(row.Returned, clock.MasterCycles);
                timings++;
            }
            (prior, current) = (current, prior);
        }
        Assert.Equal((10098, 4587, 4, 6, 2), (locks, splitters, objects, palettes, timings));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_GAP_SCENE to check the native triggers.";
        }
    }
}
