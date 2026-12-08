using System;
using XSharp.Serialization;

namespace XSharp.Engine;

public class RNG : ISerializable
{
    public const ushort INITIAL_SEED = 0x0D37; // Initial seed used by SNES MMX games.

    public ushort Value
    {
        get; private set;
    }

    /// <summary>Optional diagnostics for actual generator steps: previous seed and committed new seed. Reads and seed restoration do not notify.</summary>
    public event Action<ushort, ushort> Advanced;

    internal RNG(ushort seed = INITIAL_SEED)
    {
        UpdateSeed(seed);
    }

    public void Deserialize(ISerializer reader)
    {
        Value = reader.ReadUShort();
    }

    public void Serialize(ISerializer writer)
    {
        writer.WriteUShort(Value);
    }

    public void UpdateSeed(ushort seed)
    {
        Value = seed;
    }

    public ushort NextValue()
    {
        ushort previous = Value;
        // Verified against X2 USA $08:CB42..CB5B. Call scheduling belongs to the game/actors, not this generator.
        byte next_rng_H = (byte)(((3 * Value) >> 8) & 0xff);
        byte next_rng_L = (byte)((next_rng_H + Value) & 0xff);
        Value = (ushort)((next_rng_H << 8) | next_rng_L);
        Advanced?.Invoke(previous, Value);
        return Value;
    }

    /// <summary>Advance the same seed but return the original X1/X2 helper's
    /// full accumulator. XBA leaves the low byte of three times the old seed
    /// in B; this is not the high byte of the committed seed. Callers masking
    /// more than eight bits, such as Snowball debris, must retain that value.</summary>
    public ushort NextAccumulatorValue()
    {
        ushort previous = Value;
        ushort next = NextValue();
        return (ushort)(((3 * previous & 255) << 8) | (next & 255));
    }

    public ushort NextValue(ushort count)
    {
        return NextValue(0, count);
    }

    public ushort NextValue(ushort start, ushort end)
    {
        return (ushort)(start + Value % (end - start)); // This one will change the distribution by using modulus, but original game does the same thing.
    }

    public uint NextInt()
    {
        ushort hi = Value;
        ushort lo = NextValue();
        return (uint)(hi << 16) | lo;
    }

    public uint NextInt(uint count)
    {
        return NextInt(0, count);
    }

    public uint NextInt(uint start, uint end)
    {
        return start + NextInt() % (end - start);
    }

    public ulong NextLong()
    {
        uint hi = NextInt();
        uint lo = NextInt();
        return (ulong)(hi << 32) | lo;
    }

    public ulong NextLong(ulong count)
    {
        return NextLong(0, count);
    }

    public ulong NextLong(ulong start, ulong end)
    {
        return start + NextLong() % (end - start);
    }

    public float NextFloat()
    {
        return (float)Value / ushort.MaxValue;
    }
}
