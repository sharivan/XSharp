using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 projectile $20, ordinary subdispatch. One controller per allocated slot.</summary>
[XSharp.Serialization.Serializable]
public sealed class BlizzardIceControl
{
    public const int Group = 0x62;
    public enum Phase { Inactive, Starting, Flight, FloorSpike, WallSpike, Breaking }
    public readonly record struct Input(int PlayerX, Vector Camera, bool OwnerDefeated = false, bool Shatter = false);
    public readonly record struct Terrain(Vector Position, bool Floor = false, bool RightWall = false, bool LeftWall = false);
    public readonly record struct Contact(Vector Origin, int HalfWidth, int HalfHeight, int Damage)
    {
        // $04:CC5C compares integer centers and includes touching edges.
        public bool Intersects(Vector center, int halfWidth, int halfHeight) =>
            System.Math.Abs(Origin.X.Floor() - center.X.Floor()) <= HalfWidth + halfWidth &&
            System.Math.Abs(Origin.Y.Floor() - center.Y.Floor()) <= HalfHeight + halfHeight;
    }

    public readonly record struct Result(bool RetireShard = false, bool SpawnFragments = false,
        byte Cue = 0, byte DamageCue = 0)
    {
        public bool SpawnCleanupEffect => Cue == 0x23;
    }

    public Phase State { get; private set; }
    public bool Active => State != Phase.Inactive;
    public bool Embedded => State is Phase.FloorSpike or Phase.WallSpike;
    public bool Visible { get; private set; }
    public bool Right { get; private set; }
    public int Health { get; private set; }
    public int Damage => 3;
    public int Receiver => 2;
    public int Selector { get; private set; }
    public int Frame { get; private set; }
    public int Remaining { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity => new(FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));

    private int horizontal, upward, aimOffset;
    private bool terminal;

    // $06:EE55, $06:EE5F and $06:EE69. Keep collision centers separate from sprite origins.
    public Contact Hitbox => Selector switch
    {
        5 or 6 => new(Origin.RoundToFloor() + (0, -12), 14, 16, Damage),
        7 or 8 => new(Origin.RoundToFloor() + (Right ? 12 : -12, 0), 16, 14, Damage),
        _ => new(Origin.RoundToFloor(), 8, 8, Damage)
    };

    /// <summary>Receiver $02 at $06:E55D. Use the native X3 attack column before applying damage.</summary>
    public static int DamageFor(int column) => column switch
    {
        0x00 => 3,
        0x01 or 0x06 or 0x0B or 0x11 or 0x18 or 0x19 or 0x1B or 0x1C => 5,
        0x02 or 0x13 or 0x22 => 30,
        0x03 or 0x07 or 0x0A or 0x0F or 0x10 or 0x14 or 0x1A or 0x1D or 0x20 or 0x21 or 0x23 => 9,
        0x04 or 0x1F => 18,
        0x05 => 4,
        0x08 or 0x0E => 2,
        0x09 or 0x0D or 0x12 or 0x16 or 0x1E => 15,
        0x17 or 0x24 => 6,
        0x25 => 127,
        _ => 0
    };

    public void Initialize(BlizzardBuffaloControl.Projectile shot)
    {
        if (shot.Beam || !shot.Allocated)
            throw new ArgumentException("Expected an allocated ordinary ice shot.", nameof(shot));

        Origin = shot.Origin;
        Right = shot.Facing == Direction.RIGHT;
        aimOffset = shot.AimOffset;
        horizontal = upward = 0;
        Health = 6;
        Visible = false;
        State = Phase.Starting;
        Select(1);
    }

    /// <summary>
    /// Advance once per projectile update. Terrain receives the integrated position and returns
    /// its correction before embedding. Weapon damage is the accepted HP loss, or zero for no hit.
    /// The host owns collision eligibility, effect allocation and the parent counter.
    /// </summary>
    public Result Advance(Input input, Func<Vector, Terrain> terrain,
        Func<Contact, bool>? overlapsOwner = null, Func<Contact, int>? weaponDamage = null,
        Action<Contact>? touch = null)
    {
        switch (State)
        {
            case Phase.Inactive:
                return default;
            case Phase.Starting:
                // $08:9D00 samples X on slot admission and returns before animation or visibility.
                horizontal = unchecked((short)(6 * (input.PlayerX - Origin.X.Floor() + aimOffset)));
                upward = 0x600;
                State = Phase.Flight;
                return default;
            case Phase.Breaking:
                // $08:9F5E executes on the dispatch after the five fragment requests.
                Retire();
                return new(RetireShard: true);
        }

        if (input.OwnerDefeated)
        {
            // $08:9F56 bypasses the owner's counter and requests the shared cleanup effect.
            Retire();
            return new(Cue: 0x23);
        }

        bool shatter = false;
        if (State == Phase.Flight)
        {
            upward = unchecked((short)(upward - 0x40));
            Origin += Velocity;
            Resolve(terrain(Origin));
        }
        else
        {
            // The embedded branch first runs on the update after the terrain hit.
            if (terminal && Selector is 5 or 7)
                Select(Selector + 1);
            shatter = overlapsOwner?.Invoke(Hitbox) == true || input.Shatter;
        }

        Result result = default;
        if (!shatter && Visible)
        {
            var box = Hitbox;
            int loss = weaponDamage?.Invoke(box) ?? 0;
            if (loss > 0)
            {
                Health = System.Math.Max(0, Health - loss);
                shatter = Health == 0;
                if (!shatter)
                    result = new(DamageCue: 0x20);
            }
            if (!shatter)
                touch?.Invoke(box);
        }

        if (shatter)
        {
            State = Phase.Breaking;
            result = new(SpawnFragments: true, Cue: 0x2C);
        }

        // $02:D636 sets next update's contact gate. Off-camera projectiles still run.
        int dx = unchecked((short)(Origin.X.Floor() - input.Camera.X.Floor()));
        int dy = unchecked((short)(Origin.Y.Floor() - input.Camera.Y.Floor()));
        Visible = dx is >= -32 and < 288 && dy is >= -32 and < 256;
        Animate();
        return result;
    }

    private void Resolve(Terrain terrain)
    {
        Origin = terrain.Position;
        if (terrain.Floor)
        {
            Origin += (0, 8);
            State = Phase.FloorSpike;
            Select(5);
        }
        else if (terrain.LeftWall || terrain.RightWall)
        {
            // $08:9DC9 tests the negative-side bit first after excluding floor contact.
            Right = !terrain.LeftWall;
            Origin += (Right ? 8 : -8, 0);
            State = Phase.WallSpike;
            Select(7);
        }
    }

    private void Retire()
    {
        State = Phase.Inactive;
        Visible = false;
    }

    // $3F:B59C. The last growing pose holds the same image as the terminal marker.
    private void Select(int selector)
    {
        Selector = selector;
        (Frame, Remaining) = selector switch
        {
            1 => (4, 5),
            5 => (15, 6),
            6 => (16, 255),
            7 => (17, 6),
            8 => (18, 255),
            _ => throw new ArgumentOutOfRangeException(nameof(selector))
        };
        terminal = selector is 6 or 8;
    }

    private void Animate()
    {
        if (--Remaining != 0)
            return;

        if (Selector == 1)
        {
            Frame = Frame == 7 ? 4 : Frame + 1;
            Remaining = 5;
        }
        else if (Selector is 6 or 8)
            Remaining = 255;
        else if (Frame is 15 or 17)
        {
            Frame++;
            Remaining = 6;
        }
        else
        {
            terminal = true;
            Remaining = 255;
        }
    }
}
