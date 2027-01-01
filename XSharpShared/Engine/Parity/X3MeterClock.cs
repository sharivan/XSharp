using System;

namespace XSharp.Engine.Parity;

/// <summary>Meter bytes at $03:8DAE. Health and energy include their status bits.</summary>
internal readonly record struct X3MeterWork(int CpuMasterCycles, byte Health, byte VehicleHealth, byte Energy,
    byte HealthMode, byte WeaponMode, ushort ReservedSprites, byte ReservedBytes)
{
    // $04:B028 selects the hide pass on return to the buster. It
    // persists until $04:B058 starts the selected weapon's display.
    // $03:91BC only retires an unselected setup pass.
    internal static (byte Dispatch, byte AfterDraw) SelectWeapon(byte previous, byte current, byte mode)
    {
        if (previous != current)
            mode = current == 0 ? (byte)4 : (byte)0;
        return (mode, mode == 0 && current == 0 ? (byte)6 : mode);
    }
}

internal readonly record struct X3MeterTaskResume(X3MeterWork Meters, X3SpriteTaskResume Sprites);

internal ref partial struct X3TaskReturnClock
{
    /// <summary>
    /// Ordinary X3 USA task at $00:DD59. Follow the three meter calls, the
    /// sprite lists and the next pad poll. No active boss, HDMA or game over.
    /// The input is read-only. The reservation and updated meter values are
    /// returned separately from the later sprite and task timings.
    /// </summary>
    public static X3MeterTaskResume ResumeFromMeters(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> tilePayloads, X3PadSample admitted, X3PadSample discarded = default,
        X3Cx4BusyReads waits = default, bool? portReady = null, X3Cx4Program? program = null)
    {
        var path = new X3TaskReturnClock(clock, memory, discarded.First, discarded.Second, Entry.Meters, 0x139);
        var transfers = path.PlanNormal(tilePayloads, admitted, portReady);
        int records = path.ValidateLists(waits, program);
        path.ValidateMeters();
        var meters = path.Meters();
        return new(meters, path.SubmitSprites(records, waits, transfers, admitted, program, meters.ReservedSprites & 255));
    }

    private void ValidateMeters()
    {
        byte hp = memory[0x9FF], capacity = memory[0x1FD2];
        byte lifeMode = memory[0x1F22], armMode = memory[0x1F23], selected = memory[0xA0B];
        if (Word(0x1F1F) != 0 || (hp & 127) == 0 || lifeMode > 12 || armMode > 6 ||
            selected > 18 || ((lifeMode | armMode | selected) & 1) != 0 ||
            (lifeMode is 0 or 2 && capacity is < 1 or > 32))
            throw new NotSupportedException("Expected live X3 player meters with ordinary selection and no boss bar.");
    }

    private X3MeterWork Meters()
    {
        int start = cpu;
        byte hp = memory[0x9FF], vehicleHealth = memory[0xCEF], capacity = memory[0x1FD2];
        byte lifeMode = memory[0x1F22], armMode = memory[0x1F23], selected = memory[0xA0B];
        Step(0x038DA0, 62, stackDelta: -3); // JSL
        Step(0x038DA1, 22, stackDelta: -1); // PHP
        Step(0x038DA3, 22, 6);
        Step(0x038DA5, 22, 6);
        ReadOnlySpan<int> health = [0x9005, 0x904E, 0x9181, 0x9194, 0x919E, 0x9109, 0x9155];
        MeterDispatch(0x038FED, 0x030000 + health[lifeMode / 2]);
        switch (lifeMode)
        {
            case 0:
            case 2:
                hp = HealthMeter(hp, capacity, false, lifeMode == 0);
                break;
            case 10:
            case 12:
                if (lifeMode == 10)
                    hp &= 127; // $9118 TRB clears the player's refresh request.
                vehicleHealth = HealthMeter(vehicleHealth, 32, true, lifeMode == 10);
                break;
            case 4:
                HideMeter(0x039181);
                ReserveMeter(0x039194);
                break;
            case 6:
                ReserveMeter(0x039194);
                break;
        }
        Step(0x038DA8, 42, 6, stackDelta: 2);
        ReadOnlySpan<int> weapon = [0x91B1, 0x91FB, 0x92AB, 0x92AA];
        MeterDispatch(0x03919F, 0x030000 + weapon[armMode / 2]);
        byte energy = memory[0x1FBA + selected];
        if (armMode is 0 or 2)
            energy = WeaponMeter(energy, selected, ref armMode);
        else if (armMode == 4)
            HideMeter(0x0392AB);
        Step(0x038DAB, 42, 6, stackDelta: 2);

        Step(0x0392BF, 46, stackDelta: -2);
        Step(0x0392C2, 40);
        Step(0x0392BE, 22, 6); // No boss owner, return through the preceding RTS.
        Step(0x038DAE, 42, 6, stackDelta: 2);
        return new(cpu - start, hp, vehicleHealth, energy, lifeMode, armMode,
            lifeMode == 8 ? Word(0xE4) : (ushort)16, lifeMode == 8 ? memory[0xE6] : (byte)4);
    }

    private void MeterDispatch(int pc, int target)
    {
        Step(pc, 46, stackDelta: -2);
        Step(pc + 2, 16);
        Step(pc + 3, 20, 6);
        Step(pc + 6, 32);
        Step(pc + 7, 14, 6, implied: true);
        Step(target, 46);
    }

    private void ReserveMeter(int pc)
    {
        Step(pc + 2, 16);
        Step(pc + 4, 24);
        Step(pc + 6, 24);
        Step(pc + 8, 16);
        Step(pc + 10, 24);
    }

    private void HideMeter(int pc)
    {
        Step(pc + 3, 24);
        for (int i = 7; i >= 0; i--)
        {
            Step(pc + 5, 16);
            Step(pc + 8, 38);
            MeterStride(pc + 8);
            if (i != 0) Step(pc + 3, 22, 6);
            else Step(pc + 14, 16);
        }
        Step(pc + 16, 16);
        Step(pc + 19, 32);
    }

    private void MeterStride(int pc)
    {
        // Four consecutive INX (or DEX on hide) can each yield separately.
        for (int i = 1; i <= 4; i++)
            Step(pc + i, 14, 6, implied: true);
    }

    private void ClearMeter(int pc, bool weapon)
    {
        Step(pc + 3, 24); // LDX #0
        int count = weapon ? 9 : 16;
        for (int i = 0; i < count; i++)
        {
            for (int field = 0; field < 4; field++)
            {
                Step(pc + 5 + field * 5, weapon && field == 3 ? 24 : 16);
                Step(pc + 8 + field * 5, 38);
            }
            MeterStride(pc + 23);
            Step(pc + 30, 24);
            if (i + 1 < count) Step(pc + 3, 22, 6);
            else Step(pc + 32, 16);
        }
        Step(pc + 34, 16);
        Step(pc + 37, 32);
        Step(pc + 39, 16);
        Step(pc + 42, 32);
    }

    private byte HealthMeter(byte value, byte capacity, bool dedicated, bool initial)
    {
        if (initial)
        {
            ReserveMeter(dedicated ? 0x039109 : 0x039005);
            int start = dedicated ? 0x039113 : 0x03900F;
            Step(start + 2, 16);
            Step(start + 5, 46, mode: X3DialogueWindow.Addressing.ModifyAbsolute); // TSB
            if (dedicated) Step(0x03911B, 46, mode: X3DialogueWindow.Addressing.ModifyAbsolute); // TRB
            int pc = dedicated ? 0x03911B : 0x039014;
            Step(pc + 2, 16);
            Step(pc + 5, 32);
            Step(pc + 8, 32);
            Step(pc + 11, 32);
            Step(pc + 13, 16);
            Step(pc + 16, 32);
            ClearMeter(pc + 16, false);
            value |= 128;
        }

        ReserveMeter(dedicated ? 0x039155 : 0x03904E);
        int load = dedicated ? 0x039161 : 0x03905B;
        Step(load, dedicated ? 16 : 32);
        Step(load + 2, 24);
        Step(load + 4, 16);
        Step(load + 6, 24);
        Step(load + 8, 16);
        Step(load + 10, 24);
        Step(load + 13, 32);
        if ((value & 128) == 0)
        {
            Step(load + 15, 16);
            Step(0x039194, 24);
            ReserveMeter(0x039194);
            return value;
        }
        Step(load + 18, 22, 6);
        Step(load + 20, 16);
        int compare = dedicated ? 0x039177 : 0x039072;
        Step(compare, dedicated ? 24 : 32);
        value &= 127;
        if (value < capacity)
            Step(dedicated ? 0x03917E : 0x03907A, 22, 6);
        else
        {
            Step(compare + 2, 16);
            Step(compare + (dedicated ? 4 : 5), dedicated ? 24 : 32);
            Step(dedicated ? 0x03917E : 0x03907A, 32);
            value = capacity;
        }
        if (dedicated) Step(0x03907A, 24);
        FilledMeter(0x03907A, value);
        Step(0x0390BD, 40);
        Step(0x0390BF, 16);
        Step(0x0390C1, 40); // STA ($10) clears bit seven in the active source.
        Step(0x0390C3, 24);
        Step(0x0390C4, 14, 6, implied: true);
        Step(0x0390C6, 40);
        Step(0x0390C8, 24);
        EmptyMeter(0x0390C8, capacity - value);
        return value;
    }

    private byte WeaponMeter(byte value, byte selected, ref byte mode)
    {
        if (mode == 0)
        {
            Step(0x0391B4, 32);
            Step(0x0391B5, 14, 6, implied: true);
            if (selected == 0)
            {
                Step(0x0391B7, 16);
                Step(0x0391B9, 16);
                Step(0x0391BC, 32);
                mode = 6;
                return value;
            }
            Step(0x0391BD, 22, 6);
            Step(0x0391BF, 16);
            if (selected == 18)
            {
                Step(0x0391C5, 22, 6);
                Step(0x0391C7, 16);
            }
            else
            {
                Step(0x0391C1, 16);
                Step(0x0391C3, 16);
                Step(0x0391C7, 22, 6);
            }
            Step(0x0391C9, 24);
            Step(0x0391CC, 38);
            Step(0x0391CE, 16);
            Step(0x0391D1, 38);
            ClearMeter(0x0391D1, true);
            value |= 128;
        }
        // A direct refresh with selection zero still reads $1FBA.
        Step(0x0391FE, 32);
        Step(0x0391FF, 14, 6, implied: true);
        Step(0x039202, 38);
        if ((value & 128) == 0)
        {
            Step(0x039204, 16);
            Step(0x0392AA, 24);
            return value;
        }
        Step(0x039207, 22, 6);
        Step(0x039209, 16);
        Step(0x03920B, 16);
        value &= 63;
        if (value < 28)
            Step(0x039214, 22, 6);
        else
        {
            Step(0x03920D, 16);
            Step(0x03920F, 16);
            Step(0x039212, 38);
            Step(0x039214, 16);
            value = 28;
        }
        FilledMeter(0x039214, value);
        Step(0x039258, 38);
        Step(0x03925A, 16);
        Step(0x03925C, 16);
        Step(0x03925F, 38);
        Step(0x039261, 16);
        Step(0x039263, 24);
        Step(0x039265, 16);
        Step(0x039266, 14, 6, implied: true);
        Step(0x039268, 24);
        Step(0x03926A, 24);
        EmptyMeter(0x03926A, 28 - value);
        return (byte)(64 | value);
    }

    // The two bars share the same row loops. The filled loop skips
    // the partial record for multiples of eight. The empty loop always
    // emits its last record, even with no unfilled energy.
    private void FilledMeter(int pc, int value)
    {
        Step(pc + 2, 24);
        Step(pc + 4, 16);
        Step(pc + 6, 24);
        Step(pc + 9, 24);
        pc += 9;
        while (true)
        {
            Step(pc + 2, 24);
            if (value == 0)
            {
                Step(pc + 56, 22, 6);
                return;
            }
            Step(pc + 4, 16);
            if (MeterRow(pc + 4, value)) return;
            Step(pc, 22, 6);
            value -= 8;
        }
    }

    private void EmptyMeter(int pc, int value)
    {
        while (true)
        {
            Step(pc + 2, 24);
            if (MeterRow(pc + 2, value)) break;
            Step(pc, 22, 6);
            value -= 8;
        }
        Step(pc + 56, 24);
        Step(pc + 59, 38);
        Step(pc + 61, 16);
        Step(pc + 64, 38);
    }

    private bool MeterRow(int pc, int value)
    {
        Step(pc + 1, 14, 6, implied: true); // SEC
        Step(pc + 3, 16);
        Step(pc + 5, 24);
        if (value < 8)
        {
            Step(pc + 28, 22, 6);
            Step(pc + 30, 38); // ASL $00
            Step(pc + 32, 24);
            Step(pc + 33, 14, 6, implied: true);
            Step(pc + 35, 24);
            pc += 35;
        }
        else
        {
            Step(pc + 7, 16);
            Step(pc + 9, 24);
            pc += 9;
        }
        Step(pc + 3, 38);
        Step(pc + 4, 14, 6, implied: true);
        Step(pc + 6, 16);
        Step(pc + 8, 24);
        Step(pc + 10, 16);
        Step(pc + 13, 38);
        MeterStride(pc + 13);
        return value < 8;
    }
}
