using XSharp.Bosses.X2;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2OstrichOrderTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ApproachAndBodyStayBehindThePlayerInTheRematch(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(12, 1, levelTest: true);
        for (int i = 0; i < 330; i++) stage.Tick();
        Assert.True(game.TryReloadRoom(8));
        bool shadow = false, handoff = false;
        for (int i = 0; i < 550; i++)
        {
            stage.Tick();
            var player = game.Player;
            if (game.Boss is not OverdriveOstrich boss || !boss.Visible) continue;
            // $12 is 4 for the two projected records and the ordinary body.
            // All three submit after the player, so X wins an opaque overlap.
            Assert.Equal((byte?)4, boss.ReleasedQueue);
            Assert.Equal(player.Layer, boss.Layer);
            // The shared submission queue does not override the two
            // projections' OBJ0 flags. Only the body rejoins X's plane.
            Assert.Equal(boss.Runner.Active ? -2 : player.ObjectPlane, boss.ObjectPlane);
            Assert.True(boss.Priority < player.Priority);
            shadow |= boss.Runner.Active && boss.Origin.X.Floor() == player.Origin.X.Floor() &&
                System.Math.Abs((boss.Origin.Y - player.Origin.Y).Floor()) <= 16;
            handoff |= shadow && !boss.Runner.Active;
            if (!player.InputLocked && handoff) break;
        }
        Assert.True(shadow && handoff);
    }
}
