using System.Buffers.Binary;
using XSharp.Graphics.Snes;

namespace XSharp.Gameplay.X2;

/// <summary>Unrotated X2 mode 1 display with BG3 priority, no color math,
/// no windows, no line scroll and the ordinary $A000/$B000 maps.</summary>
internal sealed class X2Mode1Display
{
    internal const int Width = 256, Height = 224;
    private readonly uint[] objects = new uint[Width * Height];
    private readonly byte[] owners = new byte[Width * Height];
    private readonly uint[] palette = new uint[256];

    internal void Draw(Span<uint> pixels, ReadOnlySpan<byte> vram, ReadOnlySpan<byte> cgram,
        ReadOnlySpan<byte> oam, ushort x, ushort y, ushort backgroundX, ushort backgroundY, byte brightness)
    {
        if (pixels.Length != Width * Height || vram.Length != 65536 || cgram.Length != 512 ||
            oam.Length != X2SpriteProjection.OamSize)
            throw new ArgumentException("Expected a 256 by 224 display and full SNES video memories.");
        if (brightness > 15) throw new ArgumentOutOfRangeException(nameof(brightness));
        if (brightness == 0)
        {
            pixels.Fill(0xFF000000);
            return;
        }
        CheckBudget(oam);
        for (int i = 0; i < palette.Length; i++)
        {
            int value = BinaryPrimitives.ReadUInt16LittleEndian(cgram[(2 * i)..]);
            // BSNES rounds each channel at five bits before expanding RGB.
            int red = ((value & 31) * brightness + 7) / 15;
            int green = (((value >> 5) & 31) * brightness + 7) / 15;
            int blue = (((value >> 10) & 31) * brightness + 7) / 15;
            palette[i] = SnesTileRenderer.Color((ushort)(red | green << 5 | blue << 10));
        }

        var foreground = new SnesTileLayer(0xA000, 0x2000, 4, x, y + 1, Wide: true);
        var background = new SnesTileLayer(0xB000, 0x2000, 4, backgroundX, backgroundY + 1, Wide: true);
        var third = new SnesTileLayer(0x1000, 0, 2, 0, 1, Tall: true);
        // A later OBJ with a higher priority cannot replace an earlier
        // opaque texel even if the earlier one is behind a background.
        SnesTileRenderer.Objects(objects, Width, Height, vram, palette, oam, 0xC000, 0x2000, owners);
        pixels.Fill(palette[0]);
        Overlay(pixels, oam, 0);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, third, false);
        Overlay(pixels, oam, 1);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, background, false);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, foreground, false);
        Overlay(pixels, oam, 2);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, background, true);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, foreground, true);
        Overlay(pixels, oam, 3);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, third, true);
    }

    private void Overlay(Span<uint> pixels, ReadOnlySpan<byte> oam, int priority)
    {
        for (int i = 0; i < pixels.Length; i++)
        {
            byte slot = owners[i];
            if (slot != byte.MaxValue && ((oam[slot * 4 + 3] >> 4) & 3) == priority)
                pixels[i] = objects[i];
        }
    }

    private static void CheckBudget(ReadOnlySpan<byte> oam)
    {
        // Count even off-screen objects before clipping, a conservative
        // bound. A line exceeding either budget needs the PPU fetch order.
        Span<byte> sprites = stackalloc byte[Height];
        Span<byte> columns = stackalloc byte[Height];
        sprites.Clear();
        columns.Clear();
        for (int i = 0; i < 128; i++)
        {
            int high = oam[512 + (i >> 2)] >> ((i & 3) * 2);
            int side = (high & 2) == 0 ? 8 : 16;
            int left = oam[4 * i] - ((high & 1) << 8);
            int count = 0;
            for (int col = 0; col < side; col += 8)
                if (left == -256 || left + col is >= -7 and <= 255) count++;
            for (int dy = 0; dy < side; dy++)
            {
                int line = (oam[4 * i + 1] + dy) & 255;
                if (line >= Height) continue;
                columns[line] += (byte)count;
                if (++sprites[line] > 32 || columns[line] > 34)
                    throw new NotSupportedException("The OBJ scanline requires evaluation or fetch limits.");
            }
        }
    }
}
