using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerSigmaLayerTests
{
    private sealed class FinalRoom : TheoryAttribute
    {
        public FinalRoom()
        {
            var banks = typeof(DopplerSigmaLayerTests).Assembly.GetManifestResourceNames();
            if (!banks.Contains("Objects/X3/DopplerSigma.bin") || !banks.Contains("Objects/X3/DopplerKaiser.bin") ||
                !banks.Contains("Objects/X3/DopplerHatch.bin"))
                Skip = "Requires both forms of the final boss and the approach hatch.";
        }
    }

    private sealed record Sample(int Visit, int Action, int Step, int X, int Y, int Fraction, int Speed,
        int H, int V, int[] Poses, int Shared, int Hidden, string Indices);
    private sealed record Projection(string AscentRow, Sample[] Samples);

    private static Projection ReadProjection([CallerFilePath] string source = "")
    {
        var file = Path.Combine(Path.GetDirectoryName(source)!, "..", "docs", "parity", "cloud-reviews",
            "b195-kaiser-engine-layers.json");
        return JsonSerializer.Deserialize<Projection>(File.ReadAllBytes(file),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
    }

    private static DopplerSigma Enter(PackagedStage stage, bool crossMarker, string ascentRow, out string savedRow)
    {
        stage.LoadX3(13, 0, levelTest: true);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var body = Assert.Single(game.Entities.OfType<DopplerSigma>());
        for (int i = 0; i < 400 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        if (crossMarker)
        {
            // Admit the Y=2816 resource marker before entering the hatch.
            X3SceneEntrance.Position(game, 1792, 2848, 1911, 2864);
            for (int i = 0; i < 3; i++) stage.Tick();
        }
        Assert.Equal(0, game.Palette);
        DopplerHatchStageTests.Approach(stage);
        Assert.Equal(crossMarker ? 1 : 0, game.Palette);
        game.Player.Invincible = true;
        for (int i = 0; i < 2200 && !body.Fighting; i++) stage.Tick(Keys.SHOT);
        Assert.True(body.Fighting && !body.Kaiser);
        savedRow = Row(game.BackgroundPalette, 80);
        Assert.Equal(crossMarker, savedRow == ascentRow);
        game.Player.Hurt(body, 32);
        Assert.True(body.Exploding);
        var reveal = new List<int>();
        int heldVisits = 0;
        bool released = false;
        for (int i = 0; i < 2200 && !body.Fighting; i++)
        {
            stage.Tick(Keys.SHOT);
            if (!body.Kaiser || body.Opening.Action != 10) continue;
            if (reveal.Count < 5) reveal.Add(body.BackgroundCameraPosition.X.Floor());
            bool held = body.Opening.Step < 6;
            Assert.Equal((byte?)(held ? 12 : 6), body.ReleasedQueue);
            Assert.Equal(!held, body.Visible);
            if (held) heldVisits++;
            if (!released)
            {
                var links = game.Entities.OfType<DopplerSigmaPart>().Where(p => p.Alive).ToArray();
                Assert.Equal(3, links.Length);
                Assert.All(links, link => Assert.Equal(!held, link.Visible));
                released = !held;
            }
        }
        Assert.Equal(new[] { 240, 224, 208, 204, 204 }, reveal);
        Assert.Equal(428, heldVisits);
        Assert.True(released);
        Assert.True(body.Fighting && body.Kaiser);
        Assert.Equal(new Vector(1792, 2560), game.Camera.LeftTop);
        return body;
    }

    // Read the fifteen nontransparent colors in SNES word order.
    private static string Row(Palette palette, int offset)
    {
        Span<byte> colors = stackalloc byte[30];
        for (int i = 1; i < 16; i++)
        {
            var c = palette.GetColor(offset + i);
            int word = (c.R >> 3) | ((c.G >> 3) << 5) | ((c.B >> 3) << 10);
            BinaryPrimitives.WriteUInt16LittleEndian(colors[(2 * (i - 1))..], (ushort)word);
        }
        return Convert.ToHexString(SHA256.HashData(colors));
    }

    [FinalRoom]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void KaiserUsesTheSavedMapRowAndHidesOnlyTheLastLinkUnderHighBg2(bool slots, bool crossMarker)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var expected = ReadProjection();
        var body = Enter(stage, crossMarker, expected.AscentRow, out string saved);
        var parts = game.Entities.OfType<DopplerSigmaPart>().Where(p => p.Alive).ToDictionary(p => p.Kind);
        var hull = game.Entities.OfType<DopplerSigmaHull>().Where(p => p.Alive).ToArray();
        Assert.Equal(2, hull.Length);
        var row = hull[0].Palette;
        Assert.NotSame(body.Palette, row);
        Assert.Equal(0, row.GetColor(0).A);
        Assert.Equal(saved, Row(row, 0));
        Assert.Equal(expected.AscentRow, Row(body.Palette, 0));

        var actors = new Sprite[] { body, parts[4], parts[0], parts[2] };
        Assert.Equal(new byte?[] { 3, 3, 3, 2 }, actors.Select(o => o.OriginalObjectPriority));
        Assert.All(actors, actor => Assert.Equal((byte?)6, actor.ReleasedQueue));
        Assert.All(hull, page =>
        {
            Assert.Null(page.ReleasedQueue);
            Assert.Same(row, page.Palette);
            Assert.True(parts[2].Priority < page.Priority && page.Priority < parts[0].Priority);
        });
        Assert.True(parts[0].Priority < parts[4].Priority && parts[4].Priority < body.Priority);
        var group = actors.Concat(hull).ToArray();
        Assert.All(group, item => Assert.Equal(body.ObjectPlane, item.ObjectPlane));

        // The original-room control starts combat with $09D6=0 and a
        // stationary player. Keep X alive during the intervening volley.
        game.RNG.UpdateSeed(0);
        game.Player.Invincible = true;
        int t = 0;
        foreach (var sample in expected.Samples)
        {
            while (t < sample.Visit)
            {
                stage.Tick();
                t++;
            }
            Assert.Equal((sample.Visit, sample.Action, sample.Step, sample.Speed),
                (t, body.Battle.Action, body.Battle.Step, body.Battle.VerticalSpeed));
            Assert.Equal(new Vector(sample.X, sample.Y + FixedSingle.FromSubpixels(sample.Fraction)), body.Origin);
            Assert.Equal(new Vector(sample.H, sample.V), body.BackgroundCameraPosition);
            Assert.Equal(sample.Poses, actors.Select(x => (int)x.CurrentAnimation.CurrentFrame));
            CheckPixels(game, group, row, sample);
        }
    }

    // Sample only this group from the actual indexed draws. Preserve call
    // order. A page index uses row 5 and the four object records use OBJ4.
    private static void CheckPixels(BaseEngine game, Sprite[] group, Palette row, Sample sample)
    {
        var calls = Mock.Get(game).Invocations;
        calls.Clear();
        game.DrawWorldActors(group[0].ObjectPlane);
        var art = group.Select(x => x.SpriteSheet.GetFrameSequence(x.CurrentAnimation.FrameSequenceName)
            [x.CurrentAnimation.CurrentFrame].Texture).ToArray();
        var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite) && art.Contains(c.Arguments[0])).ToArray();
        Assert.Equal(group.Length, draws.Length);
        var indices = new byte[256 * 224];
        var bg = new byte[indices.Length];
        var objects = new byte[indices.Length];
        foreach (var call in draws)
        {
            bool page = ReferenceEquals(call.Arguments[1], row);
            var ink = new byte[indices.Length];
            X2IndexedActorPlane.Compose(game, [call], ink);
            for (int i = 0; i < ink.Length; i++)
                if (ink[i] != 0)
                    (page ? bg : objects)[i] = indices[i] = (byte)((page ? 80 : 192) + ink[i]);
        }
        if (sample.Visit == 0)
        {
            (int Map, int Object, int Winner) Pixel(int p) => (bg[p], objects[p], indices[p]);
            Assert.Equal((90, 207, 90), Pixel(96 * 256 + 140));
            Assert.Equal((90, 207, 207), Pixel(93 * 256 + 163));
        }

        int both = 0, covered = 0;
        for (int i = 0; i < indices.Length; i++)
            if (bg[i] != 0 && objects[i] != 0)
            {
                both++;
                if (indices[i] < 128) covered++;
            }
        Assert.Equal((sample.Visit, sample.Shared, sample.Hidden, sample.Indices),
            (sample.Visit, both, covered, Convert.ToHexString(SHA256.HashData(indices))));
    }
}
