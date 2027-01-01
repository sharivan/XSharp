using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2EntryPaletteTests
{
    private sealed class WithImageAttribute : FactAttribute
    {
        public WithImageAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA source.";
        }
    }

    private static PaletteAnimationData Program(byte selector = 0x20)
    {
        var path = Path.Combine(NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels",
            "X2", "01.xlevel");
        using var archive = ZipFile.OpenRead(path);
        using var stream = archive.GetEntry($"animations/palette-{selector:X2}.json")!.Open();
        return JsonSerializer.Deserialize<PaletteAnimationData>(stream)!;
    }

    private static readonly X2PalettePlacement Placement = new(0, 0x20, 128, 896, 0xFA07);
    private static readonly Box Bounds = new(0, 0, 4863, 8191);

    [Fact]
    public void TheFirstVisitArmsTheSlotAndTheSecondCanPublish()
    {
        var entry = new X2EntryPalette(Placement, Bounds, Program());
        var queue = new X2GraphicsTransferQueue();
        Assert.Equal(X2SmallObjectWorkPlanner.StartPalette(0, 1, linked: true).IntrinsicMasterCycles,
            entry.Visit(queue, 128, 896, 26));
        Assert.False(queue.PalettePending);
        Assert.Equal(0, entry.Task.Instruction);
        entry.Visit(queue, 128, 896, 26);
        Assert.True(queue.PalettePending);
        Assert.Equal((0x8128, 12), ((int)entry.Task.Instruction, (int)entry.Task.Remaining));
        Assert.Throws<NotSupportedException>(() => new X2EntryPalette(Placement with { Selector = 0x1E }, Bounds, Program()));
    }

    [WithImage]
    public void ThePackageProgramMatchesEveryCountdownWriteAndLoopAcrossTheGate() =>
        Compare(Placement, 13);

    [WithImage]
    public void TheFieldChildUsesThreeColorsAndLoopsAfterFourSteps() =>
        Compare(new(4, 0x1C, 896, 928, 0), 16);

    private static void Compare(X2PalettePlacement placement, int expectedWrites)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank05 = image.AsSpan(5 * 32768, 32768);
        var bank06 = image.AsSpan(6 * 32768, 32768);
        var entry = new X2EntryPalette(placement, Bounds, Program(placement.Selector));
        var expected = new X2PaletteUploadTask(placement.Selector);
        var first = new X2GraphicsTransferQueue();
        var second = new X2GraphicsTransferQueue();
        int writes = 0;
        for (int visit = 0; visit < 160; visit++)
        {
            ushort x = visit is 0 or 50 ? (ushort)4863 : (ushort)4862;
            ushort y = visit is 1 or 70 ? (ushort)8191 : (ushort)8190;
            byte health = visit is 2 or 90 ? (byte)128 : (byte)26;
            var work = expected.Visit(first, bank05, bank06, 1, x, y, health);
            Assert.Equal(work, entry.Task.Visit(second, entry, x, y, health));
            Assert.Equal(expected.Instruction, entry.Task.Instruction);
            Assert.Equal(expected.Remaining, entry.Task.Remaining);
            Assert.Equal(expected.ColorCount, entry.Task.ColorCount);
            Assert.Equal(expected.DestinationOffset, entry.Task.DestinationOffset);
            Assert.Equal(first.PalettePending, second.PalettePending);
            if (work.Posted) ++writes;
            first.Acknowledge();
            second.Acknowledge();
        }
        Assert.Equal(expectedWrites, writes);
    }
}
