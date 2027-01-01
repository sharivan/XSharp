using System;

namespace XSharp.Engine.Parity;

/// <summary>
/// Ordinary X3 USA player dispatch from $04:8054 until $04:8059.
/// Keep the charge palette, movement and script tick in their existing
/// clocks. Unmodeled preparations and actions can be omitted independently.
/// </summary>
internal static class X3PlayerActionClock
{
    private static int Dispatch(bool startingDash)
    {
        // $81D0..8241 and the short $AA46, $A8C8, $A994, $B104, $A9E0 paths.
        // $A994 accepts a rightward ground dash through $C9E3. Leave
        // the two direct terrain reads with their own service.
        int dispatch = 670 + 342 + 234 + (startingDash ? 1736 : 158) + 206 + 248;
        // $AB61 issues three JSRs. Exclude the body and RTS of $AF13.
        const int guards = 3 * 46 + 266 + 142;
        return dispatch + guards;
    }

    // $04:AB6A reads +$7D. A carried shield returns through $AB60
    // without changing the charge counter or checking held fire.
    internal static int PrepareCarried(bool startingDash) => Dispatch(startingDash) + 30 + 22 + 42;

    // $AD28 enters the same stored-shot cleanup as $AD07.
    internal static int ReleaseFrost(byte phase) => Dispatch(false) + (phase switch
    {
        8 => 7764,
        10 => 7816,
        _ => throw new NotSupportedException("Expected the charged shield release.")
    });

    // $04:AB6A..AD6E. Both arm stocks are ready. The saber is
    // absent, so $AD85 restores the Buster palette via $B6D6.
    internal static int ReleaseGroundArm() => Dispatch(false) + 1396 + 5630 + 728;

    // The ordinary helper exits require unlocked X, no competing request,
    // a dry ground weapon and the standard arm charge path. The caller
    // owns both indexed JSRs. The selected action starts at callee entry.
    public static int Prepare(byte level, byte timer, out byte nextLevel, out byte nextTimer, bool startingDash = false)
    {
        int dispatch = Dispatch(startingDash);
        nextLevel = level;
        if (level == 0)
        {
            // $ABC3 with fire released.
            nextTimer = 0;
            return dispatch + 696;
        }
        if (level == 10)
        {
            // $04:AD28 rewrites +$57 before checking held fire. The
            // release branch at $AD38 is outside this preparation.
            nextTimer = 201;
            return dispatch + 788;
        }
        if (level is not (4 or 6 or 8))
            throw new NotSupportedException("Expected idle or an ordinary held-charge level.");

        // INC $57 precedes the comparison. An overflow restarts the byte.
        nextTimer = unchecked((byte)(timer + 1));
        int work = dispatch + 838;
        if (nextTimer >= (level switch { 4 => 0x50, 6 => 0x8C, _ => 0xC8 }))
        {
            nextLevel += 2;
            work += level switch { 4 => 116, 6 => 378, _ => 214 };
        }
        return work;
    }

    // $83E3 substate 02. Incoming +$1A, not the new speed, decides the
    // $CAFB branch. $CAD9 uses CPX #3 followed by BPL, including wrap.
    public static int Walking(bool left, byte kind, short velocity, out byte facing)
    {
        int selection = kind switch
        {
            0 => 702,
            < 3 or >= 0x83 => 770,
            < 5 => 822,
            < 9 => 874,
            < 13 => 926,
            _ => 900
        };
        if (velocity <= 0)
        {
            selection += velocity == 0 ? 16 : 10;
            if (kind is > 0 and < 13 or >= 0x83)
                selection -= 50;
        }
        // $A62A sets facing before $AF8E reads the direction bit.
        facing = (byte)(left ? 0 : 0x40);
        int direction = left ? 134 : 188;
        if (left) selection += 32;
        // Exclusive action work and the JSL/RTS at $B862 and $B866.
        return 904 + direction + selection + 104;
    }

    // $8A29, ordinary rightward ground dash. The initial tick includes
    // resetting +$75 before $B42F looks for a free short actor.
    public static int Dash(bool startup, byte budget, byte logic, bool blocked, bool ceiling,
        int? firstFree, out byte nextBudget)
    {
        if (startup && budget != 0)
            throw new ArgumentException("Startup resets the dust budget.", nameof(budget));

        return (startup ? 4996 : 1298) + Dust(budget, logic, blocked, ceiling, firstFree, out nextBudget);
    }

