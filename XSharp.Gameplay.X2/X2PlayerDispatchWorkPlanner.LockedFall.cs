using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

public static partial class X2PlayerDispatchWorkPlanner
{
    // The stationary gate lock still runs the facing and directional
    // timers and the charge display. It does not consume the charge.
    internal static int HoldGateControls(ref X2PlayerDispatchTimers timers, ref X2ArmDispatchState arm,
        byte flags, ushort held, ushort pressed, byte logic, out X2ArmDisplayWork display, out byte surface)
    {
        int clocks = Facing(0, 0, (flags & 64) != 0, out int flat);
        surface = (byte) flat;
        clocks += DirectionTimers(ref timers, held & 0xF00, arm.Direction69 != 0, pressed);
        return clocks + ArmDisplay(ref arm, logic, out display);
    }

    internal static X2PlayerDispatchWork MeasureLockedFall(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, X2BusterChargeControl charge, ref X2LockedFallState state,
        byte life, byte maximumLife)
    {
        var motion = player.Motion;
        var arm = player.Arm;
        var shot = player.Shot;
        var before = charge.Snapshot;
        bool entering = state.ActionA3 == 0x9E;
        bool continuing = state.ActionA3 == 0 && player is { Mode: 0x1E, Substate: 2, CachedFrame: 0x1B,
            Animation: { Remaining: 4, Flags: 0x82, FrameFlags: 0x1B or 0x9B, ScriptAddress: 0xA530 } };
        if (state.Lock6E == 0 || (state.Flags5E & 4) != 0 || (state.PriorityA2 & ~0x30) != 0 ||
            !(continuing || entering && player is { Mode: 0x18, Substate: 0 }) ||
            player is not { Contacts2B: 0, Contact2C: 0, Descriptor20: 0xA153 } ||
            motion is not { VelocityX: 0, VelocityY: <= 0, GravityY: 64, TerminalY: -1408, SurfaceDrift: 0 } ||
            motion.VelocityY < short.MinValue + motion.GravityY || (uint)motion.XRaw > 0xFFFFFF ||
            (uint)motion.YRaw > 0xFFFFFF || input.SmallSlots >> 40 != 0)
            throw new NotSupportedException("Expected an unobstructed, locked X2 fall.");

        if (shot is not { Timer50: 0 or 0xFF, Active35: 0 } ||
            arm is not { Active7E: 0 or 0x40, Stock8E: 0, Stock8F: 0, Charged7D: 0, Weapon33: 0,
                TriggerA5: <= 1, Direction69: 0 or 0x40 } ||
            before != new SnesBusterChargeControl.State(shot.Charge57, shot.ChargeMode58,
                arm.PaletteTimer5B, arm.PaletteCountdown5A, arm.PaletteSelector82) ||
            before is not ({ Phase: 0, PaletteLevel: 0, PaletteTimer: 0, PaletteIndex: 0 } or
                { Phase: 6, PaletteLevel: 2, PaletteTimer: 1 or 2, PaletteIndex: 0 or 2 }))
            throw new NotSupportedException("Expected the resident X2 buster without a stored shot.");

        // $08:9428..94C5 with $08:BBD1 and the action dispatch. On
        // entry $08:A749 installs the script before any vertical motion.
        int clocks = entering ? 11614 : 10682;
        if ((player.Flags11 & 0x40) == 0) clocks += 10;
        if (arm.Direction69 == 0) clocks += 10;
        IReadOnlyList<X2SpriteTileTransfer> transfers = [];
        if (entering)
        {
            var animation = new X2PlayerAnimationClock();
            animation.Set(0x4F);
            clocks += LoadFrame(animation, player.CachedFrame, out transfers);
            player = player with { Mode = 0x1E, Substate = 2, Animation = animation.State,
                CachedFrame = (byte)(animation.State.FrameFlags & 127) };
            motion = motion with { VelocityY = 0 };
        }
        else
        {
            // The unbounded step has already reached the position when
            // the terminal speed comparison writes the next velocity.
            int speed = motion.VelocityY - motion.GravityY;
            int y = (motion.YRaw - speed) & 0xFFFFFF;
            if (speed <= motion.TerminalY)
            {
                speed = motion.TerminalY;
                clocks += 32;
            }
            motion = motion with { YRaw = y, VelocityY = (short)speed };
        }

        // $08:BFAD uses the quarter-health threshold even under +$6E.
        bool low = life <= (maximumLife >> 2);
        if (low) clocks -= 12;
        else if (state.Low73 != 0)
            clocks += !entering ? 108 : state.Previous6A != 0 ? 154 : 178;
        state = state with { ActionA3 = 0, Low73 = low ? (byte)30 : (byte)0 };

        // $08:BE18 advances the blink before testing the control lock.
        // The caller's buster and the imported player must stay in sync.
        clocks += ArmDisplay(ref arm, input.LogicCounter, out var display);
        charge.Step((input.Held & FireButton) != 0, (input.Pressed & FireButton) != 0,
            frozen: true, canFire: false);
        byte flags = (byte)((player.Flags11 & 0x8F) | arm.Direction69 | state.PriorityA2);
        player = player with { Motion = motion, Arm = arm, Flags11 = flags };
        return new(clocks, player, input.SmallSlots, null, null, transfers) { ArmDisplay = display };
    }
}
