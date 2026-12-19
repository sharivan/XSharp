using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Blast Hornet projectile $21/04. One Advance per projectile dispatch, including initialization.</summary>
[XSharp.Serialization.Serializable]
public sealed class BlastHornetTrackerControl
{
    public const int Group = 0x53;
    public enum Phase { Inactive, Starting, Seeking, Acquiring, Tracking, Retiring }

    public Phase State { get; private set; }
    public bool Alive => State != Phase.Inactive;
    public bool Right { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public Box Hitbox => new(-6, -6, 12, 12);
    public int Timer { get; private set; }
    public int RetargetTicks { get; private set; }
    public int RetargetsRemaining { get; private set; }
    public bool Locked { get; private set; }
    public bool Expired { get; private set; }
    public bool Finished => Locked || Expired;
    public int Sound { get; private set; }
    public bool Visible { get; private set; }
    public int Selector { get; private set; }
    public int AnimationAge { get; private set; }

    // Group $53, selectors 0..2. The lock marker is the start of the final pose of selector 1.
    public int Frame => Selector switch
    {
        0 => AnimationAge < 4 ? 0 : 3,
        1 => (AnimationAge / 4) switch { 0 or 2 => 1, 1 or 3 => 4, 4 => 2, _ => 5 },
        _ => AnimationAge < 4 ? 2 : 5
    };

    public void Initialize(Vector origin, bool right)
    {
        State = Phase.Starting;
        Origin = origin;
        Right = right;
        Velocity = (right ? 2 : -2, 0);
        Timer = 300;
        RetargetTicks = 10;
        RetargetsRemaining = 48;
        Locked = Expired = Visible = false;
        Selector = AnimationAge = Sound = 0;
    }

    /// <summary>
    /// Supply the world-space player hitbox, or an empty box to suppress contact.
    /// Pass updateDisplay only on odd logic counters. Latch both status bits on the owner.
    /// </summary>
    public void Advance(Vector camera, Vector player, Box playerHitbox, bool swarmActive = true,
        bool beesReturned = false, bool interrupted = false, bool updateDisplay = true)
    {
        Sound = 0;
        Visible = false;
        if (!Alive || interrupted)
        {
            State = Phase.Inactive;
            return;
        }

        switch (State)
        {
            case Phase.Starting:
                // $08:A125 selects the first pose without motion, contact, visibility or a pose tick.
                State = Phase.Seeking;
                return;

            case Phase.Retiring:
                // $08:A527 also sets bit 6 when a locked tracker retires.
                Expired = true;
                State = Phase.Inactive;
                return;

            case Phase.Seeking:
                Seek(player, playerHitbox);
                break;

            case Phase.Acquiring:
            case Phase.Tracking:
                // $08:A354 tests the old marker before copying only the integer player coordinates.
                if (State == Phase.Acquiring && AnimationAge >= 20)
                {
                    Locked = true;
                    State = Phase.Tracking;
                    Selector = 2;
                    AnimationAge = 0;
                }
                Origin = player.RoundToFloor() + (Origin - Origin.RoundToFloor());
                break;
        }

        if (!swarmActive || beesReturned)
            State = Phase.Retiring;

        // $08:A2F3 gates both $02:D636 and $04:B94A. Contact and tracking run every turn.
        if (!updateDisplay)
            return;
        int x = Origin.X.Floor() - camera.X.Floor();
        int y = Origin.Y.Floor() - camera.Y.Floor();
        Visible = x is >= -32 and < 288 && y is >= -32 and < 256;
        if (!Visible)
            State = Phase.Retiring;
        int period = Selector switch { 0 => 9, 1 => 24, _ => 8 };
        AnimationAge = (AnimationAge + 1) % period;
    }

    private void Seek(Vector player, Box target)
    {
        // $08:A312 moves even on timeout. Time zero bypasses retargeting and player contact.
        Origin += Velocity;
        if (Timer == 0)
        {
            Expired = true;
            return;
        }

        Timer--;
        if (RetargetsRemaining > 0 && --RetargetTicks == 0)
        {
            RetargetsRemaining--;
            RetargetTicks = 10;
            Velocity = VelocityFor(BlastHornetControl.Aim(Origin, player));
        }

        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        if (!target.IsValid() || target.Left.Floor() > x + 6 || target.Right.Floor() < x - 6 ||
            target.Top.Floor() > y + 6 || target.Bottom.Floor() < y - 6)
            return;

        State = Phase.Acquiring;
        Sound = 0x72;
        Selector = 1;
        AnimationAge = 0;
    }

    /// <summary>$06:E10E. One 32-step turn, in world coordinates with positive Y downward.</summary>
    public static Vector VelocityFor(int angle)
    {
        return new Vector(FixedSingle.FromSubpixels(Component(angle)),
            FixedSingle.FromSubpixels(-Component(angle + 8)));

        static int Component(int direction)
        {
            ReadOnlySpan<int> quarter = [0, 93, 171, 230, 271, 307, 343, 372, 384];
            int step = direction & 15;
            int magnitude = quarter[step > 8 ? 16 - step : step];
            return (direction & 16) == 0 ? magnitude : -magnitude;
        }
    }
}
