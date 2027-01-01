using System.Buffers.Binary;
using System.IO.Compression;
using System.Text.Json;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2CameraPlacementStreamTests
{
    private sealed class WithImageAttribute : FactAttribute
    {
        public WithImageAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA source.";
        }
    }

    [WithImage]
    public void AllNativeEventGroupsRetainTheOrderAndTerminatorsOfTheStageDirectory()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank = image.AsSpan(0x29 * 32768, 32768);
        for (int stage = 0; stage < 13; stage++)
        {
            var path = Path.Combine(NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels",
                "X2", $"{stage:D2}.xlevel");
            using var archive = ZipFile.OpenRead(path);
            using var stream = archive.GetEntry("events/native.json")!.Open();
            using var events = JsonDocument.Parse(stream);
            var columns = X2CameraPlacementStream.Read(stage, events.RootElement);
            Assert.NotNull(columns);
            int start = BinaryPrimitives.ReadUInt16LittleEndian(bank[(0x53D1 + 2 * stage)..]) - 0x8000;
            int end = BinaryPrimitives.ReadUInt16LittleEndian(bank[(0x53D3 + 2 * stage)..]) - 0x8000;
            Assert.Equal(stage, columns.Stage);
            Assert.Equal(bank[start..end].ToArray(), columns.Groups.ToArray());
        }
    }

    [WithImage]
    public void EntryGateUsesTheSameBoundariesAndScratchWordsAsTheSource()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank = image.AsSpan(2 * 32768, 32768);
        var gate = new X2EntryCameraLock(96, 864, 160, 960, 512, 760);
        var actor = new X2GraphicsTrigger(0, 0, 0, 0, 96, 864, true, 0xFA02, 0);
        var previous = new XSharp.Engine.Parity.X2CameraLimits(9, 1280, 10, 900);
        Assert.Equal(X2GraphicsTriggerWorkPlanner.ReadCameraRequest(actor, 1, bank, previous), gate.Apply(previous));
        foreach (byte routine in new byte[] { 0, 2 })
        foreach (ushort x in new ushort[] { 95, 96, 159, 160 })
        foreach (ushort y in new ushort[] { 863, 864, 959, 960 })
        foreach (ushort cameraX in new ushort[] { 0, 224, 225 })
        foreach (ushort cameraY in new ushort[] { 544, 545, 1024, 1025 })
        {
            var view = new X2TriggerView(1, x, y, cameraX, cameraY);
            var current = actor with { Routine = routine };
            var expected = X2GraphicsTriggerWorkPlanner.Visit(current, view, bank, []);
            Assert.Equal(expected, gate.Visit(current, view));
        }
    }

    [WithImage]
    public void TheOtherEntranceGatesIssueTheirOwnRequestsAndScratchWords()
    {
        CheckGate(1, 800, 640, 832, 704, null, null, 768);
        CheckGate(2, 800, 800, 832, 960, 512, 760, null);
        CheckGate(3, 832, 800, 864, 960, 760, null, 2048);
    }

    private static void CheckGate(byte selector, ushort left, ushort top, ushort right, ushort bottom,
        int? minY, int? maxY, int? maxX)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank = image.AsSpan(2 * 32768, 32768);
        var gate = new X2EntryCameraLock(left, top, right, bottom, minY, maxY, MaxX: maxX);
        var actor = new X2GraphicsTrigger(0, selector, 0, 0, left, top, true);
        var previous = new XSharp.Engine.Parity.X2CameraLimits(9, 1280, 10, 900);
        Assert.Equal(X2GraphicsTriggerWorkPlanner.ReadCameraRequest(actor, 1, bank, previous), gate.Apply(previous));
        foreach (byte routine in new byte[] { 0, 2 })
        foreach (int x in new[] { left - 1, left, right - 1, right })
        foreach (int y in new[] { top - 1, top, bottom - 1, bottom })
        foreach (int cx in new[] { left - 320, left - 319, right + 64, right + 65 })
        foreach (int cy in new[] { top - 320, top - 319, bottom + 64, bottom + 65 })
        {
            var view = new X2TriggerView(1, (ushort)x, (ushort)y, (ushort)cx, (ushort)cy);
            var current = actor with { Routine = routine };
            Assert.Equal(X2GraphicsTriggerWorkPlanner.Visit(current, view, bank, []), gate.Visit(current, view));
        }
    }

    private static object Row(int index, int x, int flags = 4) =>
        new { index, type = 2, id = 0, subtype = 0, x, y = 260, match = 0, flags };

    [Fact]
    public void SearchUsesTheOriginalLinkAndExcludesHighByteOnlyHeaders()
    {
        var rows = JsonSerializer.SerializeToElement(new[] { Row(0, 64), Row(1, 96) });
        var columns = X2CameraPlacementStream.Read(1, rows);
        Assert.NotNull(columns);
        var pool = new X2TriggerPlacementBuffer(1) { Columns = columns };
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(0, 0, 0, 1, stage: 0, placements: pool));
        Assert.Empty(pool.Added);
        X2CameraEventScan.Measure(0, 0, 0, 1, stage: 1, linkedPlacements: [0xFA02], placements: pool);
        Assert.Equal(new X2GraphicsTrigger(0, 0, 0, 0, 96, 260, true, 0xFA07, 1), Assert.Single(pool.Added));
        X2CameraEventScan.Measure(0, 1, 0, 2, stage: 1, linkedPlacements: [0xFA02], placements: pool);
        Assert.Single(pool.Added);
    }

    [Fact]
    public void InvalidLinksAndColumnBoundariesPreventAdmission()
    {
        static void Reject(params object[] rows) =>
            Assert.Null(X2CameraPlacementStream.Read(1, JsonSerializer.SerializeToElement(rows)));

        Reject();
        Reject(Row(1, 32));
        Reject(Row(0, 8192));
        Reject(Row(0, 32, 8));
        Reject(Row(0, 32, 0));
        Reject(Row(0, 32, 0), Row(1, 64));
        Reject(Row(0, 64), Row(1, 32));
        Reject(Row(0, 64), Row(1, 72));
        Reject(Row(0, 64), new { index = 1 });
    }
}
