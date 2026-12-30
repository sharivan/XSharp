using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public sealed partial class X2SigmaVirus
{
    private static readonly Cx4Wireframe head = new(typeof(X2SigmaVirus).Assembly, "Objects/X2/X2VirusHead.bin", 114, 79);
    private static readonly Cx4Wireframe jaw = new(typeof(X2SigmaVirus).Assembly, "Objects/X2/X2VirusJaw.bin", 31, 26);
    private static readonly Color[] colors = ReadColors();

    private static Color[] ReadColors()
    {
        using var source = typeof(X2SigmaVirus).Assembly.GetManifestResourceStream("Objects/X2/X2VirusColors.bin");
        if (source == null) return [];
        using var reader = new BinaryReader(source);
        var result = new Color[7 * 4];
        for (int row = 0; row < 7; row++)
        {
            // $2A:DD14 transfers three words at eight-byte intervals.
            for (int i = 1; i <= 3; i++)
                result[row * 4 + i] = Color.FromBgra(SnesTileRenderer.Color(reader.ReadUInt16()));
            reader.ReadUInt16();
        }
        if (source.ReadByte() != -1) throw new InvalidDataException("Unexpected X2 virus colors.");
        return result;
    }

    public static bool HasGeometry => head.Available && jaw.Available && colors.Length == 28;

    // $2A:D939 submits both lists to the same 2bpp surface. Clipping
    // the first list during a warp must not cut off the jaw.
    public static void DrawWireframe(X2SigmaVirusControl body, Span<byte> pixels)
    {
        head.Draw(body.Pitch, body.ViewYaw, body.Roll, body.Scale, pixels, body.Segments, append: false);
        jaw.Draw(body.Pitch + body.Jaw, body.ViewYaw, body.Roll, body.Scale, pixels, 31, append: true);
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (!HasGeometry || !Control.Visible) return;
        const int side = Cx4Wireframe.Side;
        Span<byte> pixels = stackalloc byte[side * side];
        DrawWireframe(Control, pixels);
        var origin = PixelOrigin - new Vector(48, 49);
        int row = Control.Colors * 4;
        for (int y = 0; y < side; y++)
        {
            int x = 0;
            while (x < side)
            {
                int start = x;
                byte index = pixels[y * side + x++];
                if (index == 0) continue;
                while (x < side && pixels[y * side + x] == index) x++;
                Engine.FillRectangle(origin + new Box(start, y, x - start, 1), colors[row + index], FadingControl);
            }
        }
    }
}
