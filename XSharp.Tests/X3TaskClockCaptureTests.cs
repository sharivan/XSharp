using System.Text.Json;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;
using static XSharp.Tests.X3EventClockTests;

namespace XSharp.Tests;

public sealed class X3TaskClockCaptureTests
{
    private sealed class PrivateClockFact : FactAttribute
    {
        public PrivateClockFact(bool requireHandlers = false, bool requireContinuation = false)
        {
            var folder = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK");
            if (!Directory.Exists(folder) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")) ||
                requireHandlers && !File.Exists(Path.Combine(folder, "Frost Shield", "handlers.jsonl")))
                Skip = "Run linux_x3_task_clock.py with --work and set XSHARP_TEST_X3_CLOCK and XSHARP_TEST_ROM_X3.";
            else if (requireContinuation &&
                (!File.Exists(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES") ?? "", "Frost Shield.bk2")) ||
                 !File.Exists(Path.Combine(folder, "Frost Shield", "pause.jsonl")) ||
                 !File.Exists(Path.Combine(folder, "Frost Shield", "continuation.jsonl")) ||
                 !File.Exists(Path.Combine(folder, "Frost Shield", "terminal.jsonl"))))
                Skip = "Add --complete-frost to the private CPU export for the long test.";
        }
    }

    private sealed record ContactInput(ushort Page, byte[] Actor, byte Control, ushort X, ushort Y, byte Flags);

    private sealed record TerrainInput(X3TerrainLookupClock[] Queries, int Other,
        ContactInput[]? Contacts = null, int? Residual = null);

    private sealed record ChargeCall(X3ChargePaletteClock Before, byte Timer, byte Next, byte? Copied, bool Notify);

    private sealed record FrameCall(X3AnimationTick Before, X3AnimationTick After);

    private sealed record TransferCall(X3PoseTransfer Before, X3PoseTransfer After);

    private sealed record RequestCall(X3PlayerPoseGate Before, bool Requested);

    private sealed record SteeringCall(X3FrostFlightClock Before, byte Timer, short Speed);

    private sealed record FlickerCall(X3EffectDisplayGate Before, bool Submitted);

    private sealed record DisplayInput(ChargeCall[] Palette, FrameCall[] Ticks, TransferCall[] Transfers, int Other,
        RequestCall[]? Requests = null, SteeringCall[]? Steering = null, FlickerCall[]? Flicker = null);

    private sealed record MotionCall(X3ActorMotionClock Entry, X3ActorMotion Before, X3ActorMotion After);

    private sealed record MotionInput(MotionCall[] Moves, int Other);

    private sealed record WindowCall(X3ActorWindowClock Entry, bool Inside);

    private sealed record VisibilityInput(WindowCall[] Checks, int Other);

    private sealed record SweepInput(ulong[] Visits, int Measured, TerrainInput? Terrain = null,
        DisplayInput? Display = null, MotionInput? Motion = null, VisibilityInput? Visibility = null);

    private sealed record CameraInput(ushort X, ushort Y, ushort PreviousX, ushort PreviousY,
        byte Health, byte[] Planes, int Other, ushort NextX, byte[] Expected, SweepInput? Sweep = null);

    private sealed record TaskInput(int Sample, long Start, int H, int V, bool Odd, int Front, byte[] Memory,
        byte[] Links, ushort? First, ushort? Second, long Camera, int Pages, int Reads, long Poll,
        int Pc, int Stack, bool Held, long Vector, long Next, ushort[]? Joy, CameraInput? CameraVisit = null);

    private static IEnumerable<TaskInput> Read(string movie, string file) =>
        File.ReadLines(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK")!, movie, file))
            .Select(line => JsonSerializer.Deserialize<TaskInput>(line)!);

    private static SnesNtscCpuClock FromCounter(long start, int h, int v, bool odd)
    {
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(start);
        Assert.Equal((odd, v, h), (clock.OddField, clock.Scanline, clock.HorizontalMasterCycles));
        return clock;
    }

    private static X3EventMarker[] Markers(TaskInput input)
    {
        Assert.Equal(Catfish.Length, input.Links.Length);
        var markers = (X3EventMarker[])Catfish.Clone();
        for (int i = 0; i < markers.Length; i++)
            markers[i] = markers[i] with { Linked = input.Links[i] != 0 };
        return markers;
    }

    private static readonly Lazy<Func<int, int, byte>> Material = new(() =>
    {
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "Catfish.xlevel"));
        var lookup = X3BossTerrainFixture.Read(stream);
        return (x, y) => (byte)lookup(x, y);
    });

