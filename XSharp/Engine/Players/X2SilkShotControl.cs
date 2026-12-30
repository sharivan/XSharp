using System;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

internal readonly record struct X2SilkOwner(Vector Muzzle, Vector Displacement, bool Right, bool Holding);

/// <summary>$01:9181 and $01:A122. Material and ordinal choose the flight
/// program. Parent and fragment have separate dispatch and admission rules.</summary>
[Serializable]
internal struct X2SilkShotControl
{
    private static readonly X2TerrainSweep Terrain = new(0, 0, 8, 8, 3);
    private static ReadOnlySpan<byte> ParentIds => [9, 24, 27, 28, 30, 9, 0];
    private static ReadOnlySpan<byte> ChargedIds => [18, 31, 32, 33, 34];
    private static ReadOnlySpan<byte> ParentImages => [2, 3, 6, 7, 10, 11, 16, 16, 19, 20];
    private static ReadOnlySpan<byte> FragmentImages => [4, 5, 8, 8, 14, 15, 17, 17, 21, 22];
    private static ReadOnlySpan<byte> ChargedImages =>
    [
        2, 3, 2, 3, 4, 5, 4, 5, 6, 7, 6, 7, 8, 9, 8, 9,
        10, 11, 12, 13, 14, 15, 14, 15, 16, 16, 16, 16, 18, 18, 18, 18,
        19, 20, 19, 20, 21, 22, 21, 22
    ];
    private static ReadOnlySpan<byte> ColdImages => [17, 23, 24, 25];
    private static ReadOnlySpan<byte> Bounces => [2, 3, 1, 1, 127];
    private static ReadOnlySpan<short> Loss => [384, 256, 512, 1280, 16];
    private static ReadOnlySpan<byte> Gravity => [96, 64, 64, 32, 64];
    private static ReadOnlySpan<sbyte> Anchor => [-8, 0, -4, -10, 4, 4, 8, -8, -4, -12, -4, 8, -2, -2, 10, 0];
    private static ReadOnlySpan<sbyte> Rays => [0, -1, 1, -1, 1, 0, 1, 1, 0, 1, -1, -1, -1, 0, -1, 1];
    private static ReadOnlySpan<sbyte> Scatter => [8, 4, -8, 8, 4, -8, -5, 0];
    private static ReadOnlySpan<sbyte> ItemBias => [-16, -16, 0, 16, 16, -16, 0, 16];

