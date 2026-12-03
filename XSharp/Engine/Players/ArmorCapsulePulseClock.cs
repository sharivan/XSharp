namespace XSharp.Engine.Players;

/// <summary>Counter arithmetic shared by X1 CE53/CEF3, X2 29:96D1/9771
/// and X3 C46F/C520.
/// Callers retain their source-specific fields, palette bases and serialized
/// type identities. Allocation, RNG, emitted positions and ownership stay local.</summary>
internal static class ArmorCapsulePulseClock
{
    internal static bool Particles(ref byte growth, ref byte remaining, ref byte growthRemaining, bool receding)
    {
        if (--remaining != 0) return false;
        remaining = (byte)(9 - growth);
        if (--growthRemaining == 0)
        {
            if (receding) { if (growth != 1) growth--; growthRemaining = 1; }
            else { if (growth != 7) growth++; growthRemaining = 3; }
        }
        return true;
    }

    internal static ushort? Palette(ref byte period, ref byte remaining, ref byte cycleRemaining,
        ref byte frame, bool receding, ushort resourceBase)
    {
        if (--remaining != 0) return null;
        remaining = period;
        if (--cycleRemaining == 0)
        {
            cycleRemaining = 3;
            if (receding) { if (period != 8) period++; }
            else if (period != 1) period--;
        }
        frame = (byte)((frame + 1) & 3);
        return (ushort)(resourceBase + frame * 2);
    }
}
