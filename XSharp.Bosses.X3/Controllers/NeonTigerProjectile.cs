using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

/// <summary>Hostile projectile 25, $08:AAB6. Call once per child update, including
/// its separate initialization and retirement updates. The host owns the parent reference.</summary>
[XSharp.Serialization.Serializable]
public sealed class NeonTigerProjectile
{
    private bool hadContact;
    public bool Initialized { get; private set; }
    public bool Right { get; private set; }
    public int ScriptAge { get; private set; }
    public int Pose => NeonTigerAnimation.ProjectilePose(1, ScriptAge);
    public bool Visible => Kind == NeonTigerProjectileKind.Ray && Contact;
    public NeonTigerProjectileKind Kind { get; private set; }
    public int Angle { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool Contact { get; private set; }
    public bool Retiring { get; private set; }
    public bool Removed { get; private set; }
    public int ContactDamage => Kind == NeonTigerProjectileKind.Ray ? 2 : 8;

    public NeonTigerProjectile() { }
    public NeonTigerProjectile(NeonTigerProjectileKind kind, Vector origin, int angle, bool right = false)
    {
        Kind = kind;
        // $13:E461 copies two integer words and $11 once at allocation.
        Origin = origin.RoundToFloor();
        Right = right;
        Angle = angle;
    }

    public void Advance(Vector camera, NeonTigerControl owner)
    {
        Contact = false;
        if (Removed)
            return;
        if (Retiring)
        {
            Removed = true;
            return;
        }
        if (!Initialized)
        {
            Initialized = true;
            if (Kind == NeonTigerProjectileKind.Ray)
                Velocity = (Component(Angle), -Component(Angle + 8));
            return;
        }
        if (Kind != NeonTigerProjectileKind.Ray)
        {
            Origin = ((Origin.X.Floor() & ~255) | (owner.Origin.X.Floor() & 255),
                (Origin.Y.Floor() & ~255) | (owner.Origin.Y.Floor() & 255));
            Contact = owner.AttackMarker;
            Retiring = hadContact && !Contact;
            hadContact |= Contact;
            return;
        }
        if (owner.Phase == NeonTigerPhase.Defeat)
        {
            Retiring = true;
            return;
        }
        Origin += Velocity;
        Contact = unchecked((ushort) (Origin.X.Floor() - camera.X.Floor() + 32)) < 320 &&
            unchecked((ushort) (Origin.Y.Floor() - camera.Y.Floor() + 32)) < 288;
        Retiring = !Contact;
        // $08:AB60 advances the ray only on a successful $02:D636 check.
        if (Contact)
            ScriptAge = NeonTigerAnimation.AdvanceProjectile(1, ScriptAge);
    }

    private static FixedSingle Component(int angle)
    {
        // $08:AAE4 doubles each $06:E18E component. Fold the symmetric quadrants.
        ReadOnlySpan<int> quarter = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int step = angle & 15;
        int magnitude = quarter[step <= 8 ? step : 16 - step];
        return FixedSingle.FromSubpixels((angle & 16) == 0 ? 2 * magnitude : -2 * magnitude);
    }
}
