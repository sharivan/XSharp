using System;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>A scene may retain the native wait image independently of the movement owner.</summary>
public interface IX3PlayerWaitPose
{
    byte? PlayerWaitImage { get; }
}

/// <summary>Player action1E at04:936E. Uses engine-positive-down Q8 speeds;
/// the retained original code uses positive-up vertical speed. Motion and stored
/// speed differ at initialization, floor transitions and the terminal clamp.</summary>
[Serializable]
public sealed class X3PlayerWaitControl
{
    public enum Phase { Pending, Air, Grounded, Reinitialize, Releasing, Done }
    [Serializable]
    public readonly record struct State(Phase Phase, int Animation, int Entry, byte Remaining);
    public readonly record struct Input(bool Floor, short VelocityX, short VelocityY,
        short TerminalSpeed, byte HorizontalDeceleration = 0, bool AlternateIdle = false);
    public readonly record struct Update(short VelocityX, short VelocityY, short MotionX, short MotionY,
        bool GroundPose, byte Image, bool ResetMovement = false, bool Released = false);

    private State state = new(Phase.Pending, -1, -1, 0);
    public State Snapshot => state;
    public bool Active => state.Phase != Phase.Done;
    public bool Waiting => state.Phase is Phase.Air or Phase.Grounded or Phase.Reinitialize or Phase.Releasing;
    public byte Image => state.Animation < 0 ? (byte)0 : Frame.Image;
    private X3PlayerWaitData.Entry[] Script => X3PlayerWaitData.Animations[state.Animation];
    private X3PlayerWaitData.Entry Frame => Script[state.Entry];
    private int NextEntry => state.Entry + 1 < Script.Length ? state.Entry + 1 : X3PlayerWaitData.Loops[state.Animation];

    // Idle image changes are visible to the actor queue one visit before
    // the corresponding sprite transfer. Report the two events without
    // advancing the script or retaining a second animation clock.
    public (byte? Transfer, byte? Select) IdleImageEvents
    {
        get
        {
            if (state is not { Phase: Phase.Grounded, Animation: 0 }) return default;
            return (state.Remaining == Frame.Duration ? Frame.Image : null,
                state.Remaining == 1 ? Script[NextEntry].Image : null);
        }
    }

    public void RequestRelease()
    {
        if (Waiting) state = state with { Phase = Phase.Releasing };
        else Cancel();
    }
    public void Cancel() => state = new(Phase.Done, -1, -1, 0);

    public PlayerControlFrame AdvancePlayer(Player player) => AdvancePlayer(player, false);

    // $18 left the floor flag clear. On the first $1E visit the newly
    // patched floor is resolved *after* selecting the fall cell. Even a
    // foot one pixel inside the panel may not select idle until next time.
    public PlayerControlFrame AdvanceHatch(Player player, int floorY)
    {
        if (state.Phase != Phase.Pending) return AdvancePlayer(player);
        int overlap = player.CollisionBox.Bottom.Floor() - floorY + 1;
        if (overlap is >= 1 and <= 16) player.Origin -= (0, overlap);
        return AdvancePlayer(player, true) with { AnimationStart = 4 };
    }

    private PlayerControlFrame AdvancePlayer(Player player, bool enteringHatchWait)
    {
        static short Q8(FixedSingle value) => unchecked((short)(value.RawValue >> (FixedSingle.FIXED_BITS_COUNT - 8)));
        static Vector VectorQ8(short x, short y) => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
        var physics = player.Physics;
        var terminal = player.Underwater ? physics.WaterMaximumFallSpeed : physics.MaximumFallSpeed;
        var step = Advance(new(!enteringHatchWait && player.HasFloorContact, Q8(player.Velocity.X), Q8(player.Velocity.Y), Q8(terminal)));
        // $04:938F / $939F enter the fall or idle script with the arm lowered.
        if (step.Released)
            player.RestartIdleAfterX3Wait();
        else if (step.ResetMovement)
        {
            // $3F:E2BA releases the held pools and $1E replaces the
            // player action. Scene control bypasses the usual command
            // lock check, so end the previous attack on this visit.
            player.InterruptFightingTechnique();
            player.EndFiringPose();
        }
        return new(VectorQ8(step.VelocityX, step.VelocityY), VectorQ8(step.MotionX, step.MotionY),
            step.GroundPose ? PlayerState.STAND : PlayerState.FALL, step.ResetMovement);
    }

    public Update Advance(Input input)
    {
        switch (state.Phase)
        {
            case Phase.Done: return default;
            case Phase.Releasing:
                Cancel();
                return new(0, 0, 0, 0, true, 0, ResetMovement: true, Released: true);
            case Phase.Pending:
            case Phase.Reinitialize:
                state = state with { Phase = input.Floor ? Phase.Grounded : Phase.Air };
                Select(input.Floor ? 0 : 1);
                return new(input.Floor ? input.VelocityX : (short)0, input.Floor ? input.VelocityY : (short)0,
                    0, 0, input.Floor, Image, ResetMovement: true);
            case Phase.Air:
                AdvanceAnimation();
                if (input.Floor)
                {
                    state = state with { Phase = Phase.Grounded };
                    Select(0);
                    return new(input.VelocityX, input.VelocityY, 0, 0, true, Image, ResetMovement: true);
                }
                short vx = unchecked((short)(input.VelocityX - input.HorizontalDeceleration));
                short proposed = unchecked((short)(input.VelocityY + X3PlayerWaitData.Gravity));
                //02:D6F8 moves first.04:93BD then clamps the stored speed using
                //the sign of a wrapped16-bit CMP result, not an unbounded Min.
                short stored = unchecked((short)(proposed - input.TerminalSpeed)) < 0 ? proposed : input.TerminalSpeed;
                return new(vx, stored, vx, proposed, false, Image);
            case Phase.Grounded:
                if (!input.Floor) state = state with { Phase = Phase.Reinitialize };
                int animation = input.AlternateIdle ? 2 : 0;
                if (state.Animation != animation) Select(animation);
                AdvanceAnimation();
                return new(input.VelocityX, input.VelocityY, 0, 0, true, Image);
            default: throw new InvalidOperationException("Invalid X3 player wait phase.");
        }
    }

    private void Select(int animation) => state = state with
    { Animation = animation, Entry = 0, Remaining = X3PlayerWaitData.Animations[animation][0].Duration };
    private void AdvanceAnimation()
    {
        byte remaining = (byte)(state.Remaining - 1);
        if (remaining != 0) { state = state with { Remaining = remaining }; return; }
        int entry = NextEntry;
        state = state with { Entry = entry, Remaining = Script[entry].Duration };
    }
    public void Restore(State value)
    {
        bool empty = value.Animation == -1 && value.Entry == -1 && value.Remaining == 0;
        bool frame = value.Animation is >= 0 and < 3 && value.Entry >= 0 &&
            value.Entry < X3PlayerWaitData.Animations[value.Animation].Length && value.Remaining > 0 &&
            value.Remaining <= X3PlayerWaitData.Animations[value.Animation][value.Entry].Duration;
        bool valid = Enum.IsDefined(value.Phase) && (value.Phase is Phase.Pending or Phase.Done ? empty :
            frame && (value.Phase != Phase.Air || value.Animation == 1) &&
                (value.Phase is not (Phase.Grounded or Phase.Reinitialize) || value.Animation != 1));
        if (!valid) throw new ArgumentException("Invalid X3 player wait snapshot.");
        state = value;
    }
}
