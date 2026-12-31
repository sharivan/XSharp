using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2AgileFlyerOrderTests
{
    private sealed record Sample(int Frame, int[] Scroll, int[] Order, int Shared, int Covered, string Winners, string Cover);
    private static Sample[] Read(int seed, [CallerFilePath] string file = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(file)!, "..", "docs", "parity", "cloud-reviews", "b418-agile-order.json");
        return JsonSerializer.Deserialize<Dictionary<int, Sample[]>>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })![seed];
    }

    private static AgileFlyer Enter(PackagedStage stage, int seed)
    {
        stage.LoadX2(11, 2);
        var game = stage.Game;
        var boss = Assert.Single(game.Entities.OfType<AgileFlyer>());
        for (int i = 0; i < 860 && boss.Control.Phase != AgileFlyerPhase.Active; i++) stage.Tick(Keys.RIGHT);
        Assert.Equal(AgileFlyerPhase.Active, boss.Control.Phase);
        Assert.Equal(new Vector(3072, 3072), game.Camera.LeftTop);
        game.RNG.UpdateSeed((ushort)seed);
        return boss;
    }

    [Fact]
    public void SplitVisitsTheLaterSlotNowAndReusedLowerSlotNextTime()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        Enter(stage, 131);
        var shots = () => stage.Game.Entities.OfType<AgileFlyerShot>().Where(s => (s.Alive || s.Spawning) && !s.MarkedToRemove)
            .OrderBy(s => s.NativeSlot).Select(s => ((int)s.NativeSlot, s.Variant, s.Age, s.Alive && s.Visible)).ToArray();
        for (int f = 0; f <= 80; f++) stage.Tick();
        Assert.Equal([(0x1318, 0, 5, true), (0x1358, 0, 1, false), (0x1398, 2, 1, false), (0x13D8, 4, 1, false)], shots());
        stage.Tick();
        Assert.Equal([(0x1358, 0, 2, true), (0x1398, 2, 2, true), (0x13D8, 4, 2, true)], shots());
        for (int f = 82; f <= 84; f++) stage.Tick();
        Assert.True(Assert.Single(stage.Game.Entities.OfType<AgileFlyerShot>(), s => s.NativeSlot == 0x1318).Spawning);
        Assert.Equal([(0x1318, 2, 0, false), (0x1358, 0, 5, true), (0x1398, 2, 5, true),
            (0x13D8, 4, 5, true), (0x1418, 4, 1, false)], shots());
        stage.Tick();
        Assert.Equal([(0x1318, 2, 1, false), (0x1398, 2, 6, true), (0x13D8, 4, 6, true), (0x1418, 4, 2, true)], shots());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheSatelliteLeavesTheVolleyBehindAndRisesAboveBothMapsOnTheShock(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        var boss = Enter(stage, 91);
        for (int f = 0; f <= 115; f++)
        {
            stage.Tick();
            if (f < 87) continue;
            var satellite = Assert.IsType<AgileFlyerSatellite>(boss.Satellite);
            var shots = stage.Game.Entities.OfType<AgileFlyerShot>().Where(s => s.Alive && s.Visible).ToArray();
            Assert.Equal(5, shots.Length);
            Assert.Equal((byte?)2, satellite.ReleasedQueue);
            Assert.Equal((byte?)4, satellite.OriginalObjectPalette);
            Assert.Equal((byte?)(f < 113 ? 2 : 3), satellite.OriginalObjectPriority);
            Assert.Equal(f < 113 ? 0 : 1, satellite.ObjectPlane);
            Assert.All(shots, shot =>
            {
                Assert.Equal(6, shot.Variant);
                Assert.Equal((byte?)4, shot.ReleasedQueue);
                Assert.Equal((byte?)4, shot.OriginalObjectPalette);
                Assert.Equal((byte?)2, shot.OriginalObjectPriority);
                Assert.Equal(0, shot.ObjectPlane);
                Assert.True(satellite.Layer > shot.Layer || satellite.Priority > shot.Priority);
            });
        }
    }

    private sealed record TilePass(Scene Page, int Left, int Top, int Calls);
    private sealed class Recorder(int id, List<TilePass> passes) : Scene(id)
    {
        protected override void TesselateImpl() { }
        protected override void RefreshLayersImpl(int startRow, int startCol, int endRow, int endCol) { }
        protected internal override void RenderLayer(int layer, ITexture tilemap, Palette palette, FadingControl fade, Box box)
        {
            if (layer != 1 || !ReferenceEquals(tilemap, Engine.BackgroundTilemap)) return;
            var pos = Engine.WorldBoxToScreen(box, false);
            int count = Mock.Get(Engine).Invocations.Count(i => i.Method.Name == nameof(BaseEngine.RenderSprite));
            passes.Add(new TilePass(this, (int)pos.Left, (int)pos.Top, count));
        }
    }

    private static byte Key(Sprite s) => s switch
    {
        AgileFlyerArm arm => arm.Mirrored ? (byte)2 : (byte)1,
        AgileFlyerShot shot => (byte)(3 + shot.Variant + (shot.Direction == Direction.RIGHT ? 1 : 0)),
        _ => throw new ArgumentOutOfRangeException(nameof(s))
    };

    [Theory]
    [InlineData(284, true)]
    [InlineData(8, true)]
    [InlineData(131, true)]
    [InlineData(155, true)]
    [InlineData(139, true)]
    [InlineData(16, true)]
    [InlineData(131, false)]
    [InlineData(155, false)]
    public void HighHullMasksTheArmsAfterTheFirstOpaqueObjectWins(int seed, bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var passes = new List<TilePass>();
        Mock.Get(game).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns((int id) => new Recorder(id, passes));
        var boss = Enter(stage, seed);
        int frame = -1;
        foreach (var sample in Read(seed))
        {
            while (++frame < sample.Frame) stage.Tick();
            passes.Clear();
            stage.TickAndRender(Keys.NONE);
            Assert.Equal(new Vector(sample.Scroll[0], sample.Scroll[1]), boss.BackgroundCameraPosition);
            Verify(game, passes, sample);
        }
    }

    private static void Verify(BaseEngine game, List<TilePass> passes, Sample sample)
    {
        // Undo only the shared view translation. The original assembly and
        // the BG2 owner are measured in the same unshaken camera space.
        var actors = game.Entities.OfType<Sprite>().Where(s => s is AgileFlyerArm or AgileFlyerShot &&
            s.Visible && s.Alive && !s.MarkedToRemove).ToArray();
        var draws = Mock.Get(game).Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        var order = new List<int>();
        byte[] winners = new byte[256 * 224], over = new byte[winners.Length], hits = new byte[winners.Length];
        int boundary = -1;
        for (int call = 0; call < draws.Length; call++)
        {
            var args = draws[call].Arguments;
            var actor = actors.SingleOrDefault(a =>
            {
                var frame = a.SpriteSheet.GetFrameSequence(a.CurrentAnimation.FrameSequenceName)[a.CurrentAnimation.CurrentFrame];
                return ReferenceEquals(frame.Texture, args[0]) && args[3] is Box b &&
                    b.LeftTop == (a.PixelOrigin + frame.BoundingBox).LeftTop;
            });
            if (actor == null) continue;
            byte key = Key(actor);
            order.Insert(0, key);
            boundary = call;
            var image = Assert.IsType<Texture>(args[0]);
            var box = Assert.IsType<Box>(args[3]);
            var m = Assert.IsType<Matrix>(args[4]);
            Assert.Equal(Format.A8R8G8B8, image.Format);
            Assert.Equal(m.M22, System.Math.Abs(m.M11));
            int left = (box.Left - game.Camera.Left).Floor(), top = (box.Top - game.Camera.Top).Floor();
            int pivot = (int)(m.M41 / m.M22) + 2 * game.WorldShakeOffset.X.Floor();
            for (int v = 0; v < image.Height; v++)
            for (int u = 0; u < image.Width; u++)
            {
                int x = m.M11 < 0 ? pivot - (left + u) - 1 : left + u;
                int y = top + v;
                if ((uint)x >= 256 || (uint)y >= 224 || image.Bytes[v*image.Pitch + 4*u+3] == 0) continue;
                winners[256*y+x] = key;
                hits[256*y+x]++;
            }
        }
        var tiles = Assert.IsType<Texture>(game.BackgroundTilemap);
        foreach (var tile in passes.Where(t => t.Calls > boundary))
        for (int p = 0; p < winners.Length; p++)
        {
            if (winners[p] == 0) continue;
            int x = p%256 - tile.Left - game.WorldShakeOffset.X.Floor();
            int y = p/256 - tile.Top - game.WorldShakeOffset.Y.Floor();
            if ((uint)x >= 256 || (uint)y >= 256) continue;
            var cell = tile.Page.GetMapFrom((x, y));
            if (cell == null || !cell[(y & 15)/8, (x & 15)/8].UpLayer) continue;
            int line = (cell.ID/32*16 + (y & 15)) * tiles.Pitch;
            byte index = tiles.Bytes[line + cell.ID%32*16 + (x & 15)];
            if ((index & 15) != 0) over[p] = index;
        }
        Assert.Equal((sample.Frame, sample.Covered), (sample.Frame, over.Count(c => c != 0)));
        Assert.Equal(sample.Cover, Convert.ToHexString(SHA256.HashData(over)));
        Assert.Equal(sample.Shared, hits.Count(n => n > 1));
        Assert.Equal(sample.Winners, Convert.ToHexString(SHA256.HashData(winners)));
        Assert.Equal(sample.Order, order);
        foreach (var actor in actors)
        {
            Assert.Equal((byte?)2, actor.OriginalObjectPriority);
            Assert.Equal((byte?)(actor is AgileFlyerArm ? 6 : 5), actor.OriginalObjectPalette);
            Assert.Equal((byte?)(actor is AgileFlyerArm ? 4 : actor is AgileFlyerShot { Variant: 0 } ? 0 : 2), actor.ReleasedQueue);
            Assert.True(actor is AgileFlyerArm ? actor.Priority < game.Player.Priority : actor.Priority > game.Player.Priority);
        }
    }
}