    // $A994 replaces the short dash gate. $CA52 probes both sides
    // and $C9E3 checks the forward corners. All eight terrain lookups
    // are charged by the caller. No steering reversal or upper dash.
    internal static int BeginAirDash(bool right)
    {
        const int sides = 318 + 550 + 276 + 296 + 134 + 574 + 276 + 296 + 134 + 66;
        const int gate = 68 + 200 + 68 + 400 + 474 + 336 + 114 + 74 + 162 + 62 + 102;
        return sides + gate - (right ? 24 : 0) - 158;
    }

    // $8AB6 installs the firing strip, queues the sound and sets
    // horizontal speed before the ordinary $8AF0 control path.
    internal static int AirDashStrip(bool right) =>
        244 + 466 + 46 + 586 + 106 + 92 + 42 + 338 + 200 + 22 - 52 - (right ? 18 : 0);

    // $04:8AB6..8B2D, after setup with Dash held. $B862 owns the
    // motion wrapper only. $8B1E underflow selects recovery after
    // this move, bypassing the spark, arm decrement and script tick.
    internal static int HorizontalAirDash(bool right, bool underflow, bool firing)
    {
        int move = 52 + 366 + 52 + 212 + 68 + 104 - (right ? 20 : 0);
        if (underflow) return move + 90 + 124 + 102;
        return move + 152 + (firing ? 144 : 84) + 24 + 104;
    }

    // $04:8B7A. Bind the recovery strip once. Timer expiry at $8BB3
    // precedes the direction test. Either exit skips motion and tick.
    internal static int HorizontalRecovery(bool first, bool expired, bool steering, bool firing)
    {
        int setup = first ? 234 + 200 + 190 + 74 + 512 + 106 + 92 + 42 : 52;
        const int exit = 84 + 102 + 88;
        if (expired) return setup + 288 + exit;
        if (steering) return setup + 180 + 68 + 114 + exit;
        return setup + 180 + 108 + 104 + 40 + (firing ? 136 : 76) + 104;
    }

    // $04:8A5D calls $B42F before testing release. On the short
    // $A7A8 exit there is no movement or script tick.
    // $B57C takes the shorter path through $B583 on opposite input.
    // $8AA1 moves before $8AA4 decrements +$52. On underflow
    // $8AA6 skips the script tick. The motion clock charges the step.
    internal static int DashRelease(byte budget, byte logic, int? firstFree, bool opposite, bool timedOut) =>
        (timedOut ? 1188 : opposite ? 942 : 966) + Dust(budget, logic, false, false, firstFree, out _);

    // $04:C988 admits on three open probes. The terrain service
    // owns the lookups. Only the walk continues into $845C here.
    internal static int GroundJump(byte action, bool right, byte budget, byte logic, int? firstFree)
    {
        const int headroom = 324 + 252 + 252 + 76 + 44;
        int orient = right ? 500 : 532;
        return headroom + orient + (action switch
        {
            0 => 76 + 306 + 40 + 238 + 102 + 46 + 24 + 148,
            4 => 76 + 238 + 62 + 136 + 62 + 102 + 278 + 24,
            0x14 => 52 + 46 + Dust(budget, logic, false, false, firstFree, out _) + 238 +
                62 + 200 + 24 + 182 + 62 + 102 + 130,
            _ => throw new NotSupportedException("Expected X3 jump from idle, walk or ground dash.")
        });
    }

    private static int Dust(byte budget, byte logic, bool blocked, bool ceiling, int? firstFree, out byte nextBudget)
    {
        nextBudget = budget;
        int skip = blocked ? 132 : ceiling ? 194 : budget >= 6 ? 256 : (logic & 3) != 0 ? 320 : 0;
        if ((skip == 0) != firstFree.HasValue || firstFree is < 0 or > 40)
            throw new ArgumentException("Expected the first free slot only when a search ran.", nameof(firstFree));
        if (firstFree is not int index) return skip;
        if (index == 40) return 8274;

        // The successful request still owns the scan, position and
        // budget update. Terrain and the actor itself run separately.
        nextBudget++;
        return 1836 + 174 * index;
    }

    public static int Cleanup(byte flags, out byte cleared)
    {
        // $8244..8248 tail-jumps to $A600. Only the +$B8 zero exit ends here.
        cleared = (byte)(flags & ~0x29);
        return 84 + 88;
    }
}
