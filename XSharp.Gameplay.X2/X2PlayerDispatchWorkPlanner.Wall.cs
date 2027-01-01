using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

[Serializable]
public readonly record struct X2PlayerWallState(byte SlideDelay77, byte Probe81, short SlideVelocity61,
    byte DashWindow56 = 0, ushort WaterLine1F40 = 0, bool SuppressDust70 = false);

/// <summary>$C189 allocated the slot and consumed exactly one $CB42 draw.</summary>
public readonly record struct X2WallSlideParticle(int Slot, ushort X, ushort Y, byte Flags11, ushort Seed);

/// <summary>Work already allocated by $C375. The small handler owns initialization and drawing.</summary>
public readonly record struct X2WallKickFlash(int Slot, ushort X, ushort Y, byte Flags11);

public static partial class X2PlayerDispatchWorkPlanner
{
    private static int BeginSlide(ref X2PlayerDispatchState player)
    {
        // $9938..9949 via $BA57 selects the wall routine before
        // executing the rest of this visit's fall movement.
        player = player with { Mode = 0x12, Substate = 0, DashBoost55 = 0 };
        return 356;
    }

    // The wall routines reuse +4E (StepTime) for facing, then a countdown,
    // and +4F (WalkGrace) for the retained wall direction.
    private static int Slide(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        ref X2PlayerDispatchTimers timers, bool right, X2PlayerDispatchInput input,
        X2PlayerAnimationClock animation, Func<ushort, ushort, byte> readTile)
    {
        int clocks = 574; // $9BA6, $9BD9..9C07. $B930 is charged by Animate.
        var wall = player.Wall;
        if (player.Substate == 0)
        {
            // $9BAF sets both +$1C and +$61 from $06:AE93. An immediate
            // kick or exit returns before the delay can clear +$1C.
            clocks += 2982 + (right ? 0 : 32);
            player = player with { Substate = 2 };
            wall = wall with { SlideDelay77 = 8, SlideVelocity61 = -512 };
            timers = timers with { StepTime = (byte) (right ? 0x40 : 0) };
            motion = motion with { VelocityX = (short) (right ? 256 : -256), AirSpeed = 376,
                VelocityY = wall.SlideVelocity61, GravityY = 0, SurfaceDrift = 0 };
            animation.Set(0x61);
        }

        if (timers.StepTime is not (0 or 0x40))
            throw new NotSupportedException("Unexpected X2 wall facing.");
        if ((input.Pressed & JumpButton) != 0)
        {
            // $9C09..9C20 selects the dust height. $BA47 switches modes
            // after the slide animation, without moving or allocating yet.
            clocks += 574 + ProbeWall(motion, readTile, out byte probe, out _, out _);
            timers = timers with { WalkGrace = timers.StepTime };
            player = player with { Mode = 0x10, Substate = 0, DashBoost55 = 0, Wall = wall with { Probe81 = probe } };
            return clocks;
        }

        if (player.Contacts2B == 0)
        {
            // $9C32..9C3A. The slide pose advances even when $BA25
            // starts a fall before the displacement and the dust check.
            player = player with { Mode = 8, Substate = 0, Wall = wall };
            return clocks + 464;
        }
        // $9C23 and $C2A6. The extra collision probe tests +4F, not +4E.
        bool probeRight = (timers.WalkGrace & 0x40) != 0;
        ushort x = unchecked((ushort) ((motion.XRaw >> 8) + (probeRight ? 14 : -14)));
        ushort y = unchecked((ushort) ((motion.YRaw >> 8) + 8));
        if (readTile(x, y) is 0x3E or 0x3F)
            throw new NotSupportedException("The wall encountered a spike handler.");
        clocks += 418 + (probeRight ? 3108 : 3164);

        // $9C58..9C6D. $00:D9AF uses both velocities without gravity.
        bool delay = wall.SlideDelay77 != 0;
        if (delay)
            wall = wall with { SlideDelay77 = (byte) (wall.SlideDelay77 - 1) };
        short vy = delay ? (short) 0 : wall.SlideVelocity61;
        motion = motion with { VelocityY = vy, XRaw = (motion.XRaw + motion.VelocityX) & 0xFFFFFF,
            YRaw = (motion.YRaw - vy) & 0xFFFFFF };
        player = player with { Wall = wall };
        clocks += 1172 + (motion.VelocityX < 0 ? 8 : 0) + (vy < 0 ? 40 : 0) - (delay ? 0 : 98);
        return clocks;
    }

