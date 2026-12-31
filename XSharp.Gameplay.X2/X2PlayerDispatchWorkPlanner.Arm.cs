using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

[Serializable]
public readonly record struct X2ArmDispatchState(byte Active7E, byte Stock8F, byte TriggerA5, byte Direction69,
    byte Weapon33 = 0, byte PaletteTimer5B = 0)
{
    [field: XSharp.Serialization.NamedSnapshotOnly] public byte Charged7D { get; init; }
    [field: XSharp.Serialization.NamedSnapshotOnly] public byte PaletteCountdown5A { get; init; }
    [field: XSharp.Serialization.NamedSnapshotOnly] public byte PaletteSelector82 { get; init; }
    [field: XSharp.Serialization.NamedSnapshotOnly] public byte Stock8E { get; init; }
}

/// <summary>The selector copied before the marker and the optional command 7.
/// A successful second launch restores the ordinary row after this copy.</summary>
public readonly record struct X2ArmDisplayWork(byte? CopiedSelector, bool NotifyStoredShot);

/// <summary>Writes made by $08:B05F and $08:B078 before the $10D8 pool starts. The
/// projectile handler owns its position, motion and subsequent clock.</summary>
public readonly record struct X2ArmDispatchRequest(int Slot)
{
    public ushort Address => (ushort)(0x10D8 + Slot * 64);
    public bool First { get; init; }
    public byte Actor => First ? (byte)3 : (byte)0x1D;
    public byte Attribute12 => First ? (byte)0 : (byte)4;
    public byte Pose18 => First ? (byte)0 : (byte)8;
    public byte Command3C => First ? (byte)0x78 : (byte)0x84;
    public byte Posted1F1E => (byte)(Actor + 1);
    public byte Sound => 6;
}

public static partial class X2PlayerDispatchWorkPlanner
{
    // $08:BE18..BE73 runs between the stock check and the charged-parts
    // gate. The normal path already includes its 162-clock inactive visit.
    private static int ArmDisplay(ref X2ArmDispatchState arm, byte logic, out X2ArmDisplayWork display)
    {
        display = default;
        if (arm.PaletteTimer5B == 0)
            return 0;
        if (arm.PaletteSelector82 is not (0 or 2 or 4 or 6))
            throw new NotSupportedException("Unknown X2 charge palette selector.");

        byte timer = arm.PaletteCountdown5A;
        byte next = arm.PaletteSelector82;
        byte applied = SnesChargePalette.Advance(ref timer, ref next, SnesChargePalette.Normal);
        int clocks = 60; // DEC +5A, BNE, including the changed BEQ at $BE1A.
        if (next != arm.PaletteSelector82)
        {
            // The nonzero $06:AF88 words use the biased $01:8000 copy.
            // The others call $01:8011 for the selected buster row.
            clocks += SnesChargePalette.Highlight(applied) ? 5502 : 5500;
            display = new(applied, false);
        }
        arm = arm with { PaletteCountdown5A = timer, PaletteSelector82 = next };
        if (arm.PaletteTimer5B != 1)
            return clocks;
        if (arm.Stock8E != 0)
            return clocks + 46;
        if (arm.Stock8F == 0)
            return clocks + 92;
        bool notify = (logic & 15) == 0;
        display = display with { NotifyStoredShot = notify };
        return clocks + 156 + (notify ? 538 : 0);
    }

