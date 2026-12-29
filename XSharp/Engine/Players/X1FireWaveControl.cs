using System;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 $83:943D and $83:9DD4. The charged projectile becomes an
/// invisible ground follower. Each stationary flame owns a separate slot.</summary>
[Serializable]
internal struct X1FireWaveControl
{
    private NativeWeaponAnimation animation;
    private bool right, charged, child, entered;
    private byte airborne, below, side, gravity;
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool Cue { get; private set; }
    public bool Smoke { get; private set; }
    public bool Seed { get; private set; }
    public Vector RequestOrigin { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public byte Phase { get; private set; }
    public byte Timer { get; private set; }
    public byte ScanBlock { get; private set; }
    public bool CanDamage => Alive && ScanBlock == 0;
    public byte Image => animation.Image;
    public int Shape => animation.Flags & 15;
    private static ReadOnlySpan<sbyte> Centers => [0, -8, -16, -30, -39];
    public Box Hitbox => !charged ? new((0, 0), (-10, -9), (10, 9))
        : !child ? new((0, 0), (-4, -10), (4, 10))
        : new((0, Centers[Shape]), (-11, Shape == 0 ? -9 : -19), (11, Shape == 0 ? 9 : 19));

    // $81:9FD7 runs before charge processing. Releases and blocked visits
    // preserve the old count. A zero in an imported slot wraps to $FF.
    public static bool Repeat(ref byte countdown, bool held, bool blocked, byte palette)
    {
        if (!held || blocked || palette == 1) return false;
        countdown = unchecked((byte)(countdown - 1));
        if (countdown != 0) return false;
        countdown = 2;
        return true;
    }

    public void Begin(Vector origin, bool facingRight, bool isCharged, bool isChild,
        bool wet, byte clock, Func<Vector, byte> sample)
    {
        this = new()
        {
            Origin = origin, Alive = true, right = facingRight, charged = isCharged, child = isChild,
            Velocity = new(isCharged ? 0 : facingRight ? 7 : -7, 0),
            Phase = (byte)(isCharged ? isChild ? 2 : 0 : wet ? 2 : 0),
            ScanBlock = isCharged ? (byte)8 : (byte)2,
            Cue = !isCharged && (clock & 14) == 0
        };
        if (charged) CheckWater(sample, wet, -16);
    }

    public void Contact() => ScanBlock = 0;

    public void Step(NativeSpecialWeaponArt art, X1ShotgunIceControl.View view, bool wet, Func<Vector, byte> sample)
    {
        Cue = Seed = Smoke = Visible = false;
        if (Phase == 4 || !Alive)
        {
            Alive = false;
            return;
        }
        if (!charged) Ordinary(art);
        else if (Phase == 0) Falling(art, wet, sample);
        else if (Phase == 2) Flame(art);
        else FollowGround(view, wet, sample);
        if (!Alive || Phase == 6) return;
        Visible = view.Contains(Origin);
        if (charged && !Visible) Phase = 4;
        ScanBlock ^= 1;
    }

    private void Ordinary(NativeSpecialWeaponArt art)
    {
        if (!entered)
        {
            entered = true;
            if (Phase == 0)
            {
                ScanBlock = 0;
                Timer = 5;
            }
            animation.Set(art, 0x46, (byte)(Phase / 2));
            return;
        }
        if (Phase == 0)
        {
            if (--Timer == 0)
            {
                Phase = 2;
                entered = false;
            }
            Origin += Velocity;
        }
        else if ((animation.Flags & 0x80) != 0)
        {
            Alive = false;
            return;
        }
        animation.Advance(art);
    }

    private void Falling(NativeSpecialWeaponArt art, bool wet, Func<Vector, byte> sample)
    {
        if (!entered)
        {
            entered = true;
            ScanBlock = 0;
            gravity = 64;
            Velocity = (FixedSingle.FromSubpixels(right ? 384 : -384), 0);
            animation.Set(art, 0x8C, 1);
            return;
        }
        // The airborne path tests the current point *before* the move,
        // including the last displacement on the floor-contact visit.
        if ((Resolve(Origin, sample) & 4) != 0)
        {
            Phase = 6;
            entered = false;
        }
        Velocity += (0, FixedSingle.FromSubpixels(gravity));
        Origin += Velocity;
        if (Velocity.Y > 2) Velocity = (Velocity.X, 2);
        animation.Advance(art);
        CheckWater(sample, wet, 0);
    }

    private void FollowGround(X1ShotgunIceControl.View view, bool wet, Func<Vector, byte> sample)
    {
        if (!entered)
        {
            entered = true;
            ScanBlock++;
            airborne = 0;
            Timer = 1;
        }
        CheckWater(sample, wet, -16);
        if (--Timer == 0)
        {
            Timer = 10;
            Seed = true;
            RequestOrigin = Origin.RoundToFloor();
        }
        Vector previous = Origin;
        Origin += (Velocity.X, 0);
        byte flags = Resolve(previous, sample);
        if (!view.Contains(Origin) || (flags & 7) != 4) Phase = 4;
    }

    private byte Resolve(Vector previous, Func<Vector, byte> sample)
    {
        var hit = X1EnemyTerrain.Resolve(Origin, unchecked((ushort)previous.X.Floor()),
            unchecked((ushort)previous.Y.Floor()), unchecked((short)-(Velocity.Y.RawValue >> 8)),
            gravity, airborne, right, new(0, 0, 4, 10, 4), p => sample(new(p.X, p.Y)), below, side);
        (Origin, below, side, airborne, gravity) = (hit.Origin, hit.Below, hit.Side, hit.Airborne, hit.Gravity);
        return hit.Contact;
    }

    private void CheckWater(Func<Vector, byte> sample, bool wet, int offset)
    {
        int tile = sample(Origin.RoundToFloor() + (0, offset)) & 63;
        if (tile is not (13 or 14) && (!wet || tile < 0x34)) return;
        Phase = 4;
        Smoke = true;
        RequestOrigin = Origin.RoundToFloor();
    }

    private void Flame(NativeSpecialWeaponArt art)
    {
        if (!entered)
        {
            entered = Cue = true;
            ScanBlock = 0;
            animation.Set(art, 0x8C, 0);
            return;
        }
        if ((animation.Flags & 0x80) != 0) Phase = 4;
        animation.Advance(art);
    }
}
