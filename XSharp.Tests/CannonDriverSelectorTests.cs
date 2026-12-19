using XSharp.Enemies.X2;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverSelectorTests
{
    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    public void AlternateHeavyControlsOnlyResetHealthAndLeaveOtherControlsIndependent(byte selector)
    {
        var body = new CannonDriverBodyMotion((100, 200), Direction.LEFT, CannonDriverDeployment.Stationary) { HeavySelector = selector, LightSelector = 4 };
        var shots = new List<CannonDriverLaunch>();
        body.Advance(s => { shots.Add(s); return true; }, _ => { });
        Assert.True(body.ResetsHealth);
        Assert.Equal(0, body.HeavyStep);
        Assert.Equal(0, body.HeavyCount);
        Assert.Equal(2, Assert.Single(shots).Id);
        Assert.Equal(1, body.LightCount);
    }

    [Fact]
    public void PursuitSamplesOnlyEvery64TicksAndRetainsFractionalCoordinates()
    {
        var body = new CannonDriverBodyMotion((100.5, 200.25), Direction.LEFT, CannonDriverDeployment.Stationary) { MovementSelector = 2 };
        body.Advance(_ => false, _ => { }, 63, (200, 0));
        Assert.Equal(100.5, (double) body.Origin.X);
        body.Advance(_ => false, _ => { }, 64, (200, 0));
        Assert.Equal(101.5, (double) body.Origin.X);
        Assert.Equal(1, body.DirectionByte);
        body.Advance(_ => false, _ => { }, 65, (0, 0));
        Assert.Equal(102.5, (double) body.Origin.X);
        Assert.Equal(Direction.RIGHT, body.Facing);
        body.Advance(_ => false, _ => { }, 128, (102, 0));
        Assert.Equal(101.5, (double) body.Origin.X);
        Assert.Equal(0, body.DirectionByte);
        Assert.Equal(200.25, (double) body.Origin.Y);
    }

    [Fact]
    public void FiringUsesTheDirectionBeforeTheMovementControlRetargetsIt()
    {
        var body = new CannonDriverBodyMotion((100, 200), Direction.LEFT, CannonDriverDeployment.Stationary) { MovementSelector = 2 };
        CannonDriverLaunch? shot = null;
        int frame = 0;
        while (shot is null && frame++ < 100)
        {
            var before = body.Origin;
            body.Advance(s => { shot = s; return true; }, _ => { }, 64, (1000, 0));
            if (shot is { } launched)
            {
                Assert.Equal(before.X.Floor() + 30, launched.Origin.X.Floor());
                Assert.Equal(640, launched.Horizontal);
            }
        }
        Assert.NotNull(shot);
        Assert.Equal(Direction.RIGHT, body.Facing);
        // Retarget left on another firing event: muzzle still uses the old right direction.
        while ((body.Animation.Flags & 64) == 0 && frame++ < 200)
            body.Advance(_ => true, _ => { }, 65, (0, 0));
        var origin = body.Origin;
        shot = null;
        body.Advance(s => { shot = s; return true; }, _ => { }, 128, (0, 0));
        Assert.NotNull(shot);
        Assert.Equal(origin.X.Floor() + 30, shot.Value.Origin.X.Floor());
        Assert.Equal(640, shot.Value.Horizontal);
        Assert.Equal(Direction.LEFT, body.Facing);
        Assert.Equal(-256, body.Horizontal);
    }
}
