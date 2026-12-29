using System.Text.Json;
using XSharp.Engine.Parity;
using Xunit;
using static XSharp.Tests.X3EventClockTests;

namespace XSharp.Tests;

public sealed class X3TaskClockCaptureTests
{
    private sealed class PrivateClockFact : FactAttribute
    {
        public PrivateClockFact(bool requireHandlers = false)
        {
            var folder = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK");
            if (!Directory.Exists(folder) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")) ||
                requireHandlers && !File.Exists(Path.Combine(folder, "Frost Shield", "handlers.jsonl")))
                Skip = "Run linux_x3_task_clock.py with --work and set XSHARP_TEST_X3_CLOCK and XSHARP_TEST_ROM_X3.";
        }
    }

    private sealed record TaskInput(int Sample, long Start, int H, int V, bool Odd, int Front, byte[] Memory,
        byte[] Links, ushort First, ushort Second, long Camera, int Pages, int Reads, long Poll,
        int Pc, int Stack, bool Held, long Vector, long Next, ushort[]? Joy);

    private static IEnumerable<TaskInput> Read(string movie, string file) =>
        File.ReadLines(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK")!, movie, file))
            .Select(line => JsonSerializer.Deserialize<TaskInput>(line)!);

    private static SnesNtscCpuClock FromCounter(long start, int h, int v, bool odd)
    {
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(start);
        Assert.Equal((odd, v, h), (clock.OddField, clock.Scanline, clock.HorizontalMasterCycles));
        return clock;
    }

    private static X3SpriteTaskResume Run(TaskInput input, SnesNtscCpuClock clock, byte[] image,
        bool resident = true)
    {
        Assert.Equal(0, clock.AdvanceCpuWork(input.Front).VBlankEdges);
        if (input.Camera != 0)
            Assert.Equal(input.Camera, clock.MasterCycles);
        Assert.Equal(8192, input.Memory.Length);
        Assert.Equal(Catfish.Length, input.Links.Length);
        var markers = (X3EventMarker[])Catfish.Clone();
        for (int i = 0; i < markers.Length; i++)
            markers[i] = markers[i] with { Linked = input.Links[i] != 0 };
        var strips = X3CameraStripClock.FromOrdinaryScan(input.Memory);

        // Both valid JOY words take the same port path. Predict the number
        // of posts before choosing which pad sample reaches the next task.
        Assert.Equal(0, (input.First | input.Second) & 15);
        X3SpriteTaskResume Simulate(SnesNtscCpuClock time, ushort admitted) =>
            X3TaskReturnClock.ResumeFromCameraEvents(time, input.Memory, markers, strips.Payloads,
                new(admitted), new(input.First), portReady: true, program: new X3Cx4Program(image, resident, resident)).Sprites;
        var retry = new SnesNtscCpuClock(clock.MasterCycles, clock.HorizontalMasterCycles, clock.Scanline, clock.OddField);
        var result = Simulate(clock, input.First);
        if (result.Task.DiscardedPost.HasValue && input.First != input.Second)
        {
            result = Simulate(retry, input.Second);
            Assert.Equal(retry.MasterCycles, clock.MasterCycles);
        }
        return result;
    }

    [PrivateClockFact]
    public void CommandListsAndAcknowledgementMatchTheLiveVectorAndNextFetch()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (var (movie, count, holds) in new[]
        {
            ("Frost Shield", 25, 21),
            ("Catfish Stage (begin)", 8, 7),
            ("Catfish Stage (climbing to body armor)", 8, 8)
        })
        {
            int visits = 0, discarded = 0;
            foreach (var input in Read(movie, "visits.jsonl"))
            {
                var clock = FromCounter(input.Start, input.H, input.V, input.Odd);
                var sprites = Run(input, clock, image);
                var cmd = sprites.Command!.Value;
                var task = sprites.Task;
                var interrupt = task.Acknowledgement.Interrupt ?? task.NormalInterrupt;
                Assert.Equal((input.Pages, input.Reads, input.Poll + 36),
                    (cmd.PageReads, cmd.CommandReads, cmd.FinalStrobe));
                Assert.Equal((input.Pc, input.Stack, input.Vector - 62),
                    (interrupt.ResumePc, interrupt.StackPointer, interrupt.AcceptedAt));
                Assert.Equal(input.Held, task.DiscardedPost.HasValue);
                Assert.Equal(input.Next, clock.MasterCycles);
                var pad = task.NormalHandler.First;
                Assert.Equal(input.Joy, new[] { pad.Current, pad.Previous, pad.Pressed });
                visits++;
                if (task.DiscardedPost.HasValue) discarded++;
            }
            Assert.Equal((count, holds), (visits, discarded));
        }
    }

