using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 projectile $21, dispatch $02. One Advance per active slot after initialization.</summary>
[XSharp.Serialization.Serializable]
public sealed class BlastHornetBeeControl
{
    public enum Phase { Emerging, Orbit, Launched, Homing, Contact, Leaving, Retiring, Retired }

    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool FacingRight { get; private set; }
    public int Health { get; private set; } = 6;
    public int Receiver => 3;
    public int ContactDamage => Health > 0 && !Retired ? 2 : 0;
    public int OrbitIndex { get; private set; }
    public int Angle { get; private set; } = 24;
    public int Timer { get; private set; } = 10;
    public int LifeRemaining { get; private set; }
    public int Selector { get; private set; }
    public int Frame => Script[index].Frame;
    public int Remaining { get; private set; }
    public bool Retiring => State == Phase.Retiring;
    public bool Retired => State == Phase.Retired;
    public bool Returned { get; private set; }

    private int index;

    // $08:A15C overwrites the integer spawn coordinates with an orbit sample immediately.
    public BlastHornetBeeControl(Vector parent, bool facingRight)
    {
        OrbitIndex = facingRight ? 0x50 : 0x30;
        Orbit(parent);
        Select(3);
    }

    /// <summary>Supply the latched terminal flags independently and the previous visibility.
    /// The direct overlap uses the player's oriented world box before homing movement.</summary>
    public void Advance(Vector parent, Vector player, Box playerHitbox, bool trackerExpired,
        bool trackerLocked, bool parentDefeated = false, bool wasVisible = true)
    {
        Returned = false;
        if (Retired)
            return;
        if (parentDefeated || Retiring)
        {
            // $08:A1DA and $08:A50E. Normal cleanup reports once on the next dispatch.
            Returned = !parentDefeated;
            State = Phase.Retired;
            return;
        }

        switch (State)
        {
            case Phase.Emerging:
                if (EndMarker)
                {
                    Select(4);
                    State = Phase.Orbit;
                }
                Orbit(parent);
                break;
            case Phase.Orbit:
                Orbit(parent);
                if (trackerExpired || trackerLocked)
                {
                    // $08:A3FA reads the incremented Y index.
                    Angle = -(YIndex >> 2) & 31;
                    Velocity = BlastHornetControl.VelocityFor(Angle);
                    Timer = 20;
                    LifeRemaining = 300;
                    State = Phase.Launched;
                }
                break;
            case Phase.Launched:
                if (!wasVisible)
                {
                    State = Phase.Retiring;
                    break;
                }
                Origin += Velocity;
                if (trackerLocked && --Timer == 0)
                {
                    Timer = 4;
                    State = Phase.Homing;
                }
                break;
            case Phase.Homing:
                Home(player, playerHitbox, wasVisible);
                break;
            case Phase.Contact:
                if (EndMarker)
                {
                    if (Selector == 5)
                    {
                        Timer = 1;
                        Select(6);
                    }
                    else
                        State = Phase.Retiring;
                }
                break;
            case Phase.Leaving:
                Origin += Velocity;
                if (!wasVisible)
                    State = Phase.Retiring;
                break;
        }

        // $04:B94A is run even on the dispatch that selected a different script.
        if (--Remaining == 0)
        {
            index = (index + 1) % Script.Length;
            Remaining = Script[index].Duration;
        }
    }

    // $08:A3B0 retires on any nonzero weapon result. The later player pass still checks HP.
    public void Hit(int damage = 1)
    {
        if (damage <= 0 || Retired || Retiring)
            return;
        Health = System.Math.Max(0, Health - damage);
        State = Phase.Retiring;
    }

    private void Home(Vector player, Box hitbox, bool wasVisible)
    {
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        if (hitbox.IsValid() && hitbox.Left.Floor() <= x + 6 && hitbox.Right.Floor() >= x - 6 &&
            hitbox.Top.Floor() <= y + 6 && hitbox.Bottom.Floor() >= y - 6)
        {
            Select(5);
            Timer = 0;
            State = Phase.Contact;
            return;
        }
        if (--LifeRemaining == 0 || !wasVisible)
        {
            State = Phase.Leaving;
            return;
        }

        Origin += Velocity;
        if (--Timer != 0)
            return;

        int delta = (BlastHornetControl.Aim(Origin, player) - Angle) & 31;
        if (delta == 0)
        {
            Timer = 20;
            return;
        }

        // $02:E11F turns a single step, increasing the angle on an exact half-turn.
        Timer = 4;
        Angle = (Angle + (delta <= 16 ? 1 : -1)) & 31;
        Velocity = BlastHornetControl.VelocityFor(Angle);
        FacingRight = Angle < 16;
    }

    private int YIndex => (OrbitIndex + 32) & 127;

    private void Orbit(Vector parent)
    {
        Origin = parent.RoundToFloor() + (Offset(OrbitIndex), Offset(YIndex));
        OrbitIndex = (OrbitIndex + 1) & 127;
        FacingRight = ((OrbitIndex - 32) & 64) == 0;
    }

    // $06:EE9D is symmetric about indices 33 and 97, with different signed extrema.
    private static int Offset(int position)
    {
        ReadOnlySpan<sbyte> rising =
        [
            -34, -34, -34, -34, -34, -33, -33, -32, -32, -31, -30, -29, -28, -28, -27, -26,
            -25, -24, -22, -21, -20, -19, -18, -16, -15, -14, -12, -11, -9, -8, -6, -5,
            -3, -2, 0, 1, 2, 4, 5, 7, 8, 9, 11, 12, 13, 14, 15, 17,
            18, 19, 20, 21, 22, 22, 23, 24, 25, 25, 26, 26, 27, 27, 27, 27,
            27
        ];
        int offset = (position - 33) & 127;
        return rising[offset <= 64 ? offset : 128 - offset];
    }

    // Assembly $53 at $3F:B1CD. Selectors 3..6 loop from their first record.
    private readonly record struct Cel(int Duration, int Frame);
    private static readonly Cel[][] Scripts =
    [
        [new(1,15), new(1,6), new(1,15), new(1,8)],
        [new(1,6), new(1,7), new(1,8), new(1,7), new(1,9), new(1,10), new(1,11), new(1,10),
         new(1,6), new(1,7), new(1,8), new(1,7), new(1,12), new(1,13), new(1,14), new(1,13)],
        [new(1,6), new(1,15), new(1,8), new(1,15), new(1,9), new(1,16), new(1,11), new(1,16),
         new(1,6), new(1,15), new(1,8), new(2,15)],
        [new(1,12), new(1,17), new(1,14), new(4,17), new(7,18), new(6,19), new(5,20), new(4,21),
         new(3,22), new(2,23), new(2,24)]
    ];
    private Cel[] Script => Scripts[Selector - 3];
    private bool EndMarker => index == Script.Length - 1;

    private void Select(int selector)
    {
        Selector = selector;
        index = 0;
        Remaining = Script[0].Duration;
    }
}
