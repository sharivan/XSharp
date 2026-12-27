using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningLinkTests
{
    // The port command is outside this interval. Establish a legal point
    // request through normal control, then align once on its first publication.
    // No captured elapsed time, pass flag or state feeds the scheduler.
    [LinkTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void PointPublicationThroughChoiceUsesOneInputPerField(bool odd)
    {
        using var capture = X2OpeningCapture.Open("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C");
        var image = BootstrapGraphicsSource.ReadImage();
        X2OpeningListRequest ReadList(byte selector) => X2OpeningListSource.Read(image, selector);
        var point = new X2OpeningPointLoader(ReadList, X2OpeningPointSourceReader.Read(image), 0);
        long origin = (225L + (odd ? 262 : 0)) * 1364;
        var clock = new SnesNtscCpuClock(origin, scanline: 225, oddField: odd);
        X2OpeningWorkClock.NormalNmi(clock, [], []);
        var rng = new RNG();
        var scheduler = new X2OpeningScheduler(ReadList, clock, rng, default, 0);
        while (scheduler.Boundary == X2OpeningBoundary.Field)
        {
            scheduler.AdvanceField(Keys.NONE);
            Assert.InRange(scheduler.Nmis, 1, 100);
        }
        Assert.Equal(X2OpeningBoundary.PointCommand, scheduler.Boundary);
        scheduler.ResumePointCommand(scheduler.Pad, point);
        while (point.PendingUploads.IsEmpty)
        {
            scheduler.AdvanceField(Keys.NONE);
            Assert.InRange(scheduler.Nmis, 1, 120);
        }
        Assert.Equal((ushort) 0xA00, Assert.Single(point.PendingUploads.ToArray()));

        byte[] ram = capture.Ram;
        do
        {
            Assert.True(capture.ReadNext());
        }
        while (ram[0x1FB4] != 3 || ram[0x1F23] != 4 || ram[0x98] != 0x0F || ram[0xA4] != 8);
        int passOffset = ram[0x9CB] - scheduler.Admissions;
        int nmiOffset = ram[0x9CF] - scheduler.Nmis;
        var opening = scheduler.Opening;
        while (true)
        {
            Assert.Equal((passOffset + scheduler.Admissions) & 255, ram[0x9CB]);
            Assert.Equal((nmiOffset + scheduler.Nmis) & 255, ram[0x9CF]);
            Assert.Equal(0, ram[0x1F63]);
            Assert.Equal(0, ram[0x1F36] & 0x80);
            Assert.Equal(scheduler.Pad.Pressed.HasStart() ? 0x10 : 0, ram[0xAD] & 0x10);
            Assert.Equal(opening.Mode, ram[0x38]);
            Assert.Equal(opening.SceneClock, ram[0x9CC]);
            Assert.Equal(opening.Checkpoint, ram[0x1FB4]);
            Assert.Equal(opening.PendingWork == X2OpeningWork.LoadPoint ? point.CameraY : opening.CameraY,
                capture.Word(0x1E60));
            Assert.Equal(point.DisplayResetCrossing ? 0x80 : opening.Brightness, ram[0xB4]);
            Assert.Equal(opening.TransitionActive ? 2 : 0, ram[0x70]);
            Assert.Equal(opening.TransitionDelay, ram[0x71]);
            if (opening.Menu is { } menu)
            {
                Assert.Equal(menu.Phase, ram[0x39]);
                Assert.Equal(menu.TransitionPosted ? 1 : 0, ram[0x3A]);
                Assert.Equal(menu.Countdown, ram[0x3B]);
                Assert.Equal(menu.Choice, ram[0x3C]);
                Assert.Equal(rng.Value, capture.Word(0x9D6));
            }
            else
            {
                Assert.Equal(opening.Phase, ram[0x39]);
                Assert.Equal(opening.Scene, ram[0x3A]);
            }
            if (scheduler.Boundary != X2OpeningBoundary.Field)
                break;
            Assert.True(capture.ReadNext());
            scheduler.AdvanceField(capture.Input);
        }

        Assert.Equal(X2OpeningBoundary.ChoiceCleanup, scheduler.Boundary);
        Assert.Equal(4, opening.MenuActorVisits);
        Assert.Equal(1, Assert.IsType<X2OpeningMenuControl>(opening.Menu).Choice);
    }

    private sealed class LinkTheoryAttribute : TheoryAttribute
    {
        public LinkTheoryAttribute()
        {
            if (!BootstrapGraphicsSource.Available ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(X2OpeningCapture.Root)))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_OPENING for the linked control check.";
        }
    }
}
