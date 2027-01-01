using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

internal readonly record struct X3FrostLaunch(ushort X, ushort Y, byte Pose, byte Flags);

internal readonly record struct X3FrostWindupVisit(int CpuMasterCycles, byte Resident,
    byte Cursor, byte Queue, ushort? Command);

/// <summary>US X3 $01:A683 setup and $01:A72E dry windup without impact.
/// Direct material reads, movement, contact, existing animation ticks
/// and the visibility check have their own clocks.</summary>
internal readonly record struct X3FrostWindupClock(ushort Page, byte Resident, byte Cursor, byte Queue)
{
    // $04:A407..A4C9 on the first free slot, including the new
    // firing strip. $A511 tests the dash latch even for special weapons.
    // The two callers replace different short paths in the action clock.
    internal static int FireCycles(bool recovering) =>
        5728 + (recovering ? 56 + 94 : 100);

    // $04:A32F to the return from $A3ED. Dispatch already owns
    // the indexed call at $8241.
    internal const int ChargedFire = 624 + 180 + 68 + 2274 + 444 + 114 +
        364 + 466 + 100 + 1002 + 92 + X3AnimationStart.BaseCycles + 42 + 368;

    // $01:BAC8 to $BB21. The first pose queues two graphics transfers.
    internal static int ChargedStart(bool right, bool negativeX, bool negativeY) =>
        520 + 1404 + (negativeX ? 18 : 0) + (negativeY ? 18 : 0) + (right ? 32 : 0) +
        44 + 416 + X3AnimationStart.BaseCycles + 62 + 1938 + 1188 + 32;

    internal const int InitialUploadCycles = 1852;

    private static int Start(bool right) => 2988 + (right ? 64 : 0);

    internal static int Anchored(bool right, bool negativeX, bool negativeY) =>
        Start(right) + 598 + (negativeX ? 18 : 0) + (negativeY ? 18 : 0) + (right ? 32 : 0);

    // $01:A702..A72D. The second request also clears the hit gate.
    internal static int UploadCycles(int pending) => pending switch
    {
        1 => 1868,
        0 => 1868 + 24,
        _ => throw new NotSupportedException("Expected one of the two pending shield requests.")
    };

    // $01:A702 excluding pending graphics transfers. The launch
    // branch owns the speed and collision descriptor changes.
    // The caller installs the flight strip separately.
    internal static int TickCycles(bool disabled, bool right, byte flags, byte previous, bool queued)
    {
        int work = 1154 + (disabled ? 38 : 0);
        return flags switch
        {
            0 => work,
            1 or 2 => work + 46 + (flags == previous ? 0 : queued ? 614 : 92),
            128 => work + (right ? 1282 : 1218),
            _ => throw new NotSupportedException("Unknown ordinary Frost Shield windup marker.")
        };
    }

    public X3FrostWindupVisit Advance(Span<byte> shot, X3FrostLaunch? launch, X3AnimationTick? tick, bool inside,
        ReadOnlySpan<byte> bank06, ReadOnlySpan<byte> bank39, ReadOnlySpan<byte> bank3F)
    {
        if (Page < 0x10D8 || Page >= 0x1318 || (Page - 0x10D8) % 64 != 0 || shot.Length != 64 ||
            shot[10] != 13 || shot[2] != 0 || shot[3] != 0 || bank06.Length != 0x8000 || (Queue & ~30) != 0)
            throw new NotSupportedException("Expected an ordinary Frost Shield windup.");

        int clocks;
        byte resident = Resident, cursor = Cursor;
        ushort? command = null;
        X3AnimationTick frame;
        if (launch is { } origin)
        {
            if (shot[1] != 0 || tick.HasValue || bank39.Length != 0x8000)
                throw new NotSupportedException("Unexpected Frost Shield setup.");
            clocks = Setup(shot, origin, bank39);
            frame = X3AnimationStart.Install(Page, 16, 0, bank3F, ref clocks);
            if (Resident == 0)
            {
                // Request $66, then $64 and $62 on the following visits.
                resident = 1;
                shot[56] = 1;
                cursor = unchecked((byte)(cursor + 8));
                clocks += InitialUploadCycles;
            }
        }
        else
        {
            if (shot[1] != 2 || shot[57] != 0 || shot[56] is >= 2 and < 128 ||
                tick is not { } current || current.Page != Page || current.Flags is not (0 or 1 or 2 or 128))
                throw new NotSupportedException("Unexpected Frost Shield tick.");
            clocks = 0;
            if (shot[56] < 128)
            {
                // Final upload clears the gate before the common DEC.
                cursor = unchecked((byte)(cursor + 8));
                clocks += UploadCycles(shot[56]);
                shot[56] = unchecked((byte)(shot[56] - 1));
                if (shot[56] == 255) shot[48] = 0;
            }
            bool disabled = shot[48] != 0;
            if (disabled) shot[48]--;
            bool right = (shot[17] & 64) != 0;
            frame = current;
            if ((current.Flags & 128) != 0)
            {
                // $A752 installs the flight script, acceleration, speed
                // cap and hit descriptor before the visibility test.
                shot[2] = 2;
                shot[58] = 0;
                shot[31] = unchecked((byte)(right ? -bank06[0x3A1C] : bank06[0x3A1C]));
                int cap = BinaryPrimitives.ReadInt16LittleEndian(bank06[0x3A26..]);
                Put(shot, 60, right ? -cap : cap);
                Put(shot, 62, 0);
                Put(shot, 32, 0xB9F4);
                frame = X3AnimationStart.Install(Page, 16, bank06[0x3A24], bank3F, ref clocks);
            }
            else if (current.Flags != 0 && shot[55] != current.Flags)
            {
                // $A9DE compares the whole flag byte to the last marker.
                byte request = bank06[0x3A2E + current.Flags - 1];
                if (request < 128) command = request;
            }
            clocks += TickCycles(disabled, right, current.Flags, shot[55], command.HasValue);
        }

        shot[1] = (byte)(inside ? 2 : 10);
        shot[15] = shot[55] = frame.Flags;
        shot[19] = frame.Timer;
        Put(shot, 20, frame.Pointer);
        shot[23] = frame.Pose;
        byte queue = command.HasValue ? (byte)((Queue + 2) & 30) : Queue;
        return new(clocks + (inside ? 0 : 40), resident, cursor, queue, command);
    }

    private static void Put(Span<byte> shot, int offset, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(shot[offset..], unchecked((ushort)value));

    private static int Setup(Span<byte> shot, X3FrostLaunch origin, ReadOnlySpan<byte> bank39)
    {
        shot[16] = shot[56] = 255;
        shot[18] = shot[24] = shot[30] = shot[41] = shot[42] = shot[57] = shot[59] = 0;
        shot[48] = 4;
        shot[22] = 16;
        shot[17] = (byte)((origin.Flags & 0x70) | 6);
        bool right = (shot[17] & 64) != 0;
        shot[31] = (byte)(right ? 16 : 240);
        Put(shot, 26, right ? 16 : -16);
        Put(shot, 28, 0);
        Put(shot, 32, 0xB9EA);
        Put(shot, 49, 0xE485);

        // $01:8B99. A missing anchor keeps the slot's old position.
        // Both signs and all three right-facing negations affect timing.
        int pair = bank39[0x1000 + (origin.Pose & 127)];
        if (pair == 0) return Start(right);
        int y = unchecked((sbyte)bank39[0x1064 + pair]);
        int x = unchecked((sbyte)bank39[0x1065 + pair]);
        Put(shot, 5, origin.X + (right ? -x : x));
        Put(shot, 8, origin.Y + y);
        return Anchored(right, x < 0, y < 0);
    }
}
