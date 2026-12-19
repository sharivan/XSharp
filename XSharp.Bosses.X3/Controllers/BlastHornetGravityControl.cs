using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Blast Hornet response 3. The owner retains position, velocity, HP and the pose cursor.</summary>
[XSharp.Serialization.Serializable]
public sealed class BlastHornetGravityControl
{
    public enum Transition { Hold, Resume, Defeat }

    public readonly record struct Result(Vector Position, Vector Velocity, int Health, Transition Transition,
        bool StartPose = false, bool TickAnimation = false, byte Cue = 0);

    private enum Phase { Idle, Begin, Bound, Release }
    private Phase phase;
    private bool charged, pulseStarted;

    public bool Active => phase != Phase.Idle;
    public int FlashTicks { get; private set; }

    // $01:A5CE..A615, $06:E74B. Both columns select reaction 3. Row 1 rejects both.
    public bool TryBind(int receiver, bool charged)
    {
        if (Active || receiver != 0x12)
            return false;

        this.charged = charged;
        phase = Phase.Begin;
        pulseStarted = false;
        FlashTicks = 0;
        return true;
    }

    // fieldActive models the receiver's source test at $02:DDD3. The charged flag
    // ($1FFF bit 3) can clear one dispatch before that source slot is retired.
    public Result Advance(Vector origin, Vector velocity, int health, int logicCounter, bool fieldActive,
        Func<Vector, Vector?> floor, bool? chargedFlag = null)
    {
        if (!Active)
            throw new InvalidOperationException("The boss is not bound to a Gravity Well.");

        if (phase == Phase.Release)
            return Release(origin, velocity, health, floor);

        bool first = phase == Phase.Begin;
        byte cue = 0;
        // $39:9BBC..9C0D. The first call selects pose 8. No normal body or pose tick.
        if (!(chargedFlag ?? (charged && fieldActive)))
        {
            if (!pulseStarted)
            {
                pulseStarted = true;
                FlashTicks = 120;
                cue = 0x21;
            }
            if (FlashTicks > 0)
                FlashTicks--;
            if ((FlashTicks & 31) == 2)
            {
                cue = 0x21;
                if (--health == 0)
                {
                    phase = Phase.Idle;
                    return new(origin, velocity, 0, Transition.Defeat, TickAnimation: true, Cue: cue);
                }
            }
        }

        // $02:DB82 initializes immediately. $02:DD14 checks the source on subsequent
        // calls. Reaction 3 does not decrement a generic capture-delay counter.
        if (first)
            phase = Phase.Bound;
        else if (!fieldActive)
            phase = Phase.Release;
        else
            origin += ((logicCounter & 3) is 0 or 3 ? 1 : -1, 0); // $02:DCCE, $06:BC06

        return new(origin, velocity, health, Transition.Hold, StartPose: first, Cue: cue);
    }

    private Result Release(Vector origin, Vector velocity, int health, Func<Vector, Vector?> floor)
    {
        byte cue = 0;
        if (charged)
        {
            // $39:9C14..9C41 calls the vertical integrator only. Horizontal speed survives.
            velocity = new Vector(velocity.X, 8);
            origin += (0, 8);
            if (floor(origin) is not { } contact)
                return new(origin, velocity, health, Transition.Hold, TickAnimation: true);

            origin = contact;
            if (health <= 6)
            {
                phase = Phase.Idle;
                return new(origin, velocity, 0, Transition.Defeat, TickAnimation: true);
            }
            health -= 6;
            cue = 0x21;
        }

        // $39:9C42..9C63 resumes the ordinary fight in the same dispatch.
        phase = Phase.Idle;
        FlashTicks = 120;
        return new(origin, velocity, health, Transition.Resume, Cue: cue);
    }
}
