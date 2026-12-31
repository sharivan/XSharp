using Moq;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using RectangleF = XSharp.Math.Geometry.RectangleF;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1DRexReviewTests
{
    private static DRexRoom Cannon(PackagedStage stage)
    {
        var room = X1DRexStageTests.Enter(stage);
        var game = stage.Game;
        game.PlayerGodMode = true;
        game.RNG.UpdateSeed(0x1234);
        for (int t = 0; t < 2400 && room.Head?.Control.Shoot != true; t++) stage.Tick();
        Assert.True(room.Head?.Control.Shoot);
        return room;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ChargeAndFlightObeyTheJawAndHeadOrdering(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true);
        var room = Cannon(stage);
        var game = stage.Game;
        var head = room.Head!;
        // Observe the actual scene between the two actor draws. Column two
        // contains the 3,276 opaque pixels identified by B347.
        int jawDraw = -1;
        Mock.Get(game.World.BackgroundLayout[0, 2])
            .Setup(page => page.RenderLayer(1, It.IsAny<ITexture>(), It.IsAny<Palette>(),
                It.IsAny<FadingControl>(), It.IsAny<Box>()))
            .Callback(() => jawDraw = Mock.Get(game).Invocations.Count(call =>
                call.Method.Name == nameof(BaseEngine.RenderSprite)));
        var scroll = (IBackgroundScrollSource)room;
        Assert.True(scroll.UpperBackgroundOverActors);
        Assert.Equal(1, head.ObjectPlane);
        Assert.Equal((byte)3, head.OriginalObjectPriority);
        Assert.Equal((byte)2, head.ReleasedQueue);
        // +0 is the first cannon request. Select visits from the B347 sweep.
        for (int t = 1; t <= 190; t++)
        {
            if (t is not (2 or 33 or 63 or 94 or 95 or 120 or 134 or 168 or 190))
            {
                stage.Tick();
                continue;
            }
            jawDraw = -1;
            stage.TickAndRender(Keys.NONE);
            int headDraw = DrawIndex(game, head);
            Assert.InRange(jawDraw, 1, headDraw);
            var shots = game.Entities.OfType<DRexShot>().Where(s => s.Alive && s.Visible).ToArray();
            Assert.Equal(t is 33 or 63 ? 2 : 1, shots.Length);
            foreach (var shot in shots)
            {
                Assert.Equal(0, shot.ObjectPlane);
                Assert.Equal((byte)2, shot.OriginalObjectPriority);
                Assert.Equal((byte)4, shot.ReleasedQueue);
                Assert.InRange(DrawIndex(game, shot), 0, jawDraw - 1);
                Assert.Equal((t switch { 168 => 126, 190 => 0, _ => 192 }, 121),
                    (shot.Origin.X.Floor() - 4352, shot.Origin.Y.Floor() - 512));
            }
            if (shots.Length == 2)
            {
                // Both use queue 4. The primary took the lower OAM index.
                var first = Assert.Single(shots, s => s.CurrentAnimation.CurrentFrame < 15);
                var second = Assert.Single(shots, s => s.CurrentAnimation.CurrentFrame >= 15);
                Assert.True(DrawIndex(game, second) < DrawIndex(game, first));
            }
            if (t is 94 or 95 or 120)
            {
                bool pulse = t < 120 && (game.Player.X1LogicCounter & 1) != 0;
                Assert.Equal((byte)(pulse ? 6 : 4), head.OriginalObjectPalette);
            }
            if (t == 134) Assert.Equal(22, shots[0].CurrentAnimation.CurrentFrame);
        }
    }

    private static int DrawIndex(BaseEngine game, Sprite actor)
    {
        var pose = actor.CurrentAnimation;
        var frame = actor.SpriteSheet.GetFrameSequence(pose.FrameSequenceName)[pose.CurrentFrame];
        var calls = Mock.Get(game).Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToList();
        return calls.FindIndex(c => ReferenceEquals(c.Arguments[0], frame.Texture)
            && ReferenceEquals(c.Arguments[2], actor.FadingControl));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheFirstBurstRestoresBothRowsAndTheFinalFlashCoversBothHalves(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true);
        var room = Cannon(stage);
        var game = stage.Game;
        var player = game.Player;
        var head = room.Head!;
        if ((player.X1LogicCounter & 1) != 0) stage.Tick();
        player.Hurt(head, 32);
        var normal = game.GetPaletteByName("DRexJaw");
        var charge = game.GetPaletteByName("DRexJawCharge");
        for (int t = 0; t <= 491; t++)
        {
            bool check = t is 0 or 41 or 42 or 297 or 298 or 315 or 330 or 421 or 489 or 490 or 491;
            if (check) stage.TickAndRender(Keys.NONE);
            else stage.Tick();
            Assert.Equal(0, head.Control.Health);
            Assert.Equal(t < 42 ? DRexColor.Charge : DRexColor.Normal, head.Control.Color);
            if (t == 42) Assert.Equal(DRexColor.Normal, head.Control.JawWrite);
            if (!check) continue;
            for (int i = 0; i < 16; i++)
                Assert.Equal((t < 42 ? charge : normal).GetColor(i), game.BackgroundPalette.GetColor(i + 80));
            Assert.Equal(t < 490, DrawIndex(game, head) >= 0);
            Assert.Equal(0f, game.World.ForegroundLayout.FadingControl.FadingLevel.X);
            Assert.Equal(0f, game.World.BackgroundLayout.FadingControl.FadingLevel.X);
            var levels = t switch
            {
                < 298 => (0, 0), 298 => (0, 1), 315 => (5, 1),
                330 => (16, 15), 491 => (30, 30), _ => (31, 31)
            };
            Assert.Equal(levels, (Overlay(95), Overlay(153)));
        }

        int Overlay(int y)
        {
            var point = game.WorldBoxToScreen(game.Camera.LeftTop + new Box(0, y, 256, 1));
            var spans = Mock.Get(game).Invocations.Where(call =>
                call.Method.Name == nameof(BaseEngine.FillRectangle) &&
                ReferenceEquals(call.Arguments[2], room.FadingControl) &&
                call.Arguments[0] is RectangleF box && box.Top <= point.Top && box.Bottom > point.Top).ToList();
            if (spans.Count == 0) return 0;
            var color = (Color)Assert.Single(spans).Arguments[1];
            Assert.Equal(color.R, color.G);
            Assert.Equal(color.G, color.B);
            return (color.R * 31 + 127) / 255;
        }
    }
}
