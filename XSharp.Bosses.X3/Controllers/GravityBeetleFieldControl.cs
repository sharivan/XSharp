using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 projectile $22/04. One Advance per admitted child update.</summary>
[XSharp.Serialization.Serializable]
public sealed class GravityBeetleFieldControl
{
    public const int Group = 0x5C;
    public enum Phase { Inactive, Starting, Rising, Anchored, Retiring }

    /// <summary>PlayerState is the native action byte at $09DA, independent of the engine enum.</summary>
    public readonly record struct Input(Vector Camera, bool OwnerDefeated = false,
        int PlayerHealth = 0, int PlayerState = 0, bool Grounded = false, bool Ceiling = false);

    /// <summary>Apply PullY to player position before evaluating CheckPlayer. Leave velocity unchanged.</summary>
    public readonly record struct Result(FixedSingle PullY = default, bool CheckPlayer = false,
        bool SpawnEffect = false, byte Cue = 0);

    public readonly record struct Contact(Vector Origin, int HalfWidth, int HalfHeight, int Damage)
    {
        public bool Intersects(Vector center, int halfWidth, int halfHeight) =>
            System.Math.Abs(Origin.X.Floor() - center.X.Floor()) <= HalfWidth + halfWidth &&
            System.Math.Abs(Origin.Y.Floor() - center.Y.Floor()) <= HalfHeight + halfHeight;
    }

    public Phase State { get; private set; }
    public bool Active => State != Phase.Inactive;
    public bool Anchored { get; private set; }
    public bool Visible { get; private set; }
    public bool Right { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public Vector Center { get; private set; }
    public int Damage => 8;
    public int Health => 8;
    public int Receiver => 2;
    public int Selector => 3;
    public int Frame => Images[index];
    public int Remaining { get; private set; }

    // $06:EF46 while rising. $06:EF27 only participates in player contact after anchoring.
    public Contact Hitbox => Anchored
        ? new(Center, 64, 24, Damage)
        : new(Origin.RoundToFloor(), 12, 12, Damage);

    // $3F:B476 loops after sixteen two-update records. Anchoring does not restart it.
    private static ReadOnlySpan<byte> Images => [12, 1, 13, 6, 12, 11, 13, 5, 12, 2, 13, 7, 12, 9, 13, 6];
    private int index;

    public void Initialize(GravityBeetleControl.Projectile shot, bool facingRight = false)
    {
        if (!shot.Allocated || shot.Kind != GravityBeetleControl.ShotKind.Field)
            throw new ArgumentException("Expected an allocated Gravity Beetle field.", nameof(shot));

        Origin = shot.Origin;
        Velocity = (0, shot.Velocity.Y);
        Right = facingRight;
        Center = Vector.NULL_VECTOR;
        Anchored = Visible = false;
        index = 0;
        Remaining = 2;
        State = Phase.Starting;
    }

    /// <summary>$04:DBC6..DC3F applies a global displacement of minus 32 subpixels.</summary>
    public static bool CanPull(Input input) =>
        input.PlayerHealth > 0 && (input.PlayerHealth & 0x7F) != 0 &&
        !input.Grounded && !input.Ceiling &&
        input.PlayerState is not (0x10 or 0x12 or 0x2C or 0x4A or 0x4C);

    internal static FixedSingle Displacement(Input input) =>
        CanPull(input) ? FixedSingle.FromSubpixels(-32) : default;

    public Result Advance(Input input, Func<Vector, GravityBeetleTerrain.Contact> terrain)
    {
        switch (State)
        {
            case Phase.Inactive:
                return default;
            case Phase.Starting:
                // $08:A64A selects script 3 and returns without a motion or animation tick.
                State = Phase.Rising;
                return default;
            case Phase.Retiring:
                // $08:A5FB receives a cleared cleanup flag from $08:A714.
                State = Phase.Inactive;
                Anchored = Visible = false;
                return default;
        }

        if (input.OwnerDefeated)
        {
            State = Phase.Retiring;
            return new(Cue: 0x72);
        }

        Result result = default;
        if (State == Phase.Rising)
        {
            // $08:A730 uses vertical integration only. Every nonzero terrain flag anchors.
            var hit = terrain(Origin + Velocity);
            Origin = hit.Position;
            if (hit.Any)
            {
                State = Phase.Anchored;
                Anchored = true;
                Center = Origin.RoundToFloor();
                result = new(SpawnEffect: true);
            }
        }
        else
        {
            // $08:A759 invokes pull even when the previous visibility latch blocks $04:CB31.
            result = new(PullY: Displacement(input),
                CheckPlayer: Visible);
        }

        int dx = unchecked((short)(Origin.X.Floor() - input.Camera.X.Floor()));
        int dy = unchecked((short)(Origin.Y.Floor() - input.Camera.Y.Floor()));
        Visible = dx is >= -32 and < 288 && dy is >= -32 and < 256;
        if (--Remaining == 0)
        {
            index = (index + 1) % Images.Length;
            Remaining = 2;
        }
        return result;
    }
}
