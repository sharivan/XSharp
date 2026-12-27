using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void CheckX2StandingCell(Probe player, SpriteSheet sheet, string sequence, int index)
    {
        var before = (player.Origin, player.Velocity, player.CurrentAnimation.CurrentFrame);
        var calls = Mock.Get(engine).Invocations;
        calls.Clear();
        player.DrawPose();
        var draw = Assert.Single(calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)));
        Assert.Same(sheet.GetFrameSequence(sequence)[index].Texture, draw.Arguments[0]);
        Assert.Equal(before, (player.Origin, player.Velocity, player.CurrentAnimation.CurrentFrame));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StandingBusterStartsWithFourTicksAndReturnsToTheFullIdleCell(bool landing)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = landing ? BeginLanding(PlayerPhysicsProfile.MegaManX2) : StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        if (landing)
        {
            player.Tick(Keys.SHOT, animate: true);
            player.Tick(Keys.NONE, animate: true);
            player.Tick(Keys.NONE, animate: true);
            Assert.True(player.Standing);
            Assert.Null(player.X2StandingBusterPresentation);
            Assert.True(player.X2LandingPresentation is { Image: 38, Ticks: 3 });
            CheckX2StandingCell(player, sheet, "ShootLanding", 2);
        }

        // The landing request holds +$50. Only the two preceding
        // active landing updates already consumed part of the shot.
        int duration = landing ? 14 : 16;
        for (int i = 0; i < duration; i++)
        {
            player.Tick(!landing && i == 0 ? Keys.SHOT : Keys.NONE, animate: true);
            Assert.True(player.Shooting);
            Assert.Equal("Shooting", player.CurrentAnimationName);
            Assert.Equal(i, player.CurrentAnimation.CurrentFrame);
            int cell = i < 4 ? 0 : 4;
            var expected = new Player.X1StandPose((byte)(i < 4 ? 49 : 50),
                (byte)(i < 4 ? 4 - i : 2 - i % 2), "Shooting", cell, (ushort)(i < 4 ? 0xA540 : 0xA543));
            Assert.Equal(expected, player.X2StandingBusterPresentation);
            CheckX2StandingCell(player, sheet, "Shooting", cell);
        }

        player.Tick(Keys.NONE, animate: true);
        Assert.False(player.Shooting);
        Assert.Null(player.X2StandingBusterPresentation);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        CheckX2StandingCell(player, sheet, "Stand", 0);
        for (int i = 1; i <= 80; i++)
        {
            player.Tick(Keys.NONE, animate: true);
            Assert.Equal(i, player.CurrentAnimation.CurrentFrame);
        }
        CheckX2StandingCell(player, sheet, "Stand", 80);
        Assert.Single(shots);
    }

    [Fact]
    public void X2StandingBusterRepeatShotRestartsItsOwnFiringCell()
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Tick(Keys.SHOT, animate: true);
        for (int i = 0; i < 4; i++)
            player.Tick(Keys.NONE, animate: true);
        CheckX2StandingCell(player, sheet, "Shooting", 4);
        player.Tick(Keys.SHOT, animate: true);
        Assert.Equal(2, shots.Count);
        Assert.True(player.X2StandingBusterPresentation is { Image: 49, Ticks: 4 });
        CheckX2StandingCell(player, sheet, "Shooting", 0);
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.X2StandingBusterPresentation is { Image: 49, Ticks: 3 });
    }
}
