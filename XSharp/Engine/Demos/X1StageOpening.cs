using System;
using System.Buffers.Binary;

using XSharp.Engine.Timing;

namespace XSharp.Engine.Demos;

/// <summary>X1 stage task before gameplay, measured in accepted video inputs.
/// A paused host or an extra presentation never advances the task.</summary>
public readonly record struct X1StageOpening
{
    private const int FirstScript = 0xAF76;
    private const int LastEntry = 24;
    private const int Delay = 32;
    private const int RowHeight = 32;
    private const int FillHeight = 256;
    private const int FillTicks = FillHeight / RowHeight + 1;
    private const int Terminal = 1;
    private const int FirstVisible = 12 * 2 + 10 + 12 * 8;
    private const int Allocated = FirstVisible + Delay + 2;
    private static readonly int Music = X1TransferBudget.ForIntroMusic(0x11).HeldTicks;
    private static readonly int Fill = Allocated + Music;
    private static readonly int Graphics = Fill + FillTicks;

    public int Remaining { get; }
    public int Phase => Remaining > Fill ? 0 : Remaining > 0 ? 2 : 4;
    public int Step => Remaining > Fill || HasReady ? 1 : 0;
    public bool HasReady => Remaining is > 0 and <= Allocated;
    // $80:99D7 fills 32-pixel bands from above. The Intro marker at
    // y=368 enters at scroll y=128 (bottom probe +240) and waits for
    // the first small-effect dispatch, one tick after READY allocation.
    public bool HasHighwayMarker => Remaining >= Allocated &&
        Remaining <= Fill + 1 + (FillHeight - (368 - 240)) / RowHeight;
    public bool Initialized => HasReady && Remaining < Allocated;
    public int DelayTicks => Initialized ? System.Math.Max(0, Remaining - FirstVisible - 1) : 0;
    public bool Enabled => Remaining is > 0 and <= FirstVisible;
    public bool ForcedBlank => Remaining > Allocated;
    public int Brightness => ForcedBlank ? 0 : System.Math.Min(15, 2 + (Allocated - Remaining) / 2);
    public int Script { get; }
    public int Ticks { get; }
    public int Image { get; }
    public int ScrollOffset => Remaining > Fill && Remaining <= Graphics
        ? -RowHeight * (Remaining - Fill - 1) : 0;

    // $AF:AF76..AFC1. The terminal opcode repeats image 12 once before
    // $81:F091 releases the HUD. The first update consumes its own tick.
    private static int Duration(int entry) => entry < 12 ? 2 : entry == 12 ? 10 : 8;

    internal X1StageOpening(int remaining)
    {
        Remaining = remaining;
        if (!Initialized)
            return;

        int entry = LastEntry + 1;
        int ticks = 8;
        if (remaining > Terminal)
        {
            ticks = System.Math.Min(remaining, FirstVisible + 1) - Terminal;
            entry = LastEntry;
            while (ticks > Duration(entry))
                ticks -= Duration(entry--);
        }
        Ticks = ticks;
        Script = FirstScript + 3 * entry;
        Image = entry <= 12 ? entry : entry == LastEntry + 1 ? 12 : 12 + (entry & 1);
    }

    // $80:9976 -> $80:9D9E -> $80:B577. The saved task stack identifies
    // the interrupted resource call. Reject other blank screens and stages
    // whose graphics queues and music costs have not been established.
    internal static bool LoadingIntro(ReadOnlySpan<byte> ram) =>
        ram[0x1F7A] == 0 && ram[0x1F82] == 0 && ram[0xB3] == 0x80 &&
        ram[0xD2] == 4 && ram[0xD3] == 0 && ram[0xD4] == 1 &&
        ram[0x1F08] == 0 && ram[0x1F09] == 0 &&
        ram.Slice(0x30, 8).SequenceEqual<byte>([0x02, 0x01, 0x2C, 0x85, 0x2C, 0x01, 0x3F, 0x01]) &&
        ram.Slice(0x138, 8).SequenceEqual<byte>([0xFD, 0x9D, 0xB9, 0x99, 0xDD, 0x94, 0x5A, 0x8C]);

    internal static int ReadRemaining(ReadOnlySpan<byte> ram)
    {
        if (LoadingIntro(ram))
            return Graphics + X1TransferBudget.IntroGraphicsTicks;
        if (ram[0xD3] != 2)
            return 0;
        if (ram[0xD4] == 1 && ram[0x1CE8] != 0 && ram[0x1CE9] == 0 && ram[0x1CF2] == 0x0A)
            return Allocated;
        if (ram[0x1CFE] != 0x19)
            return 0;
        int cursor = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1CFC..]) - FirstScript;
        int ticks = ram[0x1CFB];
        if (cursor == (LastEntry + 1) * 3 && ticks == 8)
            return Terminal;
        if (cursor < 0 || cursor > LastEntry * 3 || cursor % 3 != 0)
            return 0;
        int entry = cursor / 3;
        if (ticks == 0 || ticks > Duration(entry))
            return 0;
        if (entry == 0)
        {
            int wait = ram[0x1CF4];
            if (wait > Delay || wait != 0 && ticks != 2)
                return 0;
            ticks += wait;
        }
        for (int i = entry + 1; i <= LastEntry; i++)
            ticks += Duration(i);
        return ticks + Terminal;
    }
}
