using System;
using System.Runtime.InteropServices;

namespace XSharp.Graphics.Snes;

/// <summary>Declarative SNES tilemap geometry. Addresses are byte offsets in 64-KiB VRAM.</summary>
public readonly record struct SnesTileLayer(int MapBase, int CharacterBase, int BitsPerPixel = 4,
    int ScrollX = 0, int ScrollY = 0, bool LargeTiles = false, bool Wide = false, bool Tall = false);

/// <summary>CPU-only indexed SNES tile/object decoding, usable by extraction, menu rendering and
/// headless pixel comparisons. Layer priority and state/animation belong to the caller.</summary>
public static class SnesTileRenderer
{
    public static uint Color(ushort bgr15)
    {
        uint r = (uint) bgr15 & 31, g = ((uint) bgr15 >> 5) & 31, b = ((uint) bgr15 >> 10) & 31;
        return 0xFF000000u | ((r << 3 | r >> 2) << 16) | ((g << 3 | g >> 2) << 8) | (b << 3 | b >> 2);
    }

    public static uint[] Palette(ReadOnlySpan<byte> cgram)
    {
        if (cgram.Length != 512)
            throw new ArgumentException("Expected 512 bytes of SNES CGRAM.", nameof(cgram));
        var result = new uint[256];
        for (int i = 0; i < result.Length; i++)
            result[i] = Color((ushort) (cgram[i * 2] | cgram[i * 2 + 1] << 8));
        return result;
    }

    /// <summary>Fixed-color subtraction in the native five-bit channels, before RGB expansion.</summary>
    public static uint SubtractFixedColor(uint color, int red, int green, int blue)
    {
        if ((uint) red > 31 || (uint) green > 31 || (uint) blue > 31)
            throw new ArgumentOutOfRangeException(nameof(red));
        int r = System.Math.Max(0, (int) (color >> 19 & 31) - red);
        int g = System.Math.Max(0, (int) (color >> 11 & 31) - green);
        int b = System.Math.Max(0, (int) (color >> 3 & 31) - blue);
        return Color((ushort) (r | g << 5 | b << 10));
    }

    private static int Texel(ReadOnlySpan<byte> vram, int at, int x, int y, int bpp)
    {
        int value = 0;
        for (int bit = 0; bit < bpp; bit++)
            value |= ((vram[(at + (bit >> 1) * 16 + y * 2 + (bit & 1)) & 65535] >> (7 - x)) & 1) << bit;
        return value;
    }

    /// <summary>Draw one layer of 4bpp OBJ records (flags, signed x/y, tile).
    /// The first entry has highest priority. Color zero leaves the destination intact.</summary>
    public static void DrawSpriteAssembly(Span<byte> pixels, int width, int originX, int originY,
        ReadOnlySpan<byte> tiles, ReadOnlySpan<byte> objects, bool mirror)
    {
        if (width <= 0 || pixels.Length % width != 0 || objects.Length % 4 != 0 ||
            tiles.Length % 32 != 0 || tiles.Length > 65536)
            throw new ArgumentException("Invalid indexed sprite geometry.");
        for (int i = objects.Length - 4; i >= 0; i -= 4)
        {
            int flags = objects[i], size = (flags & 32) == 0 ? 8 : 16;
            int left = unchecked((sbyte)objects[i + 1]), top = unchecked((sbyte)objects[i + 2]);
            int first = objects[i + 3];
            if ((first + (size == 16 ? 18 : 1)) * 32 > tiles.Length)
                throw new ArgumentException("Sprite assembly exceeds its tile data.");
            for (int y = 0; y < size; y++)
            {
                int dy = originY + top + y;
                if ((uint)dy >= pixels.Length / width) continue;
                int sy = (flags & 128) == 0 ? y : size - 1 - y;
                for (int x = 0; x < size; x++)
                {
                    int dx = originX + (mirror ? -left - 1 - x : left + x);
                    if ((uint)dx >= width) continue;
                    int sx = (flags & 64) == 0 ? x : size - 1 - x;
                    int tile = first + sx / 8 + sy / 8 * 16;
                    int color = Texel(tiles, tile * 32, sx & 7, sy & 7, 4);
                    if (color != 0)
                        pixels[dy * width + dx] = (byte)color;
                }
            }
        }
    }

