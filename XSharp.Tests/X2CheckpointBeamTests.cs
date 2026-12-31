using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CheckpointBeamTests
{
    [Theory]
    [InlineData(3, 1, 0)]
    [InlineData(5, 0, 1)]
    public void StationaryBeamUsesTheStageObjectPlaneBeforeDescent(int number, int checkpoint, int plane)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(number, (ushort)checkpoint);
        var game = stage.Game;
        game.DrawScale = 1;
        ITexture? stationary = null;
        for (int t = 0; t <= 274; t++)
        {
            stage.Tick();
            if (t < 271) continue;
            var p = game.Player;
            var beam = p.SpriteSheet.GetFrameSequence("Spawn")[0];
            Assert.Equal(t == 274, p.Alive);
            Assert.Equal(t == 273, p.Spawning);
            Assert.Equal(plane, p.ObjectPlane);
            var before = (p.State, p.Origin, p.Velocity, p.FrameCounter);
            foreach (int pass in new[] { 0, 1 })
            {
                var calls = Mock.Get(game).Invocations;
                calls.Clear();
                game.DrawWorldActors(pass);
                var beams = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
                    c.Arguments[0] is ITexture { Width: 8, Height: 48 } &&
                    ReferenceEquals(game.GetPaletteByName(game.NormalPlayerPalette), c.Arguments[1]));
                if (t < 272 || pass != plane)
                {
                    Assert.Empty(beams);
                    continue;
                }
                var draw = Assert.Single(beams);
                stationary ??= Assert.IsAssignableFrom<ITexture>(draw.Arguments[0]);
                Assert.Same(stationary, draw.Arguments[0]);
                var box = Assert.IsType<Box>(draw.Arguments[3]);
                Assert.Equal((p.PixelOrigin + beam.BoundingBox).LeftTop, box.LeftTop);
                if (number == 3)
                {
                    var pixels = X2IndexedActorPlane.Compose(game, draw);
                    Assert.Equal(t == 274 ? 184 : 120, pixels.Count(c => c != 0));
                }
            }
            Assert.Equal(before, (p.State, p.Origin, p.Velocity, p.FrameCounter));
        }
    }

    [Fact]
    public void CrabCheckpointKeepsTheFeetOnOneScanlineForEveryTeleportCell()
    {
        // X2 US, Crab checkpoint 1. First and last nontransparent scanline
        // on the OBJ plane, accounting for the one-display OAM transfer.
        int[] tops = [114, 114, 101, 104, 107, 109, 111, 111];
        using var stage = new PackagedStage(false, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(3, 1);
        var game = stage.Game;
        game.DrawScale = 1;
        for (int t = 0; t <= 297; t++)
        {
            stage.Tick();
            if (t < 290) continue;
            var p = game.Player;
            Assert.Equal(PlayerState.SPAWN_END, p.State);
            var calls = Mock.Get(game).Invocations;
            calls.Clear();
            game.DrawWorldActors(p.ObjectPlane);
            var draw = Assert.Single(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
                ReferenceEquals(p.Palette, c.Arguments[1]));
            var pixels = X2IndexedActorPlane.Compose(game, draw);
            Assert.Equal(tops[t - 290], Array.FindIndex(pixels, c => c != 0) / 256);
            Assert.Equal(142, Array.FindLastIndex(pixels, c => c != 0) / 256);
            Assert.Equal(new Vector(368, 1119), p.Origin);
        }
    }
}