    // $08:ADAC. The first stored shot can be fired without pressing
    // the button again. Its allocation and palette do not finish $8F.
    private static X2PlayerDispatchWork MeasureFirstAirborneArm(X2PlayerDispatchState player, X2PlayerDispatchInput input,
        Func<ushort, ushort, byte> readTile)
    {
        var arm = player.Arm;
        var shot = player.Shot;
        var motion = player.Motion;
        var timers = player.Timers;
        int direction = input.Held & (Right | Left);
        bool right = (player.Flags11 & 0x40) != 0;
        if (player.Substate is not (0 or 2) || player.Contacts2B != 0 || player.Descriptor20 is not (0xA153 or 0xB045) ||
            player.Ladder.Skip64 != 0 || (arm.Active7E & 1) == 0 || arm.Weapon33 != 0 ||
            arm.Stock8E is not (0 or 2) || arm.Stock8F != 2 || player.Wall.DashWindow56 != 0 ||
            shot.ChargeMode58 != 0 || direction == (Left | Right) || (input.Pressed & ~direction) != 0 ||
            (input.Held & ~(Left | Right | JumpButton)) != 0 || (player.FallFlags87 & 2) != 0 ||
            motion.GravityY != 64 || motion.SurfaceDrift != 0)
            throw new NotSupportedException("Expected the dry airborne first arm shot with the second stock held.");
        if ((uint)motion.XRaw > 0xFFFFFF || (uint)motion.YRaw > 0xFFFFFF || motion.AirSpeed < 0 ||
            player.Animation.Remaining == 0 || input.SmallSlots >> 40 != 0 || input.WeaponSlots > 0x1FF)
            throw new ArgumentOutOfRangeException(nameof(player));
        if (readTile((ushort)(motion.XRaw >> 8), unchecked((ushort)((motion.YRaw >> 8) + 8))) == 0x0E)
            throw new NotSupportedException("Water entry requires bubble and splash work.");

        int clocks = 4340 + Facing(motion.VelocityX, player.Slope2E, right);
        clocks += (shot.Active35 != 0 ? 286 : 346) + 560;
        clocks += DirectionTimers(ref timers, direction, right, input.Pressed) - 30;
        clocks += (arm.Charged7D != 0 ? 614 : 968) + ArmDisplay(ref arm, input.LogicCounter, out var display) + 892;
        clocks += 128 + 340;
        var animation = new X2PlayerAnimationClock();
        if (player.Substate == 0)
        {
            // No inherited script offset on an air dash release.
            if (arm.Stock8E == 0 || player.Animation.ScriptAddress != 0xA3F3)
                throw new NotSupportedException("Expected the airborne release animation.");
            animation.Set(0x3C);
            arm = arm with { TriggerA5 = (byte)(arm.TriggerA5 & ~2) };
            clocks += 1660;
        }
        else
        {
            if (player.Animation.ScriptAddress is < 0xA3A0 or > 0xA3AF)
                throw new NotSupportedException("Expected a first shot animation cell.");
            animation.ImportInitialState(player.Animation.ScriptAddress, player.Animation.Remaining, player.Animation.FrameFlags);
            if (animation.State.Flags != player.Animation.Flags)
                throw new ArgumentException("Player animation flags disagree with the script.", nameof(player));
        }

        // $BEB3 updates air control before clipping a released jump.
        short vx = direction == Right ? motion.AirSpeed : direction == Left ? (short)-motion.AirSpeed : (short)0;
        short vy = motion.VelocityY;
        clocks += direction == Right ? 916 : direction == Left ? 894 : 724;
        if (vy < 0)
            clocks -= 62;
        else if ((input.Held & JumpButton) == 0)
        {
            vy = 0;
            clocks += 54;
        }
        byte facing = direction == 0 ? arm.Direction69 : (byte)(direction == Right ? 0x40 : 0);
        arm = arm with { Direction69 = facing };
        X2ArmDispatchRequest? request = null;
        byte flags = animation.State.Flags;
        clocks += 52;
        if ((flags & 0x40) != 0)
        {
            if (input.WeaponSlots is not ushort mask || arm.Stock8E != 2)
                throw new NotSupportedException("The first marker requires a weapon slot mask and full stock.");
            int slot = FirstUnusedWeaponSlot(mask);
            clocks += 174 * slot;
            if (slot == 9)
                clocks += 200;
            else
            {
                clocks += 1528;
                request = new(slot) { First = true };
                arm = arm with { Stock8E = 0, TriggerA5 = (byte)(arm.TriggerA5 | 2) };
                shot = shot with { Active35 = unchecked((byte)(shot.Active35 + 1)) };
            }
        }

        clocks += 68 + ((flags & 0x10) != 0 ? 62 : 0);
        byte action = 0x4E, step = 2;
        IReadOnlyList<X2SpriteTileTransfer> transfers = [];
        if ((flags & 0x80) != 0)
        {
            // $AED0..$BA25 switches to falling without movement or a
            // script advance. The new horizontal velocity still survives.
            clocks += 552;
            action = 8;
            step = 0;
            arm = arm with { Active7E = (byte)(arm.Active7E & ~1) };
            player = player with { FallFlags87 = (byte)(player.FallFlags87 | 4) };
        }
        else
        {
            clocks += 52 + Animate(animation, player.CachedFrame, 150, out transfers);
            if (unchecked((short)(motion.TerminalY - vy)) >= 0)
            {
                vy = motion.TerminalY;
                clocks += 32;
            }
            vy = unchecked((short)(vy - motion.GravityY));
            clocks += 1822 + (vx < 0 ? 8 : 0) + (vy < 0 ? 40 : 0);
            motion = motion with { XRaw = (motion.XRaw + vx) & 0xFFFFFF, YRaw = (motion.YRaw - vy) & 0xFFFFFF };
        }
        clocks += 996 + 148 + 500 + 116;
        player = player with { Mode = action, Substate = step, Motion = motion with { VelocityX = vx, VelocityY = vy },
            Timers = timers, Shot = shot, Arm = arm, Flags11 = (byte)((player.Flags11 & ~0x40) | facing),
            Animation = animation.State, CachedFrame = (byte)(animation.State.FrameFlags & 127) };
        return new(clocks, player, input.SmallSlots, null, null, transfers, ArmRequest: request)
            { ArmDisplay = display };
    }

