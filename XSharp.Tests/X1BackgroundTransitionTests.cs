using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(576, 1280, 1280)]
    [InlineData(3440, 128, 1279)]
    public void X1AirportBackgroundWaitsForTheFirstVerticalCrossing(int x, int y, int initialY)
    {
        var (follow, marker, _) = LoadBackgroundEntrance(5, x, y, "X1");
        var offset = new Vector(0, -1536);
        follow.Change(offset, BackgroundFollowMode.Full);
        void Step(int playerY)
        {
            engine.Player.Origin = (x, playerY);
            AdvanceBackgroundEntrance(follow, marker);
            Assert.True(follow.BackgroundVisible);
            Assert.False(marker.MarkedToRemove);
        }

        Step(initialY);
        Step(initialY);
        Assert.Equal(BackgroundFollowMode.Full, follow.Mode);
        if (initialY < 1280)
        {
            Step(1280);
            Assert.Equal(BackgroundFollowMode.HalfX, follow.Mode);
        }
        Step(1279);
        Assert.Equal(new Vector(1024, 0), follow.BackgroundCameraPosition);
        Step(1279);
        Assert.Equal(new Vector(1024, 256), follow.BackgroundCameraPosition);
        Step(1280);
        Assert.Equal(BackgroundFollowMode.HalfX, follow.Mode);
        Assert.Equal(offset, follow.Offset);
        for (int tick = 0; tick <= 34; tick++)
        {
            Step(1279);
            int rise = tick % 17;
            Assert.Equal(new Vector(tick < 17 ? 1024 : 1280, rise == 0 ? 0 : 256 - 16 * (rise - 1)),
                follow.BackgroundCameraPosition);
        }
        Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
    }

    [Theory]
    [InlineData(2816)]
    [InlineData(3103)]
    public void X1PowerPlantBackgroundSwitchesOnFirstSampleAndKeepsTheMaskWhenInterrupted(int x)
    {
        var (follow, marker, _) = LoadBackgroundEntrance(6, 3008, 640, "X1");
        var offset = new Vector(0, 384);
        follow.Change(offset, BackgroundFollowMode.Full);
        void Step(int y)
        {
            engine.Player.Origin = (x, y);
            AdvanceBackgroundEntrance(follow, marker);
            Assert.False(marker.MarkedToRemove);
        }

        Step(767);
        Assert.True(follow.BackgroundVisible);
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.Equal(offset, follow.Offset);
        Step(768);
        Assert.False(follow.BackgroundVisible);
        Assert.Equal(new Vector(0, 1024), follow.BackgroundCameraPosition);
        Step(767);
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.False(follow.BackgroundVisible);
        for (int tick = 0; tick <= 34; tick++)
        {
            Step(768);
            Assert.Equal(tick == 34, follow.BackgroundVisible);
            int rise = tick % 17;
            Assert.Equal(new Vector(tick < 17 ? 0 : 256, rise == 0 ? 1024 : 1280 - 16 * (rise - 1)),
                follow.BackgroundCameraPosition);
        }
        Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
    }

    [Theory]
    [InlineData(2815, true)]
    [InlineData(3104, false)]
    public void X1PowerPlantBackgroundOnlyRearmsAtTheLeftExit(int exitX, bool rearm)
    {
        var (follow, marker, scan) = LoadBackgroundEntrance(6, 3008, 640, "X1");
        engine.Player.Origin = (3008, 768);
        AdvanceBackgroundEntrance(follow, marker);
        Assert.False(follow.BackgroundVisible);
        engine.Player.Origin = (exitX, 767);
        AdvanceBackgroundEntrance(follow, marker);
        Assert.True(marker.MarkedToRemove);
        Assert.Equal(rearm, marker.KilledOnOffscreen);
        Assert.False(follow.BackgroundVisible);
        Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
        FinishRemoval(marker);
        scan(2751);
        scan(2752);
        Assert.Equal(rearm, marker.Spawning);
    }
}
