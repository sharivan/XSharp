using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed partial class X3CameraSequenceTests
{
    private static void CheckAndPublish(byte[] state, ActorInputs scene, int sample, int address, int count)
    {
        for (int i = address; i < address + count; i++)
            if (scene.Expected[i] != state[i])
                Assert.Fail($"Input {sample} at ${i:X4}, expected {scene.Expected[i]}, got {state[i]}.");
        state.AsSpan(address, count).CopyTo(scene.Memory.AsSpan(address));
    }

    private static (X3TaskReturnClock.CameraSequence Run, byte[] Scene) Setup()
    {
        var (scene, program) = X3CameraStagingClockTests.Setup();
        scene.AsSpan(0x40, 16).Clear();
        scene.AsSpan(0x90, 16).Clear();
        scene.AsSpan(0xA8, 12).Fill(0xFF);
        var sequence = new X3TaskReturnClock.CameraSequence(program, 225 * 1364, 14,
            X3TaskLoadTests.Waiting(), new(0x4000));
        return (sequence, scene);
    }

    [Fact]
    public void ConsecutivePostsPreserveThePadsAndCountersUntilTheFinalAcknowledgement()
    {
        var (run, scene) = Setup();
        var copy = scene.ToArray();
        var first = run.Advance(80000, scene, [], null, new(0xC000), new(0x2000));
        Assert.Null(first.Discarded);
        Assert.Equal((1, 1), (run.Current.TaskCounter, run.Current.NormalHandler.VideoCounter));
        Assert.Equal(new X3Pad(0xC000, 0x4000, 0x8000), run.Current.NormalHandler.First);
        long next = run.NextPlayerAt!.Value;
        var last = run.Advance(90000, scene, [], null, null);
        Assert.Equal(next, last.PlayerAt);
        Assert.Null(last.Interrupt);
        Assert.Null(run.NextPlayerAt);
        Assert.Equal(copy, scene);
        Assert.Throws<InvalidOperationException>(() => run.Advance(1, scene, [], null, default));
    }

    [Fact]
    public void ABlockConsumesBothPadsButOnlyOneNewPlayerVisit()
    {
        var (run, scene) = Setup();
        long? start = run.NextPlayerAt;
        Assert.Throws<NotSupportedException>(() => run.Advance(330000, scene, [], null, new(0x8000)));
        Assert.Equal(start, run.NextPlayerAt);
        var visit = run.Advance(330000, scene, [], null, new(0x8000), new(0x8080));
        Assert.Equal(new X3Pad(0x8000, 0x4000, 0x8000), visit.Discarded!.Value.First);
        Assert.Equal(new X3Pad(0x8080, 0x8000, 0x80), run.Current.NormalHandler.First);
        Assert.Equal((1, 2), (run.Current.TaskCounter, run.Current.NormalHandler.VideoCounter));
    }

    [Fact]
    public void MissingOrAmbiguousProducerWorkCannotResetTheRunningClock()
    {
        var (run, scene) = Setup();
        long? start = run.NextPlayerAt;
        foreach (int cycles in new[] { -1, 0, 3, 262 * 1364 })
            Assert.Throws<ArgumentOutOfRangeException>(() => run.Advance(cycles, scene, [], null, new(0)));
        Assert.Throws<NotSupportedException>(() => run.Advance(350000, scene, [], null, new(0)));
        scene[0x40] = 1;
        Assert.Throws<NotSupportedException>(() => run.Advance(80000, scene, [], 0, new(0)));
        scene[0x40] = 0;
        scene[0x8D1] = 1;
        Assert.Throws<NotSupportedException>(() => run.Advance(80000, scene, [], null, new(0)));
        Assert.Equal(start, run.NextPlayerAt);
    }

    private static string Capture(string key) => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK") ?? "",
        key + ".camera.jsonl.gz");

    private static string Window => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK") ?? "",
        "AC.window.jsonl.gz");

    private sealed class PrivateScene : FactAttribute
    {
        public PrivateScene(bool dialogue = false)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK")) ||
                !new[] { "HC", "NC", "AC" }.All(key => File.Exists(Capture(key))) || dialogue && !File.Exists(Window))
                Skip = "Run x3_camera_work.py for HC, NC and AC, also AC --dialogue for the window.";
        }
    }

    private sealed record Producer(int Sample, long Player, long Camera, int Front, int Stalls, byte[] Memory,
        byte[] Links, byte? Group, int Device, int Pages, int Reads, long Clear);

    [PrivateScene]
    public void HeartTankFromTheSavedLoadThroughTheLastPlayerYield() =>
        Check("HC", "FCE359E9BCFD53EBB0ED003B0584DE38064523B885B3704D0425588201D75E21",
            481, 2298, 1359, 440224, []);

    [PrivateScene]
    public void NeonsFromTheSavedLoadThroughBothObjectGroupsAndTheLastYield() =>
        Check("NC", "CFE3A18AD04E97FF3419CED8B1665BF7238FD3D6AC7BD228DDFF1BAA55D03454",
            701, 3922, 2365, 690912, []);

    [PrivateScene(dialogue: true)]
    public void ClimbKeepsEightHoldsThroughDialogueAndTheFinalReturn() =>
        Check("AC", "2BEE914C51348C651B022640055D80DA918CFB4C13AE432B67842923EA494C58",
            1355, 9099, 4487, 1273770, [155, 161, 192, 237, 239, 242, 245, 249]);

    private sealed record Bus(int Sample, byte[] Widths, int TotalHdma);

    private static Dictionary<int, Bus> ReadBuses()
    {
        using var file = File.OpenRead(Window);
        using var stream = new GZipStream(file, CompressionMode.Decompress);
        using var data = new MemoryStream();
        stream.CopyTo(data);
        Assert.Equal("501368F46E7EE07BBE3F9F1B77EDB590C66996EF240F48A2E7223CF2F777F4B9",
            Convert.ToHexString(SHA256.HashData(data.GetBuffer().AsSpan(0, (int)data.Length))));
        data.Position = 0;
        using var reader = new StreamReader(data);
        var result = new Dictionary<int, Bus>();
        while (reader.ReadLine() is string line)
        {
            var row = JsonSerializer.Deserialize<Bus>(line)!;
            result.Add(row.Sample, row);
        }
        Assert.Equal(307, result.Count);
        return result;
    }

    private static void Check(string key, string digest, int visits, int sprites, int transfers,
        int bytes, int[] expectedHolds)
    {
        var image = X3StagingTransferTests.ReadImage();
        var (scene, movie) = X3StagingTransferTests.ReadRecording(key);
        var start = movie.BizHawk!;
        using var file = File.OpenRead(Capture(key));
        using var stream = new GZipStream(file, CompressionMode.Decompress);
        using var data = new MemoryStream();
        stream.CopyTo(data);
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(data.GetBuffer().AsSpan(0, (int)data.Length))));
        data.Position = 0;
        using var reader = new StreamReader(data);

        var buses = key == "AC" ? ReadBuses() : [];
        using var game = new ManagedScene(movie, image);
        var capsule = new Capsule(start.LowRam.Span);
        int messages = 0, messageCpu = 0;
        int windows = 0, requests = 0, actorHdma = 0, hdma = 0;
        int sample = 1, count = 0, records = 0, dma = 0, payload = 0;
        var holds = new List<int>();
        X3PadSample? Joy(int index) => index < movie.FrameCount ? new((ushort)X2OpeningCapture.Joy(movie[index])) : null;
        var run = new X3TaskReturnClock.CameraSequence(new(image), start.InitialMasterCycles!.Value,
            start.InitialX3Load!.Value.Clocks, start.LowRam.Span, Joy(0)!.Value);
        void CheckPost(X3Pad first, X3Pad second, byte task, byte video)
        {
            int at = 8192 * sample;
            ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(scene.AsSpan(at + offset));
            Assert.Equal((scene[at + 0x9CB], scene[at + 0x9CF]), (task, video));
            Assert.Equal(new X3Pad(Word(0xA8), Word(0xAA), Word(0xAC)), first);
            Assert.Equal(new X3Pad(Word(0xAE), Word(0xB0), Word(0xB2)), second);
        }

        const bool portReady = true;
        while (reader.ReadLine() is string line)
        {
            var row = JsonSerializer.Deserialize<Producer>(line)!;
            Assert.Equal(sample, row.Sample);
            Assert.Equal(row.Player, run.NextPlayerAt);
            var bus = buses.GetValueOrDefault(sample);
            var current = run.Current;
            var admitted = current.NormalHandler;
            CheckPost(admitted.First, admitted.Second, current.TaskCounter, admitted.VideoCounter);
            var request = game.Visit(sample, scene.AsSpan(8192 * sample, 8192));
            Assert.Equal(row.Group, request);
            var inputs = new ActorInputs(row.Memory, start.LowRam.Span, sample);
            game.Scrolling.Produce(inputs, sample);
            game.Meters.Produce(inputs, sample);
            game.Draw.Produce(inputs, sample);
            game.Port.Produce(sample, inputs);
            game.Colors.Produce(inputs, sample, capsule, run.MessageRunning, game.Window);
            game.Draw.PublishUploads(inputs, sample, capsule.RequestedFont);
            game.PublishLocks(inputs, sample);
            var live = game.Events.BeforeScan(row.Links, sample, inputs);
            var visit = run.Advance(row.Front, inputs.Memory, live, request,
                Joy(sample), Joy(sample + 1), portReady: portReady, actorBus: bus?.Widths ?? []);
            game.Events.AfterScan(visit.Events);
            game.Port.Finish(sample, scene.AsSpan(8192 * sample, 8192), portReady);
            game.Meters.AfterDraw(visit, scene.AsSpan(8192 * sample, 8192));
            if (visit.MessageCycles != 0) messages++;
            messageCpu += visit.MessageCycles;
            Assert.Equal((row.Stalls, bus?.TotalHdma ?? 0), (visit.ActorHdma, visit.TotalHdma));
            if (bus != null) windows++;
            requests += visit.Requests;
            actorHdma += visit.ActorHdma;
            hdma += visit.TotalHdma;
            Assert.Equal((row.Player, row.Camera, row.Clear), (visit.PlayerAt, visit.CameraAt, visit.ClearedAt));
            Assert.Equal((row.Device, row.Pages, row.Reads),
                (visit.Command.Work.DeviceCycles, visit.Command.PageReads, visit.Command.CommandReads));
            count++;
            records += visit.Records.Count;
            dma += admitted.DmaTransfers;
            payload += admitted.PayloadBytes;
            sample++;
            if (visit.Discarded is { } dropped)
            {
                holds.Add(sample);
                CheckPost(dropped.First, dropped.Second, current.TaskCounter, dropped.VideoCounter);
                Assert.Null(game.Visit(sample, scene.AsSpan(8192 * sample, 8192)));
                sample++;
            }
        }
        Assert.Equal(key switch { "HC" => 4675320, "NC" => 7152788, "AC" => 13170600,
            _ => throw new InvalidDataException("Unexpected meter control.") }, game.Meters.Cycles);
        Assert.Equal(key switch
        {
            "HC" => (20, 20, 0),
            "NC" => (62, 62, 0),
            "AC" => (130, 130, 23),
            _ => throw new InvalidDataException("Unexpected command route.")
        }, game.Port.Totals);
        Assert.Equal(key switch
        {
            "HC" => (159, 19, 0, 66848),
            "NC" => (347, 47, 0, 147808),
            "AC" => (558, 64, 1, 232288),
            _ => throw new InvalidDataException("Unexpected upload route.")
        }, game.Draw.Uploads);
        Assert.Equal(key switch
        {
            "HC" => (147, 223, 0, 47),
            "NC" => (215, 204, 0, 56),
            "AC" => (369, 393, 2, 42),
            _ => throw new InvalidDataException("Unexpected palette route.")
        }, game.Colors.Totals);
        var drawTotals = key switch
        {
            "HC" => (855, 0, 0, 0, 1947),
            "NC" => (1819, 344, 0, 0, 6223),
            "AC" => (5034, 804, 139, 2, 20032),
            _ => throw new InvalidDataException("Unexpected list control.")
        };
        Assert.Equal(drawTotals, game.Draw.Totals);
        Assert.Equal(key switch
        {
            "HC" => (1443, 0, 729),
            "NC" => (2103, 134, 585),
            "AC" => (4065, 63, 1065),
            _ => throw new InvalidDataException("Unexpected fixed submissions.")
        }, game.Draw.FixedImages);
        var camera = game.Scrolling;
        Assert.Equal(key == "HC" ? 89 : 0, camera.Held);
        string scroll = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-camera-scroll.json");
        var reports = JsonSerializer.Deserialize<Dictionary<string, ScrollReport>>(File.ReadAllBytes(scroll))!;
        Assert.Equal(reports[key], camera.Report);
        var links = game.Events;
        var expectedLinks = key switch
        {
            "HC" => (6, 4, 1, 1),
            "NC" => (5, 18, 17, 0),
            "AC" => (8, 16, 18, 1),
            _ => throw new InvalidDataException("Unexpected placement control.")
        };
        Assert.Equal(expectedLinks, (links.InitialOwners, links.Added, links.Released, links.Retained));
        Assert.Equal(key == "NC" ? 2 : 1, game.Requests);
        Assert.Equal(expectedHolds, holds);
        Assert.Equal((visits, sprites, transfers, bytes), (count, records, dma, payload));
        if (key == "AC")
        {
            Assert.Equal((307, 68787, 520844, 2271812), (windows, requests, actorHdma, hdma));
            Assert.Equal((166, 606220), (messages, messageCpu));
            Assert.Equal((311, 307, 307, 136, 1), capsule.Totals);
        }
        else
            Assert.Equal((0, 0), (messages, messageCpu));
        Assert.False(run.MessageRunning);
        Assert.Null(run.NextPlayerAt);
        Assert.Equal(movie.FrameCount + 1, sample);
    }
}
