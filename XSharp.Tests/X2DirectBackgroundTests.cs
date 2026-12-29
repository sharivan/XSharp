using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2DirectBackgroundTests
{
    [Theory]
    [InlineData(883, 438, 2658, 0)]
    [InlineData(890, 442, 36512, 160)]
    public void RetainedPositionCanStillCrossATileBoundary(ushort foregroundY, ushort y, int cycles, int posted)
    {
        var anchor = X2BackgroundAnchor.Retain(1156, (ushort) (y - 3));
        var tiles = new X2CameraTileQueue();
        Assert.Equal(194, anchor.AdjustmentMasterCycles);
        Assert.Equal(new X2BackgroundCameraWork(1156, y, cycles),
            tiles.AppendDirectBackground(1156, y, 7176, foregroundY, anchor));
        Assert.Equal(posted, tiles.QueueBytes);
    }

    [Theory]
    [InlineData(888, 438, 1824)]
    [InlineData(896, 442, 1832)]
    public void ANewOwnerSnapshotsTheCurrentPositionBeforeTheCameraMoves(ushort foregroundY, ushort y, ushort result)
    {
        var anchor = X2BackgroundAnchor.Follow(7424, 688, 1648, 1880);
        var tiles = new X2CameraTileQueue();
        Assert.Equal(614, anchor.AdjustmentMasterCycles);
        Assert.Equal(new X2BackgroundCameraWork(1172, result, 65844),
            tiles.AppendDirectBackground(1156, y, 7176, foregroundY, anchor));
        Assert.Equal(296, tiles.QueueBytes);
    }

    [Theory]
    [InlineData(0, 0, 2658)]
    [InlineData(15, 15, 65498)]
    [InlineData(16, 16, 65828)]
    [InlineData(17, 16, 65828)]
    [InlineData(263, 16, 65828)]
    [InlineData(264, 8, 65838)]
    [InlineData(265, 9, 65838)]
    public void AnchorDisplacementsKeepTheSignedTrackingLimits(int displacement, int distance, int cycles)
    {
        foreach (var sign in new[] { -1, 1 })
        {
            var anchor = X2BackgroundAnchor.Follow((ushort) (600 - sign * displacement),
                (ushort) (600 + sign * displacement), 0, 0);
            var tiles = new X2CameraTileQueue();
            var work = tiles.AppendDirectBackground(600, 800, 1200, 1400, anchor);
            Assert.Equal((ushort) (600 + sign * distance), work.X);
            Assert.Equal((ushort) (800 - sign * distance), work.Y);
            Assert.Equal(cycles, work.IntrinsicMasterCycles);
            Assert.Equal(displacement == 0 ? 0 : 296, tiles.QueueBytes);
        }
    }

    private static (X2NormalGameplayClock Clock, X2CameraBoundsControl Bounds) BeforeCamera()
    {
        var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
            0x100, 0xBF49, 255, X2PlayerDispatchWorkPlannerTests.AirStart, 5251, 280, 2625, 140);
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(0, 6000, 280, 280), new(0, 6000, 280, 280));
        Assert.NotNull(clock.BeginDisplay(0x100));
        clock.DispatchPlayer(0, static (_, _) => 0);
        clock.ResolvePlayer(8, 0, static (_, _) => 0);
        return (clock, bounds);
    }

    [Fact]
    public void ACallerWithoutAnAnchorKeepsTheNormalHalfSpeedPath()
    {
        var (active, bounds) = BeforeCamera();
        var (reference, control) = BeforeCamera();
        Assert.Equal(reference.TrackCamera(control), active.TrackCamera(bounds, null));
        Assert.Equal((reference.Clock.MasterCycles, reference.BackgroundX, reference.BackgroundY),
            (active.Clock.MasterCycles, active.BackgroundX, active.BackgroundY));
        Assert.Equal(reference.Tiles.Sizes.ToArray(), active.Tiles.Sizes.ToArray());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheLiveCallerChargesOneAdjustmentAndOneLayer(bool owner)
    {
        var (active, bounds) = BeforeCamera();
        var anchor = owner ? X2BackgroundAnchor.Follow(2625, 140, 20, 5) : X2BackgroundAnchor.Retain(2623, 140);
        var (reference, control) = BeforeCamera();
        var foreground = active.TrackCamera(bounds, anchor);
        Assert.Equal(reference.TrackCamera(control), foreground);
        var tiles = new X2CameraTileQueue();
        tiles.AppendLayer(5251, 280, foreground.X, foreground.Y);
        var background = tiles.AppendDirectBackground(2625, 140, foreground.X, foreground.Y, anchor);
        Assert.Equal((background.X, background.Y), (active.BackgroundX, active.BackgroundY));
        Assert.Equal(tiles.Sizes.ToArray(), active.Tiles.Sizes.ToArray());
        var (expected, _) = BeforeCamera();
        expected.Clock.AdvanceCpuWork(foreground.IntrinsicMasterCycles);
        expected.Clock.AdvanceCpuWork(anchor.AdjustmentMasterCycles);
        expected.Clock.AdvanceCpuWork(background.IntrinsicMasterCycles);
        Assert.Equal(expected.Clock.MasterCycles, active.Clock.MasterCycles);
        Assert.Equal(X2NormalGameplayPhase.Actors, active.Phase);
    }
}
