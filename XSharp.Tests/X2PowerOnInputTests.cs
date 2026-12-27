using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PowerOnInputTests
{
    [Fact]
    public void ResetConsumesTheFirstTwoRowsWithoutPollingOrDelayingTheFirstEnabledEdge()
    {
        // A held Start spans the last reset edge and the first controller read.
        var movie = Movie(["|.R.|", "|S..|", "|S..|", "|...|"]);
        var frames = X2PowerOnInputDiagnostic.Read(movie).ToArray();
        Assert.Equal(new Keys?[] { null, Keys.RIGHT, Keys.START, Keys.START, Keys.NONE },
            frames.Select(f => f.Input));
        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, frames.Select(f => f.Frame));
        Assert.Equal(new long?[] { 0, 225 * 1364, 487 * 1364, null, null },
            frames.Select(f => f.ResetMasterCycles));
        Assert.Equal(X2BootstrapStop.ResetDisplay, frames[0].Stop);
        Assert.Equal(X2BootstrapStop.ResetDisplay, frames[1].Stop);
        Assert.Equal(X2BootstrapStop.StartupLists, frames[2].Stop);
        Assert.All(frames.Skip(3), f => Assert.Equal(X2BootstrapStop.ListRequest, f.Stop));
        Assert.Single(frames, f => f.FirstRequest.HasValue);
        Assert.All(frames.Take(4), f => Assert.Equal(DemoMode.Playback, f.Mode));
        Assert.Equal(DemoMode.Completed, frames[^1].Mode);
        Assert.Throws<InvalidOperationException>(() => frames[2].ObservePad(default, 0, 1));
        Assert.Throws<InvalidOperationException>(() => frames[3].ObservePad(default, 0, 1));
        var request = frames[3].FirstRequest!.Value;
        Assert.Equal(679796, request.MasterCycles);
        var pad = request.Pad;
        Assert.Equal(new X2OpeningPad(Keys.START, Keys.NONE, Keys.START), pad);
        Assert.Equal(new X2OpeningPad(Keys.NONE, Keys.START, Keys.NONE), frames[4].ObservePad(pad, 1, 2));
    }

    [Fact]
    public void MaskedChangesConsumeRowsWithoutInventingAPressOrLosingThePreviousEdge()
    {
        // A release and a brief B press both occur while the interrupt stays masked.
        var movie = Movie(["|...|", "|...|", "|.R.|", "|SR.|", "|...|", "|..B|", "|SR.|", "|..B|"]);
        var frames = X2PowerOnInputDiagnostic.Read(movie).ToArray();
        Assert.Equal(9, frames.Length);
        var pad = frames[3].FirstRequest!.Value.Pad;
        // Exercise the retrospective reader across a byte wrap independently.
        pad = frames[4].ObservePad(pad, 254, 255);
        Assert.Equal(new X2OpeningPad(Keys.START | Keys.RIGHT, Keys.RIGHT, Keys.START), pad);
        Assert.Equal(Keys.NONE, frames[5].Input);
        Assert.Equal(Keys.JUMP, frames[6].Input);
        Assert.Equal(pad, frames[5].ObservePad(pad, 255, 255));
        Assert.Equal(pad, frames[6].ObservePad(pad, 255, 255));
        pad = frames[7].ObservePad(pad, 255, 0);
        Assert.Equal(new X2OpeningPad(Keys.START | Keys.RIGHT, Keys.START | Keys.RIGHT, Keys.NONE), pad);
        Assert.Equal(new X2OpeningPad(Keys.JUMP, Keys.START | Keys.RIGHT, Keys.JUMP),
            frames[8].ObservePad(pad, 0, 1));
        Assert.Throws<InvalidDataException>(() => frames[8].ObservePad(pad, 0, 2));
    }

    [Fact]
    public void EndingDuringResetNeverSuppliesSyntheticRows()
    {
        var frames = X2PowerOnInputDiagnostic.Read(Movie(["|..B|"])).ToArray();
        Assert.Equal(2, frames.Length);
        Assert.Null(frames[0].Input);
        Assert.Equal(Keys.JUMP, frames[1].Input);
        Assert.Equal(X2BootstrapStop.ResetDisplay, frames[1].Stop);
        Assert.Equal(DemoMode.Completed, frames[1].Mode);
    }

    [Fact]
    public void EmptyInputOnlyAndUnreviewedStartsAreRejectedBeforeTheFirstRow()
    {
        static void Reject(DemoMovie movie) =>
            Assert.Throws<InvalidDataException>(() => X2PowerOnInputDiagnostic.Read(movie).First());
        Reject(Movie([]));
        Reject(new DemoMovie([Keys.START]));
        Reject(Movie(["|S..|"], core: "Snes9x"));
        Reject(Movie(["|S..|"], revision: "B226F7EC59283B05C1E276E2F433893F45027CAC"));
    }

    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData(X2OpeningCapture.PowerOnMovieSha256)]
    public void EveryMovieInputAndObservedPortOnePollIncludesTheResetInterval(string movieSha256)
    {
        using var capture = X2OpeningCapture.OpenPowerOn(movieSha256);

        // Derive the first poll and list request before reading observations.
        // Later rows still consume movie inputs while the CPU awaits the list.
        var frames = X2PowerOnInputDiagnostic.Read(capture.Movie).ToArray();
        Assert.Equal(7601, frames.Length);
        Assert.Equal(3, Assert.Single(frames, f => f.FirstRequest.HasValue).Frame);
        Assert.Equal(138, frames.Skip(1).TakeWhile(f => f.Input == Keys.NONE).Count());
        Assert.Equal(4230, frames.Count(f => f.Input.HasValue && f.Input != Keys.NONE));
        byte[] residue = [];
        int resets = 0, polls = 0, masked = 0, passes = 0, logic = 0, edges = 0;
        byte nmi = 0, task = 0, game = 0, irq = 0;
        var pad = new X2OpeningPad();
        foreach (var frame in frames)
        {
            Assert.True(capture.ReadNext());
            Assert.Equal(capture.Frame, frame.Frame);
            Assert.Equal(frame.Frame == capture.Movie.FrameCount ? DemoMode.Completed : DemoMode.Playback, frame.Mode);
            if (frame.Frame == 0)
            {
                Assert.Null(frame.Input);
                Assert.Equal(0L, frame.ResetMasterCycles);
                Assert.Equal(X2BootstrapStop.ResetDisplay, frame.Stop);
                // The first display edge interrupts the descending clear
                // above the port-one words. They still contain reset residue.
                residue = capture.Ram.AsSpan(0xA8, 6).ToArray();
                continue;
            }

            Assert.Equal(capture.Input, frame.Input);
            var ram = capture.Ram;
            if (frame.ResetMasterCycles.HasValue)
            {
                resets++;
                if (frame.Stop == X2BootstrapStop.ResetDisplay)
                {
                    Assert.True(ram.AsSpan(0xA8, 6).SequenceEqual(residue));
                    continue;
                }
                Assert.Equal(X2BootstrapStop.StartupLists, frame.Stop);
                Assert.Equal(0x81D7, capture.Word(0x32));
                Assert.Equal(0, ram[0x9CF]);
                Assert.Equal(0, ram[0x9CB]);
                Assert.Equal(0, ram[0x9CC]);
                irq = ram[0x1FDA];
            }
            else
            {
                Assert.Equal(X2BootstrapStop.ListRequest, frame.Stop);
                Assert.Equal(irq, ram[0x1FDA]);
                Assert.Equal(0, ram[0x1F63]);
                if (frame.FirstRequest is { } first)
                {
                    // These effects survive to the capture edge. The independent
                    // clock stops within the interval, before slot six dispatches.
                    Assert.Equal(0x20, first.Selector);
                    Assert.Equal(first.Resource, ram[0x98]);
                    Assert.Equal(first.SlotState, ram[0x30]);
                    Assert.Equal(first.Delay, ram[0x31]);
                    Assert.Equal(first.PassCount, ram[0x9CB]);
                    Assert.Equal(first.NmiCount, ram[0x9CF]);
                    pad = first.Pad;
                }
                else
                    // Subsequent comparisons require the observed NMI schedule.
                    pad = frame.ObservePad(pad, nmi, ram[0x9CF]);
                if (nmi == ram[0x9CF])
                    masked++;
                else
                {
                    polls++;
                    if (pad.Pressed != Keys.NONE)
                        edges++;
                }
                int passDelta = (ram[0x9CB] - task) & 255;
                int logicDelta = (ram[0x9CC] - game) & 255;
                Assert.InRange(passDelta, 0, 1);
                Assert.InRange(logicDelta, 0, 1);
                passes += passDelta;
                logic += logicDelta;
                nmi = ram[0x9CF];
                task = ram[0x9CB];
                game = ram[0x9CC];
            }
            Assert.True(X2OpeningCapture.Joy(pad.Held) == capture.Word(0xA8) &&
                X2OpeningCapture.Joy(pad.Previous) == capture.Word(0xAA) &&
                X2OpeningCapture.Joy(pad.Pressed) == capture.Word(0xAC),
                $"Port-one latch mismatch at observation {frame.Frame}.");
        }
        Assert.False(capture.ReadNext());
        Assert.Equal((2, 7557, 41), (resets, polls, masked));
        Assert.Equal(capture.Movie.FrameCount, resets + polls + masked);
        Assert.Equal((7199, 4313, 209), (passes, logic, edges));
    }

    private static DemoMovie Movie(string[] rows, string core = "BSNESv115+",
        string revision = "637079014421563283CDED6AEAA0604597B2E33C")
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (var header = new StreamWriter(archive.CreateEntry("Header.txt").Open()))
            {
                header.WriteLine("Platform SNES");
                header.WriteLine($"Core {core}");
                header.WriteLine($"SHA1 {revision}");
            }
            using var log = new StreamWriter(archive.CreateEntry("Input Log.txt").Open());
            log.WriteLine("[Input]");
            log.WriteLine("LogKey:#P1 Start|P1 Right|P1 B|");
            foreach (string row in rows)
                log.WriteLine(row);
            log.WriteLine("[/Input]");
        }
        stream.Position = 0;
        return Bk2MovieFile.Read(stream);
    }
}
