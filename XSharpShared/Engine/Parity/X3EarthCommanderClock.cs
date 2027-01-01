using System;
using System.Numerics;

namespace XSharp.Engine.Parity;

internal readonly record struct X3CommanderState(byte Active, byte Routine, byte Phase, byte Side,
    byte Stage, byte Angle, byte Delay, byte Wait, byte Volley, short Vx, short Vy);

internal readonly record struct X3CommanderServices(ushort X, ushort Y, ushort Player, ushort Home,
    byte Occupied, byte? Rotor, bool Submitted, bool? Pair, ushort? Weapon, bool? Draw,
    byte? First = null, byte? Last = null);

internal readonly record struct X3CommanderStep(X3CommanderState State, X3MotionKind? Move, byte Allocated,
    int CpuMasterCycles, ushort? InstalledRotor = null);

/// <summary>
/// X3 USA $07:995D. X and Y are integer origins after motion and terrain,
/// or the incoming origin on a stationary visit. Exclude motion, probes,
/// animation, receiver scan, player pair and draw costs.
/// </summary>
internal readonly record struct X3EarthCommanderClock(ushort Page)
{
    // $07:99DE calls the receiver scan. A lethal shield hit
    // dispatches $04:CEDC instead of comparing the player and
    // testing the display window. Exclude the repeated pair at $D784.
    public X3CommanderStep ShieldDefeat(X3CommanderState s, X3CommanderServices call,
        X3PairResult impact, short shieldVx, bool right)
    {
        if (Page is < 0x0D18 or >= 0x10D8 || (Page - 0x0D18) % 64 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));
        if (s is not { Active: 1, Routine: 2, Phase: 4 or 6, Side: <= 1, Volley: > 0 and <= 23 } ||
            call is not { Submitted: true, Draw: null, Rotor: null, Pair: null, Weapon: ushort slot } ||
            slot is < 0x10D8 or >= 0x1318 || (slot - 0x10D8) % 64 != 0 ||
            impact is not { Hit: true, OverlapX: >= -10 and < 0, OverlapY: short dy } ||
            System.Math.Abs((int)dy) <= 17) throw Unsupported();

        int work = Ground(ref s, call, unchecked((short)(call.Player - call.X)),
            (short)(call.Home - call.Y), out var move);
        if (move == null) throw Unsupported();
        int horizontal = 512 + 612 - (right ? 0 : 24);
        work += DefeatAdjustment(shieldVx, horizontal, 114 + 220);
        return new(s with { Routine = 4, Phase = 0, Side = 0, Volley = (byte)(s.Volley - 1) }, move, 0, work);
    }

    public X3CommanderStep IceDefeat(X3CommanderState s, X3CommanderServices call,
        X3PairResult impact, short iceVx, bool right)
    {
        if (Page is < 0x0D18 or >= 0x10D8 || (Page - 0x0D18) % 64 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));
        if (s is not { Active: 1, Routine: 2, Phase: 0 or 2, Side: <= 1, Volley: > 0 and <= 23 } ||
            call is not { Submitted: true, Draw: null, Rotor: 2, Pair: null, Weapon: ushort slot, First: null, Last: null } ||
            slot is < 0x10D8 or >= 0x1318 || (slot - 0x10D8) % 64 != 0 ||
            impact is not { Hit: true, OverlapX: short x, OverlapY: short y } ||
            x is < -20 or 0 or > 20 || y is < -16 or 0 or > 16) throw Unsupported();

        int work = Fly(ref s, unchecked((short)(call.Player - call.X)), (short)(call.Home - call.Y), out var move);
        // $04:D794 and $D81A compare the penetration depth on each
        // axis with the corresponding radius from $06:BAD8. Deeper
        // contacts copy the ice origin and skip the facing adjustment.
        int horizontal = System.Math.Abs((int)x) > 11 ? 586 : 512 + 612 - (right ? 0 : 24) - (x > 0 ? 72 : 0);
        int vertical = System.Math.Abs((int)y) > 7 ? 114 + 220 : 702 + 72 + (y < 0 ? 72 : 0);
        work += DefeatAdjustment(iceVx, horizontal, vertical);
        return new(s with { Routine = 4, Phase = 0, Volley = (byte)(s.Volley - 1) }, move, 0, work);
    }

    private static int DefeatAdjustment(short vx, int horizontal, int vertical)
    {
        const int normal = 208 + 372 + 82 + 156;
        // $04:CFA8 reads the weapon's retained horizontal velocity.
        int recoil = vx switch { < 0 => 256 + 200, > 0 => 192 + 200, _ => 176 + 306 };
        int feedback = 668 + 244 + 154 + recoil + horizontal + vertical + 374;
        return 124 + feedback + 38 + 118 - normal;
    }

    public X3CommanderStep Advance(X3CommanderState s, X3CommanderServices call)
    {
        if (Page is < 0x0D18 or >= 0x10D8 || (Page - 0x0D18) % 64 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));
        if (s.Active != 1 || s.Side > 1) throw Unsupported();
        int dx = unchecked((short)(call.Player - call.X));
        if (s.Routine != 2)
        {
            if (call.Rotor.HasValue || call.Draw.HasValue || call.Weapon.HasValue || call.Pair.HasValue ||
                call.First.HasValue || call.Last.HasValue)
                throw Unsupported();
            if (s.Routine == 4 && s.Phase == 4)
                return new(s with { Active = 0, Routine = 0, Phase = 0, Side = 0 }, null, 0,
                    X3CommanderBreakClock.ReleaseBody(linked: true));
            if (s.Routine != 0 || s.Phase != 0) throw Unsupported();
            int setup = dx < 0 ? 4884 : 4868;
            byte rotor = 0;
            ushort? installed = null;
            // Exhaustion leaves the former +3C pointer in place.
            if (call.Occupied == 255) setup += 530;
            else
            {
                rotor = Allocate(call.Occupied, 1, ref setup);
                installed = (ushort)(0x1318 + 64 * BitOperations.TrailingZeroCount((uint)rotor));
            }
            // Hover leaves +36 at the previous occupant's value. Only
            // entering a sweep or losing the rotor replaces that byte.
            return new(new(1, 2, 0, 0, 0, s.Angle, 0, 0, 8, 0, 208), null, rotor, setup, installed);
        }

        if (call.Weapon != 0 || call.Pair == true || !call.Draw.HasValue ||
            (!call.Submitted && call.Pair.HasValue) || s.Volley > 23)
            throw Unsupported();
        int height = (short)(call.Home - call.Y);
        X3MotionKind? move;
        int work;
        byte allocated = 0;
        if (s.Phase is 0 or 2)
        {
            if (call.Rotor is not (2 or 4) || call.First.HasValue || call.Last.HasValue)
                throw Unsupported();
            work = Fly(ref s, dx, height, out move);
            if (call.Rotor == 4)
            {
                if (s.Volley == 0) throw Unsupported();
                // A dying rotor forces the rotating pair after motion.
                // Clear only the low byte of the horizontal speed.
                s = s with { Phase = 4, Stage = 0, Angle = 0, Wait = 80, Vx = (short)(s.Vx & ~255) };
                work += 5648 + (dx < 0 ? 16 : 0) + VolleySide(call.X, call.Player);
                allocated = Allocate(call.Occupied, 2, ref work);
            }
        }
        else
        {
            if (call.Rotor.HasValue) throw Unsupported();
            work = Ground(ref s, call, dx, height, out move);
        }

        // $07:9BC9 runs even on the ground. Neither a failed second
        // allocation nor a full projectile pool defers the timer reload.
        if (s.Volley == 0)
        {
            work += 3678 + VolleySide(call.X, call.Player);
            allocated = Allocate(call.Occupied, 2, ref work);
        }
        s = s with { Volley = s.Volley == 0 ? (byte)23 : (byte)(s.Volley - 1) };
        if (!call.Submitted) work -= 246;
        else if (!call.Pair.HasValue) work -= 96;
        if (!call.Draw.Value)
        {
            s = s with { Routine = 4, Phase = 4 };
            work += 70;
        }
        return new(s, move, allocated, work);
    }

    private static int Fly(ref X3CommanderState s, int dx, int height, out X3MotionKind? move)
    {
        move = X3MotionKind.VelocityOnly;
        if (s.Phase == 0)
        {
            if (height is >= -48 and < 48) return 2550;
            bool ascending = s.Vy > 0;
            s = s with { Vy = (short)-s.Vy };
            if (!ascending) return 2768;
            if (dx is < -64 or >= 64) return 3332;
            s = s with { Phase = 2, Side = (byte)(dx > 0 ? 0 : 1), Angle = (byte)(dx > 0 ? 8 : 24), Delay = 6 };
            return dx > 0 ? 3632 : 3660;
        }

        if (s.Stage == 0)
        {
            // Motion used the old velocities. The new pair is for the
            // next dispatch, even when the angle changes on this one.
            if (s.Angle > 31 || s.Delay > 6) throw Unsupported();
            s = s with { Vx = Component(s.Angle), Vy = Component(s.Angle + 8) };
            if (s.Delay > 0)
            {
                s = s with { Delay = (byte)(s.Delay - 1) };
                return 2600;
            }
            bool braking = s.Angle == 16;
            int work = s.Side == 0 ? 2754 : s.Angle == 0 ? 2768 : 2776;
            int next = s.Angle + (s.Side == 0 ? 1 : -1);
            s = s with { Delay = 6, Angle = (byte)(next & 31) };
            if (!braking) return work;
            s = s with { Side = (byte)(s.Side ^ 1), Stage = 1, Wait = 40 };
            return work + 150;
        }
        if (s.Stage == 2)
        {
            move = null;
            bool rise = s.Wait == 0;
            s = rise ? s with { Stage = 3 } : s with { Wait = (byte)(s.Wait - 1) };
            return rise ? 2366 : 2350;
        }

        move = X3MotionKind.SubtractXAddY;
        s = s with { Vy = (short)(s.Vy + 16) };
        if (s.Stage == 1)
        {
            if (s.Vy < 0) return 2598;
            s = s with { Stage = 2 };
            return 2658;
        }
        if (s.Stage != 3) throw Unsupported();
        if (s.Vy < 464) return 2648;
        s = s with { Stage = 0, Angle = 0, Delay = 6 };
        return 2786;
    }

    private static int Ground(ref X3CommanderState s, X3CommanderServices call, int dx,
        int height, out X3MotionKind? move)
    {
        move = X3MotionKind.SubtractBoth;
        if (s.Phase == 4 && call.First == 0)
        {
            if (call.Last == 0)
            {
                s = s with { Vy = (short)(s.Vy - 64) };
                return 2206;
            }
            if (call.Last != 4 || dx >= 0) throw Unsupported();
            s = s with { Phase = 6, Vx = -32, Vy = 0 };
            return 2510;
        }
        if (s.Phase != 6 || s.Wait == 0 || height is < -128 or >= 128) throw Unsupported();
        s = s with { Wait = (byte)(s.Wait - 1) };
        if (s.Wait == 0)
        {
            if (call.First.HasValue || call.Last.HasValue) throw Unsupported();
            move = null;
            s = s with { Routine = 4, Phase = 2 };
            return 1862;
        }
        if (call.First != 4 || call.Last != 4 || s.Vx is >= 0 or < -512) throw Unsupported();
        bool capped = s.Vx == -512;
        s = s with { Angle = 1, Vx = (short)System.Math.Max(-512, s.Vx - 32) };
        return capped ? 3426 : 3408;
    }

    private static short Component(int angle)
    {
        ReadOnlySpan<short> quarter = [0, 99, 195, 284, 361, 425, 472, 501, 512];
        int i = angle & 15;
        int speed = quarter[i > 8 ? 16 - i : i];
        return (short)((angle & 16) == 0 ? speed : -speed);
    }

    // The launch uses the opposite subtraction from facing. Negating
    // the signed minimum in wider arithmetic would take the wrong path.
    private static int VolleySide(ushort x, ushort player) => unchecked((short)(x - player)) switch
    {
        < -254 => 58,
        >= 0 and <= 253 => 0,
        _ => 18
    };

    private static byte Allocate(int occupied, int count, ref int work)
    {
        byte allocated = 0;
        for (int i = 0; i < 8 && count > 0; i++)
        {
            if ((occupied & (1 << i)) != 0) continue;
            allocated |= (byte)(1 << i);
            work += 174 * i;
            count--;
        }
        work += count switch { 0 => 0, 1 => 428, _ => 778 };
        return allocated;
    }

    private static NotSupportedException Unsupported() => new("Unmodeled Earth Commander dispatch.");
}