    /// <summary>Paints nonzero texels. A null priority includes both tilemap priority bits.</summary>
    public static void Background(Span<uint> pixels, int width, int height, ReadOnlySpan<byte> vram,
        ReadOnlySpan<uint> palette, SnesTileLayer layer, bool? priority = null,
        ReadOnlySpan<byte> colorMask = default, int subtractRed = 0, int subtractGreen = 0, int subtractBlue = 0)
    {
        Validate(pixels.Length, width, height, vram.Length, palette.Length);
        if (layer.BitsPerPixel is not (2 or 4 or 8))
            throw new ArgumentException("Expected 2, 4 or 8 bitplanes.", nameof(layer));
        if (!colorMask.IsEmpty && colorMask.Length != pixels.Length)
            throw new ArgumentException("Color mask must cover the canvas.", nameof(colorMask));
        int size = layer.LargeTiles ? 16 : 8, mapWidth = layer.Wide ? 64 : 32, mapHeight = layer.Tall ? 64 : 32;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int wx = (x + layer.ScrollX) & (mapWidth * size - 1), wy = (y + layer.ScrollY) & (mapHeight * size - 1);
                int tx = wx / size, ty = wy / size;
                int page = (ty / 32) * (mapWidth / 32) + tx / 32;
                int at = (layer.MapBase + page * 2048 + ((ty & 31) * 32 + (tx & 31)) * 2) & 65535;
                int descriptor = vram[at] | vram[(at + 1) & 65535] << 8;
                if (priority.HasValue && priority.Value != ((descriptor & 8192) != 0))
                    continue;
                int px = wx % size, py = wy % size;
                if ((descriptor & 16384) != 0)
                    px = size - 1 - px;
                if ((descriptor & 32768) != 0)
                    py = size - 1 - py;
                int tile = ((descriptor & 1023) + px / 8 + py / 8 * 16) & 1023;
                int color = Texel(vram, layer.CharacterBase + tile * layer.BitsPerPixel * 8, px & 7, py & 7, layer.BitsPerPixel);
                if (color == 0)
                    continue;
                int bank = layer.BitsPerPixel == 8 ? 0 : (descriptor >> 10 & 7) << layer.BitsPerPixel;
                uint rgba = palette[bank + color];
                if (!colorMask.IsEmpty && colorMask[y * width + x] != 0)
                    rgba = SubtractFixedColor(rgba, subtractRed, subtractGreen, subtractBlue);
                pixels[y * width + x] = rgba;
            }
    }

    /// <summary>Paints OBJ texels in OAM order; a null priority includes all four priority values.
    /// The caller supplies OBSEL-decoded bases/sizes, avoiding game-specific assumptions.</summary>
    public static void Objects(Span<uint> pixels, int width, int height, ReadOnlySpan<byte> vram,
        ReadOnlySpan<uint> palette, ReadOnlySpan<byte> oam, int characterBase, int nameOffset,
        int smallSize = 8, int largeSize = 16, int yOffset = 0, int? priority = null) =>
        PaintObjects(pixels, width, height, vram, palette, oam, characterBase, nameOffset, smallSize,
            largeSize, yOffset, priority, default);

    /// <summary>Resolve all OBJs before testing a background. Each opaque
    /// point records its winning unrotated OAM index, with 255 for no OBJ.
    /// The caller must verify that the scanline limits were respected.</summary>
    public static void Objects(Span<uint> pixels, int width, int height, ReadOnlySpan<byte> vram,
        ReadOnlySpan<uint> palette, ReadOnlySpan<byte> oam, int characterBase, int nameOffset,
        Span<byte> ownerSlots, int smallSize = 8, int largeSize = 16, int yOffset = 0) =>
        Objects(pixels, width, height, vram, palette, oam, characterBase, nameOffset, ownerSlots,
            false, smallSize, largeSize, yOffset);

    /// <summary>Optionally enforce unrotated OBJ evaluation and tile fetch limits on each line.</summary>
    public static void Objects(Span<uint> pixels, int width, int height, ReadOnlySpan<byte> vram,
        ReadOnlySpan<uint> palette, ReadOnlySpan<byte> oam, int characterBase, int nameOffset,
        Span<byte> ownerSlots, bool limitScanlines, int smallSize = 8, int largeSize = 16, int yOffset = 0)
    {
        if (ownerSlots.Length != pixels.Length || ownerSlots.Overlaps(vram) || ownerSlots.Overlaps(oam) ||
            ownerSlots.Overlaps(MemoryMarshal.AsBytes(pixels)) || ownerSlots.Overlaps(MemoryMarshal.AsBytes(palette)))
            throw new ArgumentException("Supply one separate byte per pixel.", nameof(ownerSlots));
        PaintObjects(pixels, width, height, vram, palette, oam, characterBase, nameOffset, smallSize,
            largeSize, yOffset, null, ownerSlots, limitScanlines);
    }

    // Evaluate the first 32 horizontally eligible objects in OAM order.
    // Painting goes backwards, so decrementing the total finds the same
    // 32 without saving a list of indices per line. X = -256 is special:
    // it occupies both a range slot and fetch time without drawing pixels.
    private static void CountObjects(ReadOnlySpan<byte> oam, int smallSize, int largeSize,
        int yOffset, Span<byte> counts)
    {
        counts.Clear();
        for (int index = 0; index < 128; index++)
        {
            int high = oam[512 + index / 4] >> (index % 4 * 2);
            int size = (high & 2) != 0 ? largeSize : smallSize;
            int left = oam[index * 4] - ((high & 1) << 8);
            if (left != -256 && left <= -size) continue;
            for (int y = 0; y < size; y++)
                counts[(oam[index * 4 + 1] + yOffset + y) & 255]++;
        }
    }

    // Fetch up to 34 eight-pixel columns in reverse object order and
    // left-to-right screen order within each object. Neither transparency
    // nor a horizontal flip changes the number of fetches.
    internal static int FetchEnd(int left, int size, ref byte columns)
    {
        for (int x = 0; x < size; x += 8)
        {
            if (left != -256 && (left + x < -7 || left + x >= 256)) continue;
            if (columns == 34) return x;
            columns++;
        }
        return size;
    }

    private static void PaintObjects(Span<uint> pixels, int width, int height, ReadOnlySpan<byte> vram,
        ReadOnlySpan<uint> palette, ReadOnlySpan<byte> oam, int characterBase, int nameOffset,
        int smallSize, int largeSize, int yOffset, int? priority, Span<byte> ownerSlots, bool limitScanlines = false)
    {
        Validate(pixels.Length, width, height, vram.Length, palette.Length);
        if (oam.Length != 544 || !ValidSize(smallSize) || !ValidSize(largeSize) || priority is < 0 or > 3)
            throw new ArgumentException("Invalid SNES object presentation data.");
        Span<byte> counts = stackalloc byte[256];
        Span<byte> columns = stackalloc byte[256];
        if (limitScanlines)
        {
            CountObjects(oam, smallSize, largeSize, yOffset, counts);
            columns.Clear();
        }
        ownerSlots.Fill(byte.MaxValue);
        for (int index = 127; index >= 0; index--)
        {
            int at = index * 4, flags = oam[at + 3], high = oam[512 + index / 4] >> (index % 4 * 2) & 3;
            if (priority.HasValue && priority.Value != (flags >> 4 & 3))
                continue;
            int sx = oam[at] | (high & 1) << 8;
            if (sx >= 256)
                sx -= 512;
            int sy = (oam[at + 1] + yOffset) & 255;
            int size = (high & 2) != 0 ? largeSize : smallSize;
            if (limitScanlines && sx != -256 && sx <= -size) continue;
            for (int y = 0; y < size; y++)
            {
                int dy = (sy + y) & 255;
                if (dy >= height || (limitScanlines && --counts[dy] >= 32)) continue;
                int end = limitScanlines ? FetchEnd(sx, size, ref columns[dy]) : size;
                for (int x = 0; x < end; x++)
                {
                    int dx = sx + x;
                    if (dx < 0 || dx >= width)
                        continue;
                    int px = (flags & 64) != 0 ? size - 1 - x : x, py = (flags & 128) != 0 ? size - 1 - y : y;
                    int tile = (oam[at + 2] & 240) + ((oam[at + 2] + px / 8) & 15) + py / 8 * 16;
                    int address = characterBase + ((flags & 1) != 0 ? nameOffset : 0) + (tile & 255) * 32;
                    int color = Texel(vram, address, px & 7, py & 7, 4);
                    if (color == 0) continue;
                    int dest = dy * width + dx;
                    pixels[dest] = palette[128 + (flags >> 1 & 7) * 16 + color];
                    if (!ownerSlots.IsEmpty) ownerSlots[dest] = (byte)index;
                }
            }
        }
    }

    private static bool ValidSize(int value)
    {
        return value is 8 or 16 or 32 or 64;
    }

    private static void Validate(int length, int width, int height, int vram, int colors)
    {
        if (width <= 0 || height <= 0 || (long) width * height != length || vram != 65536 || colors != 256)
            throw new ArgumentException("Invalid SNES pixel buffer, VRAM or palette extent.");
    }
}