    private NativeWeaponAnimation animation;
    private byte member, contacts, substep;
    private bool charged, submitted, scattered, live;
    [XSharp.Serialization.NamedSnapshotOnly] private bool? scanBlocked;
    private int vx, vy;
    public byte Material { get; private set; }
    public byte Weapon { get; private set; }
    public byte Routine { get; private set; }
    public byte Phase { get; private set; }
    public byte Count { get; private set; }
    public byte Cue { get; private set; }
    public byte Item { get; private set; }
    public bool Right { get; private set; }
    public bool Split { get; private set; }
    public bool Burst { get; private set; }
    public bool Trail { get; private set; }
    public bool Impact { get; private set; }
    public bool Debit { get; private set; }
    public bool Refund { get; private set; }
    public bool Alive => Routine != 0;
    public bool Visible => submitted && live;
    // Older snapshots stored only the attachment and release substates.
    private bool BeforeRelease => charged ? Phase < 4 || Phase == 4 && substep == 0 :
        member != 0 && (Material == 3 || substep == 0);
    public bool CanDamage => Alive && !(scanBlocked ?? BeforeRelease);
    public byte Image => animation.Image;
    public byte Remaining => animation.Remaining;
    public byte ItemAge => (byte)(30 - Count);
    public Vector Origin { get; private set; }
    public Vector Velocity => (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
    public Box Hitbox => !charged && member != 0
        ? new((0, 0), (-5, -5), (5, 5)) : new((0, 0), (-8, -8), (8, 8));

    public void Begin(NativeSpecialWeaponArt art, Vector at, bool right, bool isCharged, byte ordinal,
        bool release, byte inherited, byte current, bool heightRule, int cameraX, int cameraY, Func<byte> random)
    {
        if (ordinal > (isCharged ? 8 : 4) || (isCharged && ordinal == 0))
            throw new ArgumentOutOfRangeException(nameof(ordinal));
        if (current > 6 || (!isCharged && ordinal != 0 && inherited > 4))
            throw new ArgumentOutOfRangeException(nameof(current));
        this = new()
        {
            Origin = at, Right = right, charged = isCharged, member = ordinal,
            Material = !isCharged && ordinal != 0 ? inherited : current, Routine = 2,
            submitted = true, scanBlocked = isCharged || ordinal != 0
        };
        if (charged)
        {
            Phase = release ? (byte)4 : (byte)0;
            if (current >= 5)
            {
                Weapon = 18;
                Routine = 12;
                submitted = false;
                return;
            }
            Weapon = ChargedIds[current];
            animation.Set(art, 0x48, ChargedImages[current * 8 + member - 1]);
            Attach(at, right);
            Approach();
            Count = 32;
            if (ordinal == 1) Cue = 0x4B;
        }
        else if (ordinal != 0)
        {
            Weapon = ParentIds[current];
            Phase = (byte)(Material * 2);
            animation.Set(art, 0x48, FragmentImages[Phase + (member & 1)]);
        }
        else
        {
            Cue = 0x48;
            if (current >= 5)
            {
                Refund = true;
                Routine = 0;
                submitted = false;
                return;
            }
            Weapon = ParentIds[current];
            Count = Bounces[Material];
            Phase = heightRule ? (byte)6 : Material == 3 ? (byte)4 : (byte)0;
            vx = Right ? 512 : -512;
            vy = -768;
            animation.Set(art, 0x48, ParentImages[Material * 2 + (random() & 1)]);
        }
        live = X2TerrainSweep.InView(Origin, cameraX, cameraY);
    }

    public void Contact() => Contact(X2WeaponResponse.Lethal);

    internal void Contact(X2WeaponResponse response)
    {
        bool eligible = CanDamage;
        if (!response.AppliesTo(Routine, eligible)) return;
        scanBlocked = response.Inhibit || !eligible;
        Routine = response.Routine;
        if (response.ClearsPhase) Phase = 0;
        if (response.ClearsSubstep) substep = 0;
    }

    internal void RestoreMotion(Vector velocity, byte previousContacts)
    {
        vx = velocity.X.RawValue >> 8;
        vy = velocity.Y.RawValue >> 8;
        contacts = previousContacts;
    }

    public void Step(NativeSpecialWeaponArt art, X2SilkOwner owner, int tick, int cameraX, int cameraY,
        Func<int, int, CollisionData> sample, Func<byte> random)
    {
        Split = Burst = Trail = Impact = Debit = Refund = false;
        Item = Cue = 0;
        submitted = false;
        switch (Routine)
        {
            case 0:
            case 10:
                Routine = 0;
                return;
            case 4:
            case 6:
            case 8:
                if (charged && scattered || !charged && member != 0)
                {
                    Routine = 10;
                    Burst = charged;
                    Impact = !charged;
                    return;
                }
                Routine = 2;
                Phase = (byte)(charged ? 6 : 2);
                substep = 0;
                Impact = !charged;
                return;
            case 12:
                Recover(owner);
                break;
            default:
                submitted = true;
                if (charged) ChargedStep(art, owner, tick, sample, random);
                else if (member != 0) Fragment(art, tick, random);
                else Parent(tick, sample);
                break;
        }
        live = X2TerrainSweep.InView(Origin, cameraX, cameraY);
    }

    private void Parent(int tick, Func<int, int, CollisionData> sample)
    {
        if (!live)
        {
            Routine = 10;
            submitted = false;
            return;
        }
        var previous = Origin;
        switch (Phase)
        {
            case 0:
                if ((contacts & 8) != 0) vy = 0;
                // $92C0 tests A. After a rebound it contains the low
                // speed byte, not the old side contact mask.
                if ((contacts & 4) != 0 ? !Bounce() || (vy & 3) != 0 : (contacts & 3) != 0)
                {
                    Phase = 2;
                    break;
                }
                Integrate(Gravity[Material], 8);
                break;
            case 2:
                Split = true;
                Burst = Material != 3;
                Routine = 10;
                break;
            case 4:
                TimedParent(tick);
                break;
            case 6:
                if ((ushort)Origin.Y.Floor() > 168 && !Bounce()) Phase = 2;
                else Integrate(Gravity[Material]);
                break;
        }
        Origin = Terrain.Resolve(previous, Origin, vy, sample, out contacts);
    }

    private bool Bounce()
    {
        if (--Count == 0) return false;
        int up = vy - Loss[Material];
        vy = up <= 0 ? -256 : -up;
        return true;
    }

    private void TimedParent(int tick)
    {
        if (substep == 0)
        {
            substep = 2;
            Count = 20;
            vx = Right ? 1280 : -1280;
            vy = 0;
        }
        else if (substep == 2)
        {
            if (contacts != 0 || --Count == 0)
            {
                substep = 4;
                vx = 0;
                vy = -256;
                return;
            }
            vx += Right ? -64 : 64;
            Integrate(-32);
            if ((-vy >> 8) > 3) vy = -(768 | (-vy & 255));
            Trail = (tick & 3) == 0;
        }
        else
        {
            if (contacts == 0) Integrate(32);
            if (contacts != 0 || vy > 0) Phase = 2;
        }
    }

    private void Integrate(int gravity, int maximum = 0)
    {
        vy += gravity;
        Origin += Velocity;
        // Clamp the high byte after displacement without losing the fraction.
        if (maximum != 0 && (-vy >> 8) < -maximum)
            vy = -((-maximum << 8) | (-vy & 255));
    }

    private void Fragment(NativeSpecialWeaponArt art, int tick, Func<byte> random)
    {
        if (Material != 3)
        {
            if (!live) Routine = 10;
            if (substep == 0)
            {
                substep = 1;
                scanBlocked = false; // $01:945A, ordinary fragments only
                int speed = Material == 4 ? 1280 : 1024;
                vx = (member & 1) == 0 ? -speed : speed;
                vy = member >= 3 ? speed : -speed;
            }
            else Origin += Velocity;
            return;
        }
        if (substep == 0)
        {
            substep = 1;
            int index = (member - 1) * 2;
            Origin += new Vector(Scatter[index] + (random() & 7), Scatter[index + 1] + (random() & 7));
            vx = 0;
            vy = 256 + random();
            Count = 60;
            animation.Set(art, 0x48, ColdImages[random() & 3], true);
        }
        else Fall(art);
        submitted = (tick & 1) != 0;
    }

    private void Attach(Vector muzzle, bool facing)
    {
        int i = 2 * (member - 1);
        Origin = muzzle.RoundToFloor() + (Origin - Origin.RoundToFloor()) +
            new Vector(facing ? Anchor[i] : -Anchor[i], Anchor[i + 1]);
        Right = facing ^ ((member - 1 & 2) != 0);
    }

    private void Approach()
    {
        int i = 2 * (member - 1);
        Origin += new Vector(Rays[i] * 256, Rays[i + 1] * 256);
        Fan();
    }

    private void Fan()
    {
        int i = 2 * (member - 1);
        vx = -Rays[i] * 2048;
        vy = -Rays[i + 1] * 2048;
    }

    private void ChargedStep(NativeSpecialWeaponArt art, X2SilkOwner owner, int tick,
        Func<int, int, CollisionData> sample, Func<byte> random)
    {
        switch (Phase)
        {
            case 0:
            case 2:
                if (!owner.Holding)
                {
                    Phase = 4;
                    break;
                }
                if (Phase == 2) Attach(owner.Muzzle, owner.Right);
                else if (--Count == 0) Phase = 2;
                else Origin += Velocity + owner.Displacement;
                break;
            case 4 when substep == 0:
                substep = 1;
                scanBlocked = false; // $01:A24D, release from the charged cluster
                vx = owner.Right ? 1024 : -1024;
                vy = -256;
                Debit = true;
                Attach(owner.Muzzle, owner.Right);
                break;
            case 4:
                if (sample != null && ((int)sample(Origin.X.Floor(), Origin.Y.Floor()) & 63) >= 0x33)
                {
                    Phase = 6;
                    substep = 0;
                    return;
                }
                Integrate(32, 5);
                if (!live) Routine = 10;
                break;
            case 6:
                if (substep == 0)
                {
                    substep = 1;
                    if (Material == 3)
                    {
                        animation.Set(art, 0x48, ColdImages[random() & 3], true);
                        Count = 60;
                        vy = 256 + random();
                    }
                    else
                    {
                        scattered = Burst = true;
                        Cue = 0x4C;
                        Fan();
                    }
                }
                else if (Material == 3) Fall(art);
                else
                {
                    if (!live) Routine = 10;
                    Origin += Velocity;
                }
                submitted = Material != 3 || (tick & 1) != 0;
                break;
        }
    }

    private void Fall(NativeSpecialWeaponArt art)
    {
        if (--Count == 0) Routine = 10;
        Origin += new Vector(0, FixedSingle.FromSubpixels(vy));
        animation.Advance(art);
    }

    private void Recover(X2SilkOwner owner)
    {
        if (Phase != 2)
        {
            Phase = 2;
            Approach();
            Count = 30;
            Origin += new Vector(ItemBias[member - 1], 0);
        }
        else if (--Count == 0)
        {
            Routine = 10;
            Item = Material == 5 ? (byte)2 : (byte)1;
        }
        else
        {
            Origin += Velocity + owner.Displacement;
            submitted = true;
        }
    }
}
