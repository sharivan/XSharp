using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3MainInput(ushort Held, ushort Previous, ushort Pressed, ushort Seed);

/// <summary>
/// Intrinsic CPU clocks from X3 USA $00:9987 to arrival at the normal
/// actor dispatcher $00:D957. Gate is $1F24, Pad is the raw word at $A8.
/// </summary>
internal readonly record struct X3MainInputClock(ushort Pad, byte Gate)
{
    public X3MainInput Advance(X3MainInput before, ReadOnlySpan<byte> bindings, out int clocks)
    {
        // 530 clocks outside the two calls and 376 for $04:BE35.
        // The taken inhibit branch saves 40 clocks and skips $00:E49E.
        clocks = 530 + 376;
        ushort seed = SnesRandom.NextSeed(before.Seed);
        if (Gate != 0)
        {
            clocks -= 40;
            return before with { Seed = seed };
        }

        var mapped = SnesControllerClock.Decode(Pad, before.Held, bindings);
        clocks += mapped.CpuMasterCycles;
        return new(mapped.Held, before.Held, mapped.Pressed, seed);
    }
}
