using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 projectile $22/02. Initialization selects script zero without moving.</summary>
[XSharp.Serialization.Serializable]
public sealed class GravityBeetleOrbControl
{
    /// <summary>Corrected center and native flags. Side bits are 1/2, floor 4 and ceiling 8.</summary>
    public readonly record struct Contact(Vector Origin, int Flags = 0);

    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool FacingRight { get; private set; }
    public int Bounces { get; private set; }
    public int Cooldown { get; private set; }
    public int Radius => 4 * (Selector + 1);
    public int ContactDamage => Retired ? 0 : 2 << Selector;
    public int Receiver => 2;
    public int Health => 2;
    public bool Visible { get; private set; }
    public bool Retiring { get; private set; }
    public bool Retired { get; private set; }
    public bool Explode { get; private set; }
    public byte Cue { get; private set; }

    // $3F:B42C, assembly $5C. Each size has the same six two-tick records.
    private static ReadOnlySpan<byte> Sequence => [0, 1, 0, 2, 0, 3];
    public int Selector => System.Math.Min(Bounces, 2);
    public int AnimationAge { get; private set; }
    public int Frame => 4 * Selector + Sequence[AnimationAge / 2];

    public GravityBeetleOrbControl(Vector origin, Vector velocity, bool facingRight)
    {
        Origin = origin;
        Velocity = velocity;
        FacingRight = facingRight;
    }

    /// <summary>Run once per dispatch after initialization. Terrain receives the proposed
    /// center, incoming velocity and radius before any growth. Use current visibility for contact.</summary>
    public void Advance(Vector camera, Func<Vector, Vector, int, Contact> terrain, bool parentDefeated = false)
    {
        Cue = 0;
        Explode = false;
        if (Retired)
            return;
        if (Retiring)
        {
            // $08:A5FB: a visible parent-defeat cleanup alone requests $04:D6E0.
            Explode = Visible;
            Visible = Retiring = false;
            Retired = true;
            return;
        }

        // $08:A69D tests the bounce cap before the four-dispatch collision delay.
        Origin += Velocity;
        if (Bounces < 5)
        {
            if (Cooldown > 0)
                Cooldown--;
            else
            {
                var contact = terrain(Origin, Velocity, Radius);
                Origin = contact.Origin;
                if (contact.Flags != 0)
                    Bounce(contact.Flags);
            }
        }

        // $02:D636 precedes $04:B94A, player contact, then the two retirement gates.
        int x = Origin.X.Floor() - camera.X.Floor();
        int y = Origin.Y.Floor() - camera.Y.Floor();
        Visible = x is >= -32 and < 288 && y is >= -32 and < 256;
        AnimationAge = (AnimationAge + 1) % 12;
        Retiring = !Visible || parentDefeated;
    }

    private void Bounce(int flags)
    {
        // $08:A762. A floor or ceiling takes priority at a corner.
        if ((flags & 12) != 0)
            Velocity = new Vector(Velocity.X == 0 ? (FacingRight ? 3 : -3) : Velocity.X, -Velocity.Y);
        else
            Velocity = new Vector(-Velocity.X, Velocity.Y == 0 ? -3 : Velocity.Y);

        Cooldown = 4;
        Cue = 0x70;
        if (++Bounces <= 2)
            AnimationAge = 0;
    }
}
