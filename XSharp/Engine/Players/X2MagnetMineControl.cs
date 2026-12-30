using System;
using XSharp.Engine.Collision;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Direct-page controller for $02:AC08 and $08:E57F. Attachment
/// returns the ordinary shot allowance without freeing the weapon slot.</summary>
[Serializable]
internal struct X2MagnetMineControl
{
    private static readonly X2TerrainSweep Terrain = new(0, 0, 4, 5, 4);
    private NativeWeaponAnimation animation;
    private bool charged;
    private int vx, vy;
    private byte explosionAge;
    public Vector Origin { get; private set; }
    public Vector Velocity => (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
    public byte Routine { get; private set; }
    public byte Phase { get; private set; }
    public byte Attachment { get; private set; }
    public byte Timer { get; private set; }
    public bool Alive => Routine != 0;
    public bool Released { get; private set; }
    public bool Visible { get; private set; }
    public bool ScanBlocked { get; private set; }
    public bool CanDamage => Alive && !ScanBlocked;
    public bool Chain { get; private set; }
    public bool Absorbed { get; private set; }
    public byte Growth { get; private set; }
    public byte Cue { get; private set; }
    public byte Selector => animation.Selector;
    public bool Exploding => explosionAge != 0;
    public int Image => Exploding ? 28 + BurstRow(explosionAge) : animation.Image;
    private int Radius => animation.Selector switch { 0 => 8, 1 => 16, _ => 24 };
    public Box Hitbox => charged ? new((0, 0), (-Radius, -Radius), (Radius, Radius))
        : Exploding ? new((0, -8), (-17, -18), (17, 18)) : new((0, 0), (-4, -4), (4, 4));

    // $2F:A982 (sheet 08, selector 05). The existing defeat-effect
    // resource contains nine poses in script order, including repeated 05.
    private static int BurstRow(int age) => age switch
    {
        1 => 0, <= 3 => 1, <= 6 => 2, <= 9 => 3, <= 12 => 4, <= 15 => 5,
        <= 18 => 6, <= 20 => 7, _ => 8
    };

    public void Begin(NativeSpecialWeaponArt art, Vector origin, bool right, bool isCharged, int cameraX, int cameraY)
    {
        this = new()
        {
            Routine = 2, Origin = origin, charged = isCharged,
            vx = (right ? 1 : -1) * (isCharged ? 128 : 512),
            Visible = X2TerrainSweep.InView(origin, cameraX, cameraY)
        };
        animation.Set(art, isCharged ? (byte)0x13 : (byte)0x0F, isCharged ? (byte)0 : (byte)1);
    }

    public void Contact() => Contact(X2WeaponResponse.MineChain);

    internal void Contact(X2WeaponResponse response)
    {
        if (!response.AppliesTo(Routine, CanDamage)) return;
        Routine = response.Routine;
        if (response.ClearsPhase) Phase = 0;
        if (response.ClearsSubstep) Attachment = 0;
        if (response.Inhibit) ScanBlocked = true;
    }

    public void Step(NativeSpecialWeaponArt art, int cameraX, int cameraY, long clock, bool up, bool down,
        Func<Vector, bool> peer, Func<int, int, CollisionData> material, Func<bool, bool> pull)
    {
        Cue = 0;
        Absorbed = Chain = false;
        if (Routine is 0 or 10)
        {
            Routine = 0;
            Visible = false;
            return;
        }
        if (charged && Routine is 4 or 6 or 8)
        {
            // $08:E5E0 resets the alternating scan on a hit.
            Routine = 2;
            ScanBlocked = false;
        }
        if (Routine is 4 or 6 or 8)
            Explode(clock);
        else if (!Visible)
        {
            Routine = 10;
            return;
        }
        else if (charged)
        {
            ScanBlocked = !ScanBlocked;
            Absorbed = pull(!ScanBlocked);
            if (Absorbed && ++Growth is 16 or 32)
                animation.Set(art, 0x13, (byte)(Growth >> 4));
            if ((clock & 15) == 0) Cue = 0x55;
            Move(up, down);
            animation.Advance(art);
        }
        else if (Phase == 0)
        {
            if ((clock & 15) == 0) Cue = 0x52;
            Vector previous = Origin;
            Move(up, down);
            if (peer(Origin)) Phase = 2;
            else
            {
                Origin = Terrain.Resolve(previous, Origin, vy, material, out var flags, airborne: true);
                if (flags != 0) Phase = 2;
            }
            animation.Advance(art);
        }
        else if (Attachment == 0)
        {
            Attachment = 2;
            Cue = 0x53;
            animation.Set(art, 0x0F, 2);
        }
        else if (Attachment == 2)
        {
            if ((animation.Flags & 128) != 0)
            {
                Attachment = 4;
                Timer = 60;
                Released = true;
            }
            animation.Advance(art);
        }
        else if (--Timer == 0)
            Routine = 8;
        Visible = X2TerrainSweep.InView(Origin, cameraX, cameraY);
    }

    private void Move(bool up, bool down)
    {
        // $08:E6C4 tests and clamps Up before testing Down.
        if (up) vy = System.Math.Max(-1024, vy - 128);
        if (down) vy = System.Math.Min(1024, vy + 128);
        Origin += Velocity;
    }

    private void Explode(long clock)
    {
        // $02:ACDC restores the saved explosion action even if a hit
        // reset the main phase. The timer and chain request keep running.
        Routine = 8;
        Phase = 2;
        explosionAge++;
        if (explosionAge == 1) Cue = 0x23;
        if (explosionAge == 24)
        {
            Routine = 10;
            Chain = true;
        }
        ScanBlocked = (clock & 1) != 0;
    }

    // $08:E67A uses signed integer differences, including the negative
    // displacement on equality. It never writes a target fraction.
    // $08:E691 and $08:E6A5 branch on the sign bit of a word
    // subtraction. Equality follows the negative displacement path.
    internal static Vector Attraction(Vector mine, Vector target) =>
        new(unchecked((short)(target.X.Floor() - mine.X.Floor())) < 0 ? 5 : -5,
            unchecked((short)(target.Y.Floor() - mine.Y.Floor())) < 0 ? 3 : -3);

    internal static bool Overlaps(Box first, Box second) =>
        second.Width > 0 && second.Height > 0 && X2BusterControl.Intersects(first, second);
}
