using System.Buffers.Binary;
using XSharp.Graphics.Snes;

namespace XSharp.Gameplay.X2;

/// <summary>Unrotated X2 mode 1 with optional priority BG3 and fixed-color
/// OBJ subtraction. Ordinary $A000/$B000 maps, no windows or line scroll.</summary>
internal sealed class X2Mode1Display
{
    internal const int Width = 256, Height = 224;
    private readonly uint[] objects = new uint[Width * Height];
    private readonly byte[] owners = new byte[Width * Height];
    private readonly uint[] palette = new uint[256];

    internal void Draw(Span<uint> pixels, ReadOnlySpan<byte> vram, ReadOnlySpan<byte> cgram,
        ReadOnlySpan<byte> oam, ushort x, ushort y, ushort backgroundX, ushort backgroundY, byte brightness,
        bool showBg3 = true, (byte Red, byte Green, byte Blue) objectSubtraction = default)
    {
        if (pixels.Length != Width * Height || vram.Length != 65536 || cgram.Length != 512 ||
            oam.Length != X2SpriteProjection.OamSize)
            throw new ArgumentException("Expected a 256 by 224 display and full SNES video memories.");
        if (brightness > 15) throw new ArgumentOutOfRangeException(nameof(brightness));
        var (r, g, b) = objectSubtraction;
        if (r > 31 || g > 31 || b > 31) throw new ArgumentOutOfRangeException(nameof(objectSubtraction));
        if (brightness == 0)
        {
            pixels.Fill(0xFF000000);
            return;
        }
        for (int i = 0; i < palette.Length; i++)
        {
            int value = BinaryPrimitives.ReadUInt16LittleEndian(cgram[(2 * i)..]);
            // Color math uses five bits and precedes brightness rounding.
            // Only OBJ palettes 4..7 participate, regardless of OBJ priority.
            int Channel(int component, int fixedColor) =>
                (System.Math.Max(0, (component & 31) - (i >= 192 ? fixedColor : 0)) * brightness + 7) / 15;
            int red = Channel(value, r);
            int green = Channel(value >> 5, g);
            int blue = Channel(value >> 10, b);
            palette[i] = SnesTileRenderer.Color((ushort)(red | green << 5 | blue << 10));
        }

        var foreground = new SnesTileLayer(0xA000, 0x2000, 4, x, y + 1, Wide: true);
        var background = new SnesTileLayer(0xB000, 0x2000, 4, backgroundX, backgroundY + 1, Wide: true);
        var third = new SnesTileLayer(0x1000, 0, 2, 0, 1, Tall: true);
        // A later OBJ with a higher priority cannot replace an earlier
        // opaque texel even if the earlier one is behind a background.
        SnesTileRenderer.Objects(objects, Width, Height, vram, palette, oam, 0xC000, 0x2000, owners,
            limitScanlines: true);
        pixels.Fill(palette[0]);
        Overlay(pixels, oam, 0);
        if (showBg3) SnesTileRenderer.Background(pixels, Width, Height, vram, palette, third, false);
        Overlay(pixels, oam, 1);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, background, false);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, foreground, false);
        Overlay(pixels, oam, 2);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, background, true);
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette, foreground, true);
        Overlay(pixels, oam, 3);
        if (showBg3) SnesTileRenderer.Background(pixels, Width, Height, vram, palette, third, true);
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
}
