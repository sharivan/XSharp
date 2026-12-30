using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1SigmaHatchTests
{
    [Theory]
    [InlineData(108, 244, false)]
    [InlineData(128, 264, true)]
    [InlineData(148, 308, true)]
    public void SigmaDoorHoldsThroughFloorSealThenWalksXLeft(int startX, int cameraY, bool strict)
    {
        using var level = new PackagedStage(originalSlots: true, keepFrames: true)
        {
            ProfileOverride = strict ? null : Engine.Players.PlayerProfile.X1
        };
        level.LoadX1(12, 0);
        var game = level.Game;
        for (int t = 0; t < 500; t++)
        {
            level.Tick();
            if (game.Player is { Alive: true, Landed: true, Standing: true }) break;
        }
        var x = game.Player;
        var sigma = Assert.IsType<JediSigma>(game.Boss);
        for (int i = 0; i < 5; i++) level.Tick(Keys.JUMP);
        game.CameraConstraintsBox = new Box(0, 0, 256, 1536 + 224);
        game.Camera.SetOrigin((128, cameraY), false);
        x.Origin = (startX, 217);
        int held = -1, gate = -1, closing = -1, closed = -1, steps = 0;
        for (int t = 0; t < 240; t++)
        {
            var before = x.Origin;
            level.Tick(Keys.JUMP | (held < 0 ? Keys.NONE : Keys.RIGHT));
            if (held < 0 && !x.CrossingBossDoor) continue;
            if (held < 0) held = t;
            Assert.True(x.InputLocked);
            Assert.True(x.Alive && !x.Dying);
            Assert.InRange(x.Origin.Y.Floor(), 165, 192);
            if (gate < 0 && game.Camera.Top.Floor() == 0) gate = t;
            if (closing < 0 && sigma.Door.State == JediSigmaDoorState.CLOSING) closing = t;
            if (closed < 0 && sigma.Door.State == JediSigmaDoorState.CLOSED) closed = t;
            if (closed < 0)
            {
                Assert.True(x.CrossingBossDoor);
                if (t != held) Assert.Equal(before, x.Origin);
            }
            if (t == closing || t == closed)
            {
                for (int i = 0; i < 4; i++)
                {
                    var cell = new Vector(96 + i * 16, 208) + Consts.WORLD_OFFSET;
                    var map = game.World.ForegroundLayout.GetMapFrom(cell);
                    if (closed >= 0 || i is 0 or 3)
                        Assert.Same(game.ResolveLevelMap("ForegroundTilemap", 0x22 + i), map);
                    else
                        Assert.Equal(0, (int)(map?.CollisionData ?? 0));
                }
            }
            if (x.Walking && x.Origin.X < before.X)
            {
                Assert.True(x.Landed);
                Assert.Equal(FixedSingle.FromSubpixels(-376), x.Velocity.X);
                Assert.Equal(x.Velocity.X, x.Origin.X - before.X);
                steps++;
            }
            if (game.BossBattle) break;
        }
        Assert.True(held >= 0 && gate > held, $"held {held}, gate {gate}, closing {closing}, closed {closed}, {x.Origin}");
        Assert.InRange(closing - gate, 30, 31);
        Assert.Equal(16, closed - closing);
        Assert.True(steps > 0);
        Assert.True(game.BossBattle && x.Landed && !x.CrossingBossDoor);
        Assert.InRange(x.Origin.X.Floor(), 47, 49);
        Assert.Equal(Direction.RIGHT, x.Direction);
        Assert.Equal(Vector.NULL_VECTOR, game.Camera.LeftTop);
    }
}