    private static int VisibilityWork(VisibilityInput? input, byte[] ram, byte[] expected, int other)
    {
        if (input is null) return other;
        Assert.NotEmpty(input.Checks);
        int clocks = input.Other;
        foreach (var call in input.Checks)
        {
            Assert.Equal(call.Inside, call.Entry.Advance(ram, out int work));
            clocks += work;
        }
        Assert.Equal(other, clocks);
        // Rebuild each active list in service order, before its
        // independent traversal by the CX4 sprite producer.
        Assert.Equal(expected[0xE8..0xEE], ram[0xE8..0xEE]);
        for (int group = 0; group < 6; group++)
        {
            int start = 0x700 + group * 64, end = start + ram[0xE8 + group] * 2;
            Assert.Equal(expected[start..end], ram[start..end]);
        }
        return clocks;
    }

    private static int MotionWork(MotionInput? motion, int other, int clocks)
    {
        if (motion is null) return clocks;
        Assert.NotEmpty(motion.Moves);
        foreach (var call in motion.Moves)
        {
            Assert.Equal(call.After, call.Entry.Advance(call.Before, out int work));
            clocks += work;
        }
        Assert.Equal(other, clocks);
        return clocks;
    }

    private static int DisplayWork(DisplayInput display, byte[] image, int clocks)
    {
        foreach (var call in display.Requests ?? [])
        {
            Assert.Equal(call.Requested, call.Before.Requested);
            clocks += call.Before.CpuMasterCycles;
        }
        foreach (var call in display.Steering ?? [])
        {
            Assert.Equal((call.Timer, call.Speed), call.Before.Advance(out int work));
            clocks += work;
        }
        foreach (var call in display.Flicker ?? [])
        {
            Assert.Equal(call.Submitted, call.Before.Submitted);
            clocks += call.Before.CpuMasterCycles;
        }
        foreach (var call in display.Palette)
        {
            var visit = call.Before.Advance();
            Assert.Equal((call.Timer, call.Next, call.Copied, call.Notify),
                (visit.Timer, visit.Next, visit.Copied, visit.Notify));
            clocks += visit.CpuMasterCycles;
        }
        foreach (var call in display.Ticks)
        {
            Assert.Equal(call.After, call.Before.Advance(image.AsSpan(0x3F * 0x8000, 0x8000), out int work));
            clocks += work;
        }
        foreach (var call in display.Transfers)
        {
            Assert.Equal(call.After, call.Before.Advance(image.AsSpan(5 * 0x8000, 0x8000), out int work));
            clocks += work;
        }
        return clocks;
    }

    private static int TerrainWork(TerrainInput terrain, byte[] image, int other)
    {
        int previous = terrain.Other + terrain.Queries.Sum(query => query.CpuMasterCycles);
        if (terrain.Contacts is not { } contacts)
        {
            Assert.Null(terrain.Residual);
            Assert.Equal(terrain.Other, other);
            return other + terrain.Queries.Sum(query => query.CpuMasterCycles);
        }

        Assert.NotEmpty(contacts);
        Assert.NotNull(terrain.Residual);
        Assert.Equal(terrain.Residual.Value, other);
        int clocks = other + terrain.Queries.Where(q => q.Direct).Sum(q => q.CpuMasterCycles);
        var generated = new List<X3TerrainLookupClock>();
        foreach (var call in contacts)
        {
            var result = X3TerrainContactClock.Advance(call.Page, call.Actor, call.Control,
                image.AsSpan(6 * 0x8000, 0x8000), Material.Value, generated.Add);
            Assert.Equal((call.X, call.Y, call.Flags), (result.X, result.Y, result.Flags));
            clocks += result.CpuMasterCycles;
        }
        Assert.Equal(terrain.Queries.Where(q => !q.Direct), generated);
        Assert.Equal(previous, clocks);
        return clocks;
    }

