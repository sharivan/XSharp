using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Weapons;
using XSharp.Enemies.X3;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

internal sealed class ZeroShotTheoryAttribute : TheoryAttribute
{
    public ZeroShotTheoryAttribute() => Skip = new MacRoomFactAttribute().Skip;
}

[Collection("Engine singleton")]
public sealed class X3ZeroBusterStageTests
{
    private const string Sheet = "X3 Zero Buster";
    private sealed record Frame(bool Right, int Pixels, string Sha);
    private sealed record Capture(Frame[] Frames, string Bank);
    private static Capture Read([CallerFilePath] string file = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(file)!, "..", "docs", "parity", "cloud-reviews",
            "b447-zero-buster.json");
        return JsonSerializer.Deserialize<Capture>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
    }

    private static Player Start(PackagedStage stage, bool right)
    {
        X3MacStageTests.Arrival(stage);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var owner = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        var player = game.Player;
        player.Invincible = true;
        game.TryUnlockWeapon("frost_shield");
        Assert.True(game.TrySelectWeapon("frost_shield"));
        Assert.True(player.TryLockSceneInput(owner));
        Assert.True(player.TryEnterX3IntroZero(owner, player.PixelOrigin));
        player.ReleaseSceneInput(owner);
        for (int i = 0; i < 10; i++) stage.Tick();
        Assert.True(player.PlayingX3Zero && player.Landed);
        Assert.Null(game.SelectedSpecialWeapon);
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        return player;
    }

    [ZeroShotTheory]
    [InlineData(25, false)]
    [InlineData(25, true)]
    [InlineData(85, false)]
    [InlineData(85, true)]
    [InlineData(152, false)]
    [InlineData(152, true)]
    [InlineData(211, false)]
    [InlineData(211, true)]
    public void HoldReleaseAndBufferedPressUseTheActivePilotsProjectiles(int age, bool right)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var player = Start(stage, right);
        var game = stage.Game;
        var renderer = Mock.Get(game);
        for (int i = 0; i < age; i++) stage.Tick(Keys.SHOT);
        bool pair = age > 140;
        int first = pair ? 7 : 0;
        int sign = right ? 1 : -1;
        bool semi = age is 25 or 152;
        NativeX3Buster? primary = null;
        int trailCount = 0;
        for (int tick = 0; tick <= (pair ? 28 : 14); tick++)
        {
            stage.TickAndRender(pair && tick == 8 ? Keys.SHOT : Keys.NONE);
            Assert.Null(game.SelectedSpecialWeapon);
            var weapons = game.Entities.OfType<Weapon>().Where(w => w.Alive && !w.MarkedToRemove).ToArray();
            Assert.DoesNotContain(weapons, w => w is X3ArmOrbWeapon);
            var shots = weapons.OfType<NativeX3Buster>().Where(s => s.WeaponId is 1 or 3).ToArray();
            if (tick < first)
            {
                Assert.Empty(shots);
                continue;
            }
            if (tick == first)
                primary = Assert.Single(shots);
            var shot = tick < 24 ? primary! : Assert.Single(shots, s => !ReferenceEquals(s, primary));
            int elapsed = tick - (tick < 24 ? first : 24);
            bool half = semi && tick < 24;
            Assert.Equal((byte)(half ? 1 : 3), shot.WeaponId);
            Assert.Equal(player.Direction, shot.Direction);
            Assert.Equal((byte?)2, shot.OriginalObjectPriority);
            Assert.Equal((byte?)3, shot.OriginalObjectPalette);
            Assert.Equal((byte?)(tick < 24 ? 0 : 4), shot.ReleasedQueue);
            int x = pair ? tick >= 24 ? 34 : elapsed == 0 ? 8 : 29 : 27;
            int y = pair ? tick >= 24 ? 3 : elapsed == 0 ? -8 :
                half ? -8 + 3 * System.Math.Min(3, elapsed) : 3 : 1;
            if (elapsed > 3)
                x += half ? (elapsed - 3) * 6 : (elapsed - 4) * 8;
            Assert.Equal(player.PixelOrigin + (sign * x, y), shot.PixelOrigin);
            Assert.Equal(half || elapsed > 0, shot.Visible);
            var frames = game.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original");
            Assert.NotNull(frames);
            if (shot.Visible)
            {
                int image = (half ? 0 : 12) + shot.OriginalState.AnimationFrame;
                var draw = Assert.Single(renderer.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite)
                    && ReferenceEquals(c.Arguments[0], frames[image].Texture));
                Assert.Same(game.GetPaletteByName(Sheet), draw.Arguments[1]);
                Assert.Equal((float)sign, Assert.IsType<Matrix>(draw.Arguments[4]).M11);
            }
            foreach (var effect in game.Entities.OfType<X3BusterTrailEffect>().Where(s => s.Alive && s.Visible))
            {
                int index = 24 + effect.CurrentAnimation.CurrentFrame;
                Assert.Contains(renderer.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite)
                    && ReferenceEquals(c.Arguments[0], frames[index].Texture)
                    && ReferenceEquals(c.Arguments[1], game.GetPaletteByName(Sheet)));
                Assert.Equal((byte?)2, effect.ReleasedQueue);
                Assert.Equal((byte?)2, effect.OriginalObjectPriority);
                Assert.Equal((byte?)3, effect.OriginalObjectPalette);
                trailCount++;
            }
        }
        if (!semi) Assert.True(trailCount > 0);
        if (pair) Assert.Equal(age == 211 ? 2 : 0, player.NativeBusterChargeState.SaberStored);
    }

    [MacRoomFact]
    public void EveryChargeImpactReflectionAndTrailCellMatchesItsDynamicPage()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        Start(stage, true);
        var expected = Read();
        var frames = stage.Game.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original");
        Assert.NotNull(frames);
        Assert.Equal(28, frames.Count);
        using var stream = typeof(Mac).Assembly.GetManifestResourceStream("Objects/X3/ZeroBuster.bin");
        Assert.NotNull(stream);
        Assert.Equal(expected.Bank, Convert.ToHexString(SHA256.HashData(stream)));
        for (int i = 0; i < expected.Frames.Length; i++)
        {
            var cell = expected.Frames[i];
            var frame = frames[i / 2];
            var art = Assert.IsType<Texture>(frame.Texture);
            Assert.Equal(Format.L8, art.Format);
            var plane = new byte[96 * 96];
            for (int v = 0; v < art.Height; v++)
            for (int u = 0; u < art.Width; u++)
            {
                int x = u + frame.BoundingBox.Left.Floor();
                int y = v + frame.BoundingBox.Top.Floor();
                if (!cell.Right) x = -x - 1;
                plane[(y + 48) * 96 + x + 48] = art.Bytes[v * art.Pitch + u];
            }
            Assert.Equal((i, cell.Pixels), (i, plane.Count(b => b != 0)));
            Assert.Equal((i, cell.Sha), (i, Convert.ToHexString(SHA256.HashData(plane))));
        }
    }
}
