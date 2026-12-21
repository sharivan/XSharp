using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(375, 28, 1141, 376, 145)]
    [InlineData(376, 145, 1141, 376, 6)]
    [InlineData(137, 228, -1141, 136, 111)]
    public void X2CameraClipsAfterMotionWithoutDiscardingFractionOrSpeed(
        int x, int fraction, int speed, int expectedX, int expectedFraction)
    {
        // Right edge from Moth samples 703..705, translated by -640.
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte)OriginalGame.X2);
        Set("mmx", core);
        var player = PinnedPlayer(x + FixedSingle.FromSubpixels(fraction), PlayerPhysicsProfile.MegaManX2);
        var vx = FixedSingle.FromSubpixels(speed);
        player.Velocity = (vx, 0);
        player.Origin += (vx, 0);
        var previous = player.LastOrigin;
        engine.Camera.PostThink();
        Assert.Equal(expectedX + FixedSingle.FromSubpixels(expectedFraction), player.Origin.X);
        Assert.Equal(previous, player.LastOrigin);
        Assert.Equal(vx, player.Velocity.X);
        Assert.Equal((FixedSingle)128, engine.Camera.Left);
    }
}
