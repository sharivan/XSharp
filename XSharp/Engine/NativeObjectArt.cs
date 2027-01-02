using System;
using System.IO;

namespace XSharp.Engine;

internal static class NativeObjectArt
{
    internal sealed record Frame(int X, int Y, int Width, int Height, int[] Pixels)
    {
        internal X2ObjectPiece[] Pieces { get; init; }
        internal byte[] Owners { get; init; }
    }
    internal sealed record Group(string Name, Frame[] Frames, int[] Palette = null);

    internal static Frame ExcludeMask(Frame body, Frame mask)
    {
        var pixels = (int[])body.Pixels.Clone();
        for (int y = 0; y < mask.Height; y++)
        {
            int dy = y + body.Y - mask.Y;
            if ((uint)dy >= body.Height) continue;
            for (int x = 0; x < mask.Width; x++)
            {
                int dx = x + body.X - mask.X;
                if ((uint)dx < body.Width && mask.Pixels[y * mask.Width + x] != 0)
                    pixels[dy * body.Width + dx] = 0;
            }
        }
        return body with { Pixels = pixels };
    }

    internal static Frame ReadBackgroundPage(ReadOnlySpan<ushort> page, int[] colors, byte[] tiles,
        int firstTile, int anchorX, int anchorY)
    {
        if (page.Length != 1024) throw new InvalidDataException("Expected a 32 by 32 background page.");
        int left = 32, top = 32, right = 0, bottom = 0;
        for (int cell = 0; cell < page.Length; cell++)
        {
            if (page[cell] == 0) continue;
            int x = cell % 32, y = cell / 32;
            left = System.Math.Min(left, x);
            top = System.Math.Min(top, y);
            right = System.Math.Max(right, x + 1);
            bottom = System.Math.Max(bottom, y + 1);
        }
        if (left >= right) throw new InvalidDataException("Empty background page.");
        int width = (right - left) * 8, height = (bottom - top) * 8;
        var pixels = new int[width * height];
        for (int row = top; row < bottom; row++)
        for (int col = left; col < right; col++)
        {
            int word = page[row * 32 + col];
            if (word == 0) continue;
            int tile = (word & 1023) - firstTile;
            if ((uint)tile >= tiles.Length / 32) throw new InvalidDataException("Missing background tile.");
            for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
            {
                int pos = tile * 32 + 2 * ((word & 0x8000) == 0 ? y : 7 - y);
                int shift = (word & 0x4000) == 0 ? 7 - x : x;
                int index = (tiles[pos] >> shift & 1) | (tiles[pos + 1] >> shift & 1) << 1 |
                    (tiles[pos + 16] >> shift & 1) << 2 | (tiles[pos + 17] >> shift & 1) << 3;
                int bank = colors.Length == 128 ? (word >> 10 & 7) * 16 : 0;
                if (index != 0) pixels[((row - top) * 8 + y) * width + (col - left) * 8 + x] = colors[bank + index];
            }
        }
        return new(anchorX - left * 8, anchorY - top * 8, width, height, pixels);
    }

    internal static int[] ReadColors(BinaryReader reader)
    {
        var colors = new int[16];
        for (int i = 0; i < colors.Length; i++)
        {
            int c = reader.ReadUInt16();
            colors[i] = unchecked((int)0xFF000000) | (c & 31) << 19 | (c >> 5 & 31) << 11 | (c >> 10 & 31) << 3;
        }
        return colors;
    }

    internal static Group ReadGroup(BinaryReader reader, string name, int count, byte[] tiles, int[] colors = null, int maxHeight = 64, int maxWidth = 96)
    {
        colors ??= ReadColors(reader);
        var frames = new Frame[count];
        for (int i = 0; i < count; i++)
            frames[i] = ReadFrame(reader, tiles, colors, maxWidth, maxHeight);
        return new(name, frames);
    }

    // The image directory is ordered by transfer dependencies. Keep the tiles
    // that survive a partial upload, even when an intervening image omits them.
    internal static Group ReadProjectile(Stream stream, int imageCount) =>
        ReadTransfers(stream, imageCount, 128);

