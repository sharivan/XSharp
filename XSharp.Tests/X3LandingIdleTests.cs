using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(Keys.LEFT)]
    [InlineData(Keys.LEFT | Keys.JUMP)]
    [InlineData(Keys.RIGHT)]
    [InlineData(Keys.RIGHT | Keys.JUMP)]
    public void X3LandingInstallsIdleBeforeTheFirstWalkingRequest(Keys held)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X3;
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX3);
        var start = player.Origin;
        player.Tick(Keys.NONE, animate: true);
        player.Tick(Keys.NONE, animate: true);

        // Maoh 2338..2340. The last landing visit posts idle. The next
        // one installs it. Only the third visit can post a walk request.
        player.Tick(held, animate: true);
        Assert.True(player.X3LandingPresentation is { Image: 29, Ticks: 3 });
        player.Tick(held, animate: true);
        Assert.True(player.Standing);
        Assert.Null(player.X3LandingPresentation);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        player.Tick(held, animate: true);
        Assert.True(player.PreWalking);
        Assert.Equal(start, player.Origin);
        Assert.True(player.MovementRequestPresentation is { Image: 0 });
        Assert.Equal(79, player.X3MovementRequestTicks!.Value);

        int sign = (held & Keys.LEFT) != 0 ? -1 : 1;
        for (int i = 1; i <= 4; i++)
        {
            player.Tick(held, animate: true);
            Assert.Equal(start + (sign * i, 0), player.Origin);
            Assert.Equal(8 - i, player.X3PreWalkTicks!.Value);
        }
        player.Tick(held, animate: true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(start + (sign * 4, 0), player.Origin);
        player.Tick(held, animate: true);
        Assert.Equal(start + (sign * (4 + player.Physics.WalkingSpeed), 0), player.Origin);
    }
}
