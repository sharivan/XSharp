using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Original shared emitters called by the introductory and destruction controls.</summary>
internal static class CannonDriverEffects
{
    internal static void Burst(Vector origin, byte tick, Func<ushort> random, Action<Vector> effect, Action<byte> sound)
    {
        // $08:E10B: voice RNG precedes positional RNG; allocation comes last.
        if ((tick & 15) == 0)
            sound((byte) CannonDriver.Data.Art.OriginalAnimation.Read(0x06B094 + (random() & 1), true));
        if ((tick & 7) == 0)
        {
            int x = origin.X.Floor() - 31 + (random() & 31), y = origin.Y.Floor() - 31 + (random() & 31);
            effect((unchecked((short) x), unchecked((short) y)));
        }
    }

    internal static void Ambient(Vector origin, byte tick, Func<bool> allocate, Func<ushort> random, Action<Vector> configure)
    {
        // $03:909E -> B5C4: allocation precedes RNG, unlike the burst emitter.
        // The emitted small object is type 10/subtype 14, state 10, flags 34,
        // horizontal speed 0 and upward speed 0180. Both coordinate biases use 1A.
        if ((tick & 3) != 0 || !allocate())
            return;
        int x = origin.X.Floor() - 26 + (random() & 28), y = origin.Y.Floor() - 26 + (random() & 28);
        configure((unchecked((short) x), unchecked((short) y)));
    }
}
