using System.Buffers.Binary;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    [Fact]
    public void HighPageUsesTheLastOpaqueObjectBeforeApplyingPriorityAndReusesTheMask()
    {
        var game = new Mock<BaseEngine> { CallBase = true };
        using var page = new LevelReaderTests.MemoryTexture(4, 2, Format.L8);
        using var mask = new LevelReaderTests.MemoryTexture(4, 2, Format.L8);
        using var low = new LevelReaderTests.MemoryTexture(2, 2, Format.L8);
        using var high = new LevelReaderTests.MemoryTexture(2, 2, Format.A8R8G8B8);
        byte[] tile = [1, 2, 3, 0];
        tile.CopyTo(page.Bytes, 0);
        tile.CopyTo(page.Bytes, page.Pitch);
        low.Bytes[0] = low.Bytes[1] = low.Bytes[low.Pitch + 1] = 1;
        high.Bytes[3] = high.Bytes[high.Pitch + 3] = 255;
        var cover = new BaseEngine.X3HighPage(page, mask);
        var mirror = Matrix.Identity;
        mirror.M11 = -1;
        mirror.M41 = 2;

        void Begin()
        {
            game.Invocations.Clear();
            cover.Begin((1792, 2560));
            cover.Observe(page, null!, null!, (1790, 2570), Matrix.Identity, 1, 1);
            cover.Observe(page, null!, null!, (2046, 2570), Matrix.Identity, 1, 1);
        }

        void Draw(bool front, bool left)
        {
            cover.Front = front;
            cover.Observe(front ? high : low, null!, null!, (left ? 1792 : 2046, 2570), left ? mirror : Matrix.Identity, 1, 1);
        }

        Begin();
        Draw(true, false);
        Draw(false, false);
        Draw(false, true);
        cover.Draw(game.Object);
        Assert.Equal(new byte[] { 1, 2, 3, 0 }, mask.Bytes[..4]);
        Assert.Equal(new byte[] { 0, 2, 3, 0 }, mask.Bytes[mask.Pitch..(mask.Pitch + 4)]);
        Assert.Equal(2, game.Invocations.Count(i => i.Method.Name == nameof(BaseEngine.RenderSprite)));
        Assert.Equal(1, mask.LockCount);

        Begin();
        Draw(false, false);
        Draw(true, false);
        Draw(false, true);
        cover.Draw(game.Object);
        Assert.Equal(new byte[] { 0, 2, 3, 0 }, mask.Bytes[..4]);
        Assert.Equal(new byte[] { 0, 2, 3, 0 }, mask.Bytes[mask.Pitch..(mask.Pitch + 4)]);
        Assert.Equal(2, mask.LockCount);

        Begin();
        Draw(true, true);
        cover.Observe(low, null!, null!, (1872, 2570), Matrix.Identity, 1, 1);
        cover.Draw(game.Object);
        Assert.DoesNotContain(game.Invocations, i => i.Method.Name == nameof(BaseEngine.RenderSprite));
        Assert.Equal(2, mask.LockCount);
        Assert.Equal((1, 1, 1), (page.LockCount, low.LockCount, high.LockCount));
    }

    private sealed record LiftReference(LiftWindow[] Windows);
    private sealed record LiftWindow(int First, int Last, string Coverage, string Colors,
        string Background, string Foreground, string Under, string Over);

    // The selected objects are already composed in draw order. Take the
    // actual BG2 cover submissions and the layer-one cells of the uploaded
    // terrain atlas. Keep every high index as well as its displayed color.
    private sealed class LiftPageScan : IDisposable
    {
        private readonly IncrementalHash background = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        private readonly IncrementalHash foreground = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        private readonly IncrementalHash under = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        private readonly IncrementalHash over = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

        private readonly List<(Scene Scene, int Left, int Top, Palette Row, int Calls)> pages = [];

        internal LiftPageScan(BaseEngine game)
        {
            Mock.Get(game).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
                .Returns((int id) => new HighTiles(id, this));
        }

        private sealed class HighTiles(int id, LiftPageScan owner) : Scene(id)
        {
            protected override void TesselateImpl() { }
            protected override void RefreshLayersImpl(int startRow, int startCol, int endRow, int endCol) { }

            protected internal override void RenderLayer(int layer, ITexture tilemap, Palette palette,
                FadingControl fade, Box box)
            {
                if (layer != 1 || !ReferenceEquals(tilemap, Engine.ForegroundTilemap)) return;
                var pos = Engine.WorldBoxToScreen(box, false);
                int calls = Mock.Get(Engine).Invocations.Count(i => i.Method.Name == nameof(BaseEngine.RenderSprite));
                owner.pages.Add((this, (int)pos.Left, (int)pos.Top, palette, calls));
            }
        }

        internal void Begin() => pages.Clear();

        private static void ColorAt(byte[] ink, int p, Palette palette, byte index)
        {
            var c = palette.GetColor(index);
            int bgr = (c.R >> 3) | (c.G >> 3) << 5 | (c.B >> 3) << 10;
            BinaryPrimitives.WriteUInt16LittleEndian(ink.AsSpan(2*p), (ushort)(0x8000 | bgr));
        }

        internal void Append(BaseEngine game, IInvocation[] draws, IInvocation lastSelected, byte[] priority, byte[] ink)
        {
            var view = game.WorldCameraLeftTop;
            var page = game.GetSpriteSheetByName("X3.DopplerKaiser.BG2").GetFrameSequence("Original")[0].Texture;
            var native = draws.First(draw => ReferenceEquals(draw.Arguments[0], page));
            var row = Assert.IsAssignableFrom<Palette>(native.Arguments[1]);
            var bg = new byte[priority.Length];
            Assert.NotEmpty(pages);
            int boundary = pages.Min(page => page.Calls);
            Assert.True(Array.IndexOf(draws, lastSelected) < boundary);
            foreach (var draw in draws)
            {
                if (ReferenceEquals(draw.Arguments[0], page) || !ReferenceEquals(draw.Arguments[1], row)) continue;
                Assert.InRange(Array.IndexOf(draws, draw), Array.IndexOf(draws, lastSelected) + 1, boundary - 1);
                var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(draw.Arguments[0]);
                Assert.Equal(native.Arguments[4], draw.Arguments[4]);
                Assert.Equal((96, 112, Format.L8), (texture.Width, texture.Height, texture.Format));
                var box = Assert.IsType<Box>(draw.Arguments[3]);
                int left = (box.Left - view.X).Floor(), top = (box.Top - view.Y).Floor();
                for (int v = 0; v < texture.Height; v++)
                for (int u = 0; u < texture.Width; u++)
                {
                    int x = left + u, y = top + v;
                    if ((uint)x >= 256 || (uint)y >= 224) continue;
                    int p = 256*y+x;
                    byte index = texture.Bytes[v * texture.Pitch + u];
                    if (priority[p] == 0 || index == 0) continue;
                    Assert.Equal(2, priority[p]);
                    bg[p] = (byte)(80 + index);
                    ColorAt(ink, p, row, index);
                }
            }
            background.AppendData(bg);
            under.AppendData(ink);

            var fg = new byte[priority.Length];
            var terrain = Assert.IsType<LevelReaderTests.MemoryTexture>(game.ForegroundTilemap);
            foreach (var layer in pages)
            for (int p = 0; p < priority.Length; p++)
            {
                if (priority[p] != 2) continue;
                int x = p % 256 - layer.Left, y = p / 256 - layer.Top;
                if ((uint)x >= 256 || (uint)y >= 256) continue;
                var cell = layer.Scene.GetMapFrom((x, y));
                if (cell == null || !cell[(y & 15) / 8, (x & 15) / 8].UpLayer) continue;
                int line = (cell.ID / 32 * 16 + (y & 15)) * terrain.Pitch;
                byte index = terrain.Bytes[line + cell.ID % 32 * 16 + (x & 15)];
                if ((index & 15) == 0) continue;
                fg[p] = index;
                ColorAt(ink, p, layer.Row, index);
            }
            foreground.AppendData(fg);
            over.AppendData(ink);
        }

        internal void Compare(LiftWindow window, bool exactColors)
        {
            Assert.Equal(window.Foreground, Convert.ToHexString(foreground.GetHashAndReset()));
            Assert.Equal(window.Background, Convert.ToHexString(background.GetHashAndReset()));
            string bg = Convert.ToHexString(under.GetHashAndReset());
            string fg = Convert.ToHexString(over.GetHashAndReset());
            if (!exactColors) return;
            Assert.Equal(window.Under, bg);
            Assert.Equal(window.Over, fg);
        }

        public void Dispose()
        {
            background.Dispose();
            foreground.Dispose();
            under.Dispose();
            over.Dispose();
        }
    }
}
