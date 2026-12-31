using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

public static partial class X2PlayerDispatchWorkPlanner
{
    // A live particle can hold bit zero throughout an otherwise
    // ordinary charge. $BBBF sets +7E bit six independently. It can
    // survive the dash that set it until a command dash clears it.
    private static bool HasOnlyChargeFlag(X2ArmDispatchState arm) =>
        arm.TriggerA5 <= 1 && arm.Active7E is 0 or 0x40 &&
        (arm with { TriggerA5 = 0, Active7E = 0 }) == default;

    // $08:BBD7 checks +$7D before the projectile pass. Once the last
    // part has retired, held fire advances the existing counter at $BC19.
    private static X2PlayerDispatchWork ResumeArmCharge(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile)
    {
        var before = player.ArmCharge;
        if ((input.Held & FireButton) == 0 || (input.Pressed & FireButton) != 0 ||
            (before.Phase == 2 && (before.Counter >= 20 || before.PaletteLevel != 0 ||
                before.PaletteTimer != 0 || (player.Arm.TriggerA5 & 1) != 0)) ||
            (before.Phase == 4 && (before.Counter is < 20 or >= 80 || before.PaletteLevel != 4)) ||
            (before.Phase == 6 && (before.Counter is < 80 or >= 140 || before.PaletteLevel != 2)) ||
            (before.Phase == 8 && (before.Counter is < 140 or >= 200 || before.PaletteLevel != 1)) ||
            (before.Phase == 10 && (before.Counter != 200 || before.PaletteLevel != 1)) ||
            (before.Phase != 2 && (before.PaletteTimer == 0 || (player.Arm.TriggerA5 & 1) == 0)))
            throw new NotSupportedException("Expected a held X2 arm charge with a consistent counter and palette.");

        var movement = Move(player with { Shot = default },
            input with { Held = (ushort)(input.Held & ~FireButton) }, readTile, inactiveShot: true);
        var charge = new X2BusterChargeControl();
        charge.Restore(before);
        // $BECC is the ordinary 740-clock path. Replace only $BBD1.
        int work = AdvanceCharge(charge, true, out bool request);
        var after = charge.Snapshot;
        X2ArmDisplayWork display = before.PaletteTimer == 1 ? new(charge.AppliedPaletteIndex, false) : default;
        var arm = movement.Player.Arm with
        {
            TriggerA5 = (byte)(player.Arm.TriggerA5 | (request ? 1 : 0)),
            PaletteTimer5B = after.PaletteLevel, PaletteCountdown5A = after.PaletteTimer,
            PaletteSelector82 = after.PaletteIndex, Stock8E = after.FirstStored, Stock8F = after.SecondStored,
            Direction69 = movement.Player is { Mode: 4, Substate: 2 }
                ? (byte)(movement.Player.Flags11 & 64) : movement.Player.Arm.Direction69,
            Active7E = player.Mode is 0 or 2 or 4 && (input.Pressed & Dash) != 0
                ? (byte)0x40 : movement.Player.Arm.Active7E
        };
        var shot = player.Shot with { Charge57 = after.Counter, ChargeMode58 = after.Phase };
        return movement with
        {
            Player = movement.Player with { Arm = arm, Shot = shot },
            IntrinsicMasterCycles = movement.IntrinsicMasterCycles + work - 900,
            ArmDisplay = display, ChargeParticleRequested = request
        };
    }

    /// <summary>
    /// Continue an already visible buster charge while the ordinary
    /// controller is free to move. The input mapper has run once.
    /// The caller owns terrain after movement, the late slots and NMI.
    /// </summary>
    internal static X2PlayerDispatchWork MeasureCharging(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile,
        X2BusterChargeControl charge, X2GraphicsTransferQueue queue, bool armUpgrade)
    {
        var before = charge.Snapshot;
        if (armUpgrade && (input.Held & FireButton) == 0 && player.Mode == 0x54)
            return ReleaseDashArm(player, input, readTile, charge, queue);
        if (before.Phase is not (4 or 6 or 8 or 10) || before.PaletteTimer == 0 ||
            (!armUpgrade && (before.Phase >= 8 || before.FirstStored != 0 || before.SecondStored != 0)) ||
            (input.Held & FireButton) == 0 || (input.Pressed & FireButton) != 0 ||
            player.Shot != default || !HasOnlyChargeFlag(player.Arm))
            throw new NotSupportedException("Expected a continuing visible buster charge without firing.");

        // $BBD1 precedes dash selection. Its held bit does not participate
        // in the movement tests. Reject unsupported geometry before changing
        // the charge state or the caller's transfer queue.
        var movement = MeasureNormal(player, input with { Held = (ushort)(input.Held & ~FireButton) }, readTile);
        if (before.PaletteTimer == 1)
            queue.RequestChargePalette(before.PaletteIndex);
        int work = AdvanceCharge(charge, armUpgrade, out _);
        queue.Append(movement.Transfers);
        // Replace the ordinary $BBD1 slot, including the call instruction.
        return movement with { IntrinsicMasterCycles = movement.IntrinsicMasterCycles + work - 900 };
    }

