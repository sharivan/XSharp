using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

/// <summary>Simulation-side firing phases from player sprite 00, independent of rendered animation.</summary>
[Serializable]
public sealed class X2GunPoseClock
{
    private enum Mode : byte
    {
        Idle, Walk, Rising, Falling, Dash, Wall, Ladder
    }
    private Mode mode;
    private int phase, remaining = 1, shooting;
    private bool pendingJump;
    private PlayerState before;
    private FixedSingle priorVy;
    private static readonly int[] Walk = [2, 2, 3, 3, 3, 2, 2, 3, 3, 3], ShootWalk = [3, 3, 3, 2, 3, 3, 3, 3, 2, 3], Dash = [2, 1, 1, 2];

    public void BeforeUpdate(PlayerState state, FixedSingle vy)
    {
        before = state;
        priorVy = vy;
        if (pendingJump)
        {
            Set(Mode.Rising);
            pendingJump = false;
        }
    }
    public byte Capture(PlayerState state)
    {
        Mode firing = state == PlayerState.JUMP && mode is Mode.Dash or Mode.Walk ? mode : Select(state);
        if (firing == Mode.Rising && mode == Mode.Falling)
            firing = mode;
        if (firing == Mode.Dash && mode != Mode.Dash)
            Set(Mode.Dash);
        int argument = firing switch
        {
            Mode.Walk => 9,
            Mode.Rising => 1,
            Mode.Falling => 4,
            Mode.Dash => 19,
            Mode.Wall => 24,
            Mode.Ladder => state == PlayerState.LADDER ? 34 : 31,
            _ => 0
        };
        shooting = 16;
        return (byte) (2 * (argument + (argument == 0 ? 0 : phase)));
    }
    public void AfterMotion(PlayerState state, FixedSingle vy, bool jumpMoved = false)
    {
        Mode next = Select(state);
        if (state == PlayerState.JUMP && before is not (PlayerState.JUMP or PlayerState.GOING_UP or PlayerState.WALL_JUMP or PlayerState.FALL))
        {
            if (!jumpMoved)
            {
                pendingJump = true;
                return;
            }
            Set(Mode.Rising);
        }
        // Native normal-jump control changes to falling one update after a natural apex.
        // Ceiling cancellation installs falling immediately instead.
        if (next == Mode.Rising && vy > 0 && (priorVy > 0 || vy == FixedSingle.FromRawValue(64 << 8)))
            next = Mode.Falling;
        if (next == Mode.Rising && mode == Mode.Falling && vy >= 0)
            next = mode;
        if (next != mode)
            Set(next);
        Advance();
        if (shooting > 0)
            shooting--;
    }
    private static Mode Select(PlayerState state)
    {
        return state switch
        {
            PlayerState.WALK or PlayerState.PRE_WALK => Mode.Walk,
            PlayerState.JUMP or PlayerState.GOING_UP or PlayerState.WALL_JUMP => Mode.Rising,
            PlayerState.FALL => Mode.Falling,
            PlayerState.PRE_DASH or PlayerState.DASH or PlayerState.POST_DASH => Mode.Dash,
            PlayerState.WALL_SLIDE => Mode.Wall,
            PlayerState.LADDER or PlayerState.PRE_LADDER_CLIMB or PlayerState.TOP_LADDER_CLIMB or PlayerState.TOP_LADDER_DESCEND => Mode.Ladder,
            _ => Mode.Idle
        };
    }

    private void Set(Mode value)
    {
        mode = value;
        phase = 0;
        remaining = Duration();
    }
    private int Duration()
    {
        return mode switch
        {
            Mode.Walk => (shooting > 0 ? ShootWalk : Walk)[phase],
            Mode.Dash => Dash[phase],
            Mode.Rising or Mode.Falling => 4,
            _ => 1
        };
    }

    private void Advance()
    {
        if (--remaining != 0)
            return;
        phase = mode switch
        {
            Mode.Walk => (phase + 1) % 10,
            Mode.Dash => System.Math.Min(phase + 1, 3),
            Mode.Rising or Mode.Falling => System.Math.Min(phase + 1, 2),
            _ => 0
        };
        remaining = Duration();
    }
}
