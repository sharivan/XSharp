using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CameraRequestTests
{
    private readonly record struct Region(int Left, int Top, int Right, int Bottom,
        int? MinX, int? MaxX, int? MinY, int? MaxY)
    {
        public X2CameraLimits Apply(X2CameraLimits old, int x, int y) =>
            x >= Left && x < Right && y >= Top && y < Bottom
                ? new(MinX ?? old.MinX, MaxX ?? old.MaxX, MinY ?? old.MinY, MaxY ?? old.MaxY)
                : old;
    }

    private static int Word(byte[] memory, int address) =>
        BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(address));

    private static (Dictionary<int, Region> Regions, X2CameraLimits Pin) ReadLevel()
    {
        using var zip = ZipFile.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X3", "05.xlevel"));
        using var entities = JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        using var events = JsonDocument.Parse(zip.GetEntry("events/native.json")!.Open());
        JsonElement[] Placements(string name) => entities.RootElement.EnumerateArray()
            .Where(row => row.GetProperty("ClassName").GetString() == name)
            .Select(row => row.GetProperty("Properties")).ToArray();
        static int Field(JsonElement value, string name) => value.GetProperty(name).GetInt32();
        static int Pixel(JsonElement vector, string axis) =>
            int.Parse(vector.GetProperty(axis).GetString()!, CultureInfo.InvariantCulture);
        static int? Edge(JsonElement p, string name) =>
            p.TryGetProperty(name, out var edge) ? edge.GetInt32() : null;
        var regions = Placements("trigger_camera_lock");
        var markers = events.RootElement.EnumerateArray()
            .Where(row => Field(row, "type") == 2 && Field(row, "id") == 0).ToArray();
        Assert.Equal(40, regions.Length);
        Assert.Equal(regions.Length, markers.Length);
        var lookup = new Dictionary<int, Region>();
        foreach (var (region, marker) in regions.Zip(markers))
        {
            var box = region.TryGetProperty("boundingBox", out var bounds) ? bounds : region.GetProperty("boudingBox");
            var origin = box.GetProperty("origin");
            int X(string field) => Pixel(origin, "x") + Pixel(box.GetProperty(field), "x");
            int Y(string field) => Pixel(origin, "y") + Pixel(box.GetProperty(field), "y");
            var entry = region.GetProperty("CameraEntryOffset");
            Assert.Equal(Field(marker, "x"), Pixel(origin, "x") + Pixel(entry, "x"));
            Assert.Equal(Field(marker, "y"), Pixel(origin, "y") + Pixel(entry, "y"));
            lookup.Add(Field(marker, "subtype"), new(X("mins"), Y("mins"), X("maxs"), Y("maxs"),
                Edge(region, "MinimumX"), Edge(region, "MaximumX") - 256,
                Edge(region, "MinimumY"), Edge(region, "MaximumY") - 224));
        }
        var target = Assert.Single(Placements("func_capsule")).GetProperty("CameraTarget");
        int x = Pixel(target, "x"), y = Pixel(target, "y");
        return (lookup, new(x, x, y, y));
    }

    // Isolate camera requests. Supply the measured coordinates, game/door
    // gates, prior event admissions and capsule transitions only. The limit
    // words after sample zero are assertions, never inputs to the controller.
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (begin)", 1355, 6, -1, -1, 640, "7BDFE0954EF5B120654354F0AF9C45D123D761742EFCE3FE94664966C0D194AB")]
    [InlineData("Catfish Stage (climbing to body armor)", 1364, 2, 920, 1313, -1, "8CDC4C7D5EB87E242F32628E42290283900E7D37C261E7BA64A7DC842FAFBCDB")]
    [InlineData("Catfish Stage (heart tank)", 482, 2, -1, -1, -1, "1287DB69CA97760A820B49A9CEAA895EF07670C69D87D690E1398E6C5B8C5D62")]
    [InlineData("Catfish Stage (neons to heart tank)", 702, 6, -1, -1, -1, "19AD540E9F2F1E0BCA3E0006D7050A4F4B5A33855BC536281973AA3A42B5F636")]
    [InlineData("Frost Shield", 5516, 0, -1, -1, -1, "685901FC2DD07054A381FDEE2260039C13EE5246DEFDCA05A6296598FA93AC5C")]
    [InlineData("Tornado Fang", 2036, 0, -1, -1, -1, "2DAF55675739638AC12762E83FF28794C4A9173BAA2CAB07CD8E3FAECD4157D4")]
    public void CatfishRequestsComeFromThePreviouslyAdmittedMarkers(string title, int states,
        int changes, int saveAt, int restoreAt, int earlyAdmission, string digest)
    {
        using var file = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!,
            title, "scene-memory.bin"));
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(file)));
        file.Position = 0;
        var (regions, pin) = ReadLevel();
        var previous = new byte[8192];
        var current = new byte[8192];
        file.ReadExactly(previous);
        var control = new NativeCameraBoundsControl();
        if (previous[0x1E59] == 0)
            control.Initialize(X2SceneMemory.DecodeCameraLimits(previous), X2SceneMemory.DecodeRequestedCameraLimits(previous));
        else
            control.ImportInitialState(previous);
        X2CameraLimits? saved = null;
        int ordinary = 0, save = -1, restore = -1, early = -1;
        X2CameraLimits Request(byte[] owners, int x, int y)
        {
            var limits = control.Requested;
            if (current[0x1F2A] == 0)
                for (int slot = 0x1D18; slot < 0x1E18; slot += 16)
                    if (owners[slot] != 0 && owners[slot + 10] == 0)
                        limits = regions[owners[slot + 11]].Apply(limits, x, y);
            return limits;
        }
        for (int frame = 1; frame < states; frame++)
        {
            file.ReadExactly(current);
            if (current[0x09CC] != previous[0x09CC])
            {
                // $13:C177 saves four pending words, $05:C9E4 restores
                // them. Both run before the limit update, unlike type two.
                for (int slot = 0x0D18; slot < 0x10D8; slot += 64)
                {
                    int id = current[slot + 10];
                    if (current[slot] == 0 || previous[slot] == 0 || previous[slot + 10] != id) continue;
                    if (id == 0x4D && previous[slot + 1] == 2 && current[slot + 1] == 2 &&
                        previous[slot + 2] == 2 && current[slot + 2] == 4)
                    {
                        Assert.Null(saved);
                        save = frame;
                        saved = control.Requested;
                        control.Request(pin);
                    }
                    if (id == 0x5C && previous[slot + 1] == 2 && current[slot + 1] == 4)
                    {
                        Assert.NotNull(saved);
                        restore = frame;
                        control.Request(saved);
                        saved = null;
                    }
                }
                int x = Word(current, 0x9DD), y = Word(current, 0x9E0);
                control.CompleteUpdate(Word(current, 0x1E5D), Word(current, 0x1E60),
                    x, y, Word(previous, 0x9DD), Word(previous, 0x9E0));
                var limits = Request(previous, x, y);
                if (early < 0 && Request(current, x, y) != limits) early = frame;
                if (limits != control.Requested) ordinary++;
                control.Request(limits);
            }
            Assert.True(control.Effective == X2SceneMemory.DecodeCameraLimits(current),
                $"Effective limits differ at {frame} in {title}.");
            Assert.True(control.Requested == X2SceneMemory.DecodeRequestedCameraLimits(current),
                $"Requested limits differ at {frame} in {title}.");
            (previous, current) = (current, previous);
        }
        Assert.Equal((changes, saveAt, restoreAt, earlyAdmission), (ordinary, save, restore, early));
        Assert.Null(saved);
        Assert.Equal(file.Length, file.Position);
    }
}
