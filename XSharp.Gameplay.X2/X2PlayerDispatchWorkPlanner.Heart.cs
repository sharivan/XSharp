namespace XSharp.Gameplay.X2;

public static partial class X2PlayerDispatchWorkPlanner
{
    /// <summary>$08:9428 with the heart lock. A full charge still changes
    /// palette and the directional timers continue independently of motion.</summary>
    internal static X2PlayerDispatchWork MeasureHeartPause(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, ref X2LockedFallState state, bool lowHealth)
    {
        var arm = player.Arm;
        var timers = player.Timers;
        bool entering = state.ActionA3 == 0x98;
        bool carrying = state.Previous6A == 0x5E;
        bool valid = carrying
            ? player is { Contacts2B: 4, Descriptor20: 0xB045, Shot: { Timer50: 255, Active35: 1, ChargeMode58: 0 },
                Arm: { Weapon33: 0x10, Charged7D: 1, TriggerA5: 0, Stock8E: 0, Stock8F: 0, PaletteTimer5B: 0 } }
            : player is { Contacts2B: 0, Descriptor20: 0xA153, Shot: { Timer50: 255, Active35: 0, ChargeMode58: 6 },
                Arm: { Weapon33: 0, Charged7D: 0, Active7E: 0 or 64, Stock8E: 0, Stock8F: 0,
                    PaletteTimer5B: 2, PaletteCountdown5A: 1 or 2, TriggerA5: 10 or 11 } };
        if (!valid || state.Lock6E != 1 || player.Contact2C != 0 ||
            !(entering && (carrying ? player is { Mode: 0x5E, Substate: 1 } : player is { Mode: 8, Substate: 2 }) ||
                state.ActionA3 == 0 && player is { Mode: 0x18, Substate: 0 }) ||
            player.Motion is not { GravityY: 64, SurfaceDrift: 0, VelocityY: <= 0 } ||
            input.SmallSlots >> 40 != 0 || input.WeaponSlots is > 0)
            throw new NotSupportedException("Expected a dry X2 heart lock with a held charge or carried Speed Burner.");

        bool right = (player.Flags11 & 64) != 0;
        // $CEA4..$08:C52E. +$6E returns from $BECC before weapon selection.
        int clocks = (carrying ? 4340 + 240 + 560 : 5344) + Facing(player.Motion.VelocityX, player.Slope2E, right);
        clocks += DirectionTimers(ref timers, input.Held & 0xF00, right, input.Pressed);
        // $9602..$9613 with the two variable timer paths split out above
        // and below. The counter at +$57 stays at its previous value.
        clocks += carrying ? 552 + 892 : 296 + 120 + 554 + 486;
        clocks += ArmDisplay(ref arm, input.LogicCounter, out var display);
        if (player.Wall.DashWindow56 != 0)
        {
            player = player with { Wall = player.Wall with { DashWindow56 = (byte)(player.Wall.DashWindow56 - 1) } };
            clocks += 38;
        }
        if (lowHealth)
            clocks -= 12;
        else if (state.Low73 != 0)
            clocks += state.Previous6A != 0 ? 108 : 154;
        // The pending $98 replaces the action only once at $9613.
        clocks += (entering ? 496 : 22) + 1292;
        state = state with { ActionA3 = 0, Low73 = lowHealth ? (byte)30 : (byte)0 };
        player = player with { Mode = 0x18, Substate = 0, Arm = arm, Timers = timers };
        return new(clocks, player, input.SmallSlots, null, null, []) { ArmDisplay = display, HeldByHeart = true };
    }

    internal static X2PlayerDispatchWork RestoreHeartFall(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile, X2LockedFallState state,
        byte savedSubstate)
    {
        if (player is not { Mode: 0x18, Substate: 0 } || (player.Arm.TriggerA5 & 128) == 0 ||
            state is not { Previous6A: 8, Lock6E: 0, ActionA3: 0x88, Low73: 0 } || savedSubstate != 2)
            throw new NotSupportedException("Expected a pending X2 heart fall restoration.");
        var previous = player with
        {
            Mode = state.Previous6A, Substate = savedSubstate,
            Arm = player.Arm with { TriggerA5 = (byte)(player.Arm.TriggerA5 & 127) }
        };
        var move = MeasureNormal(previous, input, readTile);
        // $BEEE still sees mode $18 and bypasses the weapon selector.
        // $9613 then restores the old action and substate before movement.
        return move with { IntrinsicMasterCycles = move.IntrinsicMasterCycles - 284 + 588 };
    }
}
