using System.IO.Compression;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ReadyAdmissionTests
{
    [Theory]
    [InlineData(16, 0x8103, 16)]
    [InlineData(18, 0x8103, 14)]
    [InlineData(20, 0x8100, 34)]
    [InlineData(42, 0x8100, 12)]
    [InlineData(44, 0x8103, 42)]
    public void IdlePollSamplesTheEdgeBeforeItsLastBusAccess(int beforeBlank, int expected, int offset)
    {
        const int blank = 225 * 1364;
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(blank - beforeBlank);
        var timing = new X2GraphicsInterruptTiming(clock);
        Assert.Equal(expected, X2PortAdmission.WaitForPost(timing));
        Assert.Equal(blank + offset, clock.MasterCycles);
    }

    private sealed class WithSourceAttribute : TheoryAttribute
    {
        public WithSourceAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES and XSHARP_TEST_ROM_X2 for the two private entrances.";
        }
    }

    [WithSource]
    [InlineData("Moth Stage (begin with neons)")]
    [InlineData("Moth Stage (begin with burner)")]
    public void SavedTransferDeterminesEveryReadyDisplayAndFirstPlayerCall(string name)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        using var movie = ZipFile.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, name + ".bk2"));
        var start = BizHawkStart.TryRead("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C",
            movie.GetEntry("Core.bin.zst")!);
        Assert.NotNull(start);
        var incoming = X2PortAdmission.Resume(start);
        Assert.NotNull(incoming);
        byte life = start.LowRam.Span[0x9FF];
        Assert.Throws<InvalidOperationException>(() => new X2ReadyAdmission(incoming, 0, life, 26));
        for (int i = 0; i < 24; ++i) incoming.Advance();
        Assert.True(incoming.Admitted);
        var ready = new X2ReadyAdmission(incoming, (ushort) start.CameraY, life, (byte) start.HealthCapacity);
        int stale = 0, submitted = 0;
        var predictions = new List<(int Display, int Address, long Ticks, int Return)>();
        for (int display = 24; display <= 189; display++)
        {
            ready.Advance(image);
            predictions.Add((display, 0x7E2000, ready.Vector, ready.ReturnAddress));
            predictions.Add((display, 0x8105, ready.Admission, 0));
            if (ready.ReturnAddress == 0x8103) ++stale;
            Assert.Equal(display == 189, ready.PlayerRequested);
            if (ready.PlayerRequested)
            {
                predictions.Add((display, 0xCEA4, ready.Clock.MasterCycles, 0));
                break;
            }
            Assert.Equal(188 - display, ready.Ready.Remaining);
            if (ready.Ready.Enabled) ++submitted;
            predictions.Add((display, 0xD36D, ready.Lists, 0));
            predictions.Add((display, 0x7E2680, ready.Command, 0));
            predictions.Add((display, 0xD2AA, ready.Restored, 0));
            predictions.Add((display, 0x812B, ready.ClearPost, 0));
        }

        Assert.Equal(2236732142L, predictions[4].Ticks);
        Assert.Equal(2237060810L, predictions[6].Ticks);
        Assert.Equal(70, stale);
        Assert.Equal(130, submitted);
        Assert.Equal(501306L, ready.RetryCycles);
        Assert.Equal(2295668852L, ready.Vector);
        Assert.Equal(2295681110L, ready.Admission);
        Assert.Equal(2295685302L, ready.Clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => ready.Advance(image));

        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_TASKS") is not { Length: > 0 } root) return;
        var observed = File.ReadLines(Path.Combine(root, name, "tasks.csv")).Skip(1)
            .Select(line => line.Split(','))
            .Select(f => (Display: int.Parse(f[0]), Address: int.Parse(f[1]), Ticks: long.Parse(f[2]), Return: int.Parse(f[13])))
            .Where(r => r.Display is >= 24 and <= 189 && r.Address is 0x7E2000 or 0x8105 or 0xD36D or 0x7E2680 or 0xD2AA or 0x812B or 0xCEA4)
            .TakeWhile(r => r.Display < 189 || r.Address is 0x7E2000 or 0x8105 or 0xCEA4)
            .Select(r => (r.Display, r.Address, r.Ticks, r.Address == 0x7E2000 ? r.Return : 0)).ToList();
        Assert.Equal(predictions, observed);
    }
}