    private static int AdvanceCharge(X2BusterChargeControl charge, bool armUpgrade, out bool request,
        bool special = false)
    {
        var before = charge.Snapshot;
        // $BBD1 updates the previous palette before the counter.
        // Held input without a fire edge reaches $BC19 even if the
        // previous action suppressed charge. This resets the counter.
        int work = before.Phase switch
        {
            0 => 1038, 2 => 1080, 8 => 1186, 10 => 1074, _ => armUpgrade ? 1140 : 1072
        };
        // $BF61 can leave a special at phase four or six with the
        // blink disabled. $BE18 then skips DEC +5A until the next tier.
        if (before.Phase is 4 or 6 && before.PaletteLevel == 0)
            work -= 60;
        if (before.PaletteTimer == 1)
            work += 5502 - (before.PaletteIndex & 2);
        request = special
            ? charge.StepSpecial(true, false, frozen: false, canFire: false, arms: armUpgrade).StartSound
            : charge.Step(true, false, frozen: false, canFire: false, arms: armUpgrade).StartSound;
        if (before.Phase != 0 && before.Phase != charge.Snapshot.Phase)
        {
            // $BC4E and $BC54 post the cue and request the particle.
            // The first stock initializes both slots. $BD08 upgrades
            // both slots without restarting their blink.
            work += charge.Snapshot.Phase switch { 4 => 1266, 8 => 302, _ => 116 };
        }
        else if (!armUpgrade && before.Phase == 6 && charge.Snapshot.Counter >= 140)
            work += 64;
        return work;
    }

    // $08:BD19 calls $BAA4 while the air dash is still current. Its
    // new action $4A runs in this dispatch. $A7E7 tests a new jump edge.
    // $BAB2 selects $4E for the next visit. Neither action moves X yet.
    private static X2PlayerDispatchWork ReleaseDashArm(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile,
        X2BusterChargeControl charge, X2GraphicsTransferQueue queue)
    {
        var before = charge.Snapshot;
        var motion = player.Motion;
        bool right = (player.Flags11 & 0x40) != 0;
        int direction = input.Held & (Left | Right);
        if (player is not { Mode: 0x54, Substate: 1, Contacts2B: 0, Descriptor20: 0xB045 } ||
            before is not { Phase: 10, FirstStored: 2, SecondStored: 2, PaletteLevel: 1, PaletteTimer: 1 or 2 } ||
            input.Pressed is not (0 or JumpButton) || input.Held != (direction | JumpButton) ||
            direction != (right ? Right : Left) || player.Shot != default ||
            player.Arm.Active7E != 0 || !HasOnlyChargeFlag(player.Arm) ||
            motion.SurfaceDrift != 0 || player.Wall.DashWindow56 != 0)
            throw new NotSupportedException("Expected a fully stored X2 buster release during an unobstructed air dash jump.");
        if ((uint)motion.XRaw > 0xFFFFFF || (uint)motion.YRaw > 0xFFFFFF || input.SmallSlots >> 40 != 0)
            throw new ArgumentOutOfRangeException(nameof(player));
        if (readTile((ushort)(motion.XRaw >> 8), unchecked((ushort)((motion.YRaw >> 8) + 8))) == 0x0E)
            throw new NotSupportedException("Water entry requires bubble and splash work.");

        var timers = player.Timers;
        // $CEA4..946D, $BECC with a vacant buster, $9470..95CB and
        // direction timers. $BBD1 includes the ordinary palette restore.
        int clocks = 4340 + Facing(motion.VelocityX, player.Slope2E, right) + 740 + 560;
        clocks += 204 + DirectionTimers(ref timers, direction, right, input.Pressed) + 658;
        clocks += 7906 + (before.PaletteTimer == 1 ? 5502 - (before.PaletteIndex & 2) : 0);

        // $9611..9631 and $A7BA..A7DF including the $C65A script load.
        var animation = new X2PlayerAnimationClock();
        animation.Set(0x29);
        clocks += 128 + 310 + 1328;
        // $AD75, $BAB2 and $947E..94C5. There is no $C65F decrement.
        bool jumpEdge = (input.Pressed & JumpButton) != 0;
        clocks += 80 + 492 + 200 + 996 + 148 + 500 + 116;
        // With no edge the dash has already cleared the airborne jump
        // bit. $A7ED..A7FA also clears the two velocity bytes after $AD75.
        if (!jumpEdge) clocks += 128;
        clocks += LoadFrame(animation, player.CachedFrame, out var transfers);
        charge.Step(false, false, frozen: false, canFire: true, arms: true);
        var after = charge.Snapshot;
        var arm = new X2ArmDispatchState(1, after.SecondStored, 1, (byte)(player.Flags11 & 0x40),
            PaletteTimer5B: after.PaletteLevel)
        {
            PaletteCountdown5A = after.PaletteTimer, PaletteSelector82 = after.PaletteIndex,
            Stock8E = after.FirstStored
        };
        queue.RequestChargePalette();
        queue.Append(transfers);
        player = player with
        {
            Mode = 0x4E, Substate = 0, Timers = timers, Animation = animation.State,
            CachedFrame = (byte)(animation.State.FrameFlags & 127),
            Motion = motion with { VelocityY = (short)(jumpEdge ? 0x0553 : 0), AirSpeed = 0x0178, GravityY = 0x40 },
            Arm = arm, Shot = new(255, after.Counter, after.Phase, 0)
        };
        return new(clocks, player, input.SmallSlots, null, null, transfers);
    }
}
