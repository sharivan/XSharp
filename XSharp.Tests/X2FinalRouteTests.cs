using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Bosses.X2.X2FinalZeroControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2FinalRouteTests
{
    [Fact]
    public void OrdinaryStageStillPlacesTheSwordAndCentipede()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(5, 0, levelTest: true);
        var actors = stage.Game.Entities;
        Assert.Single(actors.OfType<ChopRegister>());
        Assert.Single(actors.OfType<MagnaCentipede>());
        Assert.Empty(actors.OfType<X2FinalZero>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheSealedRoomRunsUntilThePlayerCanUseTheShaft(bool recovered)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        var commands = new List<byte>();
        game.NativeMusicRequested += (g, command) => { if (g == OriginalGame.X2) commands.Add(command); };
        stage.LoadX2(5, 0, levelTest: !recovered, variant: StageVariant.X2Final);
        if (recovered) ((CampaignContext)game.GameManager.Context).ZeroParts = X2ZeroParts.All;
        Assert.Equal(recovered, game.X2RecoveredZero);
        Assert.Empty(game.Entities.OfType<ChopRegister>());
        Assert.Empty(game.Entities.OfType<MagnaCentipede>());
        var actor = Assert.Single(game.Entities.OfType<X2FinalZero>());
        for (int i = 0; i < 370; i++) stage.Tick();

        // Approach the event after letting the preceding camera locks settle.
        var player = game.Player;
        player.Origin = (3410, 440);
        game.Camera.LeftTop = (3282, 272);
        for (int i = 0; i < 450; i++) stage.Tick();
        Assert.Equal(Phase.Waiting, actor.Control.State);
        Assert.False(player.InputLocked);

        var seen = new Dictionary<Phase, int>();
        var messages = new List<byte>();
        var volley = new List<int>();
        for (int t = 0; t < 5000 && actor.Control.State != Phase.Done; t++)
        {
            foreach (var hud in game.Entities.OfType<X2CapsuleDialogueHUD>())
            {
                if (!messages.Contains(hud.InitialMessageId)) messages.Add(hud.InitialMessageId);
                hud.InputOverride = Keys.START;
            }
            if (actor.Control.State == Phase.Fight && actor.Control.Flash == 0)
                game.ShootCharged(player, actor.Origin);
            stage.Tick(actor.Control.State == Phase.Waiting ? Keys.RIGHT : Keys.NONE);
            if (actor.Control.State is Phase.Draw or Phase.Turn)
                foreach (var shot in game.Entities.OfType<X2FinalShot>())
                    if (shot.Spawning) volley.Add(shot.Mode);
            if (!seen.TryAdd(actor.Control.State, t)) continue;
            switch (actor.Control.State)
            {
                case Phase.Speech:
                    Assert.True(player.InputLocked);
                    Assert.Equal(new Vector(3584, 272), game.Camera.LeftTop);
                    Assert.Single(game.Entities.OfType<X2FinalProjection>().Where(item => item.Alive));
                    Assert.Equal(recovered, actor.Control.Copy);
                    break;
                case Phase.Cut:
                case Phase.Withdrawal:
                    // $29:BA44 visits the actor before $02:E642 clears $1F3F.
                    Assert.Equal(312, t - seen[Phase.Speech]);
                    break;
                case Phase.Fight:
                    Assert.False(recovered);
                    Assert.False(player.InputLocked);
                    Assert.Equal(32, actor.Health.Floor());
                    player.GodMode = true;
                    break;
                case Phase.Shattered:
                    Assert.Equal(1, actor.Control.Health);
                    break;
            }
        }
        Assert.Equal(Phase.Done, actor.Control.State);
        int fromProjection = seen[Phase.Projection] - 4;
        if (recovered)
        {
            Assert.Equal(716, seen[Phase.Break] - fromProjection);
            Assert.Equal(736, seen[Phase.Fragments] - fromProjection);
            Assert.Equal(784, seen[Phase.Chase] - fromProjection);
            Assert.Equal(895, seen[Phase.Greeting] - fromProjection);
            Assert.Equal(1441, seen[Phase.Explanation] - fromProjection);
            Assert.Equal(1819, seen[Phase.Debris] - fromProjection);
            Assert.Equal(2112, seen[Phase.Done] - fromProjection);
            Assert.Equal([2, 2, 4], volley);
        }
        else
        {
            Assert.Equal(921, seen[Phase.Fight] - fromProjection);
            Assert.Equal(428, seen[Phase.Cross] - seen[Phase.Apology]);
        }
        Assert.Equal(!recovered, seen.ContainsKey(Phase.Fight));
        Assert.Equal(!recovered, seen.ContainsKey(Phase.Shattered));
        Assert.Equal(recovered ? new byte[] { 0x31, 0x32, 0x33, 0x14 } : [0x31, 0x34, 0x14], messages);
        Assert.Equal(new byte[] { 0x2B, 0x21, 0x19 }, commands);
        Assert.False(player.InputLocked);
        Assert.Null(game.Boss);
        player.GodMode = false;
        for (int i = 0; i < 54; i++) stage.Tick(Keys.RIGHT);
        for (int i = 0; i < 560; i++) stage.Tick();
        Assert.True(player.Alive && player.Landed && player.Health > 0);
        Assert.Equal(3503, player.Origin.Y.Floor());
        Assert.Equal(new Vector(3584, 3328), game.Camera.LeftTop);
    }
}
