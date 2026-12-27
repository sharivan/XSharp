using System;

namespace XSharp.Engine.Graphics;

// $84:A6D9 saves all 256 working words once. Tick zero is the effect
// dispatch at $84:A76D after the hold. This clock describes WRAM writes,
// independently of when those colors reach the display.
internal readonly record struct X1DefeatPalette(int Tick)
{
    internal bool Flash => Tick is >= 120 and < 132 && (Tick & 2) == 0;

    internal int MapLevel => Tick < 353
        ? System.Math.Clamp((Tick - 130) / 2, 0, 31)
        : System.Math.Max(0, 30 - (Tick - 353) / 2);

    internal int BossRise => System.Math.Clamp(Tick - 282, 0, 31);

    // The source is the original $7F:E200 word, not the previous result.
    internal ushort Word(int index, ushort saved)
    {
        if ((uint)index >= 256)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (Tick < 0)
            return saved;
        if (Flash)
            return ushort.MaxValue;

        // $0400..047F skips bias and both ramps. $84:A97B eventually
        // rebuilds even these words from their three low components.
        if (index is >= 128 and < 192)
            return Tick < 353 ? saved : (ushort)(saved & 0x7FFF);

        // From white, each channel stops as soon as it reaches its saved
        // value. The remaining level is therefore a floor, not an offset.
        if (Tick >= 353)
            return Adjust(saved, 0, MapLevel);

        bool boss = index is >= 192 and < 208;
        if (boss && Tick >= 283)
            return (ushort)(BossRise * 0x0421);

        // $84:A6EE changes only red before the three flash pairs. At
        // $84:A855 and $84:A8B0 each channel saturates independently.
        int biased = (saved & 0xFFE0) | System.Math.Min(31, (saved & 31) + 7);
        if (Tick < 132)
            return (ushort)biased;
        return Adjust(biased, boss ? -MapLevel : MapLevel, 0);
    }

    private static ushort Adjust(int word, int add, int minimum)
    {
        int Channel(int shift) => System.Math.Clamp((word >> shift & 31) + add, minimum, 31) << shift;
        return (ushort)(Channel(0) | Channel(5) | Channel(10));
    }
}
