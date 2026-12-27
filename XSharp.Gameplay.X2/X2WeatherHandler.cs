using System.Buffers.Binary;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Upper WRAM used by the supported weather handler paths. Timer is the
/// word at $7F:CDB0 before decrement. Busy is $7F:CDA2 and HeadCode is
/// $7F:CD90 indexed by $7F:CDA0. An unknown byte can be omitted only
/// when the selected instructions skip its read.
/// </summary>
public readonly record struct X2WeatherQueueInput(ushort Timer, byte? Busy = null, byte? HeadCode = null)
{
    /// <summary>Read the inclusive $7F:CD90..CDB1 window.</summary>
    public static X2WeatherQueueInput FromUpperMemory(ReadOnlySpan<byte> queue)
    {
        if (queue.Length != 34)
            throw new ArgumentException("Expected the X2 weather queue at $7F:CD90..CDB1.", nameof(queue));
        byte head = queue[16];
        if (head >= 16)
            throw new NotSupportedException("Expected an X2 weather ring index.");
        return new(BinaryPrimitives.ReadUInt16LittleEndian(queue[32..]), queue[18], queue[head]);
    }
}

/// <summary>
/// Timing controls after an ordinary visit. The host owns the remaining
/// actor state, row payloads and descriptor publication.
/// </summary>
public readonly record struct X2WeatherControls(X2WeatherQueueInput Queue, byte Action, byte Phase,
    byte Transition, byte Hold, byte Toggle, ushort RowTimer);

public readonly record struct X2WeatherTiming(long HandlerReturn, int IntrinsicMasterCycles,
    ushort NextSeed, X2WeatherControls Next);

internal enum X2WeatherProgram : byte { Fade, Disable, Clear }

internal readonly record struct X2WeatherVisit(X2WeatherProgram Program, byte Region, bool Advance,
    bool Alternate, bool Reload, ushort NextSeed, X2WeatherControls Next)
{
    internal static X2WeatherVisit Plan(ReadOnlySpan<byte> memory, int owner, X2WeatherQueueInput queue)
    {
        if (queue.Timer is < 2 or > 600)
            throw new NotSupportedException("The X2 weather scan requires a known timer with no refresh request.");
        ushort x = BinaryPrimitives.ReadUInt16LittleEndian(memory[0x9DD..]);
        ushort y = BinaryPrimitives.ReadUInt16LittleEndian(memory[0x9E0..]);
        if (memory[0x1FAD] != 2 || memory[0x9DA] == 0x58 || x >= 0x1780 || y >= 0x400)
            throw new NotSupportedException("Expected an ordinary outdoor X2 weather visit.");

        // $FF29 advances once, even if $F7CB later finds the gate busy.
        ushort seed = X2NormalPlayerAdmission.NextSeed(
            BinaryPrimitives.ReadUInt16LittleEndian(memory[X2SceneMemory.SeedAddress..]));
        var slot = memory.Slice(owner, 32);
        if (!X2WeatherSelection.TrySelect(x, y, () => seed, out _, out byte region) ||
            region != slot[16] || region is not (0 or 3 or 6 or 24))
            throw new NotSupportedException("Expected an unchanged X2 low weather band.");
        byte action = slot[2], phase = slot[11], toggle = slot[15], transition = slot[30];
        ushort rows = BinaryPrimitives.ReadUInt16LittleEndian(slot[20..]);
        if (phase != slot[3] || slot[31] != 0 || transition > 12 || toggle > 1)
            throw new NotSupportedException("Unsupported X2 weather transition controls.");

        var next = queue with { Timer = (ushort) (queue.Timer - 1) };
        if (action == 0 && phase == 0)
        {
            // $F7C5 bypasses the busy gate. $F7F9 reads the upper ring.
            if (queue.HeadCode != 0)
                throw new NotSupportedException("Expected a known clear-weather successor.");
            return new(X2WeatherProgram.Clear, region, false, false, false, seed,
                new(next, 0, 4, transition, 19, 0, rows));
        }

        if (action != 2 || phase != 6 || queue.Busy != 1)
            throw new NotSupportedException("Expected the active X2 weather exit and a known busy gate.");
        if (transition == 12)
        {
            // $F96D clears the requests. The published $C4 is still live.
            return new(X2WeatherProgram.Disable, region, false, false, false, seed,
                new(next with { Busy = 0 }, 0, 0, transition, 0, toggle, rows));
        }
        if (rows is < 1 or > 5)
            throw new NotSupportedException("Expected the five-visit X2 weather row timer.");

        bool advance = (memory[0x9CC] & 3) == 0;
        if (advance) transition++;
        return new(X2WeatherProgram.Fade, region, advance, toggle == 1, rows == 1, seed,
            new(next, 2, 6, transition, 0, (byte) (toggle ^ 1), (ushort) (rows == 1 ? 5 : rows - 1)));
    }

    internal int IntrinsicMasterCycles
    {
        get
        {
            // $F6C9 entry, $FF03 band search and RNG, $F785 unchanged
            // region, $F806 dispatch and $F6CE ordinary return.
            int work = 486 + 588 + 208 * (Region / 3) + 376 + 230 + 206 + 174;
            if (Program == X2WeatherProgram.Clear)
                return work + 176 + 782; // $F7F9 and $F82B through the first hold decrement.
            work += 78 + 102; // $F7C7 busy and $F940 through CMP.
            if (Program == X2WeatherProgram.Disable)
                return work + 274; // $F96D

            // $F94C cadence, $F927 position and $FE93. The 33rd pair
            // repeats the first row. Every shift runs even on a zero word.
            work += 86 + (Advance ? 392 : 0) + 196 + 382;
            work += 33 * (788 + 114 * Next.Transition) - 6 + 124 + (Reload ? 116 : 0);
            // $FDDC emits six full headers and a terminal header. The
            // first full run takes the clamp. Both helpers test the page.
            return work + 232 + 6 * 540 + 18 + 546 + 164 + (Alternate ? 36 : 0);
        }
    }
}
