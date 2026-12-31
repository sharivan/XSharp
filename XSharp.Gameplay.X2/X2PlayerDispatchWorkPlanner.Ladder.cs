using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Signed probe byte, terrain bypass and the combined $1FD0 speed bits.</summary>
[Serializable]
public readonly record struct X2PlayerLadderState(byte Offset86, byte Skip64 = 0, bool FastClimb = false);

public static partial class X2PlayerDispatchWorkPlanner
{
    private const int Up = 0x800;
    private const int Down = 0x400;
    private const int LadderLookup = 2524; // $C327 and $CB5C with 8-bit indices, excluding the JSR.

    private static int FindLadder(ref X2PlayerDispatchState player, X2PlayerDispatchMotion motion,
        ref X2PlayerDispatchTimers timers, Func<ushort, ushort, byte> readTile, ref int animationEntry)
    {
        // $9882 checks before a rising step, $9968 after a falling one.
        // $C418 tries center, right, then left and retains the final offset.
        int x = motion.XRaw >> 8;
        ushort y = (ushort) (motion.YRaw >> 8);
        int clocks = 138 + 152 + LadderLookup;
        int dx = 0;
        if (readTile((ushort) x, y) != 0x12)
        {
            clocks += 124 + LadderLookup;
            dx = 8;
            if (readTile(unchecked((ushort) (x + dx)), y) != 0x12)
            {
                clocks += 108 + LadderLookup + 32;
                dx = -8;
                if (readTile(unchecked((ushort) (x + dx)), y) != 0x12)
                {
                    player = player with { Ladder = player.Ladder with { Offset86 = 0xF8 } };
                    return clocks + 62; // $996B rejoins $9974.
                }
            }
        }

        // The first two successful tests take BEQ $C437. On success
        // $BAC0 selects the mount before the usual fall pose advance.
        if (dx >= 0) clocks += 6;
        timers = timers with { StepTime = 0x2A };
        player = player with { Mode = 0x24, Substate = 0,
            Ladder = player.Ladder with { Offset86 = unchecked((byte) dx) } };
        animationEntry = 0;
        return clocks + 86 + 224;
    }

    private static int Mount(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        X2PlayerAnimationClock animation, out int animationEntry)
    {
        animationEntry = 0;
        if (player.Substate == 0)
        {
            // $B24B..B269 changes the word at +05, retaining +04.
            // $B26D resets +50. $B957 then decrements it from zero
            // and selects the script a second time without advancing.
            int offset = unchecked((sbyte) player.Ladder.Offset86);
            int center = (((motion.XRaw >> 8) + offset) & 0xFFF0) + 8;
            motion = motion with { XRaw = (center << 8) | (motion.XRaw & 255), SurfaceDrift = 0 };
            player = player with { Substate = 1 };
            animation.Set(0x68);
            return 678 + (offset < 0 ? 18 : 0) + 1282 + 240 + 1282;
        }

        if ((animation.State.Flags & 128) != 0)
        {
            // $B274 checks the marker before advancing, then $C664
            // consumes the target stored in +4E by the entry routine.
            player = player with { Mode = player.Timers.StepTime, Substate = 0 };
            return 152 + 102;
        }
        animationEntry = 180;
        return 144;
    }

    private static int Climb(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        X2PlayerDispatchInput input, X2PlayerAnimationClock animation, Func<ushort, ushort, byte> readTile,
        out int animationEntry)
    {
        // $B2F6..B32C. The first active call clears contact and disables
        // the late terrain pass. $BE74 and $C669 reset lateral speed.
        int clocks = 294;
        animationEntry = 0;
        if (player.Substate == 0)
        {
            clocks += 370 + ((player.Flags11 & 0x40) != 0 ? 500 : 532) + 148 + 1282;
            player = player with { Substate = 1, Contacts2B = 0, Ladder = player.Ladder with { Skip64 = 1 } };
            motion = motion with { VelocityX = 0, GravityY = 0, AirSpeed = 376 };
            animation.Set(0x6B);
        }

        // $B32E..B35E. The overhead probe is taken only for Up. Bit
        // pair $0A at $1FD0 doubles the signed vertical velocity.
        ushort x = (ushort) (motion.XRaw >> 8), y = (ushort) (motion.YRaw >> 8);
        bool up = (input.Held & Up) != 0;
        bool down = (input.Held & Down) != 0;
        bool blocked = false;
        if (up)
        {
            blocked = readTile(x, unchecked((ushort) (y - 22))) >= 0x33;
            clocks += (blocked ? 154 : 148) + LadderLookup + 32;
        }
        if (!blocked)
            clocks += up ? 224 : down ? 206 : 136;
        int vy = blocked ? 0 : up ? 376 : down ? -376 : 0;
        clocks += 132;
        if (player.Ladder.FastClimb)
        {
            clocks += 54;
            vy *= 2;
        }
        motion = motion with { VelocityY = (short) vy };

        // $B360..B380. Empty space or a new jump detaches before
        // movement. $BA25 initializes the actual fall on the next call.
        byte center = readTile(x, y);
        clocks += (center == 0 ? 136 : 168) + LadderLookup;
        bool release = (input.Pressed & JumpButton) != 0;
        if (center != 0)
        {
            if (center == 0x13)
            {
                if (up)
                    throw new NotSupportedException("The X2 ladder top requires a different transition.");
                clocks += 62;
            }
            clocks += release ? 62 : 68;
        }
        if (center == 0 || release)
        {
            player = player with { Mode = 8, Substate = 0, Ladder = player.Ladder with { Skip64 = 0 } };
            return clocks + 328;
        }

        if (readTile(x, unchecked((ushort) (y + 16))) == 0x3B)
            throw new NotSupportedException("An X2 ladder bottom requires a separate ground transition.");
        clocks += 130 + LadderLookup;
        if (vy == 0)
            return clocks + 140; // $B399 leaves the pose still.

        // $C615 calls $00:DA02 before $B957 advances the ladder pose.
        motion = motion with { YRaw = (motion.YRaw - vy) & 0xFFFFFF };
        animationEntry = 180;
        return clocks + 178 + 492 + (vy < 0 ? 6 : 0);
    }
}
