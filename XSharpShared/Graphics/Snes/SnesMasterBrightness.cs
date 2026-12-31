using System;

namespace XSharp.Graphics.Snes;

/// <summary>SNES master brightness after five-bit color math, before RGB bit replication.</summary>
public static class SnesMasterBrightness
{
    public static void Apply(Span<uint> pixels, int brightness)
    {
        if ((uint) brightness > 15)
            throw new ArgumentOutOfRangeException(nameof(brightness));
        if (brightness == 15)
        {
            // The stage may mix native colors shifted left by three with
            // already expanded channels. Replication is idempotent.
            for (int index = 0; index < pixels.Length; index++)
            {
                uint value = pixels[index];
                pixels[index] = (value & 0xFFF8F8F8u) | ((value >> 5) & 0x00070707u);
            }
            return;
        }
        uint Channel(uint value)
        {
            uint five = ((value >> 3 & 31) * (uint) brightness + 7) / 15;
            return five << 3 | five >> 2;
        }
        for (int index = 0; index < pixels.Length; index++)
        {
            uint pixel = pixels[index];
            pixels[index] = pixel & 0xFF000000 | Channel(pixel >> 16) << 16 | Channel(pixel >> 8) << 8 | Channel(pixel);
        }
    }
}
