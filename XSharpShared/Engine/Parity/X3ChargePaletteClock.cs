using System;
using XSharp.Gameplay;

namespace XSharp.Engine.Parity;

internal readonly record struct X3ChargePaletteVisit(int CpuMasterCycles, byte Timer, byte Next,
    byte? Copied, bool Notify);

/// <summary>
/// X3 USA $04:AF13 through $04:AF66 on the player direct page.
/// Notify counts a command in the WRAM queue. No device is involved.
/// </summary>
internal readonly record struct X3ChargePaletteClock(byte Level, byte Timer, byte Next, byte Weapon,
    bool Zero, byte Chips, byte First, byte Second, byte Saber, byte Health, byte Logic)
{
    // $01:805B. Every reviewed player program copies one sixteen-word
    // record. The record includes the last word's untaken BNE.
    private const int Word = 56 + 46 + 4 * 14 + 54 + 22;
    private const int Copy = 424 + 248 + 548 + 16 * Word;

    // $04:B6D6. Only Buster and Hyper Charge test the extra chip row.
    private int Restore()
    {
        if (Zero) return 406 + Copy;
        if ((Weapon & 1) != 0 || Weapon > 0x12)
            throw new NotSupportedException("Unknown X3 player palette.");
        int clocks = 612 + Copy;
        if (Weapon is 0 or 0x12)
        {
            clocks += Weapon == 0 ? 54 : 80;
            if ((Chips & 0xF0) == 0xF0) clocks += 80 + Copy;
        }
        return clocks;
    }

    public X3ChargePaletteVisit Advance()
    {
        if (Level == 0) return new(162, Timer, Next, null, false);

        byte timer = Timer, next = Next;
        byte? copied = null;
        int clocks = 222; // Enabled DEC, BNE and ordinary final level check.
        byte selection = SnesChargePalette.Advance(ref timer, ref next, SnesChargePalette.Normal);
        if (next != Next)
        {
            if ((selection & 1) != 0 || selection > 14)
                throw new NotSupportedException("Unknown X3 charge pair.");
            copied = selection;
            // Nonzero words at $06:B3B4 select the biased copy at
            // $01:804A. A zero companion calls the restore path.
            clocks += SnesChargePalette.Highlight(selection) ? 462 + 76 + Copy : 304 + Restore();
        }

        // $AF42. Only a stored second shot or saber can reach the
        // health and logic tests, with the first stock flag clear.
        bool notify = false;
        if (Level == 1)
        {
            clocks += First != 0 ? 46 : 122;
            if (First == 0 && (Second | Saber) != 0)
            {
                clocks += 64;
                if ((Health & 127) != 0)
                {
                    clocks += 64;
                    notify = (Logic & 15) == 0;
                    if (notify) clocks += 72 + 466; // $01:802B with byte indexes.
                }
            }
        }
        return new(clocks, timer, next, copied, notify);
    }
}
