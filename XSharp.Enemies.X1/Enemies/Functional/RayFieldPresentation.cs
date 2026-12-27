using System.Runtime.InteropServices;
using XSharp.Graphics;

namespace XSharp.Enemies.X1;

internal static class RayFieldPresentation
{
    // X1 $86:F1B7, graphic $67. Six tiles go to 0..5, six to 16..21.
    // The packaged atlas was flattened as though the second row were
    // contiguous. Its first row survives in other poses of this same sheet.
    internal static void Prepare(ITexture texture)
    {
        if (texture.Format != Format.A8R8G8B8)
            throw new InvalidDataException("Expected a 32-bit Ray Field source texture.");
        var frames = RayField.Data.Art.Frames;
        if (frames.Length != 12 || frames.Any(f => f.Left < 0 || f.Top < 0 ||
            f.Left + f.Width > texture.Width || f.Top + f.Height > texture.Height))
            throw new InvalidDataException("Invalid Ray Field source frames.");

        var memory = texture.LockRectangle();
        try
        {
            int Offset(int image, int x, int y)
            {
                var frame = frames[image];
                int column = x + frame.OriginX, row = y + frame.OriginY;
                if ((uint)column >= frame.Width || (uint)row >= frame.Height)
                    throw new InvalidDataException("Ray Field cell lies outside its frame.");
                return (frame.Top + row) * memory.Pitch + 4 * (frame.Left + column);
            }

            int[] Read(int image, int left, int top)
            {
                var pixels = new int[64];
                for (int y = 0; y < 8; y++)
                    for (int x = 0; x < 8; x++)
                        pixels[y * 8 + x] = Marshal.ReadInt32(memory.DataPointer, Offset(image, x + left, y + top));
                return pixels;
            }
            static int[] Rotate(int[] source) =>
                Enumerable.Range(0, 64).Select(i => source[(7 - i % 8) * 8 + i / 8]).ToArray();

            var idle = Read(6, -8, 40);
            var charging = Read(7, -8, 40);
            var horizontal = Read(2, -40, 0);
            var end = Read(2, -32, 0);
            var vertical = Read(4, -1, -39);
            // The two horizontal emitters are clockwise rotations of 0 and 1.
            var leftIdle = Rotate(idle);
            var leftCharging = Rotate(charging);

            // $8D:9F41. Submit opaque tiles back to front with the original
            // one-pixel overlaps. Blank source tiles leave the image clear.
            void Tile(int image, int[] tile, int left, int top, bool mirror = false, bool flip = false)
            {
                for (int y = 0; y < 8; y++)
                    for (int x = 0; x < 8; x++)
                    {
                        int pixel = tile[(flip ? 7 - y : y) * 8 + (mirror ? 7 - x : x)];
                        if ((uint)pixel >> 24 != 0)
                            Marshal.WriteInt32(memory.DataPointer, Offset(image, x + left, y + top), pixel);
                    }
            }
            void Clear(int image)
            {
                var f = frames[image];
                for (int y = f.Top; y < f.Top + f.Height; y++)
                    for (int x = f.Left; x < f.Left + f.Width; x++)
                        Marshal.WriteInt32(memory.DataPointer, y * memory.Pitch + 4 * x, 0);
            }
            foreach (int image in new[] { 0, 1, 8, 9 })
            {
                Clear(image);
                if (image < 2)
                {
                    var top = image == 0 ? idle : charging;
                    Tile(image, top, -8, 40);
                    Tile(image, top, -1, 40, true);
                    Tile(image, top, -8, -47, false, true);
                    Tile(image, top, -1, -47, true, true);
                }
                var left = (image & 1) == 0 ? leftIdle : leftCharging;
                Tile(image, left, -48, -7);
                Tile(image, left, -48, 0, false, true);
                Tile(image, left, 39, -7, true);
                Tile(image, left, 39, 0, true, true);
            }
            // Both beam scripts tile the same one-pixel strips. Overlap one
            // pixel at a join to cover 79 samples along each axis.
            foreach (int image in new[] { 2, 10 })
            {
                Clear(image);
                foreach (int x in new[] { -40, -24, -8, 7, 23 })
                {
                    Tile(image, horizontal, x, 0);
                    Tile(image, end, x + 8, 0);
                }
            }
            foreach (int image in new[] { 4, 11 })
            {
                Clear(image);
                foreach (int y in new[] { -39, -23, -8, 8, 24 })
                {
                    Tile(image, vertical, -1, y);
                    Tile(image, vertical, -1, y + 8);
                }
            }
            Clear(5);
            Tile(5, idle, -12, -11);
            Tile(5, charging, -4, -11);
            Tile(5, leftIdle, -12, -3);
            Tile(5, leftCharging, -4, -3);
            Tile(5, horizontal, -12, 5);
            Tile(5, end, -4, 5);
            Tile(5, idle, 3, -11, true);
            Tile(5, leftIdle, 3, -3, true);
            Tile(5, horizontal, 3, 5, true);
        }
        finally { texture.UnlockRectangle(); }
    }
}
