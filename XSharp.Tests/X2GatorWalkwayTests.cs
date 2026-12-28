using System.Reflection;
using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2GatorWalkwayTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PackagedCameraAdmitsTheHangarAndBothPatrols(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true);
        stage.LoadX2(8, 0);
        var game = stage.Game;
        for (int f = 0; f < 500; f++)
        {
            stage.Tick();
            if (game.Player is { Alive: true, PlayerSpawning: false, InputLocked: false, Landed: true }) break;
        }
        var player = game.Player;
        Assert.True(player.Landed);
        // Move the spectator through the actual events. Do not create or
        // reposition the barrier or either enemy in the test.
        player.NoClip = true;
        game.Camera.NoConstraints = true;
        player.Origin = (528, 1696);
        game.Camera.LeftTop = (400, 1584);
        for (int f = 0; f < 120; f++) stage.Tick();
        var barrier = Assert.Single(game.Entities.OfType<WheelGatorBarrier>().Where(b => b.Alive));
        Assert.True(barrier.Visible);
        Assert.Equal("actors", game.Stage.EntityLayer(barrier));
        var palette = game.GetPaletteByName(WheelGatorBarrier.SheetName);
        Assert.NotNull(palette);
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        var draw = typeof(BaseEngine).GetMethod("DrawWorldActors", BindingFlags.Instance | BindingFlags.NonPublic)!;
        draw.Invoke(game, [barrier.Layer]);
        var call = Assert.Single(mock.Invocations.Where(i =>
            i.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(i.Arguments[1], palette)));
        Assert.Equal(new Box(480, 1664, 64, 64), Assert.IsType<Box>(call.Arguments[3]));
        var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(call.Arguments[0]);
        using var reader = new BinaryReader(GetType().Assembly.GetManifestResourceStream("Objects/X2/WheelGatorBarrier.bin")!);
        var colors = NativeObjectArt.ReadColors(reader);
        var group = NativeObjectArt.ReadGroup(reader, "Original", 1, reader.ReadBytes(24 * 32), colors, 64);
        var pixels = Assert.Single(group.Frames).Pixels;
        for (int y = 0; y < 64; y++)
        for (int x = 0; x < 64; x++)
        {
            int index = texture.Bytes[y * texture.Pitch + x];
            Assert.Equal(pixels[y * 64 + x], index == 0 ? 0 : palette.GetColor(index).ToBgra());
        }

        player.Origin = (590, 1870);
        game.Camera.LeftTop = (462, 1758);
        for (int f = 0; f < 50; f++)
        {
            stage.Tick();
            if (Patrols().Length == 2) break;
        }
        var actors = Patrols();
        Assert.Equal(2, actors.Length);
        var left = actors[0];
        var right = actors[1];
        Assert.Equal(new Vector(496, 1880), left.Origin);
        Assert.Equal(new Vector(688, 1880), right.Origin);
        for (int t = 1; t <= 40; t++)
        {
            stage.Tick();
            Assert.True(left.Alive && right.Alive);
            Assert.Equal(t, left.ControllerAge);
            Assert.Equal(t, right.ControllerAge);
            Assert.Equal(t < 14 ? t * 32 : 0, left.Velocity.Y.RawValue >> 8);
            Assert.Equal(t < 8 ? t * 32 : 0, right.Velocity.Y.RawValue >> 8);
            if (t == 8) Assert.Equal(FixedSingle.FromSubpixels(1883 * 256 + 128), right.Origin.Y);
            if (t == 14) Assert.Equal(FixedSingle.FromSubpixels(1891 * 256 + 32), left.Origin.Y);
        }
        Assert.Equal(new Vector(457, FixedSingle.FromSubpixels(1901 * 256 + 32)), left.Origin);
        Assert.Equal(new Vector(682, FixedSingle.FromSubpixels(1881 * 256 + 128)), right.Origin);

        Tiranos[] Patrols() => game.Entities.OfType<Tiranos>().Where(a => (a.Alive || a.Spawning) && a.Origin.Y >= 1800)
            .OrderBy(a => a.Origin.X.RawValue).ToArray();
    }
}
