using System;
using static XSharp.Engine.Demos.StageReadySequence;

using XSharp.Engine.Timing;

namespace XSharp.Engine.Demos;

/// <summary>X1 stage task before gameplay, measured in accepted video inputs.
/// A paused host or an extra presentation never advances the task.</summary>
public readonly record struct X1StageOpening : IStageReady
{
    internal const int ReadyAddress = 0x1CE8;
    private const int FirstScript = 0xAF76;
    private const int RowHeight = 32;
    private const int FillHeight = 256;
    private const int FillTicks = FillHeight / RowHeight + 1;
    private static readonly int Music = X1TransferBudget.ForIntroMusic(0x11).HeldTicks;
    private static readonly int Fill = Allocated + Music;
    private static readonly int Graphics = Fill + FillTicks;

    public int Remaining { get; }
    public int Phase => Remaining > Fill ? 0 : Remaining > 0 ? 2 : 4;
    public int Step => Remaining > Fill || HasReady ? 1 : 0;
    public bool HasReady => Remaining is > 0 and <= Allocated;
    // The scan that starts the blocking transfer has already advanced.
    // Continuations, including the return before READY allocation, have not.
    internal bool ContinuesTask => Remaining > Graphics
        ? X1TransferBudget.IntroGraphicsContinuesTask(Graphics + X1TransferBudget.IntroGraphicsTicks - Remaining)
        : Remaining > Allocated && Remaining < Fill;
    // $80:99D7 fills 32-pixel bands from above. The Intro marker at
    // y=368 enters at scroll y=128 (bottom probe +240) and waits for
    // the first small-effect dispatch, one tick after READY allocation.
    public bool HasHighwayMarker => Remaining >= Allocated &&
        Remaining <= Fill + 1 + (FillHeight - (368 - 240)) / RowHeight;
    public bool Initialized => HasReady && Remaining < Allocated;
    public int DelayTicks => StageReadySequence.HiddenTicks(Remaining);
    public bool Enabled => Remaining is > 0 and <= FirstVisible;
    public bool ForcedBlank => Remaining > Allocated;
    public int Brightness => ForcedBlank ? 0 : System.Math.Min(15, 2 + (Allocated - Remaining) / 2);
    public int Script { get; }
    public int Ticks { get; }
    public int Image { get; }
    public int ScrollOffset => Remaining > Fill && Remaining <= Graphics
        ? -RowHeight * (Remaining - Fill - 1) : 0;

    internal X1StageOpening(int remaining)
    {
        Remaining = remaining;
        (Script, Ticks, Image) = StageReadySequence.At(remaining, FirstScript);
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
        if (ram[0xD4] == 1 && ram[ReadyAddress] != 0 && ram[ReadyAddress + 1] == 0 && ram[ReadyAddress + 10] == 0x0A)
            return Allocated;
        return StageReadySequence.ReadRemaining(ram[ReadyAddress..], FirstScript);
    }
}
