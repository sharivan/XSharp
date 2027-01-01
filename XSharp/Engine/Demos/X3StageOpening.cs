using System;
using System.Buffers.Binary;
using static XSharp.Engine.Demos.StageReadySequence;

namespace XSharp.Engine.Demos;

/// <summary>X3 US loading, camera fill and READY. One tick per accepted movie input.</summary>
public readonly record struct X3StageOpening : IStageReady
{
    private const int FirstScript = 0xAAC4;
    private const int RowHeight = 32;
    private const int FillHeight = 256;

    // $00:84CA, Catfish cue $2B. $06:8152 orders banks $4D, $4F,
    // $51, $5C before the sequence. Costs include acknowledgement.
    private const int Music = 6 + 6 + 18 + 2 + 5;
    private const int Fill = Allocated + Music;
    private const int Graphics = Fill + FillHeight / RowHeight + 1;
    // $00:B1FC, group 0. Decode and upload $3F, $28, $11, $C6.
    private const int ObjectPages = (2 + 1) + (4 + 3) + (4 + 3) + (2 + 2);
    private const int FinishGraphics = 1 + ObjectPages + 1 + 3;

    public int Remaining { get; }
    public int Phase => Remaining > Fill ? 0 : Remaining > 0 ? 2 : 4;
    public bool HasReady => Remaining is > 0 and <= Allocated;
    public bool Enabled => Remaining is > 0 and <= FirstVisible;
    public int Brightness => Remaining > Allocated ? 0 : System.Math.Min(15, 1 + (Allocated - Remaining) / 2);
    public int ScrollOffset => Remaining > Fill && Remaining <= Graphics
        ? -RowHeight * (Remaining - Fill - 1) : 0;
    public int Script { get; }
    public int Ticks { get; }
    public int Image { get; }
    // $00:DE43 scans descending rows only after the initial camera lift.
    internal int CameraFillStep => Remaining is > Fill and < Graphics ? RowHeight : 0;
    internal bool AwaitingCameraFill => Remaining > Fill + 1;
    internal bool DispatchEffects => Remaining < Allocated;

    // $00:8108 advances $09CB once per task scan. The last graphics
    // transfer spans two inputs. $00:84CA then runs the entire music
    // transfer in its first scan, yielding before READY is allocated.
    internal bool StartsTask => Remaining != Graphics + 1 && (Remaining >= Fill || Remaining <= Allocated);

    internal X3StageOpening(int remaining)
    {
        Remaining = remaining;
        (Script, Ticks, Image) = StageReadySequence.At(remaining, FirstScript);
    }

    internal static int ReadRemaining(ReadOnlySpan<byte> ram)
    {
        // Only the Catfish start has a verified handoff to the normal teleport.
        // Other openings can dispatch a cutscene instead (e.g. $04:811B).
        if (ram[0x1FAE] != 5 || ram[0x1FB5] != 0 ||
            ram[0xD1] != 4 || ram[0xD3] != 1 || ram[0x9D9] != 0) return 0;
        if (ram[0xD2] == 2)
        {
            var ready = ram.Slice(X2X3Address, 32);
            if (ready[0] == 0 || ready[10] != 10) return 0;
            return ready[1] switch
            {
                0 => Allocated,
                1 => StageReadySequence.ReadRemaining(ready, FirstScript),
                _ => 0
            };
        }

        // $00:9B3C -> $00:A2BC -> $00:B47A waits for the $0A decoder.
        // Other checkpoints and transfer groups have distinct costs.
        if (ram[0xD2] != 0 || ram[0x1F18] != 0 ||
            ram[0x1FB6] != 0 || ram[0x98] != 0x0A ||
            !ram.Slice(0x30, 8).SequenceEqual<byte>([2, 1, 0xDA, 0x81, 0x32, 1, 0x3F, 1]) ||
            !ram.Slice(0x136, 10).SequenceEqual<byte>([0x9D, 0xB4, 0xBE, 0xA2, 0x3E, 0x9B, 0x8B, 0x99, 0x68, 0x88]))
            return 0;

        // $00:B730 counts down output bytes at $FB. Only resume known
        // yield boundaries, since the compressed source has variable cost.
        int decode = BinaryPrimitives.ReadUInt16LittleEndian(ram[0xFB..]) switch
        {
            0x337 when ram[0xF5] == 1 => 2,
            0x104 when ram[0xF5] == 1 => 1,
            0 when ram[0xF5] == 0 => 0,
            _ => -1
        };
        return decode < 0 ? 0 : Graphics + FinishGraphics + 1 + decode;
    }
}