    private static int FirstUnusedWeaponSlot(ushort mask)
    {
        int slot = 0;
        while (slot < 9 && (mask & (1 << slot)) != 0) slot++;
        return slot;
    }

    // $08:A83F selects the second pose on a fire edge
    // during an air dash. $08:AF07 enters the airborne script
    // on the next dispatch. Neither caller integrates X or Y yet.
    private static X2PlayerDispatchWork BeginSecondArm(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile)
    {
        bool dash = player.Mode == 0x54;
        bool right = (player.Flags11 & 0x40) != 0;
        int direction = right ? Right : Left;
        var motion = player.Motion;
        var arm = player.Arm;
        bool jump = (input.Pressed & JumpButton) != 0;
        if (player.Contacts2B != 0 || player.Descriptor20 != 0xB045 || player.Ladder.Skip64 != 0 ||
            player.Wall.DashWindow56 != 0 || (player.FallFlags87 & 2) != 0 ||
            player.Timers.DashTime is 0 or > 15 || player.DashBoost55 != 16 ||
            motion.GravityY != 64 || motion.SurfaceDrift != 0 || motion.VelocityX != (right ? 885 : -885) ||
            arm is not { Weapon33: 0, Charged7D: 0, Stock8E: 0, Stock8F: 2, PaletteTimer5B: 1 } ||
            arm.Direction69 != (right ? 64 : 0) || arm.Active7E != (dash ? 0 : 1) ||
            player.Shot is not { Timer50: 255, Active35: 0 } ||
            player.Shot.ChargeMode58 != (dash ? 0 : 2) || (!dash && player.Shot.Charge57 != 0) ||
            (input.Held & ~JumpButton) != (direction | FireButton) || (input.Pressed & ~input.Held) != 0 ||
            (dash ? (input.Pressed & ~JumpButton) != FireButton : input.Pressed != 0) ||
            (dash ? player.Substate != 1 || motion.AirSpeed != 885 :
                motion.AirSpeed != 376 || motion.VelocityY is not (0 or 1363) || player.Animation.ScriptAddress != 0xA407))
            throw new NotSupportedException("Expected the stored second arm shot out of an unobstructed dry air dash.");
        if ((uint)motion.XRaw > 0xFFFFFF || (uint)motion.YRaw > 0xFFFFFF ||
            player.Animation.Remaining == 0 || input.SmallSlots >> 40 != 0 || input.WeaponSlots > 0x1FF)
            throw new ArgumentOutOfRangeException(nameof(player));
        if (readTile((ushort)(motion.XRaw >> 8), unchecked((ushort)((motion.YRaw >> 8) + 8))) == 0x0E)
            throw new NotSupportedException("Water entry requires bubble and splash work.");

        var timers = player.Timers;
        int clocks = 4340 + Facing(motion.VelocityX, player.Slope2E, right);
        // $BECC selects stock before the active arm bit is set. The
        // $BBD1 path through $BDF8 and $BC19 starts charge from zero.
        clocks += dash ? 740 + 1364 : 346 + 718;
        clocks += 46 + DirectionTimers(ref timers, direction, right, input.Pressed) + 1080 + 156 + 46 + 204 + 304;
        clocks += ArmDisplay(ref arm, input.LogicCounter, out var display);

        var animation = new X2PlayerAnimationClock();
        animation.Set(dash ? (byte)0x2F : (byte)0x42);
        if (dash)
        {
            // $AD7F restores ordinary launch speed without rewriting +1A.
            motion = motion with { VelocityY = (short)(jump ? 1363 : 0), AirSpeed = 376 };
            if (!jump) clocks += 128;
            arm = arm with { Active7E = 1 };
        }
        else arm = arm with { TriggerA5 = (byte)(arm.TriggerA5 & ~8) };
        clocks += dash ? 2500 : 1936; // $962F through the return to $947E.
        clocks += 996 + 148 + 500 + 116 + LoadFrame(animation, player.CachedFrame, out var transfers);
        player = player with
        {
            Mode = 0x50, Substate = (byte)(dash ? 0 : 2), Motion = motion, Timers = timers, Arm = arm,
            Shot = player.Shot with { Charge57 = (byte)(dash ? 0 : 1), ChargeMode58 = 2 },
            Animation = animation.State, CachedFrame = (byte)(animation.State.FrameFlags & 127)
        };
        return new(clocks, player, input.SmallSlots, null, null, transfers) { ArmDisplay = display };
    }

