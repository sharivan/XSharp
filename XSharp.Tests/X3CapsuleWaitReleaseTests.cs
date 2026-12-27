using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x3", 1)]
    [InlineData("x3", 2)]
    [InlineData("x2", 1)]
    public void X3CapsuleWaitReleaseStartsX3IdleWithItsFullFirstCell(string profile, int ticks)
    {
        // Climb 1313..1315. A waiting player already projects STAND.
        // The released player's own idle script starts again at its first cell.
        var player = PrepareEquippedX3Arms(profile);
        player.ApplyConsolePhysics(PlayerPhysicsProfile.FromName(profile));
        player.SetStandState();
        player.CurrentAnimation.Start(0);
        var origin = player.Origin;
        var source = CapsuleWaitSource(player);
        for (int i = 0; i < ticks; i++)
            player.Tick(Keys.NONE, animate: true);
        Assert.True(source.Capsule.WaitState is { Phase: X3PlayerWaitControl.Phase.Grounded });
        Assert.Equal(ticks, player.CurrentAnimation.CurrentFrame);
        CapsuleMethod(source.Capsule, "ReleaseScene");
        player.Tick(Keys.NONE, animate: true);
        Assert.False(source.ControlsPlayer(player));
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.True(player.Standing);
        Assert.Equal(profile == "x3" ? 0 : ticks + 1, player.CurrentAnimation.CurrentFrame);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(profile == "x3" ? 1 : ticks + 2, player.CurrentAnimation.CurrentFrame);
    }
}
