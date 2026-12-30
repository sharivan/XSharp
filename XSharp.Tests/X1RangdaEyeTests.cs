using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1RangdaEyeTests
{
    [Theory]
    [InlineData(2, "Green", 1, false)]
    [InlineData(4, "Blue", 0, true)]
    [InlineData(6, "Red", 2, true)]
    [InlineData(8, "Red", 3, false)]
    public void EyeColorTracksBothTheVolleyAndTheMovingBody(int command, string color, int shots, bool travels)
    {
        using var level = new PackagedStage(originalSlots: true, keepFrames: true);
        level.LoadX1(10, 3);
        var game = level.Game;
        for (int t = 0; t < 1200; t++)
        {
            level.Tick(game.BossBattle ? Keys.NONE : Keys.RIGHT);
            if (game.Boss is RangdaRoom { Phase: RangdaRoom.Stage.Watching }) break;
        }
        var room = Assert.IsType<RangdaRoom>(game.Boss);
        Assert.Equal(RangdaRoom.Stage.Watching, room.Phase);
        game.Player.GodMode = true;
        var eye = Assert.Single(game.Entities.OfType<RangdaPart>(), p => p.Alive && !p.IsNose && p.Busy);
        var start = eye.Origin;
        eye.Begin((RangdaAttack)(command >> 1), 2);
        Assert.Equal(color + "Open", eye.CurrentAnimationName);
        bool moved = false, exposed = false, closing = false;
        int maxShots = 0;
        for (int i = 0; eye.Busy && i < 450; i++)
        {
            level.Tick();
            maxShots = System.Math.Max(maxShots, game.Entities.OfType<RangdaShot>().Count(s => s.Alive && !s.MarkedToRemove));
            moved |= eye.Origin != start;
            if (eye.AcceptShots)
            {
                Assert.Equal(color, eye.CurrentAnimationName);
                exposed = true;
            }
            else if (exposed && eye.CurrentAnimationName == color + "Open") closing = true;
        }
        Assert.True(exposed && closing);
        Assert.Equal(travels, moved);
        Assert.Equal(shots, maxShots);
        Assert.Equal("Closed", eye.CurrentAnimationName);
        Assert.Equal(start, eye.Origin);
    }
}