    internal static Group ReadTransfers(Stream stream, int imageCount, int tileCount, int alternatePaletteAt = int.MaxValue,
        ReadOnlySpan<byte> tileOffsets = default)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = ReadColors(reader);
        var alternate = alternatePaletteAt < imageCount ? ReadColors(reader) : null;
        var tiles = new byte[tileCount * 32];
        var resident = new bool[tileCount];
        var frames = new Frame[imageCount];
        for (int i = 0; i < imageCount; i++)
        {
            int image = reader.ReadByte();
            if (image >= imageCount || frames[image] != null)
                throw new InvalidDataException("Invalid object image index.");
            int transfers = reader.ReadByte();
            for (int j = 0; j < transfers; j++)
            {
                int start = reader.ReadUInt16(), size = reader.ReadUInt16();
                if (size == 0 || ((start | size) & 31) != 0 || start + size > tiles.Length)
                    throw new InvalidDataException("Invalid object tile upload.");
                stream.ReadExactly(tiles.AsSpan(start, size));
                Array.Fill(resident, true, start / 32, size / 32);
            }
            var palette = image >= alternatePaletteAt ? alternate : colors;
            frames[image] = ReadFrame(reader, tiles, palette, 192, 192, resident, tileOffsets.IsEmpty ? 0 : tileOffsets[image]);
        }
        if (stream.ReadByte() != -1)
            throw new InvalidDataException("Unexpected data after object frames.");
        // Keep the resident and hit rows together so the sheet can be
        // indexed without converting the alternate poses to the normal row.
        return new("Original", frames, alternate == null ? null : [.. colors, .. alternate]);
    }

    internal static Frame ReadFrame(BinaryReader reader, byte[] tiles, int[] colors, int maxWidth = 96, int maxHeight = 64, bool[] resident = null,
        int tileOffset = 0)
    {
        int count = reader.ReadByte();
        if (count is 0 or > 128)
            throw new InvalidDataException("Invalid OBJ assembly.");
        Span<(int Flags, int X, int Y, int Tile, int Size)> parts = stackalloc (int, int, int, int, int)[count];
        int left = 128, top = 128, right = -128, bottom = -128;
        for (int i = 0; i < count; i++)
        {
            int flags = reader.ReadByte(), x = reader.ReadSByte(), y = reader.ReadSByte();
            int size = (flags & 32) == 0 ? 8 : 16;
            parts[i] = (flags, x, y, reader.ReadByte() + tileOffset, size);
            left = System.Math.Min(left, x);
            top = System.Math.Min(top, y);
            right = System.Math.Max(right, x + size);
            bottom = System.Math.Max(bottom, y + size);
        }

        int width = right - left, height = bottom - top;
        if (width > maxWidth || height > maxHeight)
            throw new InvalidDataException("Invalid OBJ frame bounds.");
        int[] pixels = new int[width * height];
        // An overlapping assembly can retain pixels of a later OBJ
        // through holes in a dropped column of an earlier one.
        byte[] owners = null;
        for (int i = 1; owners == null && i < count; i++)
        for (int j = 0; j < i; j++)
        {
            var a = parts[i];
            var b = parts[j];
            if (a.X < b.X + b.Size && b.X < a.X + a.Size && a.Y < b.Y + b.Size && b.Y < a.Y + a.Size)
            {
                owners = new byte[pixels.Length];
                break;
            }
        }
        // Lower OBJ numbers win. Color zero lets the previous part show through.
        for (int i = count - 1; i >= 0; i--)
        {
            var part = parts[i];
            for (int y = 0; y < part.Size; y++)
            for (int x = 0; x < part.Size; x++)
            {
                int sx = (part.Flags & 64) == 0 ? x : part.Size - 1 - x;
                int sy = (part.Flags & 128) == 0 ? y : part.Size - 1 - y;
                int tile = part.Tile + sx / 8 + sy / 8 * 16;
                if (tile >= tiles.Length / 32 || (resident != null && !resident[tile]))
                    throw new InvalidDataException("OBJ references an unavailable tile.");
                int row = 32 * tile + (sy & 7) * 2, shift = 7 - (sx & 7);
                int index = (tiles[row] >> shift & 1) | (tiles[row + 1] >> shift & 1) << 1 |
                    (tiles[row + 16] >> shift & 1) << 2 | (tiles[row + 17] >> shift & 1) << 3;
                if (index == 0) continue;
                int destination = (part.Y - top + y) * width + part.X - left + x;
                pixels[destination] = colors[index];
                if (owners != null) owners[destination] = (byte)i;
            }
        }
        // Retain the geometry before flattening. Transparent columns still
        // consume fetch time, even where another piece covers the same pixels.
        var layout = new X2ObjectPiece[count];
        for (int i = 0; i < count; i++)
            layout[i] = new(parts[i].X, parts[i].Y, parts[i].Size);
        return new(-left, -top, width, height, pixels) { Pieces = layout, Owners = owners };
    }
}
