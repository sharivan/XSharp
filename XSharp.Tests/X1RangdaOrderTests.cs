using Moq;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Stage = XSharp.Bosses.X1.RangdaRoom.Stage;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1RangdaOrderTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MovingPartsStayAboveTheSocketsButBehindXAndShots(bool originalSlots)
    {
        using var level = new PackagedStage(originalSlots, keepFrames: true);
        level.LoadX1(10, 3);
        var game = level.Game;
        for (int t = 0; t < 1200; t++)
        {
            level.Tick(game.BossBattle ? Keys.NONE : Keys.RIGHT);
            if (game.Boss is RangdaRoom { Phase: Stage.Choose }) break;
        }
        var room = Assert.IsType<RangdaRoom>(game.Boss);
        Assert.Equal(Stage.Choose, room.Phase);
        // Two attacks. Let the controller issue both commands so the
        // final eye closes before it starts moving the walls.
        game.RNG.UpdateSeed(0x1200);
        level.Tick();
        Assert.Equal(Stage.Watching, room.Phase);
        var player = game.Player;
        player.GodMode = player.NoClip = true;
        var parts = game.Entities.OfType<RangdaPart>().Where(p => p.Alive).ToArray();
        var nose = Assert.Single(parts, p => p.IsNose);
        var eye = Assert.Single(parts, p => !p.IsNose && p.Busy);
        var closed = Assert.Single(parts, p => !p.IsNose && !p.Busy);
        Assert.True(eye.Origin.X < closed.Origin.X, "Left eye should lead with a chase");
        Assert.Equal("BlueOpen", eye.CurrentAnimationName);
        player.Origin = closed.Origin;
        player.Velocity = Vector.NULL_VECTOR;
        level.TickAndRender(Keys.NONE);
        Assert.Equal((byte?)6, closed.ReleasedQueue);
        Assert.Equal((byte?)6, nose.ReleasedQueue);
        Assert.Equal((byte?)4, eye.ReleasedQueue);
        Assert.All(parts, p => Assert.Equal((byte?)2, p.OriginalObjectPriority));
        Assert.True(closed.Priority < player.Priority, $"Closed socket {closed.Priority} must be behind X {player.Priority}");
        Assert.True(DrawIndex(closed) < DrawIndex(player), "Closed socket must be drawn before X");

        player.Origin = nose.Origin;
        for (int i = 0; i < 120 && !eye.IntersectsHitboxes(nose); i++) level.Tick();
        Assert.True(eye.IntersectsHitboxes(nose), $"Chasing eye {eye.Origin} missed the nose {nose.Origin} while targeting X {player.Origin}");
        level.TickAndRender(Keys.NONE);
        Assert.True(DrawIndex(nose) < DrawIndex(eye), "Chasing eye must cover the resting nose");
        Assert.True(DrawIndex(eye) < DrawIndex(player), "X must cover the chasing eye");
        for (int i = 0; i < 260 && eye.Busy; i++) level.Tick();
        Assert.False(eye.Busy);
        // The final closing visit still submits to list 4. Idle restores
        // list 6 on the following visit ($88:AE93).
        Assert.Equal((byte?)4, eye.ReleasedQueue);

        if (room.Phase == Stage.Watching) level.Tick();
        Assert.Equal(Stage.Choose, room.Phase);
        game.RNG.UpdateSeed(0x124F); // Right eye, stationary volley.
        level.Tick();
        Assert.Equal("RedOpen", closed.CurrentAnimationName);
        player.Origin = eye.Origin;
        level.TickAndRender(Keys.NONE);
        Assert.True(DrawIndex(eye) < DrawIndex(player), "X must cover the newly closed eye");
        Assert.Equal((byte?)6, eye.ReleasedQueue);
        Assert.True(eye.Priority < player.Priority, $"Newly closed eye {eye.Priority} must remain behind X {player.Priority}");
        Assert.Equal((byte?)4, closed.ReleasedQueue);
        Assert.True(closed.Priority > eye.Priority && closed.Priority < player.Priority, $"Opening eye {closed.Priority} must be between socket {eye.Priority} and X {player.Priority}");
        for (int i = 0; i < 100 && !game.Entities.OfType<RangdaShot>().Any(p => p.Alive); i++) level.Tick();
        level.TickAndRender(Keys.NONE);
        var shots = game.Entities.OfType<RangdaShot>().Where(p => p.Alive).OrderBy(p => p.CameraEventSlotAddress).ToList();
        Assert.NotEmpty(shots);
        int previous = int.MaxValue;
        foreach (var shot in shots)
        {
            Assert.Equal((byte?)0, shot.ReleasedQueue);
            Assert.Equal((byte?)2, shot.OriginalObjectPriority);
            Assert.True(shot.Priority > player.Priority, $"Shot {shot.Priority} must be in front of X {player.Priority}");

            int index = DrawIndex(shot);
            Assert.InRange(index, DrawIndex(player) + 1, previous - 1);
            previous = index;
        }
        CheckWalls(Stage.Closing);
        for (int i = 0; i < 120 && !nose.AcceptShots; i++) level.Tick();
        Assert.True(nose.AcceptShots);
        Assert.Equal((byte?)4, nose.ReleasedQueue);
        Assert.Equal((byte?)6, eye.ReleasedQueue);
        Assert.Equal((byte?)6, closed.ReleasedQueue);
        Assert.True(nose.Priority > eye.Priority && nose.Priority > closed.Priority, $"Active nose {nose.Priority} must be in front of both sockets {eye.Priority} and {closed.Priority}");
        player.Origin = nose.Origin;
        level.TickAndRender(Keys.NONE);
        Assert.True(DrawIndex(nose) < DrawIndex(player), "X must cover the exposed nose");

        for (int i = 0; i < 1200 && nose.Busy; i++) level.Tick();
        Assert.False(nose.Busy);
        Assert.Equal((byte?)4, nose.ReleasedQueue);
        CheckWalls(Stage.Opening);
        Assert.Equal(Stage.Choose, room.Phase);

        void CheckWalls(Stage phase)
        {
            for (int i = 0; i < 2600 && room.Phase != phase; i++) level.Tick();
            Assert.Equal(phase, room.Phase);
            var changes = new List<(int east, int west)>();
            for (int i = 0; i < 90 && room.Phase == phase; i++)
            {
                level.TickAndRender(Keys.NONE);
                var walls = game.Entities.OfType<RangdaWall>().Where(w => w.Alive).OrderBy(w => w.Origin.X.Floor()).ToArray();
                if (walls.Length != 2) continue;
                var west = walls[0];
                var east = walls[1];
                var layers = (east.Layer, west.Layer);
                if (changes.Count > 0 && changes[^1] == layers) continue;
                changes.Add(layers);
                // Resting sockets share list 6. The right eye has the first
                // native slot, even when its return to that list was last.
                Assert.All(parts, p => Assert.Equal((byte?)6, p.ReleasedQueue));
                Assert.True(DrawIndex(nose) < DrawIndex(eye));
                Assert.True(DrawIndex(eye) < DrawIndex(closed));
                Assert.True(DrawIndex(closed) < DrawIndex(player));
                foreach (var wall in walls)
                {
                    Assert.Equal((byte?)4, wall.ReleasedQueue);
                    Assert.Equal((byte?)(wall.Layer == 1 ? 3 : 2), wall.OriginalObjectPriority);
                    Assert.True(DrawIndex(closed) < DrawIndex(wall));
                    Assert.Equal(0, wall.GetSpawnPriority([player]));
                    if (wall.Layer == player.Layer) Assert.True(DrawIndex(wall) < DrawIndex(player));
                }
                Assert.Equal(-1, east.GetSpawnPriority([west]));
                if (east.Layer == west.Layer) Assert.True(DrawIndex(west) < DrawIndex(east));
            }
            (int, int)[] expected = phase == Stage.Closing
                ? [(0, 0), (1, 0), (1, 1)]
                : [(1, 1), (0, 1), (0, 0)];
            Assert.Equal(expected, changes);
        }

        int DrawIndex(Sprite actor)
        {
            var pose = actor.CurrentAnimation;
            var frame = actor.SpriteSheet.GetFrameSequence(pose.FrameSequenceName)[pose.CurrentFrame];
            var calls = Mock.Get(game).Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToList();
            // Sockets and shots can share textures. Each actor owns its fade.
            int index = calls.FindIndex(c => ReferenceEquals(c.Arguments[0], frame.Texture)
                && ReferenceEquals(c.Arguments[2], actor.FadingControl));
            Assert.True(index >= 0, $"Missing {actor.GetType().Name} {pose.Name} in the render pass");
            return index;
        }
    }
}
