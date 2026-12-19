using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Blast Hornet's X3 projectile $21, subtype zero. One instance per allocated slot.</summary>
[XSharp.Serialization.Serializable]
public sealed class HornetVolleyControl
{
    public const int Group = 0x53;
    public enum Phase { Inactive, Starting, Flight, TerrainAttached, PlayerAttached, Warning, Detonation, Retiring }
    public readonly record struct Input(Vector Player, bool PlayerRight, Vector Camera, bool OwnerDefeated = false);
    public readonly record struct Terrain(Vector Position, bool Contact = false);
    public readonly record struct Contact(Vector Origin, int HalfWidth, int HalfHeight, int Damage)
    {
        public bool Intersects(Vector center, int halfWidth, int halfHeight) =>
            System.Math.Abs(Origin.X.Floor() - center.X.Floor()) <= HalfWidth + halfWidth &&
            System.Math.Abs(Origin.Y.Floor() - center.Y.Floor()) <= HalfHeight + halfHeight;
    }

    /// <summary>DecrementVolley requests a decrement only if the owner's native counter is nonzero.</summary>
    public readonly record struct Result(bool DecrementVolley = false, bool SpawnCleanupEffect = false,
        byte Cue = 0, byte DamageCue = 0);

    public Phase State { get; private set; }
    public bool Active => State != Phase.Inactive;
    public bool Visible { get; private set; }
    public bool Right { get; private set; }
    public int Argument { get; private set; }
    public int Health { get; private set; }
    public int Damage { get; private set; }
    public int Receiver => 3;
    public bool SkipColumn12 { get; private set; }
    public int Timer { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public int Selector { get; private set; } = 4;
    public int Remaining { get; private set; }
    public int Frame => Script[pose].Frame;
    public bool EndMarker => pose == Script.Length - 1;
    public Contact Hitbox => Selector == 4
        ? new(Origin.RoundToFloor(), 6, 6, Damage)
        : new(Origin.RoundToFloor(), 16, 16, Damage);

    private int pose, offsetX, offsetY;
    private bool playerRight;

    // $3F:B20D, $3F:B23F and $3F:B265. End flags are read before the next animation step.
    private static readonly (int Duration, int Frame)[][] Scripts =
    [
        [(1,6),(1,7),(1,8),(1,7),(1,9),(1,10),(1,11),(1,10),
         (1,6),(1,7),(1,8),(1,7),(1,12),(1,13),(1,14),(1,13)],
        [(1,6),(1,15),(1,8),(1,15),(1,9),(1,16),(1,11),(1,16),(1,6),(1,15),(1,8),(2,15)],
        [(1,12),(1,17),(1,14),(4,17),(7,18),(6,19),(5,20),(4,21),(3,22),(2,23),(2,24)]
    ];
    private (int Duration, int Frame)[] Script => Scripts[Selector - 4];

    /// <summary>Index counts successful allocations. The body has already applied the launch offset.</summary>
    public void Initialize(BlastHornetControl.ShotBatch batch, int index, bool facingRight)
    {
        if (batch.Kind != BlastHornetControl.ShotKind.Volley || batch.FirstArgument is < 0 or > 31)
            throw new ArgumentException("Expected a Blast Hornet volley with a five-bit starting direction.", nameof(batch));
        if (index < 0 || index >= batch.Count || index >= 5)
            throw new ArgumentOutOfRangeException(nameof(index));

        Origin = batch.Origin;
        Right = facingRight;
        Argument = batch.FirstArgument + index;
        Visible = playerRight = false;
        offsetX = offsetY = Timer = 0;
        Health = 6;
        SkipColumn12 = true;
        Damage = 2;
        Velocity = Vector.NULL_VECTOR;
        State = Phase.Starting;
        Select(4);
    }

    /// <summary>
    /// Terrain receives the proposed position. Player overlap is a geometric attachment test,
    /// independent of damage acceptance. The contact callbacks consume the last visibility latch.
    /// Return the accepted HP loss from weaponDamage. The host handles special weapon interactions.
    /// </summary>
    public Result Advance(Input input, Func<Vector, Terrain> terrain, Func<Contact, bool> overlapsPlayer,
        Action<Contact>? touch = null, Func<Contact, int>? weaponDamage = null)
    {
        switch (State)
        {
            case Phase.Inactive:
                return default;
            case Phase.Starting:
                Velocity = LaunchVelocity(Argument);
                State = Phase.Flight;
                return default;
            case Phase.Retiring:
                Retire();
                return default;
        }

        if (input.OwnerDefeated)
        {
            // $08:A1DA takes the forced cleanup branch at $08:A506, bypassing $08:A214.
            Retire();
            return new(SpawnCleanupEffect: true, Cue: 0x23);
        }

        switch (State)
        {
            case Phase.Flight:
                var hit = terrain(Origin + Velocity);
                Origin = hit.Position;
                if (hit.Contact)
                {
                    State = Phase.TerrainAttached;
                    SkipColumn12 = false;
                    Timer = 180;
                    Select(4);
                }
                else if (overlapsPlayer(Hitbox))
                {
                    playerRight = input.PlayerRight;
                    offsetX = unchecked((short)(input.Player.X.Floor() - Origin.X.Floor()));
                    offsetY = unchecked((short)(input.Player.Y.Floor() - Origin.Y.Floor()));
                    State = Phase.PlayerAttached;
                    Timer = 180;
                }
                break;
            case Phase.PlayerAttached:
                if (playerRight != input.PlayerRight)
                {
                    playerRight = input.PlayerRight;
                    Right = !Right;
                    offsetX = unchecked((short)-offsetX);
                }
                // $08:A2A0 replaces the integer words only. The projectile keeps its fractions.
                Origin = input.Player.RoundToFloor() - (offsetX, offsetY) + (Origin - Origin.RoundToFloor());
                goto case Phase.TerrainAttached;
            case Phase.TerrainAttached:
                if (--Timer == 0)
                {
                    State = Phase.Warning;
                    Select(5);
                }
                break;
            case Phase.Warning when EndMarker:
                Damage *= 2;
                State = Phase.Detonation;
                Select(6);
                break;
            case Phase.Detonation when EndMarker:
                Health = 0;
                break;
        }

        Result result = default;
        if (Health == 0)
        {
            State = Phase.Retiring;
            result = new(DecrementVolley: true);
        }
        else if (Visible)
        {
            // $08:A1FA runs player contact before the weapon scan, even for a lethal weapon.
            var box = Hitbox;
            touch?.Invoke(box);
            int loss = weaponDamage?.Invoke(box) ?? 0;
            if (loss > 0)
            {
                Health = System.Math.Max(0, Health - loss);
                if (Health == 0)
                {
                    State = Phase.Retiring;
                    result = new(DecrementVolley: true, SpawnCleanupEffect: true, Cue: 0x23);
                }
                else
                    result = new(DamageCue: 0x20);
            }
        }

        int dx = unchecked((short)(Origin.X.Floor() - input.Camera.X.Floor()));
        int dy = unchecked((short)(Origin.Y.Floor() - input.Camera.Y.Floor()));
        Visible = dx is >= -32 and < 288 && dy is >= -32 and < 256;
        if (--Remaining == 0)
        {
            pose = EndMarker ? 0 : pose + 1;
            Remaining = Script[pose].Duration;
        }
        return result;
    }

    private void Retire()
    {
        State = Phase.Inactive;
        Visible = false;
    }

    private void Select(int selector)
    {
        Selector = selector;
        pose = 0;
        Remaining = Script[0].Duration;
    }

    private static Vector LaunchVelocity(int argument)
    {
        // $39:A00F masks only the initial argument. $39:A1EF increments without wrapping
        // at 32, so the final four cases read the start of the next table at $06:E18E.
        Vector speed = argument < 32
            ? BlastHornetTrackerControl.VelocityFor(argument)
            : BlastHornetControl.VelocityFor(argument - 32);
        return speed + speed;
    }

    // $04:CEDE selects row $03 at $06:E583. Column $08 is a dispatch code.
    public static int ResponseFor(int column) => column switch
    {
        0x00 => 3,
        0x01 or 0x06 or 0x0B or 0x11 or 0x18 or 0x19 or 0x1B or 0x1C => 5,
        0x02 or 0x13 or 0x22 => 30,
        0x03 or 0x07 or 0x0A or 0x0F or 0x10 or 0x14 or 0x1A or 0x1D or 0x20 or 0x21 or 0x23 => 9,
        0x04 or 0x1F => 18,
        0x05 or 0x15 => 4,
        0x08 => 0x82,
        0x0C or 0x0E => 2,
        0x09 or 0x0D or 0x12 or 0x16 or 0x1E => 15,
        0x17 or 0x24 => 6,
        0x25 => 127,
        _ => 0
    };

    // $04:CB74 leaves Gravity Well to field logic. $04:D00E links the special attack.
    public static int DamageFor(int column) => column is 0x08 or 0x0C or 0x15 ? 0 : ResponseFor(column);
}