    // $08:AF4E..B030. The held second arm shot uses the same animation
    // and direction timers as the regular path. Its marker is tested
    // before $C65F advances the script, even on a graphics cache hit.
    private static X2PlayerDispatchWork MeasureAirborneArm(X2PlayerDispatchState player, X2PlayerDispatchInput input,
        Func<ushort, ushort, byte> readTile)
    {
        var arm = player.Arm;
        var shot = player.Shot;
        var motion = player.Motion;
        int direction = input.Held & (Right | Left);
        // Entering $50 from an air dash keeps $B045. Its terrain record
        // matches $A153 but its combat center and half height differ.
        if (player.Substate != 2 || player.Contacts2B != 0 || player.Descriptor20 is not (0xA153 or 0xB045) ||
            player.Ladder.Skip64 != 0 || (arm.Active7E & 1) == 0 || arm.Weapon33 != 0 ||
            shot.ChargeMode58 != 2 || shot.Charge57 >= 19 ||
            input.Pressed != 0 || (input.Held & FireButton) == 0 || direction == (Left | Right) ||
            (input.Held & ~(Left | Right | FireButton | JumpButton)) != 0 ||
            player.Animation.ScriptAddress is < 0xA3C8 or > 0xA3DA ||
            motion.GravityY != 64 || motion.SurfaceDrift != 0)
            throw new NotSupportedException("Expected the dry airborne second arm shot before the first charge threshold.");
        if ((uint)motion.XRaw > 0xFFFFFF || (uint)motion.YRaw > 0xFFFFFF || motion.AirSpeed < 0 ||
            player.Animation.Remaining == 0 || input.SmallSlots >> 40 != 0 || input.WeaponSlots > 0x1FF)
            throw new ArgumentOutOfRangeException(nameof(player));
        if (readTile((ushort)(motion.XRaw >> 8), unchecked((ushort)((motion.YRaw >> 8) + 8))) == 0x0E)
            throw new NotSupportedException("Water entry requires bubble and splash work.");

        var animation = new X2PlayerAnimationClock();
        animation.ImportInitialState(player.Animation.ScriptAddress, player.Animation.Remaining, player.Animation.FrameFlags);
        if (animation.State.Flags != player.Animation.Flags)
            throw new ArgumentException("Player animation flags disagree with the script.", nameof(player));

        bool right = (player.Flags11 & 0x40) != 0;
        var timers = player.Timers;
        // $CEA4..$946D. $BECC returns first for a live weapon, otherwise
        // it sees the active arm bit. Independently, $BBD7..BBD9 sees
        // the charged parts and returns before incrementing +57.
        int clocks = 4340 + Facing(motion.VelocityX, player.Slope2E, right);
        clocks += (shot.Active35 != 0 ? 286 : 346) + (arm.Charged7D != 0 ? 252 : 718);
        clocks += 46 + DirectionTimers(ref timers, direction, right, 0) + 1080 + 156 + 46 + 204 + 304;
        clocks += ArmDisplay(ref arm, input.LogicCounter, out var display);
        if (player.Wall.DashWindow56 != 0)
        {
            player = player with { Wall = player.Wall with { DashWindow56 = (byte)(player.Wall.DashWindow56 - 1) } };
            clocks += 38;
        }
        if (arm.Charged7D == 0)
            shot = shot with { Charge57 = (byte)(shot.Charge57 + 1) };

        // $962F..AFDE. Releasing jump clips positive upward velocity.
        short vx = direction == Right ? motion.AirSpeed : direction == Left ? (short)-motion.AirSpeed : (short)0;
        short vy = motion.VelocityY;
        clocks += 348 + (direction == Right ? 818 : direction == Left ? 796 : 626);
        if (vy < 0)
            clocks -= 62;
        else if ((input.Held & JumpButton) == 0)
        {
            vy = 0;
            clocks += 54;
        }
        byte facing = direction == 0 ? arm.Direction69 : (byte)(direction == Right ? 0x40 : 0);
        arm = arm with { Direction69 = facing };

        X2ArmDispatchRequest? request = null;
        if ((player.Animation.Flags & 0x40) != 0)
        {
            if (input.WeaponSlots is not ushort mask || arm.Stock8F is not (1 or 2))
                throw new NotSupportedException("A live weapon slot mask and second arm stock are required at the marker.");
            // $00:DB02 checks all nine slots. The full branch leaves +8F
            // intact and still consumes the animation marker.
            int slot = FirstUnusedWeaponSlot(mask);
            clocks += 144 + 174 * slot;
            if (slot == 9)
                clocks += 206;
            else
            {
                clocks += 7174;
                request = new(slot);
                // $B093..B095 consumes the stock and calls $BD51. The
                // selector has already advanced and survives this reset.
                arm = arm with { Stock8F = 0, TriggerA5 = (byte)(arm.TriggerA5 | 8),
                    PaletteTimer5B = 0, PaletteCountdown5A = 0 };
                shot = shot with { Active35 = unchecked((byte)(shot.Active35 + 1)) };
            }
        }
        else clocks += 150;

        // $B010..B01B. The last script flag hands off to $BA25.
        // Steering and jump release have already run. Keep the arm image
        // and position until $98BA consumes bit 2 on the following call.
        if ((player.Animation.Flags & 128) != 0)
        {
            clocks += 552 + 996 + 148 + 500 + 116;
            clocks += LoadFrame(animation, player.CachedFrame, out var finalTransfers);
            player = player with
            {
                Mode = 8, Substate = 0, FallFlags87 = (byte)(player.FallFlags87 | 4),
                Motion = motion with { VelocityX = vx, VelocityY = vy },
                Timers = timers, Shot = shot, Arm = arm with { Active7E = (byte)(arm.Active7E & ~1) },
                Flags11 = (byte)((player.Flags11 & ~0x40) | facing),
                Animation = animation.State, CachedFrame = (byte)(animation.State.FrameFlags & 127)
            };
            return new(clocks, player, input.SmallSlots, null, null, finalTransfers) { ArmDisplay = display };
        }

        // $B01E..C2D3 includes the command clock and a signed terminal
        // clamp before gravity. The last 354 clocks integrate surface drift.
        clocks += 52 + Animate(animation, player.CachedFrame, 212, out var transfers);
        if (unchecked((short)(motion.TerminalY - vy)) >= 0)
        {
            vy = motion.TerminalY;
            clocks += 32;
        }
        vy = unchecked((short)(vy - motion.GravityY));
        clocks += 1406 + (vx < 0 ? 8 : 0) + (vy < 0 ? 40 : 0) + 354;
        motion = motion with { XRaw = (motion.XRaw + vx) & 0xFFFFFF, YRaw = (motion.YRaw - vy) & 0xFFFFFF,
            VelocityX = vx, VelocityY = vy };
        clocks += 996 + 148 + 500 + 116;

        player = player with { Motion = motion, Timers = timers, Shot = shot, Arm = arm,
            Flags11 = (byte)((player.Flags11 & ~0x40) | facing), Animation = animation.State,
            CachedFrame = (byte)(animation.State.FrameFlags & 127) };
        return new(clocks, player, input.SmallSlots, null, null, transfers, ArmRequest: request)
            { ArmDisplay = display };
    }
}