    private sealed record Handler(int Sample, long Start, int H, int V, bool Odd, int Retries,
        long Rti, X3SpriteCall? Emitter);

    [PrivateClockFact(requireHandlers: true)]
    public void BlockedInterruptsMatchLiveEmittersControllerRetriesAndRti()
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK")!;
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (var (movie, count) in new[]
        {
            ("Frost Shield", 21), ("Catfish Stage (begin)", 7), ("Catfish Stage (climbing to body armor)", 8)
        })
        {
            var held = Read(movie, "visits.jsonl").Where(i => i.Held).ToDictionary(i => i.Sample);
            Assert.Equal(count, held.Count);
            foreach (string line in File.ReadLines(Path.Combine(root, movie, "handlers.jsonl")))
            {
                var observed = JsonSerializer.Deserialize<Handler>(line)!;
                Assert.True(held.Remove(observed.Sample, out var input));
                var clock = FromCounter(input.Start, input.H, input.V, input.Odd);
                var sprites = Run(input, clock, image);
                var blocked = sprites.Task.DiscardedPost!.Value;
                Assert.Equal(input.Vector, observed.Start);
                Assert.Equal(observed.Retries, blocked.BusyReads);
                var handler = FromCounter(observed.Start, observed.H, observed.V, observed.Odd);
                // The vector hook is 62 clocks past acceptance. The second
                // hook observes the RTI opcode before its 52-clock return.
                handler.AdvanceCpuWork(blocked.CpuMasterCycles - 62 - 52);
                Assert.Equal(observed.Rti, handler.MasterCycles);
                X3SpriteCall? emitter = sprites.InterruptedRecord is int index ? sprites.Records[index] : null;
                Assert.Equal(observed.Emitter, emitter);
            }
            Assert.Empty(held);
        }
    }

    [PrivateClockFact]
    public void OneEntryPhaseCarriesFromTheFirstPlayerUpdateThroughTheAcknowledgementBoundary()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        CheckAcknowledgement(image, null);
    }

    internal static void CheckAcknowledgement(byte[] image, SnesNtscCpuClock? clock)
    {
        int next = 13, visits = 0;
        foreach (var input in Read("Frost Shield", "continuous.jsonl"))
        {
            Assert.Equal(next, input.Sample);
            visits++;
            if (clock == null)
                clock = FromCounter(input.Start, input.H, input.V, input.Odd);
            else if (visits == 1)
                Assert.Equal((input.Start, input.Odd, input.V, input.H),
                    (clock.MasterCycles, clock.OddField, clock.Scanline, clock.HorizontalMasterCycles));
            var sprites = Run(input, clock, image);
            var task = sprites.Task;
            next += task.DiscardedPost.HasValue ? 2 : 1;
            if (input.Sample < 733)
                Assert.Null(task.DiscardedPost);
            if (input.Sample == 722)
                Assert.Equal((14, 118), (sprites.Command!.Value.PageReads, sprites.Command.Value.CommandReads));
            if (input.Sample == 733)
            {
                // The observer spans two display samples. Only the last
                // of the 118 + 17 command reads sees a ready device.
                var command = sprites.Command!.Value;
                Assert.Equal((6, 135, 6_948_932_774L),
                    (command.PageReads, command.CommandReads, command.FinalStrobe));
                var interrupt = task.Acknowledgement.Interrupt!.Value;
                Assert.Equal((0x038DF0, 0x134), (interrupt.ResumePc, interrupt.StackPointer));
                Assert.Equal(20, task.DiscardedPost!.Value.BusyReads);
                Assert.Equal(1920, task.NormalHandler.PayloadBytes);
                Assert.Equal(6_949_318_244, clock.MasterCycles);
            }
            if (input.Sample == 789)
            {
                Assert.Equal((6, 152), (sprites.Command!.Value.PageReads, sprites.Command.Value.CommandReads));
                Assert.Equal(0x038DF0, task.Acknowledgement.Interrupt!.Value.ResumePc);
                Assert.Equal(0, task.DiscardedPost!.Value.BusyReads);
                Assert.Equal(544, task.NormalHandler.PayloadBytes);
            }
            if (input.Sample == 827)
            {
                Assert.Equal((7, 101), (sprites.Command!.Value.PageReads, sprites.Command.Value.CommandReads));
                Assert.Equal(0x8131, task.NormalInterrupt.ResumePc);
                Assert.Null(task.DiscardedPost);
            }
        }
        Assert.Equal((802, 829, 6_982_906_316L), (visits, next, clock!.MasterCycles));
    }

    [PrivateClockFact]
    public void ReplacingBothResidentPagesWithCacheMissesChangesTheAcknowledgement()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var entry = Read("Frost Shield", "visits.jsonl").Single(i => i.Sample == 827);
        SnesNtscCpuClock Start() => FromCounter(entry.Start, entry.H, entry.V, entry.Odd);

        var normal = Start();
        var actual = Run(entry, normal, image);
        Assert.Equal((entry.Next, 0x8131), (normal.MasterCycles, actual.Task.NormalInterrupt.ResumePc));
        Assert.Null(actual.Task.DiscardedPost);

        var cold = Start();
        var misses = Run(entry, cold, image, resident: false);
        Assert.Equal(actual.Records, misses.Records);
        Assert.True(misses.Command!.Value.PageReads > actual.Command!.Value.PageReads);
        Assert.True(misses.Command.Value.CommandReads > actual.Command.Value.CommandReads);
        Assert.Equal(0x038DF0, misses.Task.Acknowledgement.Interrupt!.Value.ResumePc);
        Assert.NotNull(misses.Task.DiscardedPost);
        Assert.Equal(357_184L, cold.MasterCycles - normal.MasterCycles);
    }

    [Fact]
    public void BuildingBothMetersCanKeepAnOrdinaryTaskInsideTheMaskedCommand()
    {
        // Independent control at the measured $9C54 phase. The post's
        // graphics queue is still pending when the command completes.
        var memory = X3FrostCorridorTests.SetupCrossing();
        memory[0xA2] = 1;
        memory[0x1FC8] = 89;
        X3EventTaskResume AtPhase(byte mode)
        {
            memory[0x1F22] = memory[0x1F23] = mode;
            var clock = new SnesNtscCpuClock(6_948_873_650, 898, 182);
            var strips = X3CameraStripClock.FromOrdinaryScan(memory);
            return X3TaskReturnClock.ResumeFromCameraEvents(clock, memory, Catfish, strips.Payloads,
                new(0x4100), new(0x4100), waits: new(0, 5, 134), portReady: true);
        }
        var ordinary = AtPhase(2);
        Assert.Equal(1250, ordinary.Meters.CpuMasterCycles);
        Assert.Null(ordinary.Sprites.Task.DiscardedPost);
        var rebuild = AtPhase(0);
        Assert.Equal(14326, rebuild.Meters.CpuMasterCycles);
        var task = rebuild.Sprites.Task;
        var accepted = task.Acknowledgement.Interrupt!.Value;
        Assert.Equal((0x038DF0, 0x134, 6_948_932_924L), (accepted.ResumePc, accepted.StackPointer, accepted.AcceptedAt));
        Assert.Equal(20, task.DiscardedPost!.Value.BusyReads);
        Assert.Equal(1920, task.NormalHandler.PayloadBytes);
    }
}
