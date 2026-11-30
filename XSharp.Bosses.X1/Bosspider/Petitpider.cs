using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Bosses.Bosspider;

public enum PetitpiderState
{
    FLYING,
    LANDING,
    WALKING,
    CLIMBING
}

public class Petitpider : Enemy, IFSMEntity<PetitpiderState>
{
    public const int HEALTH = 2;
    public const int CONTACT_DAMAGE = 4;
    public static readonly Box HITBOX = ((0, 0), (-8, -7), (8, 7));
    public static readonly Box CLIMBING_HITBOX = ((0, 0), (-7, -11), (7, 11));
    private EntityReference<Bosspider> shooter;

    public Bosspider Shooter
    {
        get => shooter;
        internal set => shooter = Engine.Entities.GetReferenceTo(value);
    }

    public int Variant
    {
        get; internal set;
    }
    public Vector InitialVelocity
    {
        get; internal set;
    }

    public PetitpiderState State
    {
        get => GetState<PetitpiderState>();
        set => SetState(value);
    }

    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<Bosspider>();
    }

    // X1 USA $86:D664..D68B. Positive SNES vertical speed points upward.
    public static Vector GetSpawnOffset(int index)
    {
        return index switch
        {
            0 => (14, -13),
            1 => (-14, -13),
            2 => (14, -10),
            3 => (-14, -10),
            _ => throw new ArgumentOutOfRangeException(nameof(index))
        };
    }

    public static Vector GetSpawnVelocity(int index)
    {
        return index switch
        {
            0 => (3, -3),
            1 => (-3, -3),
            2 => (1, -2),
            3 => (-1, -2),
            _ => throw new ArgumentOutOfRangeException(nameof(index))
        };
    }

    public static int GetSpawnVariant(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, 3);
        return index < 2 ? 1 : 0;
    }

    public static FixedSingle GetWalkingSpeed(int variant)
    {
        return variant == 0 ? 1 : 3;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "Bosspider";
        PaletteName = "BosspiderPalette";
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SetAnimationNames("PetitpiderFlying", "PetitpiderLanding", "PetitpiderWalking", "PetitpiderClimbing");
        SetupStateArray<PetitpiderState>();
        RegisterState(PetitpiderState.FLYING, OnFlying, "PetitpiderFlying");
        RegisterState(PetitpiderState.LANDING, "PetitpiderLanding");
        RegisterState(PetitpiderState.WALKING, OnWalking, "PetitpiderWalking");
        RegisterState(PetitpiderState.CLIMBING, "PetitpiderClimbing");
    }

    protected override Box GetHitbox()
    {
        return State == PetitpiderState.CLIMBING ? CLIMBING_HITBOX : HITBOX;
    }

    public override FixedSingle GetGravity()
    {
        return State == PetitpiderState.FLYING ? FixedSingle.FromSubpixels(64) : 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        PaletteName = "BosspiderPalette";
        Health = HEALTH;
        ContactDamage = CONTACT_DAMAGE;
        Velocity = InitialVelocity;
        State = PetitpiderState.FLYING;
    }

    private void OnFlying(EntityState state, long frame)
    {
        if (BlockedLeft || BlockedRight)
            Velocity = Velocity.YVector;
    }

    protected override void OnLanded()
    {
        base.OnLanded();
        if (State == PetitpiderState.FLYING)
        {
            Velocity = Vector.NULL_VECTOR;
            State = PetitpiderState.LANDING;
        }
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);
        if (State == PetitpiderState.LANDING && animation.Name == "PetitpiderLanding")
        {
            FaceToPlayer();
            Velocity = (GetWalkingSpeed(Variant) * Direction.GetHorizontalSignal(), 0);
            State = PetitpiderState.WALKING;
        }
    }

    private void OnWalking(EntityState state, long frame)
    {
        var ahead = Origin + (Direction.GetHorizontalSignal() * 8, 0);
        // The sweep can stop one pixel before the eight-pixel center probe
        // enters the wall tile. Use resolved contact in the travel direction too.
        bool blocked = Direction == Direction.LEFT ? BlockedLeft : BlockedRight;
        if (blocked || Engine.World.ForegroundLayout.GetMapFrom(ahead)?.CollisionData == CollisionData.SOLID)
        {
            Direction = Direction.Oposite();
            CheckCollisionWithWorld = false;
            Velocity = (0, -GetWalkingSpeed(Variant));
            State = PetitpiderState.CLIMBING;
        }
    }

    protected override void OnThink()
    {
        base.OnThink();
        var boss = Shooter;
        if (boss == null || !boss.Alive || boss.Exploding || boss.MarkedToRemove)
            Kill();
    }
}
