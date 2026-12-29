using XSharp.Engine.Collision;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Projectile roles $25, $26 and $27. The object pass is later
/// than the projectile pass, so allocation and setup are separate.</summary>
[XSharp.Serialization.Serializable]
public sealed class SergesProjectileControl
{
    public enum Kind { Mine, Radial, Opening }
    public enum Phase { Setup, Flying, Landed, Armed, Exploding, Finished }
    public readonly record struct Input(int Frame, int CameraX, int CameraY)
    {
        public bool OwnerDying { get; init; }
        public Func<int, int, CollisionData>? MaterialAt { get; init; }
        public Func<bool>? WeaponScan { get; init; }
        public Func<bool>? PlayerScan { get; init; }
    }

    public readonly record struct Output(bool Submit = false, bool Retire = false, bool Explosion = false);

    public Kind Role { get; private set; }
    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool Visible { get; private set; }
    public int Angle { get; private set; }
    public int Anchor { get; private set; }
    public bool FacingRight { get; private set; }
    public X2HunterAnimation.Cursor Cursor { get; private set; }

    private bool inRange;

    public void Launch(Kind role, Vector origin, int angle = 0, bool right = false, int anchor = 0)
    {
        Role = role;
        Origin = origin;
        Angle = angle;
        FacingRight = right;
        Anchor = anchor;
    }

    internal void Displace(Vector delta) => Origin += delta;

    public static Vector VelocityFor(int angle, bool right)
    {
        var polar = X2Cx4Geometry.Velocity((angle - 128) & 511, 1536);
        return new(right ? polar.X : -polar.X, -polar.Y);
    }

    public Output Advance(Input input, X2HunterAnimation bank)
    {
        Visible = false;
        if (State == Phase.Setup)
        {
            State = Phase.Flying;
            inRange = true;
            switch (Role)
            {
                case Kind.Mine:
                    Origin += (SergesControl.AnchorX(Anchor, input.CameraX) - Origin.X.Floor(), 16);
                    Cursor = bank.Select(10);
                    break;
                case Kind.Radial:
                    Velocity = VelocityFor(Angle, FacingRight);
                    Cursor = bank.Select(13);
                    break;
                case Kind.Opening:
                    Velocity = new(-2, FixedSingle.FromSubpixels(-0x330));
                    Cursor = bank.Select(6);
                    break;
            }
            return default;
        }
        if (State is Phase.Finished or Phase.Exploding || Role != Kind.Mine && !inRange)
        {
            bool explode = State == Phase.Exploding;
            State = Phase.Finished;
            return new(Retire: true, Explosion: explode);
        }

        if (Role == Kind.Mine)
            Mine(input, bank);
        else
        {
            if (Role == Kind.Opening) Velocity += (0, FixedSingle.FromSubpixels(16));
            Origin += Velocity;
            input.PlayerScan?.Invoke();
            if (Role == Kind.Opening)
            {
                // $29:A27B omits both submission and camera testing on
                // even updates. A failed test releases on the next visit.
                if ((input.Frame & 1) == 0) return default;
            }
            else Cursor = bank.Advance(Cursor);
        }
        inRange = (ushort)(Origin.X.Floor() - input.CameraX + 32) < 320 &&
            (ushort)(Origin.Y.Floor() - input.CameraY + 16) < 256;
        Visible = inRange;
        return new(Submit: inRange);
    }

    private void Mine(Input input, X2HunterAnimation bank)
    {
        if (input.OwnerDying)
        {
            State = Phase.Exploding;
            return;
        }
        if (State == Phase.Flying)
        {
            int x = Origin.X.RawValue >> 8, y = Origin.Y.RawValue >> 8;
            var contact = X2FlatTerrain.Resolve(x, y, x, y, -(Velocity.Y.RawValue >> 8), 0, 0, 6, 4, 0, input.MaterialAt!);
            if (contact.Floor)
            {
                State = Phase.Landed;
                Origin = new(Origin.X, FixedSingle.FromSubpixels(contact.Y256));
            }
            else
            {
                Velocity += (0, FixedSingle.FromSubpixels(64));
                Origin += Velocity;
            }
        }
        else if (State == Phase.Landed)
        {
            if (Cursor.Marker)
            {
                State = Phase.Armed;
                Cursor = bank.Select(11);
            }
            Cursor = bank.Advance(Cursor);
        }
        if (input.WeaponScan?.Invoke() == true || input.PlayerScan?.Invoke() == true)
            State = Phase.Exploding;
    }
}
