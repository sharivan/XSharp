using XSharp.Math.Fixed;

namespace XSharp.Physics;

/// <summary>Preserves the velocity history of each quantized assignment, including clamp/remainder adjustments.</summary>
public readonly record struct VerticalMotionStep(FixedSingle Velocity, FixedSingle PreviousVelocity, bool Updated);

/// <summary>Vertical integration in pixels/tick, with positive Y downward. No world or device is required.</summary>
public static class VerticalPhysics
{
    /// <summary>
    /// Applies gravity before displacement, resolves already-known floor/ceiling contacts,
    /// and normalizes the first downward remainder to one gravity step. Collision detection
    /// and movement against geometry belong to the caller.
    /// </summary>
    public static FixedSingle Integrate(FixedSingle velocity, FixedSingle gravity, FixedSingle maximumFallSpeed,
        bool grounded = false, bool ceilingBlocked = false)
    {
        return Step(velocity, gravity, maximumFallSpeed, grounded, ceilingBlocked).Velocity;
    }

    public static VerticalMotionStep Step(FixedSingle velocity, FixedSingle gravity, FixedSingle maximumFallSpeed,
        bool grounded = false, bool ceilingBlocked = false)
    {
        return Step(velocity, gravity, maximumFallSpeed, grounded, ceilingBlocked, true);
    }

    /// <summary>Allows a source-specific controller to retain the fractional apex
    /// remainder. Ordinary callers keep the legacy first-downward-step normalization.</summary>
    public static VerticalMotionStep Step(FixedSingle velocity, FixedSingle gravity, FixedSingle maximumFallSpeed,
        bool grounded, bool ceilingBlocked, bool normalizeDownwardRemainder)
    {
        FixedSingle previous = velocity;
        bool updated = false;
        void Assign(FixedSingle value)
        {
            previous = velocity;
            velocity = value.TruncFracPart(); // The original engine stores 8 fractional bits after every assignment.
            updated = true;
        }
        if (!(grounded && velocity < 0) && gravity != 0)
        {
            Assign(velocity + gravity);
            if (velocity > maximumFallSpeed)
                Assign(maximumFallSpeed);
        }
        if ((grounded && velocity > 0) || (ceilingBlocked && velocity < 0))
            Assign(0);
        if (normalizeDownwardRemainder && velocity > gravity && velocity < 2 * gravity)
            Assign(gravity);
        return new(velocity, previous, updated);
    }
}

public enum GroundJumpAction
{
    Wait, Prepare, Launch, Release
}

/// <summary>Ground-jump decisions based on accepted player updates, independent of animation or rendering.</summary>
public static class GroundJumpPhysics
{
    /// <param name="age">One-based update since the jump button was first accepted.</param>
    /// <param name="prepareImpulse">X2 prepares an impulse on age 1 without moving; release can cancel age 2.</param>
    public static GroundJumpAction GetAction(int age, bool jumpHeld, bool prepareImpulse, bool immediateLaunch = false)
    {
        if (age < 1)
            throw new ArgumentOutOfRangeException(nameof(age));
        if (immediateLaunch)
            return age == 1 ? GroundJumpAction.Launch : jumpHeld ? GroundJumpAction.Wait : GroundJumpAction.Release;
        if (age == 1)
            return prepareImpulse ? GroundJumpAction.Prepare : GroundJumpAction.Wait;
        if (age == 2)
            return prepareImpulse && !jumpHeld ? GroundJumpAction.Release : GroundJumpAction.Launch;
        return jumpHeld ? GroundJumpAction.Wait : GroundJumpAction.Release;
    }
}
