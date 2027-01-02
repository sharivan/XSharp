using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerSigmaRetryTests
{
    // Stage 13 has one checkpoint. Traverse the air ducts, both ladders
    // and the upper shaft with controller input only. The two dash jumps
    // clear the staggered overhangs on either side of the shaft.
    internal static void ReachHatch(PackagedStage stage)
    {
        var player = stage.Game.Player;
        Assert.True(player.Alive && !player.InputLocked);
        Assert.Equal((384, 3759), (player.Origin.X.Floor(), player.Origin.Y.Floor()));
        for (int i = 0; i < 1640 && player.Origin.X < 1655; i++)
            stage.Tick(Keys.RIGHT | (i % 32 < 17 ? Keys.JUMP : Keys.NONE));
        for (int i = 0; i < 235 && player.Origin.Y >= 3648; i++) stage.Tick(Keys.UP);
        for (int i = 0; i < 120 && player.Origin.X > 1592; i++) stage.Tick(Keys.LEFT);
        for (int i = 0; i < 270 && player.Origin.Y >= 3440; i++)
            stage.Tick(Keys.UP | (i < 9 ? Keys.JUMP : Keys.NONE));
        for (int i = 0; i < 340 && player.Origin.X < 1976; i++) stage.Tick(Keys.RIGHT);
        Assert.True(player.LastOrigin.X < 1976);        Assert.Equal((stage.Game.PlayerProfile.SourceGame == OriginalGame.X2 ? 1977 : 1976, 3503), (player.Origin.X.Floor(), player.Origin.Y.Floor()));
        var profile = stage.Game.PlayerProfile.SourceGame;
        int kick = profile == OriginalGame.X3 ? 300 : 299;
        int cross = profile == OriginalGame.X3 ? 300 : 305;
        for (int t = 0; t < 440 && player.Origin.Y >= 2784; t++)
        {
            bool left = t >= 280 && t < kick - 4 || t >= cross && t < 357 || t >= 384;
            Keys held = left ? Keys.LEFT : Keys.RIGHT;
            // X1 needs a new Dash edge at each wall.
            if (profile == OriginalGame.X1 ? t is (>= 300 and < 336) or (>= 353 and < 372) :
                t >= kick && t < 372) held |= Keys.DASH;
            if (t < kick ? t % 25 < 23 : t is < 334 or (>= 353 and < 380) or >= 384) held |= Keys.JUMP;
            stage.Tick(held);
        }
        Assert.True(player.InputLocked);
        int expectedLeft = stage.Game.NoCameraConstraints ? player.Origin.X.Floor() - 128 : 1792;
        Assert.Equal(expectedLeft, stage.Game.Camera.LeftTop.X.Floor());
    }

    internal static DopplerSigma EnterBattle(PackagedStage stage, bool kaiser, bool expectMessage)
    {
        var game = stage.Game;
        var body = Assert.Single(game.Entities.OfType<DopplerSigma>());
        bool message = false;
        for (int i = 0; i < 2600 && !body.Fighting; i++)
        {
            stage.Tick(Keys.SHOT);
            if (message) continue;
            foreach (var hud in game.Entities.OfType<X3CapsuleDialogueHUD>())
            {
                if (!hud.Alive || hud.MarkedToRemove) continue;
                Assert.Equal(kaiser ? 0x33 : 0x32, hud.InitialMessageId);
                message = true;
            }
        }
        Assert.Equal(expectMessage, message);
        Assert.True(body.Fighting && body.Kaiser == kaiser);
        Assert.False(game.Player.InputLocked);
        return body;
    }

    private static void LoseLife(PackagedStage stage, int lives)
    {
        var player = stage.Game.Player;
        for (int i = 0; i < 1820 && player.Alive && !player.Dying; i++) stage.Tick(Keys.RIGHT);
        Assert.Equal(0, player.Health.Floor());
        for (int i = 0; i < 1620; i++)
        {
            stage.Tick();
            if (stage.Game.Player is { Alive: true, Dying: false, PlayerSpawning: false, InputLocked: false } next &&
                next.Origin.X < 510) break;
        }
        Assert.Equal(lives, stage.Game.Player.Lives);
        for (int i = 0; i < 120; i++) stage.Tick();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CampaignRetriesSkipOnlyTheOpeningsThatHavePlayed(bool slots)
        => PlayThreeAttempts(slots, levelTest: false);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LevelTestRetriesAlsoSkipTheCompletedOpeningsWithoutSpendingLives(bool slots)
        => PlayThreeAttempts(slots, levelTest: true);

    private static void PlayThreeAttempts(bool slots, bool levelTest)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX3(13, 0, levelTest);
        for (int i = 0; i < 435; i++) stage.Tick();
        for (int attempt = 0; attempt <= 2; attempt++)
        {
            ReachHatch(stage);
            Assert.InRange(stage.Game.Player.Health.Floor(), 1, 8);
            var body = EnterBattle(stage, kaiser: false, expectMessage: attempt == 0);
            if (attempt > 0)
            {
                // Only the transition to Kaiser uses a controlled lethal blow.
                stage.Game.Player.Hurt(body, 32);
                Assert.True(body.Exploding);
                EnterBattle(stage, kaiser: true, expectMessage: attempt == 1);
            }
            if (attempt < 2) LoseLife(stage, levelTest ? 2 : 1 - attempt);
        }
    }
}