    private static int SlideDust(X2PlayerDispatchState player, X2PlayerDispatchInput input, ref ulong slots,
        out X2WallSlideParticle? particle)
    {
        // $C171..C182 plus the 64-clock return at $C1CD.
        particle = null;
        var wall = player.Wall;
        if (wall.SuppressDust70) return 68 + 64;
        if (wall.SlideDelay77 != 0) return 114 + 64;
        if ((input.LogicCounter & 3) != 0) return 178 + 64;

        // $C01D tests the unresolved integer Y before $DA97 searches
        // for a free slot. An unavailable slot never advances the RNG.
        int clocks = 240 + 148 + 64;
        int y = player.Motion.YRaw >> 8;
        if (wall.WaterLine1F40 != 0)
        {
            clocks += 32;
            if (wall.WaterLine1F40 < y) return clocks + 16;
            if (wall.WaterLine1F40 > y) clocks += 10;
        }
        clocks += Allocate(ref slots, out int? slot);
        if (slot is not int index) return clocks + 84;
        if (input.Seed is not ushort seed)
            throw new NotSupportedException("A sliding dust request requires the live X2 seed.");

        // $C18F..C1CA includes $CB42. The side comes from +4E while
        // $C19C copies the post-animation facing bit from +11.
        seed = X2NormalPlayerAdmission.NextSeed(seed);
        bool right = player.Timers.StepTime == 0x40;
        int x = (player.Motion.XRaw >> 8) + X2WallSlideDustControl.HorizontalOffset(right, seed);
        particle = new(index, unchecked((ushort) x), unchecked((ushort) (y + 12)),
            (byte) ((player.Flags11 & 0xF1) | 4), seed);
        return clocks + 78 + 1128 + (right ? 0 : 18);
    }

    private static int KickFromFall(ref X2PlayerDispatchState player, X2PlayerDispatchMotion motion,
        ref X2PlayerDispatchTimers timers, X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile)
    {
        int clocks = 258 + 664; // $98A2..98E8 and $98E8..9912, $BA47, $C664.
        var wall = player.Wall;
        if ((input.Pressed & Dash) != 0)
        {
            if (player.AirDashEquipped)
                throw new NotSupportedException("An equipped X2 air dash changes the $BB65 path.");
            // $BB8D replaces the ordinary 158 clocks with 886 plus a
            // full side search before the mode dispatcher runs.
            clocks += 728 + ProbeWall(motion, readTile, out _, out _, out _);
            wall = wall with { DashWindow56 = 10 };
        }
        clocks += CheckHead(motion, readTile);
        clocks += ProbeWall(motion, readTile, out byte probe, out bool right, out int tile);
        if (tile is 0x3E or 0x3F)
            throw new NotSupportedException("A wall kick encountered a spike handler.");
        if (tile == 0x3C && probe == 0)
            clocks -= 6; // $D6F7 sets overflow, so $9910 is not taken.
        timers = timers with { WalkGrace = (byte) (right ? 0x40 : 0) };
        player = player with { Mode = 0x10, Substate = 0, DashBoost55 = 0, Wall = wall with { Probe81 = probe } };
        return clocks;
    }

    private static int ProbeWall(X2PlayerDispatchMotion motion, Func<ushort, ushort, byte> readTile,
        out byte probe, out bool right, out int tile, bool allowClear = false)
    {
        // $D673 tries the right wall first. The offset for each $CB60 call
        // is signed. The stored probe number selects a different dust offset.
        int clocks = 0;
        for (int side = 1; side >= -1; side -= 2)
        {
            right = side > 0;
            clocks += side > 0 ? 158 : 166; // $D685 or $D692.
            ushort x = unchecked((ushort) ((motion.XRaw >> 8) + side * 14));
            for (probe = 0; probe < 3; probe++)
            {
                int dy = probe == 0 ? 8 : probe == 1 ? -1 : -18;
                tile = readTile(x, unchecked((ushort) ((motion.YRaw >> 8) + dy))) & 63;
                clocks += (probe == 0 ? 378 : probe == 1 ? 244 : 296) +
                    2284 + (side < 0 ? 32 : 0) + (dy < 0 ? 32 : 0);
                if (probe == 0)
                {
                    if (tile == 0x3C)
                        return clocks + 6 + 66 + (side > 0 ? 144 : 216);
                    clocks += 32;
                }
                if (tile < 0x33)
                {
                    if (probe != 2) continue;
                    clocks += 6 + 80;
                    break;
                }
                if (probe != 2)
                    clocks += 6;
                if (tile == 0x36)
                {
                    clocks += 38 + 80;
                    break;
                }
                return clocks + 120 + (side > 0 ? 144 : 216);
            }
        }
        if (!allowClear)
            throw new NotSupportedException("No supported X2 wall was found for the kick.");
        // Both sides completed. The third height remains in +81 even
        // when neither side furnished a wall. Include the $BB8D return.
        probe = 2;
        right = false;
        tile = -1;
        // Relative to walking, $BB9C reaches $BBB8 through a 16,592
        // clock JSL. The other branches save 28 clocks before $BBB8
        // and 32 more at $BB4F. The clear path adds 16,532 in all.
        return clocks + 208;
    }

