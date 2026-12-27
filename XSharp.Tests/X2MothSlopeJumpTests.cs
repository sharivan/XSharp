using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static Vector X2SlopeVector(int x, int y) =>
        new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));

    private Probe X2MothSlopePlayer()
    {
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((128, 128), CollisionData.SLOPE_16_8);
        foreground.AddMap((144, 128), CollisionData.SLOPE_8_0);
        foreground.AddMap((128, 144), CollisionData.UP_SLOPE_BASE);
        foreground.AddMap((144, 144), CollisionData.UP_SLOPE_BASE);

        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        return player;
    }

    [Theory]
    [InlineData(true, 39236)]
    [InlineData(false, 39492)]
    public void X2MothSlopeStepPreservesTheVerticalFractionAtAWall(bool wall, int resolvedX)
    {
        // Moth (slope jumps) 64..65, translated by (1952, 736).
        var player = X2MothSlopePlayer();
        if (wall)
            for (int y = 80; y <= 128; y += 16)
                engine.World.ForegroundLayout.AddMap((160, y), CollisionData.SOLID);
        player.Origin = X2SlopeVector(39116, 29499);
        player.Walk(Direction.RIGHT);
        player.ConfirmFloorContact();

        player.Tick(Keys.RIGHT);

        Assert.Equal(X2SlopeVector(39492, 29499), player.RequestedPhysicsOrigin);
        Assert.Equal(X2SlopeVector(resolvedX, 29243), player.Origin);
        Assert.Equal(X2SlopeVector(376, 0), player.Velocity);
        Assert.Equal(wall ? Direction.RIGHT : Direction.NONE, player.ResolvedWallContact);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void X2MothSlopeSlideKickProbesTheFloorAtTheApex(int pixelsHigher, bool reachesSlope)
    {
        // Moth (slope jumps) 167..197, translated by (1984, 496).
        var player = X2MothSlopePlayer();
        for (int y = 160; y <= 208; y += 16)
            engine.World.ForegroundLayout.AddMap((128, y), CollisionData.SOLID);
        int lift = pixelsHigher * 256;
        player.Origin = X2SlopeVector(30988, 44517 - lift);
        player.Slide(Direction.RIGHT);
        player.ClearFloorContact();
        player.ResolvedWallContact = Direction.RIGHT;
        player.Velocity = X2SlopeVector(376, 256);

        const Keys input = Keys.RIGHT | Keys.JUMP;
        for (int i = 0; i < 28; i++)
            player.Tick(input);

        Assert.True(player.GoingUp);
        Assert.False(player.AirborneForEnemyReaction);
        Assert.Equal(X2SlopeVector(33620, 30678 - lift), player.Origin);
        Assert.Equal(X2SlopeVector(376, -19), player.Velocity);
        player.Tick(input);

        Assert.Equal(X2SlopeVector(33996, 30723 - lift), player.RequestedPhysicsOrigin);
        Assert.Equal(X2SlopeVector(33996, reachesSlope ? 32003 : 30723 - lift), player.Origin);
        Assert.Equal(X2SlopeVector(376, 45), player.Velocity);
        Assert.True(player.GoingUp);
        Assert.Equal(reachesSlope, player.Landed);
        if (!reachesSlope)
            return;

        player.Tick(input);

        Assert.Equal(PlayerState.WALK, player.State);
        Assert.Equal(X2SlopeVector(34372, 31747), player.Origin);
        Assert.Equal(X2SlopeVector(376, 0), player.Velocity);
    }

    [Fact]
    public void X2MothSlopeOrdinaryJumpHasNoExtraReachAtTheSameApex()
    {
        var player = X2MothSlopePlayer();
        player.Origin = X2SlopeVector(33620, 30678);
        player.AscendingJump(20);
        player.ClearFloorContact();
        player.Velocity = X2SlopeVector(376, -19);
        player.PushKeys(Keys.RIGHT | Keys.JUMP);
        player.PushKeys(Keys.RIGHT | Keys.JUMP);

        player.Tick(Keys.RIGHT | Keys.JUMP);

        Assert.Equal(X2SlopeVector(33996, 30723), player.Origin);
        Assert.Equal(X2SlopeVector(376, 45), player.Velocity);
        Assert.False(player.Landed);
    }
}
