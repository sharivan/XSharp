using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Demos;

internal interface IStageReady
{
    int Remaining { get; }
    bool HasReady { get; }
    bool Enabled { get; }
    int Script { get; }
    int Ticks { get; }
    int Image { get; }
}

/// <summary>Common READY program at X1 $AF:AF76, X2 $2F:C7D1 and X3 $3F:AAC4.</summary>
internal static class StageReadySequence
{
    internal const int X2X3Address = 0x1CF8;
    private const int LastEntry = 24;
    private const int Delay = 32;
    internal const int Terminal = 1;
    internal const int FirstVisible = 12 * 2 + 10 + 12 * 8;
    internal const int Allocated = FirstVisible + Delay + 2;

    // The initial reservation does not consume the hidden delay.
    internal static int HiddenTicks(int remaining) =>
        remaining is > FirstVisible and < Allocated ? remaining - FirstVisible - 1 : 0;

    // $AF:AF76..AFC1. The terminal opcode repeats image 12 once before
    // $81:F091 releases the HUD. The first update consumes its own tick.
    private static int Duration(int entry) => entry < 12 ? 2 : entry == 12 ? 10 : 8;

    internal static (int Script, int Ticks, int Image) At(int remaining, int firstScript)
    {
        if (remaining <= 0 || remaining >= Allocated) return default;

        int entry = LastEntry + 1;
        int ticks = 8;
        if (remaining > Terminal)
        {
            ticks = System.Math.Min(remaining, FirstVisible + 1) - Terminal;
            entry = LastEntry;
            while (ticks > Duration(entry))
                ticks -= Duration(entry--);
        }
        int image = entry <= 12 ? entry : entry == LastEntry + 1 ? 12 : 12 + (entry & 1);
        return (firstScript + 3 * entry, ticks, image);
    }

    internal static int ReadRemaining(ReadOnlySpan<byte> effect, int firstScript)
    {
        if (effect[0x16] != 0x19)
            return 0;
        int cursor = BinaryPrimitives.ReadUInt16LittleEndian(effect[0x14..]) - firstScript;
        int ticks = effect[0x13];
        if (cursor == (LastEntry + 1) * 3 && ticks == 8)
            return Terminal;
        if (cursor < 0 || cursor > LastEntry * 3 || cursor % 3 != 0)
            return 0;
        int entry = cursor / 3;
        if (ticks == 0 || ticks > Duration(entry))
            return 0;
        if (entry == 0)
        {
            int wait = effect[0x0C];
            if (wait > Delay || wait != 0 && ticks != 2)
                return 0;
            ticks += wait;
        }
        for (int i = entry + 1; i <= LastEntry; i++)
            ticks += Duration(i);
        return ticks + Terminal;
    }
}