    private static int Kick(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        ref X2PlayerDispatchTimers timers, X2PlayerDispatchInput input, X2PlayerAnimationClock animation,
        ref ulong slots, out X2WallKickFlash? flash, out int animationEntry)
    {
        animationEntry = 180; // $9ADF reaches $B957.
        flash = null;
        bool right = (timers.WalkGrace & 0x40) != 0;
        int clocks = 0;
        if (player.Substate == 0)
        {
            bool boost = (input.Held & Dash) != 0;
            var wall = player.Wall;
            if (boost)
                wall = wall with { DashWindow56 = 16 };
            // $9AA9 restores the side saved by the slide or wall probe.
            player = player with
            {
                Substate = 2, Wall = wall, Arm = player.Arm with { Direction69 = timers.WalkGrace },
                Flags11 = (byte)((player.Flags11 & 0x3F) | timers.WalkGrace)
            };
            motion = motion with { SurfaceDrift = 0 };
            timers = timers with { StepTime = 4 };
            clocks += 2364 + (boost ? 40 : 0);
            clocks += Allocate(ref slots, out int? slot);
            if (slot is int index)
            {
                // $C375 obtains a slot once. Phase zero of the ID $10
                // handler later translates subtype $0E into animation 6.
                int dy = wall.Probe81 switch
                {
                    0 => 18, 1 => 0, 2 => -16,
                    _ => throw new NotSupportedException("Invalid X2 wall kick probe.")
                };
                ushort x = unchecked((ushort) ((motion.XRaw >> 8) + (right ? 14 : -14)));
                ushort y = unchecked((ushort) ((motion.YRaw >> 8) + dy));
                flash = new X2WallKickFlash(index, x, y, (byte) ((player.Flags11 & 0xF1) | 4));
                clocks += 900 - (right ? 0 : 18) + (dy < 0 ? 18 : 0);
            }
            else
                clocks += 148;
            animation.Set(0x64);
        }

        if (player.Substate == 2)
        {
            if (timers.StepTime > 4)
                throw new NotSupportedException("Unexpected X2 wall kick preparation timer.");
            if (timers.StepTime != 0)
            {
                timers = timers with { StepTime = (byte) (timers.StepTime - 1) };
                return clocks + 290;
            }

            // $9AE4 temporarily reverses the facing bit. Velocity changes
            // on this visit, but $C61A is first reached on the next one.
            bool boost = player.Wall.DashWindow56 != 0;
            short speed = boost ? (short) 0x375 : (short) 0x178;
            motion = motion with { VelocityX = right ? (short) -speed : speed, VelocityY = 0x553,
                AirSpeed = speed, GravityY = 64 };
            timers = timers with { StepTime = 8 };
            player = player with { Substate = 4, DashBoost55 = (byte) (boost ? 16 : 0) };
            animationEntry = 0;
            return clocks + 1406 + (boost ? 110 : 0) - (right ? 0 : 64);
        }

        if (player.Contacts2B == 8)
        {
            // $9B26..9B2C jumps to $BA25 before decrementing +4E.
            // Keep the rising speed and pose through the late call.
            player = player with { Mode = 8, Substate = 0 };
            animationEntry = 0;
            return clocks + 550;
        }
        if (timers.StepTime is 0 or > 8)
            throw new NotSupportedException("Unexpected X2 wall kick motion timer.");
        timers = timers with { StepTime = (byte) (timers.StepTime - 1) };
        if (timers.StepTime == 0)
        {
            // $9B7A. The animation is selected without a countdown step.
            if ((input.Held & JumpButton) == 0)
                throw new NotSupportedException("An early X2 wall kick release enters a fresh fall.");
            player = player with { Mode = 6, Substate = 2 };
            animation.Set(0x4C);
            animationEntry = 0;
            return clocks + 326 + 1644;
        }
        animationEntry = 212;
        short vy = unchecked((short) (motion.VelocityY - motion.GravityY));
        motion = motion with { VelocityY = vy, XRaw = (motion.XRaw + motion.VelocityX) & 0xFFFFFF,
            YRaw = (motion.YRaw - vy) & 0xFFFFFF };
        return clocks + 326 + 1408 + (motion.VelocityX < 0 ? 8 : 0) + (vy < 0 ? 40 : 0);
    }
}
