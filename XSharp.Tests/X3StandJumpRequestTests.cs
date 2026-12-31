using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0, 0, 80)]
    [InlineData(79, 0, 1)]
    [InlineData(80, 1, 4)]
    [InlineData(83, 1, 1)]
    [InlineData(84, 2, 8)]
    [InlineData(90, 2, 2)]
    public void X3StandingJumpPreservesTheOutgoingIdleCellUntilLaunch(int frame, byte image, byte ticks)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.PlayerBuster = BusterProfile.X3;
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        player.CurrentAnimation.Start(frame);
        var origin = player.Origin;
        player.Tick(Keys.JUMP, animate: true);
        Assert.True(player.NormalJumping);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(image, player.MovementRequestPresentation?.Image);
        Assert.Equal(ticks, player.X3MovementRequestTicks);
        player.Tick(Keys.JUMP, animate: true);
        Assert.Null(player.MovementRequestPresentation);
        Assert.Null(player.X3MovementRequestTicks);
        Assert.True(player.AirPresentation is { Image: 23, Ticks: 3 });
        Assert.True(player.Origin.Y < origin.Y);
    }
}

public sealed partial class DopplerSigmaLayerTests
{
    [FinalRoom]
    [InlineData(3, 35, 0x1E, 1)]
    [InlineData(3, 64, 0x1F, 1)]
    [InlineData(3, 125, 0, 10)]
    [InlineData(16, 35, 0, 80)]
    [InlineData(16, 125, 2, 2)]
    public void KaiserWallJumpRetainsTheIdlePoseBeforeTheFirstMovingVisit(int hp, int last, byte image, byte ticks)
    {
        using var stage = new PackagedStage(true);
        CapturedFight(stage, hp);
        var p = stage.Game.Player;
        for (int t = 1; t <= last; t++)
        {
            stage.Tick(WallRoute(t, 20));
            if (hp == 3 && t == 35)
                Assert.Equal(new Player.X1StandPose(0x1E, 1, "Tired", 20, 0xCF53), p.TiredStandPresentation);
            if (hp == 3 && t == 104)
                Assert.Equal(new Player.X1StandPose(0x1F, 1, "Tired", 0, 0xCF6B), p.TiredStandPresentation);
        }
        Assert.True(p.Standing);
        var origin = p.Origin;
        stage.Tick(Keys.SHOT | Keys.LEFT | Keys.JUMP);
        Assert.True(p.NormalJumping);
        Assert.Equal(origin, p.Origin);
        Assert.Equal(image, p.MovementRequestPresentation?.Image);
        Assert.Equal(ticks, p.X3MovementRequestTicks);
        stage.Tick(Keys.SHOT | Keys.LEFT | Keys.JUMP);
        Assert.Null(p.MovementRequestPresentation);
        Assert.True(p.AirPresentation is { Image: 23, Ticks: 3 });
        Assert.True(p.Origin.Y < origin.Y);
    }
}
