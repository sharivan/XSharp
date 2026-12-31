using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Enemies.Common.Native;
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

    private NativeSpriteAnimation pose = new();
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)4;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = "Bosspider";
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        SetupStateArray<PetitpiderState>();
        RegisterState(PetitpiderState.FLYING, OnFlying, -1);
        RegisterState(PetitpiderState.LANDING, OnLanding, -1);
        RegisterState(PetitpiderState.WALKING, OnWalking, -1);
        RegisterState(PetitpiderState.CLIMBING, OnClimbing, -1);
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
        Health = HEALTH;
        ContactDamage = CONTACT_DAMAGE;
        Velocity = InitialVelocity;
        CheckCollisionWithWorld = true;
        Animating = false;
        pose.Select(2);
        State = PetitpiderState.FLYING;
        Present();
    }

    private void Present()
    {
        if (CurrentAnimation != null)
            CurrentAnimation.CurrentFrame = pose.Frame;
    }

    private void OnFlying(EntityState state, long frame)
    {
        if (BlockedLeft || BlockedRight)
            Velocity = Velocity.YVector;
        pose.Tick();
        Present();
    }

    protected override void OnLanded()
    {
        base.OnLanded();
        if (State == PetitpiderState.FLYING)
        {
            Velocity = Vector.NULL_VECTOR;
            State = PetitpiderState.LANDING;
            pose.Select(3);
            Present();
        }
    }

    // $88:81FC reads the end marker before advancing the clock. The last
    // landing cell is therefore visible for one visit before the walk.
    private void OnLanding(EntityState state, long frame)
    {
        if ((pose.Flags & 0x80) == 0)
            pose.Tick();
        else
        {
            FaceToPlayer();
            Velocity = (GetWalkingSpeed(Variant) * Direction.GetHorizontalSignal(), 0);
            State = PetitpiderState.WALKING;
            pose.Select(Variant == 0 ? 4 : 10);
        }
        Present();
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
            pose.Select(Variant == 0 ? 5 : 11);
        }
        // $88:82B6 also ticks the newly selected climb sequence on the turn.
        pose.Tick();
        Present();
    }

    private void OnClimbing(EntityState state, long frame)
    {
        pose.Tick();
        Present();
    }

    protected override void OnThink()
    {
        base.OnThink();
        var boss = Shooter;
        if (boss == null || !boss.Alive || boss.DestructionStarted || boss.MarkedToRemove)
            Kill();
    }
}
