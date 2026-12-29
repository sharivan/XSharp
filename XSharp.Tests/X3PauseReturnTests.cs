using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3PauseReturnTests
{
    private sealed class PrivatePauseAttribute : FactAttribute
    {
        public PrivatePauseAttribute()
        {
            string folder = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK") ?? "";
            if (!File.Exists(Path.Combine(folder, "Frost Shield", "pause.jsonl")) ||
                !File.Exists(Path.Combine(folder, "Frost Shield", "continuous.jsonl")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")) ||
                !File.Exists(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES") ?? "", "Frost Shield.bk2")))
                Skip = "Set the private X3 clock, movie and ROM paths after exporting the pause task.";
        }
    }

    private static X3PauseWork[] Inputs() => File.ReadLines(Path.Combine(
        Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK")!, "Frost Shield", "pause.jsonl"))
        .Select(line => JsonSerializer.Deserialize<X3PauseWork>(line)!).ToArray();

    private static X3PauseReturnClock Initial()
    {
        using var archive = ZipFile.OpenRead(Path.Combine(
            Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, "Frost Shield.bk2"));
        var start = BizHawkStart.TryRead("BSNESv115+", "B226F7EC59283B05C1E276E2F433893F45027CAC",
            archive.GetEntry("Core.bin.zst")!);
        Assert.NotNull(start);
        var wait = start.InitialX3Wait!.Value;
        // The private exporter resumes this saved register set.
        Assert.Equal(new X3SchedulerWait(16, 0x100, 0xFF, 6), wait);
        return new(start.InitialMasterCycles!.Value, wait.Clocks);
    }

    [PrivatePause]
    public void SavedBranchAndLatchedChannelSevenCarryThroughTheAcknowledgementBoundary()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        X3TaskClockCaptureTests.CheckAcknowledgement(image, AfterPause(image));
    }

    internal static SnesNtscCpuClock AfterPause(byte[] image)
    {
        var clock = Initial();
        var work = Inputs();
        Assert.Throws<InvalidOperationException>(() => clock.ActiveClock);
        Assert.Equal(13, work.Length);
        (int Pc, int Vector, int Dma, int Hdma, int Return, int Admission, int? Cleared)[] expected = [
            (0x8103, 110, 4376, 6102, 17060, 17160, 18684),
            (0x8103, 108, 4376, 6216, 17058, 17158, 18682),
            (0x8103, 108, 4376, 6196, 17058, 17158, 139026),
            (0x8103, 110, 8496, 0, 16762, 16862, 65730),
            (0x8103, 106, 4376, 0, 12234, 12334, 14754),
            (0x8106, 110, 4376, 0, 12238, 12360, 14780),
            (0x8106, 132, 4376, 0, 12260, 12382, 14802),
            (0x8103, 126, 4376, 0, 12254, 12354, 14774),
            (0x8106, 126, 4376, 0, 12254, 12376, 14796),
            (0x8103, 120, 4384, 0, 12256, 12356, 14776),
            (0x8106, 128, 4384, 0, 12264, 12386, 14816),
            (0x8106, 118, 4376, 0, 12246, 12368, 14716),
            (0x8106, 122, 4376, 0, 12250, 12372, null)
        ];
        var polls = new List<X3PausePoll>();
        for (int i = 0; i < expected.Length; i++)
        {
            var result = clock.Advance(work[i], image);
            Assert.Equal(expected[i], (result.Stacked, result.Vector, result.Dma, result.Hdma, result.Return,
                result.Admission, result.Cleared));
            Assert.Equal(i < 3 ? 226 : 0, result.Requests);
            polls.AddRange(result.Commands);
        }
        Assert.Equal(new[] { new X3PausePoll(3180, 14, 49), new X3PausePoll(3180, 11, 49),
            new X3PausePoll(3180, 2, 50) }, polls);
        Assert.Equal(6691283446, clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => clock.Advance(work[0], image));
        return clock.ActiveClock;
    }

    [Fact]
    public void ThePendingReadNeedsAnEvenSubstepAtTheVBlankEdge()
    {
        const long master = 6686982128;
        Assert.Throws<ArgumentException>(() => new X3PauseReturnClock(master + 2, 16));
        Assert.Throws<ArgumentException>(() => new X3PauseReturnClock(master, 15));
        Assert.Equal(0x8103, new X3PauseReturnClock(master, 14).InterruptedWait!.Value.Pc);
    }

    [Fact]
    public void RejectUnreviewedDmaPollsAndIndivisibleInstructionsAtTheHdmaEdge()
    {
        var work = new X3PauseWork(128, [], [], [8], [], [], true);
        static void Advance(X3PauseWork row) => new X3PauseReturnClock(6686982128, 16).Advance(row, []);
        Advance(work);
        foreach (var transfer in new X3PauseDma[] { new(0, 8, 2), new(1, 8, 2), new(130, 8, 2),
            new(16, 4, 2), new(16, 8, 0) })
            Assert.Throws<InvalidDataException>(() => Advance(work with { Transfers = [transfer] }));
        foreach (var invalid in new[] { work with { Service = 0 }, work with { Task = [12] },
            work with { Task = [-13] }, work with { Events = [new(1, 0x7E26E5)] },
            work with { Events = [new(1, 0x8131)] }, work with { Active = false } })
            Assert.Throws<InvalidDataException>(() => Advance(invalid));
        Assert.Throws<NotSupportedException>(() => Advance(work with { Task = [-52000], Lines = [1] }));
        Assert.Throws<InvalidDataException>(() => Advance(work with { Events = [new(1, 0x8131)],
            Active = false, Lines = [128] }));
    }

    [PrivatePause]
    public void SuppressingTheSecondLineTableChangesTheThirdVector()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var clock = Initial();
        var work = Inputs();
        clock.Advance(work[0], image);
        clock.Advance(work[1] with { Lines = [] }, image);
        // Stop at the first disagreement. The changed phase would
        // need additional bus steps inside the next display's HDMA.
        var altered = clock.InterruptedWait!.Value;
        Assert.Equal((0x8106, 134), (altered.Pc, altered.CompletedAt + 94));
    }
}
