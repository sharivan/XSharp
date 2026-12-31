using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    private sealed record ShieldSample(int Visit, int X, int Y, int Pose, bool Right,
        int Dx, int Dy, int Shield, bool Reverse, byte Queue, int Shared, string Indices);

    private static ShieldSample[] ShieldSamples([CallerFilePath] string file = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(file)!, "..", "docs", "parity", "cloud-reviews",
            "b424-cap-shield.json");
        return JsonSerializer.Deserialize<ShieldSample[]>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
    }

    private static DopplerSigma EnterCap(PackagedStage stage, bool checkStartup)
    {
        stage.LoadX3(13, 0, levelTest: true);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var body = Assert.Single(game.Entities.OfType<DopplerSigma>());
        for (int i = 0; i < 400 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        DopplerHatchStageTests.Approach(stage);
        game.Player.Invincible = true;
        int age = 0;
        for (int i = 0; i < 2200 && !body.Fighting; i++)
        {
            stage.Tick(Keys.SHOT);
            if (game.Entities.OfType<DopplerSigmaShot>().SingleOrDefault(s => s.Alive && s.Kind == 0) is not { } shield)
                continue;
            age++;
            if (!checkStartup || age > 9) continue;
            if (age == 1) Assert.False(shield.Visible);
            Assert.Equal((age, age is >= 5 and <= 8 ? 42 : 41), (age, (int)shield.CurrentAnimation.CurrentFrame));
        }
        Assert.Equal(565, age);
        Assert.True(body.Fighting && !body.Kaiser);
        Assert.Equal(new Vector(1792, 2560), game.Camera.LeftTop);
        return body;
    }

    [FinalRoom]
    [InlineData(true)]
    [InlineData(false)]
    public void ShieldCountsItsHiddenFirstVisitBeforeTheFirstPaletteSwap(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        EnterCap(stage, true);
    }

    [FinalRoom]
    [InlineData(true)]
    [InlineData(false)]
    public void CapPullsTheShieldBehindHisFiringArmInBothDirections(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var body = EnterCap(stage, false);
        var shield = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Alive && s.Kind == 0);
        game.Player.NoClip = game.Player.InputLocked = game.Player.Invincible = true;
        game.Player.Velocity = Vector.NULL_VECTOR;
        game.Player.Origin = (1856, 2735);
        int t = 0;
        foreach (var sample in ShieldSamples())
        {
            while (t < sample.Visit)
            {
                if (++t == 660) game.Player.Origin = (1984, 2735);
                stage.Tick();
            }
            Assert.Equal(new Vector(sample.X, sample.Y), body.PixelOrigin);
            Assert.Equal(new Vector(sample.Dx, sample.Dy), shield.PixelOrigin - body.PixelOrigin);
            Assert.Equal(sample.Right ? Direction.RIGHT : Direction.LEFT, body.Direction);
            Assert.Equal(sample.Reverse ? Direction.RIGHT : Direction.LEFT, shield.Direction);
            Assert.Equal((byte?)6, body.ReleasedQueue);
            Assert.Equal((byte?)sample.Queue, shield.ReleasedQueue);
            Assert.Equal((byte?)2, body.OriginalObjectPriority);
            Assert.Equal((byte?)2, shield.OriginalObjectPriority);
            Assert.Equal((byte?)4, body.OriginalObjectPalette);
            Assert.Equal((byte?)5, shield.OriginalObjectPalette);
            Assert.Equal(body.ObjectPlane, shield.ObjectPlane);
            Assert.Equal((t, sample.Queue < 6), (t, shield.Priority > body.Priority));
            if (slots && t is 390 or 803)
            {
                var fire = game.Entities.OfType<DopplerSigmaShot>()
                    .Where(s => s.Alive && s.Visible && s.Kind == 4).ToArray();
                Assert.NotEmpty(fire);
                Assert.All(fire, shot =>
                {
                    Assert.Equal((byte?)4, shot.ReleasedQueue);
                    Assert.True(shot.CameraEventSlotAddress > shield.CameraEventSlotAddress);
                    Assert.True(shot.Priority < shield.Priority);
                });
            }
            Assert.Equal((t, sample.Pose, sample.Shield),
                (t, (int)body.CurrentAnimation.CurrentFrame, (int)shield.CurrentAnimation.CurrentFrame));
            CheckShieldPixels(game, body, shield, sample);
        }
    }

    private static void CheckShieldPixels(BaseEngine game, DopplerSigma body, DopplerSigmaShot shield, ShieldSample sample)
    {
        var calls = Mock.Get(game).Invocations;
        calls.Clear();
        game.DrawWorldActors(body.ObjectPlane);
        var actors = new Sprite[] { body, shield };
        var art = actors.Select(a => a.SpriteSheet.GetFrameSequence(a.CurrentAnimation.FrameSequenceName)
            [a.CurrentAnimation.CurrentFrame].Texture).ToArray();
        var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite) && art.Contains(c.Arguments[0])).ToArray();
        Assert.Equal(2, draws.Length);
        Assert.Same(sample.Queue < 6 ? art[1] : art[0], draws[^1].Arguments[0]);
        var indices = new byte[256 * 224];
        int shared = 0;
        foreach (var draw in draws)
        {
            bool onBody = ReferenceEquals(draw.Arguments[0], art[0]);
            Assert.Same(onBody ? body.Palette : shield.Palette, draw.Arguments[1]);
            var ink = new byte[indices.Length];
            X2IndexedActorPlane.Compose(game, [draw], ink);
            for (int i = 0; i < ink.Length; i++)
            {
                if (ink[i] == 0) continue;
                if (indices[i] != 0) shared++;
                indices[i] = (byte)((onBody ? 192 : 208) + ink[i]);
            }
        }
        Assert.Equal((sample.Visit, sample.Shared, sample.Indices),
            (sample.Visit, shared, Convert.ToHexString(SHA256.HashData(indices))));
    }
}
