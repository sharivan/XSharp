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
