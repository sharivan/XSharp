using System;

namespace XSharp.Engine.Parity;

/// <summary>
/// X3 USA $04:804B to $8054. Each cost includes its JSR and RTS. When
/// the selector enters the weapon list, only the two following guards
/// are priced here, using the selection at $804E.
/// </summary>
internal readonly record struct X3PlayerShoulderClock(
    byte Action, byte Weapon, byte Active, byte Held37, byte Pressed3A, byte Charge, byte Blink,
    byte Lock6E, byte Flags7E, byte LockAA, byte Delay, byte Zero, byte Gate1F36, byte Gate1F45,
    byte Gate1F71, byte CursorCount, byte FangCount, byte CursorEnergy, byte FangEnergy)
{
    public int Selection(out byte delayAfter)
    {
        delayAfter = Delay;
        if (Delay != 0)
        {
            delayAfter--;
            return 178;
        }
        if (Zero != 0) return 192;
        if (Gate1F36 != 0) return 240;
        if (Lock6E != 0) return 286;
        if (Active != 0) return 332;
        if (LockAA != 0) return 378;
        if ((Flags7E & 1) != 0) return 438;
        if (Gate1F45 != 0) return 486;
        if (Action == 0x18) return 548;
        if (Action == 0x42) return 580;
        if ((Pressed3A & 0x30) != 0)
            throw new NotSupportedException("Weapon list changes need the scan, cleanup and transfer calls.");
        return 748;
    }

    // $04:AFBF. The caller supplies the old selector, while Cursor and Fang
    // read the one installed at $804E. Only the reviewed sparse scans can
    // skip $14 and $12. Neither the list nor its later DMA is a pose upload.
    public int Change(byte old, byte held, bool arms)
    {
        if ((this with { Pressed3A = 0 }).Selection(out _) != 748)
            throw new NotSupportedException("A vetoed selector cannot install a new weapon.");

        const int call = 46;
        const int reset = 138 + 680 + 5576 + 120; // $B045, $AD76 and the first palette.
        const int loadFang = 168 + 6194 + 94;     // $B058 calls $00:872F.
        const int loadShield = 168 + 2810 + 94;
        const int confirm = 46 + 176 + 42 + 5312 + 68 + 5750; // $B06E through the final palette.
        return (old, Weapon, held & 0x30, Pressed3A & 0x30, Charge, Blink) switch
        {
            (0, 16, 32, 32, 0, _) => call + 734 + 110 + 220 + 266 + 250 + reset + loadFang + confirm,
            (16, 14, 32, 32, 0, _) => call + 734 + 110 + 250 + reset + loadShield + confirm,
            (14, 16, 16, 16, 10, 1) => call + 694 + 78 + 110 + 228 + 98 + loadFang + confirm,
            (16, 0, 48, 32, 10, 1) => call + 632 + 46 + 110 + 100 + confirm + 102 + (arms ? 62 : 0) + 54,
            _ => throw new NotSupportedException("Unreviewed shoulder scan or charge cleanup.")
        };
    }

    // The cursor reads the absolute action byte. Fang uses direct
    // page and checks the active projectile count before +$58.
    public int Cursor()
    {
        if (Action == 0x2C) return 158;
        if (Weapon != 4) return 220;
        if (Charge == 0) return 266;
        if (Blink != 1) return 328;
        return EmptyMeter(542, CursorCount, CursorEnergy);
    }

    public int Fang()
    {
        if (Action == 0x2C) return 156;
        if (Weapon != 0x10) return 218;
        if (Active != 0) return 264;
        if (Charge == 0) return 310;
        if (Blink != 1) return 372;
        return EmptyMeter(586, FangCount, FangEnergy);
    }

    private int EmptyMeter(int held, byte count, byte energy)
    {
        // BIT $37 tests bit zero with A still equal to one. Only a
        // clear bit reads the global gate. Meter flags are not energy.
        bool readGate = (Held37 & 1) == 0;
        if ((readGate && Gate1F71 != 0) || count != 0 || (energy & 0x3F) != 0)
            throw new NotSupportedException("Charge cancellation, count handlers and allocations need separate clocks.");
        return held + (readGate ? 42 : 0);
    }
}
