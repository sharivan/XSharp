using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1KuwangerLadderTransfersOnlyHoldOnTheLastWindowOfTheLargePage()
    {
        var decoder = X1HighwayGraphics.Start(7, 5);
        var work = new X1KuwangerGraphicsWork();
        int previous = 2560;
        void Step(int y, int key, int submitted, bool busy = false, bool wait = false)
        {
            var load = work.Measure(1536, previous, 1536, y, 8, false, false, 0);
            previous = y;
            decoder = decoder.Advance(load, out var sample, out bool held);
            Assert.Equal(new X1GraphicsSample(5, key, busy, submitted), sample);
            Assert.Equal(wait, held);
            Assert.True(decoder.IsValid());
        }

        Step(2560, 0x58, 0);
        Step(2560, 0x58, 16);
        Step(2560, 0x63, 0);
        Step(2560, 0x63, 23);
        Step(2560, 0x08, 0);
        Step(2560, 0x08, 23);
        Step(2559, 0x6C, 0, true);
        Step(2559, 0x6C, 0, true);
        Step(2551, 0x6C, 0, true, true);
        Assert.Equal(new X1GraphicsSample(5, 0x6C, false, 0), decoder.CompletedDecode());
        Step(2543, 0x6C, 62);
        Assert.False(decoder.Advance(default, out _, out _).Active);
    }

    [Fact]
    public void X1KuwangerMovingAwayFromTheLiftLeavesTheLargePageBeforeTheFinalPoll()
    {
        // The same $6C page takes four dispatches while the old elevator
        // and three separate dust effects still consume renderer work.
        var decoder = new X1HighwayGraphics(4, 3, 0, 0, 23) { Stage = 7 };
        int previous = 1456;
        foreach (int x in new[] { 1460, 1463, 1467, 1470 })
        {
            var work = new X1KuwangerGraphicsWork();
            work.Elevator(1408 - previous, 207);
            for (int i = 0; i < 3; i++)
                work.DashDust(5, 96, true);
            var load = work.Measure(previous, 2560, x, 2560, x == 1460 ? 7 : 8, false, false, x == 1463 ? 31 : 0);
            previous = x;
            decoder = decoder.Advance(load, out var sample, out bool held);
            Assert.False(held);
            Assert.Equal(0x6C, sample.Key);
            Assert.Equal(x != 1470, sample.Busy);
        }
        Assert.Equal(1, decoder.Upload);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void X1KuwangerShotChargeAndDashEffectWorkCanInterruptTheFinalPage(bool effects, bool expected)
    {
        // $93 uploads ten tiles before the $87 page is launched.
        var decoder = new X1HighwayGraphics(8, 4, 0, 0, 10) { Stage = 7 };
        var work = new X1KuwangerGraphicsWork();
        work.Elevator(28, 1939);
        if (effects)
        {
            work.DashDust(3, 142, true);
            work.DashFlash();
        }
        var load = work.Measure(1380, 828, 1377, 828, 1, true, false, 32);
        decoder = decoder.Advance(load, out var sample, out bool held);
        Assert.Equal(expected, held);
        Assert.Equal(new X1GraphicsSample(8, 0x87, expected, 32), sample);
        Assert.Equal(1, decoder.Upload);
        decoder = decoder.Advance(load, out sample, out held);
        Assert.False(held);
        Assert.Equal(1, decoder.Upload);
        decoder = decoder.Advance(load with { TileRequests = 0 }, out sample, out held);
        Assert.False(held);
        Assert.Equal(new X1GraphicsSample(8, 0x87, false, 30), sample);
        Assert.Equal(5, decoder.Page);
    }

    [Theory]
    [InlineData(151, true)]
    [InlineData(153, false)]
    public void X1KuwangerEightPixelColumnReducesTheOpeningDecodeBudget(int previous, bool expected)
    {
        var queue = X1HighwayGraphics.Start(7, 1) with { PreviousTiles = 31 };
        var work = new X1KuwangerGraphicsWork();
        work.DodgeBlaster();
        for (int i = 0; i < 5; i++)
            work.DashDust(i == 1 ? 31 : 5, 80, true);
        var load = work.Measure(previous, 5120, 154, 5120, 8, false, false, 0);
        queue = queue.Advance(load, out var sample, out bool held);
        Assert.Equal(expected, held);
        Assert.Equal(new X1GraphicsSample(1, 0x09, expected, 0), sample);
        Assert.Equal(1, queue.Upload);
    }

    [Fact]
    public void X1KuwangerGraphicsRequiresStrictTimingAndRestoresItsOwnDirectory()
    {
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage), BindingFlags.Instance | BindingFlags.Public)!
            .SetValue(engine, (ushort)7);
        engine.QueueX1ObjectGraphics(4);
        Assert.Null(engine.CaptureX1Transfers());
        engine.UseX1TransferTiming = true;
        engine.QueueX1ObjectGraphics(4);
        var saved = engine.CaptureX1Transfers();
        Assert.NotNull(saved);
        engine.RestoreX1Transfers(null);
        engine.RestoreX1Transfers(saved);
        Assert.Equal(saved, engine.CaptureX1Transfers());
        Assert.Equal(7, X1HighwayGraphics.Start(7, 4).Stage);
        Assert.False(X1HighwayGraphics.Start(7, 0).Active);
    }
}
