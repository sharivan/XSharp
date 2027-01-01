using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;
using Phase = XSharp.Bosses.X2.MechaniloidControl.Phase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class MechaniloidCaptureTheoryAttribute : TheoryAttribute
    {
        public MechaniloidCaptureTheoryAttribute(bool withPort = false, bool withApproach = false)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CF0_INTERRUPTS")))
                Skip = "Requires local X2 USA and the private output of linux_x2_mechaniloid_clock.py.";
            else if ((withPort || withApproach) && !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CF0_PORTS")))
                Skip = "Requires a second private output of linux_x2_mechaniloid_clock.py --ports.";
            else if (withApproach && !File.Exists(Path.Combine(
                Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CF0_PORTS")!, "5128-WRAM.bin")))
                Skip = "Requires the extended hatch capture from linux_x2_mechaniloid_clock.py --approach.";
        }
    }

    [MechaniloidCaptureTheory(withPort: true)]
    [InlineData(5389)]
    [InlineData(5390)]
    [InlineData(5391)]
    [InlineData(6835)]
    [InlineData(6836)]
    [InlineData(6837)]
    public void X2MechaniloidTracksGateDisplayFromThePreviousSlotAcknowledgement(int field)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CF0_PORTS")!;
        var ram = File.ReadAllBytes(Path.Combine(root, $"{field - 1}-{0x812B}-WRAM.bin"));
        var samples = File.ReadLines(Path.Combine(root, "interrupts.csv")).Skip(1).Select(l => l.Split(','))
            .Where(r => int.Parse(r[0]) == field || int.Parse(r[0]) == field - 1 && int.Parse(r[1]) == 0x812B)
            .ToArray();
        string[] At(int pc) => Assert.Single(samples.Where(r => int.Parse(r[1]) == pc &&
            int.Parse(r[0]) == (pc == 0x812B ? field - 1 : field)));
        ushort pad = GatePad(root, field);
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(long.Parse(At(0x812B)[2]));
        var admission = X2LockedFallStageTasks.AdmitGateDisplay(clock, ram, pad);
        Assert.Equal(long.Parse(At(0x7E2000)[2]), admission.NmiEntry);
        var entry = At(0xCE75);
        Assert.Equal(long.Parse(entry[2]), clock.MasterCycles);
        Assert.Equal(byte.Parse(entry[12]), ram[0x9CB]);
        Assert.Equal(byte.Parse(entry[13]), ram[0x9CC]);
        Assert.Equal(byte.Parse(entry[14]), ram[0x9CE]);
        Assert.Equal(byte.Parse(entry[15]), ram[0x9CF]);
        Assert.Equal(ushort.Parse(entry[23]), admission.Controller.Seed);
        Assert.Equal(pad, admission.Controller.Held);
        Assert.Equal(0, admission.Controller.Pressed);
        if (!File.Exists(Path.Combine(root, "hatch.csv")))
            return;
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var held = X2LockedFallStageTasks.HoldGatePlayer(clock, ram, image);
        Assert.Equal(long.Parse(At(0xCEA4)[2]), held.Player);
        Assert.Equal(long.Parse(At(0xCEA8)[2]), held.AfterPlayer);
        Assert.Equal(long.Parse(At(0xCECA)[2]), held.AfterEffects);
        Assert.Equal(long.Parse(At(0xCED7)[2]), clock.MasterCycles);
        var sweep = File.ReadAllBytes(Path.Combine(root, $"hatch_{field}_{0xCED7}-WRAM.bin"));
        Assert.True(ram.AsSpan(0, 256).SequenceEqual(sweep.AsSpan(0, 256)));
        Assert.True(ram.AsSpan(512).SequenceEqual(sweep.AsSpan(512)));
        var hatch = X2LockedFallStageTasks.AdvanceGateHatch(clock, ram, image, 0);
        if (hatch.Action.HasValue)
            return;
        var wait = X2LockedFallStageTasks.WaitForHatch(clock, ram, image, 0);
        Assert.Equal(long.Parse(At(0xCEE4)[2]), wait.Enemies);
        Assert.Equal(long.Parse(At(0xCEF1)[2]), wait.AfterEnemies);
        Assert.Equal(long.Parse(At(0xCF1A)[2]), wait.Contact);
        Assert.Equal(long.Parse(At(0xCF1E)[2]), wait.AfterContact);
        Assert.Equal(long.Parse(At(0xCF26)[2]), clock.MasterCycles);
        Assert.Equal(1, ram[0xEB]);
        Assert.Equal(0x1518, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x7C0)));
        var post = File.ReadAllBytes(Path.Combine(root, $"{field}-{0x812B}-WRAM.bin"));
        const int x = X2SceneMemory.PlayerAddress;
        Assert.True(ram.AsSpan(x, 0xB0).SequenceEqual(post.AsSpan(x, 0xB0)));
        Assert.True(ram.AsSpan(0x1518, 48).SequenceEqual(post.AsSpan(0x1518, 48)));
    }

    // Isolate the moving item and terrain work upstream of the camera.
    // The continuous check below shares one state across the same visits.
    [MechaniloidCaptureTheory(withApproach: true)]
    [InlineData(5208, 5309)]
    [InlineData(6655, 6755)]
    public void X2MechaniloidTracksEveryMovingHatchThroughTerrain(int first, int closing)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CF0_PORTS")!;
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var visits = File.ReadLines(Path.Combine(root, "interrupts.csv")).Skip(1).Select(l => l.Split(','))
            .Select(r => (Field: int.Parse(r[0]), Pc: int.Parse(r[1]), Cycle: long.Parse(r[2])))
            .Where(r => r.Field >= first && r.Field <= closing)
            .ToLookup(r => (r.Field, r.Pc), r => r.Cycle);
        for (int field = first; field <= closing; field++)
        {
            long At(int pc) => Assert.Single(visits[(field, pc)]);
            var ram = File.ReadAllBytes(Path.Combine(root, $"hatch_{field}_{0xCED7}-WRAM.bin"));
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(At(0xCED7));
            var ride = X2LockedFallStageTasks.DescendWithHatch(clock, ram, image, 0);
            Assert.Equal(At(0xCEE4), ride.Enemies);
            Assert.Equal(At(0xCEF1), ride.AfterEnemies);
            Assert.Equal(At(0xCF1A), ride.Contact);
            Assert.Equal(At(0xCF1E), ride.AfterContact);
            Assert.Equal(At(0xCF26), clock.MasterCycles);
            Assert.Equal(field == closing ? 8 : 6, ram[0x1519]);
            var target = File.ReadAllBytes(Path.Combine(root, $"{field}-{0xCF26}-WRAM.bin"));
            Assert.True(ram.AsSpan(0, 256).SequenceEqual(target.AsSpan(0, 256)), $"Page zero on {field}");
            Assert.True(ram.AsSpan(512).SequenceEqual(target.AsSpan(512)), $"WRAM on {field}");
        }
    }

    // Keep the opening script through the entire descent, wait and release.
    // A shorter recording begins at the first available stationary sweep.
    private static (byte[] Ram, SnesNtscCpuClock Clock) RunWaitingHatchPasses(
        byte[] image, string root, int release)
    {
        bool approach = File.Exists(Path.Combine(root, "5128-WRAM.bin"));
        int first = release - (approach ? 81 : 3);
        int rideStart = !approach ? first : release switch
        {
            5391 => 5208,
            6837 => 6655,
            _ => throw new InvalidDataException("No moving hatch interval for this release.")
        };
        int contact = rideStart - 53;
        int start = !approach ? first : release == 5391 ? 5128 : 6580;
        var pads = File.ReadLines(Path.Combine(root, "pad.tsv")).Skip(start - 1).Take(release - start + 1)
            .Select(ParseGatePad).ToArray();
        var log = File.ReadLines(Path.Combine(root, "interrupts.csv")).Skip(1).Select(l => l.Split(','))
            .Select(r => (Field: int.Parse(r[0]), Pc: int.Parse(r[1]), Cycle: long.Parse(r[2])))
            .Where(r => r.Field >= start && r.Field <= release)
            .ToLookup(r => (r.Field, r.Pc), r => r.Cycle);
        long At(int field, int pc) => Assert.Single(log[(field, pc)]);
        var ram = File.ReadAllBytes(Path.Combine(root, $"hatch_{start}_{0xCED7}-WRAM.bin"));
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(At(start, 0xCED7));
        void Check(string name)
        {
            var target = File.ReadAllBytes(Path.Combine(root, name + "-WRAM.bin"));
            Assert.True(ram.AsSpan(0, 256).SequenceEqual(target.AsSpan(0, 256)), name);
            Assert.True(ram.AsSpan(512).SequenceEqual(target.AsSpan(512)), name);
        }
        void CheckDisplay(int field, X2LockedFallStageTasks.HatchDisplay display)
        {
            Assert.Equal(At(field, 0xCF2F), display.AfterCamera);
            Assert.Equal(At(field, 0xCF49), display.AfterTriggers);
            var task = display.Task;
            Assert.Equal(At(field, 0xCF4E), task.Preparation.PostMainEntry);
            Assert.Equal(At(field, 0xDC50), task.Preparation.EventScanEntry);
            Assert.Equal(At(field, 0xD25A), task.Preparation.HudEntry);
            Assert.Equal(At(field, 0xD36D), task.Preparation.ListsEntry);
            Assert.Equal(log[(field, 0x810A)].First(c => c > task.Preparation.ListsEntry), task.SlotOneEntry);
            Assert.Equal(At(field, 0x812B), clock.MasterCycles);
            Check($"{field}-{0x812B}");
        }
        for (int field = start; field <= release; field++)
        {
            if (field > start)
            {
                // The three queued opening commands and the first closing
                // command are each accepted at the next NMI on both routes.
                bool? ready = approach && ((field > contact && field <= contact + 3) || field == first) ? true : null;
                var next = field <= contact
                    ? X2LockedFallStageTasks.AdmitGateApproach(clock, ram, pads[field - start], ready)
                    : X2LockedFallStageTasks.AdmitGateDisplay(clock, ram, pads[field - start], ready);
                Assert.Equal(At(field, 0x7E2000), next.NmiEntry);
                Assert.Equal(At(field, 0xCE75), clock.MasterCycles);
                if (field <= contact)
                    X2LockedFallStageTasks.ApproachGatePlayer(clock, ram, image);
                else
                    X2LockedFallStageTasks.HoldGatePlayer(clock, ram, image);
                Assert.Equal(At(field, 0xCED7), clock.MasterCycles);
                Check($"hatch_{field}_{0xCED7}");
            }
            if (field == release)
                return (ram, clock);
            if (field < first)
            {
                bool opening = field < rideStart;
                var ride = field <= contact ? X2LockedFallStageTasks.ApproachGateHatch(clock, ram, image, 0)
                    : opening ? X2LockedFallStageTasks.OpenGateHatch(clock, ram, image, 0)
                    : X2LockedFallStageTasks.DescendWithHatch(clock, ram, image, 0);
                Assert.Equal(At(field, 0xCEE4), ride.Enemies);
                Assert.Equal(At(field, 0xCEF1), ride.AfterEnemies);
                Assert.Equal(At(field, 0xCF1A), ride.Contact);
                Assert.Equal(At(field, 0xCF1E), ride.AfterContact);
                Assert.Equal(At(field, 0xCF26), clock.MasterCycles);
                Check($"{field}-{0xCF26}");
                CheckDisplay(field, field < contact ? X2LockedFallStageTasks.FinishGateApproach(clock, ram, image)
                    : opening ? X2LockedFallStageTasks.FinishGateOpening(clock, ram, image, 0)
                    : X2LockedFallStageTasks.FinishGateMotion(clock, ram, image));
                continue;
            }
            var visit = X2LockedFallStageTasks.AdvanceGateHatch(clock, ram, image, 0);
            Assert.False(visit.Action.HasValue);
            X2LockedFallStageTasks.WaitForHatch(clock, ram, image, 0);
            Assert.Equal(At(field, 0xCF26), clock.MasterCycles);
            var display = X2LockedFallStageTasks.FinishGateWait(clock, ram, image);
            CheckDisplay(field, display);
        }
        throw new InvalidDataException("No hatch release in the capture interval.");
    }

    private static ushort GatePad(string root, int field) =>
        ParseGatePad(File.ReadLines(Path.Combine(root, "pad.tsv")).ElementAt(field - 1));

    private static ushort ParseGatePad(string line) => line.Split('\t')[1] switch
        {
            "" => 0,
            "Y" => 0x4000,
            _ => throw new InvalidDataException()
        };

    private static (byte[] Start, SnesNtscCpuClock Clock) ObserveGateSelection(
        byte[] image, int request, int palette, X2ObjectGraphicsLoader loader)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CF0_PORTS")!;
        byte[] Sample(int field, int pc) => File.ReadAllBytes(Path.Combine(root, $"{field}-{pc}-WRAM.bin"));
        var sites = File.ReadLines(Path.Combine(root, "interrupts.csv")).Skip(1).Select(l => l.Split(','))
            .Select(r => (Field: int.Parse(r[0]), Pc: int.Parse(r[1]), Cycle: long.Parse(r[2])))
            .Where(r => r.Field >= request && r.Field <= palette).ToArray();
        long Arrival(int pc) => Assert.Single(sites.Where(r => r.Pc == pc)).Cycle;

        byte[] initial;
        SnesNtscCpuClock clock;
        string hatch = Path.Combine(root, "hatch.csv");
        if (File.Exists(hatch))
        {
            // Keep one state through the moving and stationary passes and the opening.
            var marks = File.ReadLines(hatch).Skip(1).Select(l => l.Split(','))
                .Where(r => int.Parse(r[0]) == request).ToDictionary(r => int.Parse(r[1]), r => long.Parse(r[2]));
            (initial, clock) = RunWaitingHatchPasses(image, root, request);
            Assert.Equal(marks[0x00CED7], clock.MasterCycles);
            var pass = X2LockedFallStageTasks.AdvanceGateHatch(clock, initial, image, 0);
            Assert.Equal(marks[0x01DDBB], pass.Script);
            Assert.Equal(marks[0x01DDC8], pass.Maps);
            Assert.Equal(marks[0x01DDCB], pass.Action);
            Assert.Equal(Arrival(0x01DDCF), clock.MasterCycles);
            var atRelease = Sample(request, 0x01DDCF);
            Assert.True(initial.AsSpan(0, 256).SequenceEqual(atRelease.AsSpan(0, 256)));
            Assert.True(initial.AsSpan(512).SequenceEqual(atRelease.AsSpan(512)));
        }
        else
        {
            initial = Sample(request, 0x01DDCF);
            clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(Arrival(0x01DDCF));
        }
        long enemies = X2LockedFallStageTasks.ReleaseGateDoor(clock, initial.AsSpan(0, X2SceneMemory.BytesPerFrame), 0);
        Assert.Equal(Arrival(0xCEE4), enemies);
        Assert.Equal(Arrival(0x07934F), clock.MasterCycles);
        byte[] atGate = Sample(request, 0x07934F);
        Assert.True(initial.AsSpan(0, 256).SequenceEqual(atGate.AsSpan(0, 256)));
        Assert.True(initial.AsSpan(512).SequenceEqual(atGate.AsSpan(512)));
        // Project the already issued high-level request into the single
        // initial work area. No post-wait state is imported.
        Assert.Equal((1, 0, 14, 0, 0), ((int)initial[0xD18], (int)initial[0xD19], (int)initial[0xD22],
            (int)initial[0x40], (int)initial[0x41]));
        initial[0xD19] = initial[0xCF] = 2;
        initial[0xA7A] |= 0x30;
        initial[0x40] = initial[0x41] = 1;
        initial[0x1F18] = checked((byte) loader.LoadSet);
        initial[0x1F1A] = 5;
        byte[] staged = Sample(request, 0x8457);
        Assert.True(initial.AsSpan(0, 256).SequenceEqual(staged.AsSpan(0, 256)));
        Assert.True(initial.AsSpan(512).SequenceEqual(staged.AsSpan(512)));
        var port = X2LockedFallStageTasks.BeginGateRequest(clock, initial[0x1F39], image);
        Assert.NotNull(port);
        long atWrapper = Arrival(0x8457);
        long afterHead = Arrival(0x8462);
        Queue<long> Visits(int pc) => new(sites.Where(r => r.Cycle > atWrapper && r.Cycle < afterHead &&
            r.Pc == pc).Select(r => r.Cycle));
        var entries = Visits(0x837B);
        var returns = Visits(0x8456);
        var interrupts = Visits(0x7E2000);
        var gates = Visits(0x7E2027);
        var posts = Visits(0x7E2034);
        var resumes = Visits(0x7E2042);
        void Resume()
        {
            while (port.AwaitingNmi)
            {
                port.ResumeInterrupt();
                Assert.Equal(interrupts.Dequeue(), port.LastVector);
                Assert.Equal(gates.Dequeue(), port.LastBlocked.Gate);
                Assert.Equal(posts.Dequeue(), port.LastBlocked.Post);
                Assert.Equal(resumes.Dequeue(), port.LastBlocked.Return);
            }
        }
        var selectors = new Queue<byte>([0x4D, 0x4F, 0x54, 0x26]);
        bool entering = true;
        foreach (var row in File.ReadLines(Path.Combine(root, "handshake.csv")).Skip(1).Select(l => l.Split(',')))
        {
            int field = int.Parse(row[0]);
            if (field < request || field > palette)
                continue;
            Resume();
            var poll = port.Comparison;
            if (entering)
            {
                Assert.Equal(entries.Dequeue(), port.TransferEntry);
                Assert.Equal(selectors.Dequeue(), poll.Selector);
                entering = false;
            }
            int site = poll.Poll switch
            {
                X2PortTransferPoll.Shadow => 0x83B9,
                X2PortTransferPoll.Ready => 0x83CA,
                X2PortTransferPoll.Header => 0x844A,
                X2PortTransferPoll.Data => poll.ByteIndex + 1 == poll.BlockLength ? 0x83FE : 0x83EE,
                _ => throw new InvalidOperationException()
            };
            Assert.Equal(int.Parse(row[1]), site);
            long? prior = port.LastReturn;
            // Use only the comparison result, never the observed timing.
            port.Advance(row[3] switch { "0" => false, "1" => true, _ => throw new InvalidDataException() });
            Resume();
            Assert.Equal(long.Parse(row[2]), port.LastComparisonBranch);
            if (port.LastReturn != prior)
            {
                Assert.Equal(returns.Dequeue(), port.LastReturn);
                entering = true;
            }
        }
        Assert.True(port.Complete);
        Assert.Empty(interrupts);
        Assert.Empty(gates);
        Assert.Empty(posts);
        Assert.Empty(resumes);
        Assert.Empty(entries);
        Assert.Empty(returns);
        Assert.Empty(selectors);
        Assert.Equal(Arrival(0x079377), clock.MasterCycles);
        X2LockedFallStageTasks.EnterGatePalette(clock, port);
        Assert.Equal(Arrival(0xB1A8), clock.MasterCycles);
        return (initial, clock);
    }

    [MechaniloidCaptureTheory(withPort: true)]
    [InlineData(5418, 46, 614, 278, 0)]
    [InlineData(6864, 47, 943, 582, 312)]
    public void X2MechaniloidCarriesThePortWaitThroughTheLockedFall(int first, int admission,
        int at35, int at36, int at37) =>
        TrackMechaniloidFall(first, false, false, admission, at35, at36, at37, withPort: true);

    // Cross the initial height/history or the charge/pose/effect and pad between
    // the two starts. Only rows with both switches off are BSNES comparisons.
    [MechaniloidCaptureTheory]
    [InlineData(5418, false, false, 46, 614, 278, 0)]
    [InlineData(6864, false, false, 47, 943, 582, 312)]
    [InlineData(5418, true, false, 47, 654, 303, 36)]
    [InlineData(6864, true, false, 47, 864, 563, 170)]
    [InlineData(5418, false, true, 47, 864, 558, 159)]
    [InlineData(6864, false, true, 45, 226, 0, 0)]
    public void X2MechaniloidTracksTheDecoderThroughBothLockedFalls(int first, bool crossHeight,
        bool crossCharge, int admission, int at35, int at36, int at37) =>
        TrackMechaniloidFall(first, crossHeight, crossCharge, admission, at35, at36, at37, withPort: false);

    private void TrackMechaniloidFall(int first, bool crossHeight, bool crossCharge, int admission,
        int at35, int at36, int at37, bool withPort)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CF0_INTERRUPTS")!;
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(image)));
        string[] pads = File.ReadAllLines(Path.Combine(root, "pad.tsv"));
        byte[] Sample(int n) => File.ReadAllBytes(Path.Combine(root, $"{n}-WRAM.bin"));
        static ushort Word(ReadOnlySpan<byte> b, int i) => BinaryPrimitives.ReadUInt16LittleEndian(b[i..]);
        static short Signed(ReadOnlySpan<byte> b, int i) => BinaryPrimitives.ReadInt16LittleEndian(b[i..]);
        static int Raw(ReadOnlySpan<byte> b, int i) => b[i] + 256 * Word(b, i + 1);
        var hooks = File.ReadLines(Path.Combine(root, "interrupts.csv")).Skip(1).Select(l => l.Split(','))
            .ToLookup(r => (int.Parse(r[0]), int.Parse(r[1])));
        long Arrival(int field, int pc) => long.Parse(Assert.Single(hooks[(field, pc)])[2]);

        using var graphics = new StageGraphics(engine);
        var boss = PrepareMechaniloid(true);
        var loader = new X2ObjectGraphicsLoader();
        engine.X2ObjectGraphicsTask = loader;
        VisitMechaniloid(boss);
        Assert.Equal(Phase.Loading, boss.Control.State);
        Assert.True(engine.X2ObjectGraphicsBusy);
        Assert.Equal((0, 10), (loader.Stage, loader.LoadSet));
        loader.PostDisplaySignal();
        bool observed = !crossHeight && !crossCharge;
        var (request, palette) = first == 5418 ? (5391, 5418) : (6837, 6863);
        // Resume the closing door, then project the request and wait for
        // its return to the palette service with slot zero still active.
        // The crossed controls isolate the later fall at the first $812B.
        var (start, clock) = withPort ? ObserveGateSelection(image, request, palette, loader) :
            (Sample(observed ? request : first), SnesNtscCpuClock.FromNonInterlacedPowerOn(observed ?
                Arrival(palette, 0xB1A8) : Arrival(first, 0x812B)));
        if (!observed)
        {
            byte[] other = Sample(first == 5418 ? 6864 : 5418);
            var p = start.AsSpan(0x9D8);
            var a = other.AsSpan(0x9D8);
            if (crossHeight)
            {
                a.Slice(7, 3).CopyTo(p[7..]);
                a.Slice(0x24, 2).CopyTo(p[0x24..]);
            }
            if (crossCharge)
            {
                foreach (int i in new[] { 15, 19, 20, 21, 23, 0x37, 0x39, 0x50, 0x57, 0x58, 0x5A, 0x5B, 0x7E, 0xA4, 0xA5 })
                    p[i] = a[i];
                other.AsSpan(0xB48, 0x180).CopyTo(start.AsSpan(0xB48));
                other.AsSpan(0xA8, 2).CopyTo(start.AsSpan(0xA8));
            }
        }
        var tiles = X2CameraTileQueue.FromDescriptors(start.AsSpan(0xF000, Word(start, 0xA6)));
        var memory = start[..8192];
        var gameplay = X2NormalGameplayClock.FromInitialState(clock, loader, tiles, memory,
            [0x40, 0x80, 0x20, 8, 4, 1]);
        X2LockedFallStageTasks tasks;

        void CheckSuspend(int field, long? nmi)
        {
            Assert.Equal(Arrival(field, 0x7E2000), nmi);
            var signal = Assert.Single(hooks[(field, 0x819D)]);
            Assert.Equal(int.Parse(signal[26]), loader.RemainingBytes);
            // $819D to the outer loop includes a refresh if the return crosses one.
            var resume = SnesNtscCpuClock.FromNonInterlacedPowerOn(long.Parse(signal[2]));
            resume.AdvanceCpuWork(24);
            Assert.Equal(resume.MasterCycles, clock.MasterCycles);
        }
        if (observed)
        {
            var gate = X2LockedFallStageTasks.ResumeGateRequest(gameplay, memory, image,
                static (_, _) => 0, previousResident: true, commandResident: true);
            tasks = gate.Tasks;
            var setupDisplay = gate.Tail.Display;
            Assert.Equal(Arrival(palette, 0xCF26), gate.Tail.CameraEntry);
            Assert.Equal(Arrival(palette, 0xCF2F), gate.Tail.CameraReturn);
            Assert.Equal(Arrival(palette, 0xCF49), setupDisplay.ArmorEntry);
            Assert.Equal(Arrival(palette, 0xDC50), setupDisplay.EventScanEntry);
            Assert.Equal(Arrival(palette, 0xD25A), setupDisplay.HudEntry);
            Assert.Equal(96, gate.Tail.TileQueueBytes);
            Assert.Equal(Arrival(first, 0x812B), setupDisplay.SlotAcknowledgement);
            CheckSuspend(first + 1, setupDisplay.NmiEntry);
            Assert.Equal(first != palette, setupDisplay.Discarded);
            if (first == palette)
                Assert.Null(setupDisplay.BlockedNmi);
            else
            {
                Assert.Equal(Arrival(first, 0x7E2000), setupDisplay.BlockedNmi!.Value.Entry);
                Assert.Equal(Arrival(first, 0x7E2042) - Arrival(first, 0x7E2000), setupDisplay.BlockedNmi.Value.Duration);
                Assert.Equal(X2NormalGameplayPhase.Discarded, gameplay.Phase);
                var before = (clock.MasterCycles, gameplay.Held, gameplay.Seed, gameplay.LogicCounter, loader.RemainingBytes);
                Assert.Null(tasks.Advance(image, 0xFFFF, static (_, _) => 0,
                    static _ => throw new InvalidOperationException(), true, true));
                Assert.Equal(before, (clock.MasterCycles, gameplay.Held, gameplay.Seed, gameplay.LogicCounter,
                    loader.RemainingBytes));
            }
            Assert.Equal(X2NormalGameplayPhase.Retained, gameplay.Phase);
            Assert.Equal(0, tiles.QueueBytes);
        }
        else
        {
            loader.Visit(image);
            if (start[0xA1] != 0) loader.Queue.RequestPalette();
            var tick = new X2GraphicsDecodeClock(clock, loader);
            tick.SetNextNmi(tiles.Sizes);
            tick.Dispatch();
            while (loader.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
                tick.Advance();
            Assert.Equal(1, tick.NmiCount);
            tiles.Clear();
            tasks = new X2LockedFallStageTasks(gameplay, memory);
            memory[0xD22] ^= 1;
            Assert.Throws<NotSupportedException>(() => new X2LockedFallStageTasks(gameplay, memory));
        }
        var slots = Enumerable.Range(0, 40).Select(i => 0x1818 + 32 * i).Where(a => memory[a] != 0).ToArray();
        Assert.Equal(tasks.Palettes.Length, slots.Length);
        Array.Clear(memory);

        int ownerCalls = 0;
        X2LockedFallVisit VisitOwner(X2LockedFallOwner input)
        {
            ownerCalls++;
            var before = boss.Control.State;
            int timer = boss.Control.Timer;
            engine.Player.Origin = (input.X, input.Y);
            Assert.Equal(engine.X2ObjectGraphicsBusy, input.GraphicsBusy);
            VisitMechaniloid(boss);
            if (before == Phase.Loading)
                return new(X2MainActorWorkPlanner.MechaniloidGate(input.GraphicsBusy),
                    input.GraphicsBusy ? null : input.UnregisteredBackground);
            Assert.Equal(Phase.Wait, before);
            return new(X2MainActorWorkPlanner.MechaniloidDelay((byte) timer),
                X2BackgroundAnchor.Follow((ushort) boss.Control.X, (ushort) boss.Control.Y, 0x670, 0x758));
        }

        int uploaded = 0;
        for (int t = 0; t <= admission + 1; t++)
        {
            int n = first + 1 + t;
            ushort pad = pads[n - 1].Split('\t')[1] switch { "" => 0, "Y" => 0x4000, _ => throw new InvalidDataException() };
            if (crossCharge) pad ^= 0x4000;
            var pass = tasks.Advance(image, pad, static (_, _) => 0, VisitOwner,
                previousResident: true, commandResident: true);
            Assert.True(pass.HasValue);
            var result = pass.Value;
            Assert.False(tasks.Faulted);
            Assert.Equal(t + 1, ownerCalls);
            Assert.Equal(t < admission - 1, engine.X2ObjectGraphicsBusy);
            Assert.Equal(t < admission ? Phase.Loading : Phase.Wait, boss.Control.State);
            if (t >= admission)
                Assert.Equal((33 - (t - admission), (gameplay.Player.Motion.XRaw >> 8) + 120, 688),
                    (boss.Control.Timer, boss.Control.X, boss.Control.Y));
            if (t is >= 21 and <= 36) uploaded += result.TileQueueBytes;
            if (t is >= 35 and <= 37)
                Assert.Equal(t == 35 ? at35 : t == 36 ? at36 : at37, loader.RemainingBytes);
            if (t == 36)
            {
                // Resume with the active resource and its interrupted group
                // still owned by the same slot. No external alignment.
                using var stream = new MemoryStream();
                using var serializer = new BinarySerializer(stream) { MemberMetadata = true };
                serializer.WriteObject(tasks);
                stream.Position = 0;
                tasks = (X2LockedFallStageTasks) serializer.ReadObject();
                gameplay = tasks.Gameplay;
                clock = gameplay.Clock;
                engine.X2ObjectGraphicsTask = loader = gameplay.Loader;
                Assert.Equal(at36, loader.RemainingBytes);
            }
            if (!observed) continue;

            var display = result.Stage.Display;
            Assert.Equal(Arrival(n, 0xCE75), result.Stage.MainEntry);
            Assert.Equal(Arrival(n, 0xCF26), result.CameraEntry);
            Assert.Equal(Arrival(n, 0xCF2F), result.CameraReturn);
            Assert.Equal(Arrival(n, 0xCF49), display.ArmorEntry);
            Assert.Equal(Arrival(n, 0xDC50), display.EventScanEntry);
            Assert.Equal(Arrival(n, 0xD25A), display.HudEntry);
            Assert.Equal(Arrival(n, 0x812B), display.SlotAcknowledgement);
            if (display.NmiEntry is not null) CheckSuspend(n + 1, display.NmiEntry);
            else Assert.Empty(hooks[(n + 1, 0x819D)]);
            if (result.Stage.Admission.NmiEntry is long nmi) Assert.Equal(Arrival(n, 0x7E2000), nmi);

            // No later state is read until after the visit. Never feed it back.
            byte[] sample = Sample(n);
            var x = sample.AsSpan(0x9D8);
            var player = gameplay.Player;
            var motion = new X2PlayerDispatchMotion(Raw(x, 4), Raw(x, 7), Signed(x, 26), Signed(x, 28),
                Signed(x, 0x5C), Signed(x, 0x5F), x[30], Signed(x, 0x79));
            var timers = new X2PlayerDispatchTimers(x[127], x[128], x[84], x[81], x[82], x[117], x[78], x[79], x[83]);
            var animation = new X2PlayerAnimationState(x[19], x[15], x[23], Word(x, 20));
            var wall = new X2PlayerWallState(x[0x77], x[0x81], Signed(x, 0x61), x[0x56], Word(sample, 0x1F40),
                (x[0x70] & 1) != 0);
            byte equipment = sample[0x1FD0];
            var arm = new X2ArmDispatchState(x[0x7E], x[0x8F], x[0xA5], x[0x69], x[0x33], x[0x5B])
            {
                Charged7D = x[0x7D], PaletteCountdown5A = x[0x5A], PaletteSelector82 = x[0x82], Stock8E = x[0x8E]
            };
            Assert.Equal(new X2PlayerDispatchState(motion, timers, animation, x[0xA4], x[2], x[3],
                Word(x, 0x20), x[17], x[0x2B], x[0x2E], x[0x55], x[0x87], x[0x2D], wall, (equipment & 8) != 0,
                new(x[0x86], x[0x64], (equipment & 10) == 10), new(x[0x50], x[0x57], x[0x58], x[0x35]))
            {
                Arm = arm, Contact2C = x[0x2C], HelmetEquipped = (equipment & 1) != 0
            }, player);
            Assert.Equal((Word(x, 0x36), Word(x, 0x3A)), (gameplay.Held, gameplay.Pressed));
            Assert.Equal(x[0x73], gameplay.LowHealthTimer);
            var charge = tasks.Charge;
            Assert.Equal((x[0x57], x[0x58], x[0x5A], x[0x5B], x[0x82]),
                (charge.Counter, charge.Phase, charge.PaletteTimer, charge.PaletteLevel, charge.PaletteIndex));
            Assert.Equal((Word(sample, 0x1E5D), Word(sample, 0x1E60), Word(sample, 0x1E9D), Word(sample, 0x1EA0)),
                (gameplay.CameraX, gameplay.CameraY, gameplay.BackgroundX, gameplay.BackgroundY));
            Assert.Equal((sample[0x9CC], Word(sample, 0x9D6)), (gameplay.LogicCounter, gameplay.Seed));
            Assert.Equal(sample[0xD19], boss.Control.State == Phase.Wait ? 4 : 2);
            if (boss.Control.State == Phase.Wait)
                Assert.Equal(((int) sample[0xD4B], (int) Word(sample, 0xD1D), (int) Word(sample, 0xD20)),
                    (boss.Control.Timer, boss.Control.X, boss.Control.Y));
            // A completed upload can post an extra palette in slot one,
            // between the HUD and the slot-six acknowledgement.
            Assert.Equal(Assert.Single(hooks[(n, 0xD25A)])[27] != "0", result.PalettePending);
            Assert.Equal(Assert.Single(hooks[(n, 0x812B)])[27] != "0", sample[0xA1] != 0);
            if (display.NmiEntry is null)
            {
                Assert.Equal(sample[0xA1] != 0, loader.Queue.PalettePending);
                Assert.Equal(sample[0x1F38], loader.Queue.UsedUnits);
            }
            Assert.Equal(sample[0xA2], result.PlayerPaletteRequests);
            Assert.Equal(Word(sample, 0xA6), result.TileQueueBytes);
            for (int a = 0xB48; a < 0xCC8; a += 32)
            {
                Assert.Equal(sample[a] != 0, tasks.Particle.Address == a);
                if (sample[a] == 0) continue;
                var fx = tasks.Particle;
                Assert.Equal((sample[a + 22], sample[a + 23] & 127, sample[a + 17]), (fx.Group, (int) fx.Image, fx.Flags11));
                Assert.Equal(((int) Word(sample, a + 5), (int) Word(sample, a + 8)),
                    (fx.Origin.X.Floor(), fx.Origin.Y.Floor()));
            }
            int active = 0;
            for (int a = 0x1D18; a < 0x1E18; a += 16)
            {
                if (sample[a] == 0) continue;
                ushort link = Word(sample, a + 12);
                Assert.Equal(new X2GraphicsTrigger(sample[a + 10], sample[a + 11], sample[a + 1], sample[a + 2],
                    Word(sample, a + 5), Word(sample, a + 8), link != 0, link, (byte) ((a - 0x1D18) / 16)),
                    tasks.Triggers[active++]);
            }
            Assert.Equal(active, tasks.Triggers.Length);
            Assert.Equal(sample[0x40] != 0, engine.X2ObjectGraphicsBusy);
            Assert.Equal(sample[0xF5] != 0, loader.DecoderBusy);
            for (int i = 0; i < slots.Length; i++)
            {
                var task = tasks.Palettes[i];
                Assert.Equal((Word(sample, slots[i] + 20), sample[slots[i] + 19]),
                    (task.Instruction, task.Remaining));
            }
        }
        Assert.Equal(1600, uploaded);
    }
}
