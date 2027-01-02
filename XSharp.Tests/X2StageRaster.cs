using System.Reflection;
using System.Runtime.InteropServices;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;
using Rectangle = System.Drawing.Rectangle;
using Surface = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

// Memory backend for the engine's indexed maps, sprite calls and SNES
// passes. The stage supplies all layer, target and palette choices.
internal sealed class X2StageRaster(BaseEngine game)
{
    private const int Width = 256, Height = 224;

    internal static X2StageRaster Attach(BaseEngine game)
    {
        var raster = new X2StageRaster(game);
        Mock.Get(game).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns((int id) => new Page(id, raster));
        return raster;
    }

    private readonly Dictionary<IRenderTarget, int[]> targets = [];
    private readonly Dictionary<Palette, int[]> colors = [];
    private readonly int[] visible = new int[Width * Height];
    private readonly byte[] rgb = new byte[3 * Width * Height];
    private int[] stage, target;
    private int? brightness;
    private FadingControl? outputFade;

    public void Connect(SnesPassCapture pass)
    {
        stage = target = Target(pass.StageTarget);
        pass.Read = (texture, data) => Target(texture.RenderTarget).CopyTo(data, 0);
        pass.Upload = texture =>
        {
            var surface = (Surface)texture;
            // Each uploaded plane uses source alpha. Transparent pixels
            // in later OBJ passes leave the previously drawn maps intact.
            for (int y = 0; y < Height; y++)
            {
                var row = MemoryMarshal.Cast<byte, int>(surface.Bytes.AsSpan(y * surface.Pitch, Width * 4));
                for (int x = 0; x < row.Length; x++)
                {
                    int alpha = row[x] >> 24;
                    if (alpha == -1) target[y * Width + x] = row[x];
                    else if (alpha != 0) throw new NotSupportedException("Expected binary alpha in an indexed pass.");
                }
            }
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
            .Returns((ITexture texture, int level) =>
            {
                // The admitted X2 stage can be drawing into another target.
                // Read the texture given to the final brightness pass.
                stage = Target(texture.RenderTarget);
                brightness = level;
                return true;
            });
        mock.Setup(g => g.DrawTexture(It.IsAny<Box>(), It.IsAny<ITexture>(), It.IsAny<Palette>(), It.IsAny<bool>()))
            .Callback<Box, ITexture, Palette, bool>((_, texture, _, _) =>
            {
                if (texture.RenderTarget is { } surface && targets.TryGetValue(surface, out var output))
                {
                    stage = output;
                    // DrawTexture uses the global shader constants on the
                    // final pass. Native brightness has its own shader.
                    outputFade = game.FadingControl;
                }
            });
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
        mock.Setup(g => g.TryRenderRegion(It.IsAny<ITexture>(), It.IsAny<Palette>(), It.IsAny<FadingControl>(),
            It.IsAny<Box>(), It.IsAny<Vector>(), It.IsAny<Matrix>()))
            .Returns((ITexture texture, Palette palette, FadingControl fade, Box region, Vector position, Matrix transform) =>
            {
                Sprite(texture, palette, fade, new Box(position.X, position.Y, region.Width, region.Height), transform, 1, 1, region);
                return true;
            });
        mock.Setup(g => g.RenderSprite(It.IsAny<ITexture>(), It.IsAny<Palette>(), It.IsAny<FadingControl>(),
                It.IsAny<Box>(), It.IsAny<Matrix>(), It.IsAny<int>(), It.IsAny<int>()))
            .Callback<ITexture, Palette, FadingControl, Box, Matrix, int, int>((t, p, f, b, m, x, y) =>
                Sprite(t, p, f, b, m, x, y));
    }

    // Present the completed tick without advancing either player update order.
    public byte[] Present()
    {
        var mode = typeof(BaseEngine).GetField("presentationOnly", BindingFlags.Instance | BindingFlags.NonPublic)!;
        object? previous = mode.GetValue(game);
        mode.SetValue(game, true);
        try
        {
            Start();
            game.Render(game);
        }
        finally { mode.SetValue(game, previous); }
        return Scanout();
    }

    public void Start()
    {
        Mock.Get(game).Invocations.Clear();
        colors.Clear();
        brightness = null;
        outputFade = null;
    }

    public void StartActorPlane(int background = 0)
    {
        Start();
        target = stage;
        Array.Fill(stage, background);
    }

    public byte[] Scanout()
    {
        stage.CopyTo(visible, 0);
        if (outputFade != null && outputFade.RenderLevel != XSharp.Math.Geometry.Vector4.Zero)
            for (int i = 0; i < visible.Length; i++)
                visible[i] = FadingControl.Apply(Color.FromBgra(visible[i]), outputFade).ToBgra();
        if (brightness is int level)
            SnesMasterBrightness.Apply(MemoryMarshal.Cast<int, uint>(visible), level);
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
        Matrix transform, int columns, int rows, Box? region = null)
    {
        var sheet = (Surface)texture;
        var table = sheet.Format == Format.L8 ? Colors(palette, fade) : null;
        var pos = game.WorldBoxToScreen(box, false);
        int width = region?.Width.Floor() ?? sheet.Width * columns;
        int height = region?.Height.Floor() ?? sheet.Height * rows;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int row = (y % sheet.Height + (region?.Top.Floor() ?? 0)) * sheet.Pitch;
                int column = x % sheet.Width + (region?.Left.Floor() ?? 0);
                int color = table == null
                    ? BitConverter.ToInt32(sheet.Bytes, row + column * 4)
                    : table[sheet.Bytes[row + column]];
                if ((color >> 24) == 0) continue;
                float a = pos.Left + x + 0.5f, b = pos.Top + y + 0.5f;
                Pixel((int)MathF.Floor(a * transform.M11 + b * transform.M21 + transform.M41),
                    (int)MathF.Floor(a * transform.M12 + b * transform.M22 + transform.M42), color);
            }
    }

    private sealed class Page(int id, X2StageRaster raster) : Scene(id)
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
