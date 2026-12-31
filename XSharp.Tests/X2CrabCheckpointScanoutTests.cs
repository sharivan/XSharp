using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;
using Rectangle = System.Drawing.Rectangle;
using Surface = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CrabCheckpointScanoutTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CheckpointDrawsMatchThePreparedArrivalFromBlackThroughFirstBreath(bool limited)
    {
        // B220. Native RGB24 readback, 256 x 224. Reference video starts on
        // display 62, one display after the corresponding WRAM observation.
        // Each digest covers the concatenated binary frame hashes in [start, end).
        (int End, string Digest)[] segments =
        [
            (107, "dedd027c25e1480cd4f3663d703a02a491f0f0eaca157f22b2de85ed60eba09b"),
            (108, "b483bc3106cba5bdf3a73e6f9c7c8a282264ae8cacde055ea66dfe065fb678b7"),
            (272, "4191b3b8457c6018d708b638f44f99356c15b170c8bdecf41726ad25e6d2218f"),
            (274, "1f51b9b5366200c559043d347d03ae8a2f61b19d5892e5089d3c2c041b493284"),
            (295, "245ced86d4e079165713f21ad72c7d9ebe7187ae666d18501436d4e40a77765e"),
            (296, "c14346a2e74a2c06ea15e9b5e164f34c2c58d28d3c968b817497fe0c6303a608"),
            (323, "9ca001b6bd756bb391b1d7f05d5618b00457f33a5662b0468fb1d748117e1a70"),
            (337, "a1ccf51e494d4722d484d016573dadfe60b881baed97d50dbc9ec88766b9df4c"),
            (359, "557b0e842f1cd51386c3844d6244221329433750e82812b98cc431bb6d0d0f76"),
        ];
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = new Raster(game);
        Mock.Get(game).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns((int id) => new Page(id, raster));
        stage.LoadX2(3, 1);
        game.StageSize = (Width, Height);
        game.DrawScale = 1;
        game.HealthCapacity = 18;
        game.RNG.UpdateSeed(45320);
        using var pass = new SnesPassCapture(game, Width, Height, logicalTarget: true);
        raster.Connect(pass);

        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int visit = 0;
        foreach (var (end, expected) in segments)
        {
            for (; visit < end; visit++)
            {
                raster.Start();
                stage.TickAndRender(Keys.NONE);
                digest.AppendData(SHA256.HashData(raster.Scanout()));
            }
            Assert.Equal(expected, Convert.ToHexStringLower(digest.GetHashAndReset()));
        }
    }

    private const int Width = 256, Height = 224;

    // A memory backend for the indexed pages and nearest-neighbour sprite
    // calls in this room. The engine still chooses every plane, target,
    // palette and call order, and performs the SNES composition itself.
    private sealed class Raster(BaseEngine game)
    {
        private readonly Dictionary<IRenderTarget, int[]> targets = [];
        private readonly Dictionary<Palette, int[]> colors = [];
        private readonly int[] visible = new int[Width * Height];
        private readonly byte[] rgb = new byte[3 * Width * Height];
        private int[] stage, target;
        private int brightness;

        public void Connect(SnesPassCapture pass)
        {
            stage = target = Target(pass.StageTarget);
            pass.Read = (texture, data) => Target(texture.RenderTarget).CopyTo(data, 0);
            pass.Upload = texture =>
            {
                var surface = (Surface)texture;
                for (int y = 0; y < Height; y++)
                    Buffer.BlockCopy(surface.Bytes, y * surface.Pitch, target, y * Width * 4, Width * 4);
            };
            var mock = Mock.Get(game);
            var backend = mock.Protected();
            backend.Setup("Clear", ItExpr.IsAny<Color>())
                .Callback<Color>(color => Array.Fill(target, color.ToBgra()));
            backend.Setup("SetRenderTarget", 0, ItExpr.IsAny<IRenderTarget>())
                .Callback<int, IRenderTarget>((_, t) => target = Target(t));
            backend.Setup("DrawWaterRegion", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<Rectangle>(),
                ItExpr.IsAny<SnesWaterColor?>()).Callback<ITexture, Rectangle, SnesWaterColor?>(Water);
            backend.Setup<bool>("TryDrawTextureWithSnesBrightness", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<int>())
                .Returns((ITexture _, int level) => { brightness = level; return true; });
            mock.Setup(g => g.FillRectangle(It.IsAny<XSharp.Math.Geometry.RectangleF>(), It.IsAny<Color>(),
                    It.IsAny<FadingControl>()))
                .Callback<XSharp.Math.Geometry.RectangleF, Color, FadingControl>((rect, color, fade) =>
                {
                    // The spawn blackout is drawn to the back buffer after
                    // the stage blit. It covers even the composed water pass.
                    if (color == Color.Black && rect.Width >= Width && rect.Height >= Height)
                    {
                        brightness = 0;
                        return;
                    }
                    int value = FadingControl.Apply(color, fade).ToBgra();
                    for (int y = (int)rect.Top; y < (int)rect.Bottom; y++)
                        for (int x = (int)rect.Left; x < (int)rect.Right; x++)
                            Pixel(x, y, value);
                });
            mock.Setup(g => g.RenderSprite(It.IsAny<ITexture>(), It.IsAny<Palette>(), It.IsAny<FadingControl>(),
                    It.IsAny<Box>(), It.IsAny<Matrix>(), It.IsAny<int>(), It.IsAny<int>()))
                .Callback<ITexture, Palette, FadingControl, Box, Matrix, int, int>(Sprite);
        }

        public void Start()
        {
            Mock.Get(game).Invocations.Clear();
            colors.Clear();
            brightness = 15;
        }

        public byte[] Scanout()
        {
            stage.CopyTo(visible, 0);
            SnesMasterBrightness.Apply(MemoryMarshal.Cast<int, uint>(visible), brightness);
            for (int i = 0; i < visible.Length; i++)
            {
                rgb[3 * i] = (byte)(visible[i] >> 16);
                rgb[3 * i + 1] = (byte)(visible[i] >> 8);
                rgb[3 * i + 2] = (byte)visible[i];
            }
            return rgb;
        }

        private int[] Target(IRenderTarget surface)
        {
            if (surface == null) return new int[Width * Height];
            if (!targets.TryGetValue(surface, out var pixels))
                targets[surface] = pixels = new int[Width * Height];
            return pixels;
        }

        private void Water(ITexture texture, Rectangle bounds, SnesWaterColor? transform)
        {
            var source = Target(texture.RenderTarget);
            for (int y = bounds.Top; y < bounds.Bottom; y++)
                for (int x = bounds.Left; x < bounds.Right; x++)
                {
                    int index = y * Width + x;
                    target[index] = transform is { } tint
                        ? tint.Apply(Color.FromBgra(source[index])).ToBgra()
                        : source[index];
                }
        }

        public int[] Colors(Palette palette, FadingControl fade)
        {
            if (!colors.TryGetValue(palette, out var table))
            {
                colors[palette] = table = new int[256];
                for (int i = 0; i < System.Math.Min(256, palette.Count); i++)
                    table[i] = FadingControl.Apply(palette.GetColor(i), fade).ToBgra();
            }
            return table;
        }

        public void Pixel(int x, int y, int color)
        {
            if ((uint)x < Width && (uint)y < Height && (color >> 24) != 0)
                target[y * Width + x] = color;
        }

        private void Sprite(ITexture texture, Palette palette, FadingControl fade, Box box,
            Matrix transform, int columns, int rows)
        {
            var sheet = (Surface)texture;
            var table = sheet.Format == Format.L8 ? Colors(palette, fade) : null;
            var pos = game.WorldBoxToScreen(box, false);
            for (int y = 0; y < sheet.Height * rows; y++)
                for (int x = 0; x < sheet.Width * columns; x++)
                {
                    int row = (y % sheet.Height) * sheet.Pitch;
                    int column = x % sheet.Width;
                    int color = table == null
                        ? BitConverter.ToInt32(sheet.Bytes, row + column * 4)
                        : table[sheet.Bytes[row + column]];
                    if ((color >> 24) == 0) continue;
                    float a = pos.Left + x + 0.5f, b = pos.Top + y + 0.5f;
                    Pixel((int)MathF.Floor(a * transform.M11 + b * transform.M21 + transform.M41),
                        (int)MathF.Floor(a * transform.M12 + b * transform.M22 + transform.M42), color);
                }
        }
    }

    private sealed class Page(int id, Raster raster) : Scene(id)
    {
        protected override void TesselateImpl() { }
        protected override void RefreshLayersImpl(int startRow, int startCol, int endRow, int endCol) { }

        protected internal override void RenderLayer(int layer, ITexture tilemap, Palette palette,
            FadingControl fade, Box box)
        {
            var sheet = (Surface)tilemap;
            var colors = raster.Colors(palette, fade);
            var pos = Engine.WorldBoxToScreen(box, false);
            for (int row = 0; row < 32; row++)
                for (int col = 0; col < 32; col++)
                {
                    int x = (int)pos.Left + col * 8, y = (int)pos.Top + row * 8;
                    if (x >= Width || x <= -8 || y >= Height || y <= -8) continue;
                    var map = blocks[row >> 2, col >> 2]?[(row >> 1) & 1, (col >> 1) & 1];
                    var tile = map?[row & 1, col & 1];
                    if (tile == null || tile.UpLayer != (layer == 1)) continue;
                    int u = map.ID % 32 * 16 + (col & 1) * 8;
                    int v = map.ID / 32 * 16 + (row & 1) * 8;
                    for (int j = 0; j < 8; j++)
                        for (int i = 0; i < 8; i++)
                            raster.Pixel(x + i, y + j, colors[sheet.Bytes[(v + j) * sheet.Pitch + u + i]]);
                }
        }
    }
}
