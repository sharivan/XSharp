using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;

using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3StagingTransferTests
{
    private static (byte[] Ram, byte[] Image) Setup()
    {
        var (ram, program) = X3CameraStagingClockTests.Setup();
        var image = program.Image.ToArray();
        Convert.FromHexString("0201FCB174017F01").CopyTo(ram, 0x40);
        Convert.FromHexString("240000040094B20838B206").CopyTo(ram, 0x175);
        ram[0x98] = 7;
        ram[0xF9] = 96;
        Convert.FromHexString("075813000010").CopyTo(image, 0x40627);
        Convert.FromHexString("0080006000").CopyTo(image, 0x37732 + 5 * 7);
        image[0x457C9] = 16;
        Convert.FromHexString("10000260FF0262FF02E4").CopyTo(image, 0x457C9 + 14);
        Convert.FromHexString("8083").CopyTo(image, 0x30180);
        Convert.FromHexString("0200808000").CopyTo(image, 0x30380);
        return (ram, image);
    }

    private static X3CameraStagingTransfer Run(byte[] ram, byte[] image, SnesNtscCpuClock? clock = null) =>
        X3TaskReturnClock.TransferFromCameraEvents(clock ?? SnesNtscCpuClock.FromNonInterlacedPowerOn(0),
            ram, [], new(image), new(0x4000));

    private static void Resume(byte[] ram, X3StagingTransfer previous, byte budget)
    {
        ram[0x1F38] = budget;
        ram[0x44] = 0x6C;
        Convert.FromHexString("250000780094B20830B300000000040049B206").CopyTo(ram, 0x16D);
        if (previous.Boundary == X3StagingBoundary.UploadBudget)
            ram[0x175] = 0x1E;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x16E), (ushort)previous.Script);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x48), (ushort)previous.Destination);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0xF0), (ushort)previous.Consumed);
    }

    [Fact]
    public void BudgetTestCanYieldBeforeAnExplicitMarkerWithoutConsumingIt()
    {
        var (ram, image) = Setup();
        ram[0x1F38] = 0x3F;
        var before = ram.ToArray();
        var result = Run(ram, image);
        Assert.Equal(before, ram);
        var first = result.Transfer;
        Assert.Equal((X3StagingBoundary.UploadBudget, 0xD7DB, 32, 0x40),
            (first.Boundary, first.Script, first.Consumed, first.Budget));
        Assert.Equal("805873200000007F", Convert.ToHexString(first.Queue.Span));

        Resume(ram, first, 0);
        var marker = Run(ram, image).Transfer;
        Assert.Equal((X3StagingBoundary.ScriptMarker, first.Script, 32), (marker.Boundary, marker.Script, marker.Consumed));
        Assert.True(marker.Queue.IsEmpty);
        Resume(ram, marker, 0x40);
        var wait = Run(ram, image).Transfer;
        Assert.Equal(marker.Script, wait.Script);
        Assert.Equal(marker.Boundary, wait.Boundary);
        Assert.True(wait.Queue.IsEmpty);

        Resume(ram, wait, 0);
        var second = Run(ram, image).Transfer;
        Assert.Equal("805875200020007F", Convert.ToHexString(second.Queue.Span));
        Assert.Equal(64, second.Consumed);
        Resume(ram, second, 0x3F);
        var last = Run(ram, image).Transfer;
        Assert.Equal("805877200040007F", Convert.ToHexString(last.Queue.Span));
        Assert.Equal((X3StagingBoundary.NextResource, 10, 96, 0x40, 1, 3),
            (last.Boundary, last.Record, last.Consumed, last.Budget, last.Palette, last.Attributes));
    }

    [Theory]
    [InlineData(0x40, 1)]
    [InlineData(0x44, 0x6C)]
    [InlineData(0x50, 1)]
    [InlineData(0x90, 2)]
    [InlineData(0x98, 8)]
    [InlineData(0xF5, 1)]
    [InlineData(0xF9, 48)]
    [InlineData(0x175, 0x34)]
    [InlineData(0x178, 5)]
    [InlineData(0x17D, 0x7D)]
    public void MissingOrInterveningTasksDoNotAdvanceTheClock(int address, byte value)
    {
        var (ram, image) = Setup();
        ram[address] = value;
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(0);
        Assert.Throws<NotSupportedException>(() => Run(ram, image, clock));
        Assert.Equal(0, clock.MasterCycles);
    }

    [Fact]
    public void RejectIncompleteScriptsPaletteAndQueueOverflowBeforeCommitting()
    {
        var (ram, image) = Setup();
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(0);
        image[0x457C9 + 23] = 0x64;
        Assert.Throws<InvalidDataException>(() => Run(ram, image, clock));
        image[0x457C9 + 23] = 0xE4;
        ram[0xA4] = 248;
        Assert.Throws<InvalidDataException>(() => Run(ram, image, clock));
        ram[0xA4] = 0;
        var first = Run(ram, image).Transfer;
        Resume(ram, first, 0);
        ram[0xF0]++;
        Assert.Throws<NotSupportedException>(() => Run(ram, image, clock));
        Resume(ram, first, 0);
        var second = Run(ram, image).Transfer;
        Resume(ram, second, 0);
        image[0x30380 + 3] = 255;
        Assert.Throws<InvalidDataException>(() => Run(ram, image, clock));
        Assert.Equal(0, clock.MasterCycles);
    }

    [Fact]
    public void AnInterveningVBlankRejectsTheLoaderAndKeepsTheOriginalPhase()
    {
        var (ram, image) = Setup();
        long time = 225 * 1364 - Run(ram, image).YieldAt - 2000;
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(time);
        Assert.Throws<NotSupportedException>(() => Run(ram, image, clock));
        Assert.Equal(time, clock.MasterCycles);
    }

    private static string Capture => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK") ?? "",
        "scatter.jsonl");

    private static string Grants => Path.Combine(Path.GetDirectoryName(Capture) ?? "", "staging.jsonl");

    private sealed class PrivateTransferFact : FactAttribute
    {
        public PrivateTransferFact(bool grants = false)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK")) || !File.Exists(Capture) ||
                grants && !File.Exists(Grants))
                Skip = "Run x3_staging_work.py with --scatter and without it for the two private clock exports.";
        }
    }

    private sealed record Visit(string Key, int Sample, long Camera, byte[] Memory, byte[] Links, long Yield,
        long Clear, int Device, int Pages, int Reads, long Next, long? Grant = null);

    internal static byte[] ReadImage()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("65B03268AFAC296330E8FF8D60DD0825879E13ED658B37713C034A3BD074F1D7",
            Convert.ToHexString(SHA256.HashData(image)));
        return image;
    }

    private static List<Visit> ReadVisits(string file, string hash)
    {
        var data = File.ReadAllBytes(file);
        Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(data)));
        using var reader = new StreamReader(new MemoryStream(data));
        var visits = new List<Visit>();
        while (reader.ReadLine() is string line) visits.Add(JsonSerializer.Deserialize<Visit>(line)!);
        return visits;
    }

    private static List<Visit> TransferVisits() =>
        ReadVisits(Capture, "B850C13B005DB0E08A23B290472C2A06DC7EB2521E35E25E58A731AFCA2CBA46");

    internal static (byte[] Scene, DemoMovie Movie) ReadRecording(string key)
    {
        var (title, sceneHash, movieHash) = key switch
        {
            "HC" => ("Catfish Stage (heart tank)",
                "1287DB69CA97760A820B49A9CEAA895EF07670C69D87D690E1398E6C5B8C5D62",
                "DB12B9814498B394EE71602B56E59CED531697E8B23489EF496A8FAFF85B71DE"),
            "NC" => ("Catfish Stage (neons to heart tank)",
                "19AD540E9F2F1E0BCA3E0006D7050A4F4B5A33855BC536281973AA3A42B5F636",
                "931BFD02446D98FFE459958B1D9695802CA5B7F9514EEC58163419E7AE38BE88"),
            "AC" => ("Catfish Stage (climbing to body armor)",
                "8CDC4C7D5EB87E242F32628E42290283900E7D37C261E7BA64A7DC842FAFBCDB",
                "C1BBD12A24A9358A47CAF0CC04A63EB63F93CCE5D0CAEBBF18477EFAA48F5B9A"),
            _ => throw new InvalidDataException("Unexpected staging capture.")
        };
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        string input = Path.Combine(root, "source.bk2");
        byte[] scene = File.ReadAllBytes(Path.Combine(root, "scene-memory.bin"));
        Assert.Equal(sceneHash, Convert.ToHexString(SHA256.HashData(scene)));
        Assert.Equal(movieHash, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(input))));
        return (scene, Bk2MovieFile.Read(input));
    }

    [PrivateTransferFact]
    public void TransfersAndReleasesMatchTheLiveQueueAndNextPlayerFetch()
    {
        var image = ReadImage();
        int samples = 0, entries = 0, bytes = 0;
        foreach (var group in TransferVisits().GroupBy(row => row.Key))
        {
            var (scene, movie) = ReadRecording(group.Key);
            foreach (var row in group)
            {
                samples++;
                var markers = X3EventClockTests.Catfish;
                Assert.Equal(markers.Length, row.Links.Length);
                var live = markers.Select((entry, i) => entry with { Linked = row.Links[i] != 0 }).ToArray();
                var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(row.Camera);
                ushort joy = (ushort)X2OpeningCapture.Joy(movie[row.Sample]);
                var result = X3TaskReturnClock.TransferFromCameraEvents(clock, row.Memory, live, new(image),
                    new(joy), portReady: true);
                Assert.Equal((row.Device, row.Pages, row.Reads),
                    (result.Command.Work.DeviceCycles, result.Command.PageReads, result.Command.CommandReads));
                Assert.Equal((row.Yield, row.Clear, row.Next), (result.YieldAt, result.ClearedAt, clock.MasterCycles));

                int at = 8192 * row.Sample;
                int Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(scene.AsSpan(at + offset));
                int saved = Word(0x44);
                var transfer = result.Transfer;
                var expected = scene[at + 0x40] == 0 ? X3StagingBoundary.Released :
                    saved == 0x174 ? X3StagingBoundary.NextResource :
                    Word(0x175) == 0xB330 ? X3StagingBoundary.ScriptMarker : X3StagingBoundary.UploadBudget;
                Assert.Equal(expected, transfer.Boundary);
                Assert.Equal((Word(saved == 0x174 ? 0x178 : 0x17B), saved == 0x174 ? 0 : Word(0x16E)),
                    (transfer.Record, transfer.Script));
                Assert.Equal((Word(0xEE), Word(0xF0), Word(0x48), scene[at + 0x4A], scene[at + 0x1F38], scene[at + 0xA1]),
                    (transfer.Source, transfer.Consumed, transfer.Destination, transfer.Attributes,
                        transfer.Budget, transfer.Palette));
                int start = row.Memory[0xA4], end = scene[at + 0xA4];
                Assert.Equal(scene.AsSpan(at + 0x500 + start, end - start).ToArray(), transfer.Queue.ToArray());
                for (int i = start; i < end; i += 8)
                {
                    entries++;
                    bytes += Word(0x503 + i);
                }

                at += 8192;
                var task = result.Task;
                Assert.Equal((Word(0x2FD), 0x2FF, 0x13D), (task.NormalInterrupt.ResumePc,
                    task.NormalInterrupt.StackPointer, task.StackPointer));
                Assert.Equal((scene[at + 0x9CB], scene[at + 0x9CF]), (task.TaskCounter, task.NormalHandler.VideoCounter));
                Assert.Equal(new X3Pad((ushort)Word(0xA8), (ushort)Word(0xAA), (ushort)Word(0xAC)), task.NormalHandler.First);
                Assert.Equal(new X3Pad((ushort)Word(0xAE), (ushort)Word(0xB0), (ushort)Word(0xB2)), task.NormalHandler.Second);
            }
        }
        Assert.Equal((19, 15, 12192), (samples, entries, bytes));
    }
}
