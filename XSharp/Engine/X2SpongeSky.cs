using System;
using System.IO;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public readonly record struct X2SkyFrame(bool Fog, byte Wave, byte Level, bool Leaving, byte Scroll);

public interface IX2SkyDisplay
{
    X2SkyFrame? SkyFrame { get; }
}

internal sealed class X2SpongeSky
{
    private readonly byte[] fog = new byte[256 * 224];
    private readonly int[] secondary = new int[256 * 224];
    private readonly byte[] waves = new byte[96];

    internal X2SpongeSky(Stream source)
    {
        Span<byte> graphics = stackalloc byte[3072];
        source.ReadExactly(graphics);
        source.ReadExactly(waves);
        if (source.ReadByte() != -1) throw new InvalidDataException("Invalid X2 weather graphics.");
        // BG3 samples visible scanlines 1..224, with H/V flips per tile.
        for (int y = 1; y <= 224; y++)
            for (int x = 0; x < 256; x++)
            {
                int cell = 2 * (32 * (y >> 3) + (x >> 3));
                int tile = graphics[cell] | graphics[cell + 1] << 8;
                int row = (y & 7) ^ ((tile & 0x8000) == 0 ? 0 : 7);
                int bit = (x & 7) ^ ((tile & 0x4000) == 0 ? 7 : 0);
                int at = 2048 + (tile & 1023) * 16 + 2 * row;
                fog[(y - 1) * 256 + x] = (byte)((graphics[at] >> bit & 1) | (graphics[at + 1] >> bit & 1) << 1);
            }
    }

    internal ReadOnlyMemory<int> BuildFog(X2SkyFrame sky)
    {
        // CGRAM 9..11 share the storm's three component limits.
        Span<int> palette = stackalloc int[4];
        X2StormRain.Colors(palette, sky.Level, sky.Leaving);
        for (int y = 0; y < 224; y++)
        {
            int start = sky.Scroll + waves[(y + sky.Wave) & 31];
            for (int x = 0; x < 256; x++)
                secondary[256 * y + x] = palette[fog[256 * y + ((start + x) & 255)]];
        }
        return secondary;
    }

    internal void ApplySun(Span<int> pixels, ReadOnlySpan<int> adjacent, int width, int height, int viewWidth, int viewHeight,
        SnesColorLayer layer, X2SkyFrame sky)
    {
        if (layer is not (SnesColorLayer.Bg1 or SnesColorLayer.Bg2)) return;
        bool near = layer == SnesColorLayer.Bg1;
        for (int y = 0; y < height; y++)
        {
            int phase = (sky.Wave + y * viewHeight / height) & 31;
            int displacement = near ? waves[64 + phase] : waves[32 + phase] >> sky.Level;
            int shift = displacement * width / viewWidth;
            if (shift == 0) continue;
            var row = pixels.Slice(y * width, width);
            row[shift..].CopyTo(row);
            adjacent.Slice(y * width, shift).CopyTo(row[^shift..]);
        }
    }
}