    // The optional projection splits $DFC6 and $E0C6 out of the
    // instruction count. Neither final plane nor the expected total
    // participates in the prediction.
    private static int FrontWork(TaskInput input, byte[] image)
    {
        if (input.CameraVisit is not { } visit) return input.Front;
        var ram = new byte[8192];
        void Put(int at, ushort value) => System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(at), value);
        Put(0x9DD, visit.X);
        Put(0x9E0, visit.Y);
        Put(0x9FA, visit.PreviousX);
        Put(0x9FC, visit.PreviousY);
        ram[0x9FF] = visit.Health;
        Assert.Equal(128, visit.Planes.Length);
        visit.Planes.CopyTo(ram, 0x1E58);
        var camera = X3CameraVisitClock.Advance(ram);
        int other = visit.Other;
        if (visit.Sweep is { } pass)
        {
            int otherWork = pass.Display?.Other ?? pass.Terrain?.Residual ?? pass.Terrain?.Other ?? pass.Measured;
            int actors = VisibilityWork(pass.Visibility, ram, input.Memory, pass.Motion?.Other ?? otherWork);
            actors = MotionWork(pass.Motion, otherWork, actors);
            if (pass.Display is { } display)
                actors = DisplayWork(display, image, actors);
            if (pass.Terrain is { } terrain)
            {
                Assert.NotEmpty(terrain.Queries);
                actors = TerrainWork(terrain, image, actors);
            }
            Assert.Equal(pass.Measured, actors);
            other = actors + X3ActorSweepClock.CpuMasterCycles(pass.Visits);
            Assert.Equal(visit.Other, other);
        }
        int predicted = other + camera.CpuMasterCycles;
        Assert.Equal(visit.Expected, ram[0x1E58..0x1ED8]);
        Assert.Equal(visit.NextX, System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x9DD)));
        Assert.Equal(input.Front, predicted);
        return predicted;
    }

    private static X3SpriteTaskResume Run(TaskInput input, SnesNtscCpuClock clock, byte[] image,
        bool resident = true)
    {
        Assert.Equal(0, clock.AdvanceCpuWork(FrontWork(input, image)).VBlankEdges);
        if (input.Camera != 0)
            Assert.Equal(input.Camera, clock.MasterCycles);
        Assert.Equal(8192, input.Memory.Length);
        var markers = Markers(input);
        var strips = X3CameraStripClock.FromOrdinaryScan(input.Memory);

        // Both valid JOY words take the same port path. Predict the number
        // of posts before choosing which pad sample reaches the next task.
        Assert.True(input.First.HasValue, "Expected a following controller sample.");
        Assert.Equal(0, (input.First.Value | input.Second.GetValueOrDefault()) & 15);
        X3SpriteTaskResume Simulate(SnesNtscCpuClock time, ushort admitted) =>
            X3TaskReturnClock.ResumeFromCameraEvents(time, input.Memory, markers, strips.Payloads,
                new(admitted), new(input.First.Value), portReady: true, program: new X3Cx4Program(image, resident, resident)).Sprites;
        var retry = FromCounter(clock.MasterCycles, clock.HorizontalMasterCycles, clock.Scanline, clock.OddField);
        var result = Simulate(clock, input.First.Value);
        if (result.Task.DiscardedPost.HasValue && input.First != input.Second)
        {
            Assert.True(input.Second.HasValue, "The final observed post cannot be discarded.");
            result = Simulate(retry, input.Second.Value);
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
    public void EndingBeforeTheNextControllerSampleRequiresAnUninterruptedAcknowledgement()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var inputs = Read("Frost Shield", "visits.jsonl").ToDictionary(row => row.Sample);
        X3TaskReturn Stop(TaskInput input, SnesNtscCpuClock clock)
        {
            Assert.Equal(0, clock.AdvanceCpuWork(FrontWork(input, image)).VBlankEdges);
            return X3TaskReturnClock.AcknowledgeFromCameraEvents(clock, input.Memory, Markers(input), new(image));
        }

        var ordinary = inputs[722];
        var time = SnesNtscCpuClock.FromNonInterlacedPowerOn(ordinary.Start);
        var resume = Run(ordinary, SnesNtscCpuClock.FromNonInterlacedPowerOn(ordinary.Start), image);
        Assert.Equal(resume.Task.Acknowledgement, Stop(ordinary, time));
        Assert.InRange(time.MasterCycles, ordinary.Poll + 36, resume.Task.NormalInterrupt.AcceptedAt - 1);

        foreach (var sample in new[] { 733, 827 })
        {
            var input = inputs[sample];
            Assert.Throws<NotSupportedException>(() =>
                Stop(input, SnesNtscCpuClock.FromNonInterlacedPowerOn(input.Start)));
        }
    }

    [PrivateClockFact(requireContinuation: true)]
    public void TheSameInitialPhasePredictsAllFrostPostsThroughTheLastInput()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var anchors = Read("Frost Shield", "visits.jsonl").ToDictionary(row => row.Sample);
        var clock = X3PauseReturnTests.AfterPause(image);
        var held = new List<int>();
        var saved = new Dictionary<int, int>();
        int next = 13, retries = 0;
        var inputs = Read("Frost Shield", "continuous.jsonl")
            .Concat(Read("Frost Shield", "continuation.jsonl"));
        X3TaskInterrupt last = default;
        foreach (var row in inputs)
        {
            Assert.Equal(next, row.Sample);
            long start = clock.MasterCycles;
            var sprites = Run(row, clock, image);
            var task = sprites.Task;
            last = task.NormalInterrupt;
            saved[last.ResumePc] = saved.GetValueOrDefault(last.ResumePc) + 1;
            if (task.DiscardedPost is { } discarded)
            {
                held.Add(row.Sample);
                retries += discarded.BusyReads;
            }
            if (anchors.Remove(row.Sample, out var observed))
            {
                Assert.Equal(observed.Start, start);
                Assert.Equal(observed.Next, clock.MasterCycles);
                Assert.Equal(observed.Held, task.DiscardedPost.HasValue);
                var cmd = sprites.Command!.Value;
                Assert.Equal((observed.Pages, observed.Reads, observed.Poll + 36),
                    (cmd.PageReads, cmd.CommandReads, cmd.FinalStrobe));
                var irq = task.Acknowledgement.Interrupt ?? task.NormalInterrupt;
                Assert.Equal((observed.Pc, observed.Stack, observed.Vector - 62),
                    (irq.ResumePc, irq.StackPointer, irq.AcceptedAt));
                var pad = task.NormalHandler.First;
                Assert.Equal(observed.Joy, new[] { pad.Current, pad.Previous, pad.Pressed });
            }
            next += task.DiscardedPost.HasValue ? 2 : 1;
        }
        Assert.Empty(anchors);
        Assert.Equal(new[] { 733, 756, 761, 777, 780, 783, 787, 789, 791, 793, 795, 800, 804, 816,
            2904, 2910, 2916, 3984, 4011, 4336, 4354 }, held);
        Assert.Equal(607, retries);
        Assert.Equal(3, saved.Count);
        Assert.Equal((2478, 3002, 1), (saved[0x8103], saved[0x8106], saved[0x8131]));

        // Last recorded input. No synthetic pad or following idle interrupt.
        var terminal = Read("Frost Shield", "terminal.jsonl").Single();
        Assert.Equal(5515, next);
        Assert.Equal(next, terminal.Sample);
        Assert.Null(terminal.First);
        Assert.Null(terminal.Second);
        const long edge = 8_657_498_252L;
        // The vector fetch starts 62 clocks after acceptance. Its JML
        // consumes another 32 before the first instruction at $7E:2000.
        Assert.Equal((0x8103, edge + 26), (last.ResumePc, last.AcceptedAt));
        Assert.Equal(edge + 120, last.AcceptedAt + 62 + 32);
        // $8108 admits the controller at H80. The return via $814B to
        // $9987 crosses the refresh in that same scanline.
        var admitted = SnesNtscCpuClock.FromNonInterlacedPowerOn(edge + 12_356);
        Assert.Equal(80, admitted.HorizontalMasterCycles);
        admitted.AdvanceCpuWork(514);
        Assert.Equal(admitted.MasterCycles, clock.MasterCycles);
        Assert.Equal(0, clock.AdvanceCpuWork(FrontWork(terminal, image)).VBlankEdges);
        Assert.Equal(edge + 93_378, clock.MasterCycles);
        var result = X3TaskReturnClock.AcknowledgeFromCameraEvents(clock, terminal.Memory, Markers(terminal), new(image));
        Assert.True(result.PostCleared);
        Assert.Null(result.Interrupt);
        Assert.Equal(edge + 125_474, clock.MasterCycles);
    }

    [PrivateClockFact(requireContinuation: true)]
    public void RecoveryAdmitsPlayerWorkIncludingTheChargeBlinkTimer()
    {
        var expected = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "health-recovery.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .ToDictionary(row => row[1], row => row[2..]);
        Assert.Equal(47, expected.Count);
        var blink = new List<byte>();
        int visits = 0, recovery = 0;
        TaskInput? previous = null;
        foreach (var row in Read("Frost Shield", "continuous.jsonl")
            .Concat(Read("Frost Shield", "continuation.jsonl")).Concat(Read("Frost Shield", "terminal.jsonl")))
        {
            var ram = row.Memory;
            if (expected.Remove(row.Sample, out var status))
                Assert.Equal(status, new[] { ram[0x9FF] & 127, ram[0x1FD2], ram[0x153F], ram[0x1F25], ram[0x1F35] });

            Assert.All(ram[0x1F25..0x1F2C], flag => Assert.Equal(ram[0x1F25], flag));
            Assert.Equal(127 * ram[0x1F25], ram[0x1F4F]);
            if (previous != null)
            {
                var old = previous.Memory;
                Assert.Equal((old[0x9CB] + 1) & 255, ram[0x9CB]);
                Assert.Equal((old[0x9CC] + 1) & 255, ram[0x9CC]);
                Assert.Equal((old[0x9CF] + row.Sample - previous.Sample) & 255, ram[0x9CF]);
                if (old[0x1F25] != 0)
                {
                    recovery++;
                    Assert.Equal(0x18, ram[0x9DA]);
                    Assert.Equal(old[0xA2F..0xA31], ram[0xA2F..0xA31]);
                    if (old[0xA33] != 0)
                        blink.Add(ram[0xA32]);
                }
            }
            previous = row;
            visits++;
        }
        Assert.Empty(expected);
        Assert.Equal((5482, 37), (visits, recovery));
        Assert.Equal(new byte[] { 2, 1, 2, 1, 2, 1, 2, 1, 2, 1 }, blink);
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
