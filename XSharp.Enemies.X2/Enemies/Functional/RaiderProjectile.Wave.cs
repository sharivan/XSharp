using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal sealed partial class RaiderProjectile
{
    private const int Width = 40, Height = 64;
    private static byte[][]? wave;

    private static void PrecacheWave()
    {
        const string path = "Objects/X2/RaiderWave.bin";
        if (!Engine.AssetExistsForPrecache(path)) return;
        using var input = Engine.OpenAssetForPrecache(path);
        wave = DecodeWave(input);
    }

    internal static byte[][] DecodeWave(Stream input)
    {
        // $03:E1BA. The $20/$120 vertical references select the two
        // mirrored 5×8-cell regions. Keep their live background indices.
        using var reader = new BinaryReader(input, System.Text.Encoding.UTF8, leaveOpen: true);
        var tiles = reader.ReadBytes(25 * 16);
        byte[][] pages = [new byte[Width * Height], new byte[Width * Height]];
        foreach (var pixels in pages)
        for (int i = 0; i < 1024; i++)
        {
            int word = reader.ReadUInt16();
            if (word == 0) continue;
            int tile = word & 1023, left = (i % 32) * 8, top = i / 32 * 8;
            if (left >= Width || top >= Height || tile >= 25 || (word >> 10 & 7) != 3)
                throw new InvalidDataException("Invalid Raider Killer wave cell.");
            for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
            {
                int row = 16 * tile + 2 * ((word & 0x8000) == 0 ? y : 7 - y);
                int bit = (word & 0x4000) == 0 ? 7 - x : x;
                int color = (tiles[row] >> bit & 1) | (tiles[row + 1] >> bit & 1) << 1;
                if (color != 0) pixels[(top + y) * Width + left + x] = (byte)(12 + color);
            }
        }
        if (reader.BaseStream.ReadByte() != -1) throw new InvalidDataException("Unexpected Raider Killer wave size.");
        return pages;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Pattern != 6 || wave == null || Engine.BackgroundPalette is not { } palette)
        {
            base.RenderAnimation(target, animation);
            return;
        }
        var plane = wave[Direction == Direction.RIGHT ? 1 : 0];
        var topLeft = PixelOrigin - (20, 32);
        Span<Color> colors = stackalloc Color[16];
        for (int i = 13; i <= 15; i++) colors[i] = palette.GetColor(i);
        for (int y = 0; y < Height; y++)
        {
            int x = 0;
            while (x < Width)
            {
                int start = x;
                byte index = plane[y * Width + x++];
                if (index == 0) continue;
                while (x < Width && plane[y * Width + x] == index) x++;
                Engine.FillRectangle(topLeft + new Box(start, y, x - start, 1), colors[index], FadingControl);
            }
        }
    }
}
