using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1CapsuleRiseOrderTests
{
    private sealed record Capture(int Stage, bool Full, int[] Hidden, string Indices);

    private static Capture Read(int level, bool full, [CallerFilePath] string file = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(file)!, "..", "docs", "parity", "cloud-reviews",
            "b438-capsule-rise.json");
        var rows = JsonSerializer.Deserialize<Capture[]>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        return Assert.Single(rows!, row => row.Stage == level && row.Full == full);
    }

    private static bool ImageCall(IInvocation call) =>
        call.Method.Name is nameof(BaseEngine.RenderSprite) or nameof(BaseEngine.TryRenderRegion);

    private sealed class Foreground(int id, List<int> passes) : Scene(id)
    {
        protected override void TesselateImpl() { }
        protected override void RefreshLayersImpl(int startRow, int startCol, int endRow, int endCol) { }
        protected internal override void RenderLayer(int layer, ITexture tilemap, Palette palette, FadingControl fade, Box box)
        {
            if (layer == 0 && ReferenceEquals(tilemap, Engine.ForegroundTilemap))
                passes.Add(Mock.Get(Engine).Invocations.Count(ImageCall));
        }
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(2, false)]
    [InlineData(5, true)]
    [InlineData(5, false)]
    [InlineData(5, true, true)]
    [InlineData(4, true)]
    [InlineData(8, true)]
    public void FirstOpaqueObjectWinsBeforeTheLowTerrainPass(int level, bool slots, bool full = false)
    {
        var expected = Read(level, full);
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var renderer = Mock.Get(game);
        var passes = new List<int>();
        renderer.Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns((int id) => new Foreground(id, passes));
        renderer.Setup(t => t.TryRenderRegion(It.IsAny<ITexture>(), It.IsAny<Palette>(),
            It.IsAny<FadingControl>(), It.IsAny<Box>(), It.IsAny<Vector>(), It.IsAny<Matrix>())).Returns(true);
        stage.LoadX1(level, 0);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var body = Assert.Single(game.Entities.OfType<ArmorCapsule>());
        for (int i = 0; i < 400 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var origin = body.PixelOrigin;
        var offset = level switch { 2 => new Vector(216, 240), 5 => new Vector(218, 215), _ => new Vector(128, 128) };
        game.Player.NoClip = game.Player.Invincible = game.Player.InputLocked = true;
        game.Player.Velocity = Vector.NULL_VECTOR;
        game.Player.Origin = origin - (64, 88);
        game.Camera.NoConstraints = true;
        game.Camera.FocusOn = null;
        int boundary = (origin.X.Floor() & ~31) - 256;
        game.Camera.SetOrigin(new Vector(boundary + 127, origin.Y - 46), false);
        stage.Tick();
        Assert.False(body.Alive || body.Spawning);
        var pool = slots ? SnesObjectPoolController.GetOrCreate(game, 0x1928, 32, 31).Pool : null;
        int held = 0;
        if (full)
            while (pool!.TryAllocate(5000 + held, out _)) held++;
        // The cave's ordinary proximity admission is gated by RT-55J.
        // Supply its room release here and leave the authored placement intact.
        if (level == 2) body.Spawn();
        else game.Camera.SetOrigin(new Vector(boundary + 128, origin.Y - 46), false);
        stage.Tick();
        game.Camera.MoveToLeftTop(origin - offset, new Vector(32767, 32767));
        if (body.Spawning) stage.Tick();
        Assert.True(body.Alive && !body.Visible);
        if (full)
        {
            Assert.True(held > 0);
            for (int i = 0; i < held; i++) pool!.Release(5000 + i, Vector.NULL_VECTOR);
        }

        int claimed = -1;
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        digest.AppendData(new byte[256 * 224]);
        var frames = body.SpriteSheet.GetFrameSequence("Original");
        for (int t = 1; t < expected.Hidden.Length; t++)
        {
            passes.Clear();
            stage.TickAndRender(Keys.NONE);
            Assert.Equal(origin - offset, game.Camera.LeftTop);
            int rise = level is 2 or 5 ? System.Math.Min(t, 48) * 2 : 0;
            Assert.Equal(origin - (0, rise), body.PixelOrigin);
            Assert.Equal((byte?)2, body.ReleasedQueue);
            bool masked = level is 2 or 5 && !full && t <= 48;
            var images = renderer.Invocations.Where(ImageCall).ToArray();
            int low = Array.FindIndex(images, c => ReferenceEquals(c.Arguments[0], frames[13].Texture));
            int high = Array.FindIndex(images, c => ReferenceEquals(c.Arguments[0], frames[body.CurrentAnimation.CurrentFrame].Texture));
            Assert.Equal((t, masked), (t, low >= 0));
            Assert.True(high >= 0);
            Assert.Contains(passes, index => low < index && index <= high);
            var plane = new byte[256 * 224];
            if (masked)
            {
                var effect = Assert.Single(game.Entities.OfType<Sprite>(), s => s.Alive && s.Visible &&
                    s.SpriteSheet == body.SpriteSheet && s.CurrentAnimation.CurrentFrame == 13);
                Assert.Equal(origin, effect.PixelOrigin);
                Assert.Equal((byte?)0, effect.ReleasedQueue);
                Assert.Equal((byte?)0, effect.OriginalObjectPriority);
                Assert.Equal((byte?)4, effect.OriginalObjectPalette);
                Assert.Equal(-2, effect.ObjectPlane);
                Assert.True(effect.Priority > body.Priority);
                var slot = Assert.IsAssignableFrom<IX1SmallPoolEffect>(effect).NativeSlot;
                if (slots)
                {
                    if (t == 1) claimed = slot;
                    Assert.Equal(claimed, slot);
                    Assert.False(pool!.IsVacant(slot));
                }
                else Assert.Equal(-1, slot);
                Draw(game, images[low], plane, 0);
            }
            var art = Assert.IsType<Texture>(frames[body.CurrentAnimation.CurrentFrame].Texture);
            int hidden = CountHidden(plane, art, body.PixelOrigin - game.Camera.LeftTop);
            Assert.Equal((t, expected.Hidden[t]), (t, hidden));
            foreach (var call in images.Where(c => ReferenceEquals(c.Arguments[0], art)))
                Draw(game, call, plane, 16);
            digest.AppendData(plane);
        }
        Assert.Equal(expected.Indices, Convert.ToHexString(digest.GetHashAndReset()));
        if (claimed >= 0)
        {
            Assert.True(pool!.TryAllocateAt(9000, claimed, out _));
            Assert.Equal(0x1D10, pool.ReadRetainedWord(9000, 10));
            Assert.Equal(0x0008, pool.ReadRetainedWord(9000, 17));
            Assert.Equal(255, pool.ReadRetainedByte(9000, 19));
            Assert.Equal(0xB720, pool.ReadRetainedWord(9000, 20));
            Assert.Equal(0x8D26, pool.ReadRetainedWord(9000, 22));
            pool.Release(9000, Vector.NULL_VECTOR);
        }
    }

    private static int CountHidden(byte[] plane, Texture image, Vector origin)
    {
        int count = 0;
        for (int v = 0; v < image.Height; v++)
        for (int u = 0; u < image.Width; u++)
        {
            int x = origin.X.Floor() - 24 + u;
            int y = origin.Y.Floor() - 50 + v;
            if ((uint)x < 256 && (uint)y < 224 && plane[y * 256 + x] != 0 &&
                image.Bytes[v * image.Pitch + u] != 0) count++;
        }
        return count;
    }

    private static void Draw(BaseEngine game, IInvocation call, byte[] plane, int tag)
    {
        var texture = Assert.IsType<Texture>(call.Arguments[0]);
        Assert.Equal(Format.L8, texture.Format);
        bool region = call.Method.Name == nameof(BaseEngine.TryRenderRegion);
        var box = Assert.IsType<Box>(call.Arguments[3]);
        var pos = (region ? Assert.IsType<Vector>(call.Arguments[4]) : box.LeftTop) - game.Camera.LeftTop;
        var transform = Assert.IsType<Matrix>(call.Arguments[region ? 5 : 4]);
        Assert.Equal(1f, transform.M11);
        Assert.Equal(1f, transform.M22);
        int left = region ? box.Left.Floor() : 0;
        int top = region ? box.Top.Floor() : 0;
        for (int v = 0; v < box.Height.Floor(); v++)
        for (int u = 0; u < box.Width.Floor(); u++)
        {
            int x = pos.X.Floor() + u, y = pos.Y.Floor() + v;
            if ((uint)x >= 256 || (uint)y >= 224) continue;
            byte index = texture.Bytes[(v + top) * texture.Pitch + u + left];
            if (index == 0) continue;
            Assert.True(plane[y * 256 + x] == 0, $"Duplicate draw at ({x}, {y})");
            plane[y * 256 + x] = (byte)(tag + index);
        }
    }
}
