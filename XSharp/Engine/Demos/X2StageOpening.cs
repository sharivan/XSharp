using System;
using System.Buffers.Binary;
using static XSharp.Engine.Demos.StageReadySequence;

namespace XSharp.Engine.Demos;

/// <summary>X2 US normal stage entrance after the camera fill.</summary>
public readonly record struct X2StageOpening
{
    private const int FirstScript = 0xC7D1;
    public int Remaining { get; }
    public bool HasReady => Remaining is > 0 and <= Allocated;
    public bool Enabled => Remaining is > 0 and <= FirstVisible;
    public int Brightness => Remaining > Allocated ? 0 : System.Math.Min(15, 1 + (Allocated - Remaining) / 2);
    public int Script { get; }
    public int Ticks { get; }
    public int Image { get; }

    /// <summary>Remaining hidden ticks of the initialized HUD task at $1D04.</summary>
    public int DisplayDelay => Remaining is > FirstVisible and < Allocated ? Remaining - FirstVisible - 1 : 0;

    /// <summary>Allocate the normal READY task as at $00:9868, before its first update.</summary>
    public static X2StageOpening BeginReady() => new(Allocated);

    /// <summary>One admitted READY visit. The terminal release leaves Remaining at zero.</summary>
    public X2StageOpening AdvanceReady()
    {
        if (!HasReady)
            throw new InvalidOperationException("No active READY task to advance.");
        return new(Remaining - 1);
    }

    internal X2StageOpening(int remaining)
    {
        Remaining = remaining;
        (Script, Ticks, Image) = StageReadySequence.At(remaining, FirstScript);
    }

    internal static int ReadRemaining(ReadOnlySpan<byte> ram)
    {
        // $00:9785 -> $00:984F. Intro, scripted arrivals and live players
        // have different dispatch paths. Only resume normal Maverick stages.
        if (ram.Length < 8192 || ram[0x1FAD] is < 1 or > 8 || ram[0x1FB2] != 0 ||
            ram[0xD0] != 2 || ram[0xD1] != 4 || ram[0xD2] != 2 || ram[0x9D9] != 0) return 0;
        var ready = ram.Slice(0x1CF8, 32);
        if (ram[0xD3] == 1 && ready[0] != 0 && ready[10] == 10)
            return ready[1] switch
            {
                0 => Allocated,
                1 => StageReadySequence.ReadRemaining(ready, FirstScript),
                _ => 0
            };

        if (ram[0xD3] != 0 || ready[0] != 0 || ram[0x1FAD] != 1 || ram[0x1FAE] != 0 ||
            ram[0x1F18] != 0 || ram[0xB4] != 0) return 0;
        int music = RemainingMusicTransfer(ram);
        return music > 0 ? Allocated + music : 0;
    }

    // $00:9846 -> $00:8465 uploads Moth's instrument banks then cue $12.
    // During the $00:83DF byte loop the interrupt stack holds Y, X and PC.
    // X counts bytes still outstanding. Y can be one byte ahead of X.
    private static int RemainingMusicTransfer(ReadOnlySpan<byte> ram)
    {
        const int bytesPerTick = 382;
        const int sequence = 1934;
        const int lastBank = 12 + 548;
        const int largeSample = 5896;
        if (ram.Slice(0x30, 8).SequenceEqual<byte>([2, 1, 0xD7, 0x81, 0x38, 1, 0x3F, 1]) &&
            ram.Slice(0x139, 5).SequenceEqual<byte>([0x35, 0x8A, 0, 0x40, 0x96])) return 1;
        if (!ram.Slice(0x30, 8).SequenceEqual<byte>([3, 0, 0xD7, 0x81, 0x38, 1, 0x3F, 1]) ||
            !ram.Slice(0x13C, 2).SequenceEqual<byte>([0x3D, 0x96])) return 0;

        if (ram[2] == 0xFA && ram[0] == 0x12 && ram[0x12] == 0x0A && ram[0x13B] != 0x12)
        {
            if (ram.Slice(0x132, 10).SequenceEqual<byte>([0xF4, 7, 0xFF, 0xFF, 0xAA, 0xBB, 0x25, 0xCA, 0x83, 0xCC]))
                return (sequence + bytesPerTick - 1) / bytesPerTick;
            int left = RemainingBlock(ram[0x132..], 0xF86, sequence);
            return (left + bytesPerTick - 1) / bytesPerTick;
        }
        if (!ram.Slice(0x136, 2).SequenceEqual<byte>([0x97, 0x84]) ||
            !ram.Slice(0x139, 3).SequenceEqual<byte>([0x74, 0x84, 0x12])) return 0;

        // The direct page can already identify the next bank while the
        // saved stack still belongs to the previous transfer.
        var stack = ram[0x12C..];
        int sample, pending;
        switch (ram[0], ram[2], ram[0x138], ram[0x12])
        {
            case (0x53, 0xF9, 0x29, 0x0B) when ram[0x135] == 9:
                sample = RemainingBlock(stack, 0x4909, 2260);
                pending = largeSample + lastBank + sequence;
                break;
            case (0x53, 0xF9, 0x29, 0x0B or 0x0C) when ram[0x135] == 0:
            case (0x5A, 0xF9, 0x2A, 0x0C):
                sample = RemainingBlock(stack, 0x8AC0, largeSample);
                pending = lastBank + sequence;
                break;
            case (0x12, 0xFA, 0x2A, 0x0A):
                sample = RemainingBlock(stack, 0x3755, 548);
                pending = sequence;
                break;
            default:
                return 0;
        }
        return sample == 0 ? 0 : 1 + (sample + pending + bytesPerTick - 1) / bytesPerTick;
    }

    private static int RemainingBlock(ReadOnlySpan<byte> stack, int end, int size)
    {
        int cursor = BinaryPrimitives.ReadUInt16LittleEndian(stack);
        int count = BinaryPrimitives.ReadUInt16LittleEndian(stack[2..]);
        int pc = BinaryPrimitives.ReadUInt16LittleEndian(stack[7..]);
        if (pc is not (0x83DF or 0x83EB or 0x83EE) || count < 1 || count > size) return 0;
        return cursor < 0x8000 && ((cursor + count - end) & 0x7FFF) == (pc == 0x83DF ? 0 : 1) ? count : 0;
    }
}
