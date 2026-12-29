using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Stage 12 regular $68. The periodic source shares the $2C
/// assembly with $1E, but has no proximity, combat or held-child routine.</summary>
public sealed class FortressEmitter : Enemy, IMovieActorState
{
    public bool FacesRight { get; set; }
    internal int Remaining { get; private set; }
    private long initializedFrame;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool ContactsEnabledByDefault => false;
    protected override byte? OriginalObjectQueue => 6;
    // Stage $0C group 0 loads resource $2A to $1000 with adjustment $40.
    public override byte? OriginalObjectPalette => 4;
    public override byte? OriginalObjectPriority => 2;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = 2, timer = Remaining, image = 16, remaining = 16, cursor = 0xB997, flags = 128
    };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<Creeper>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        Engine.PrecacheEntityAssets<FortressPatrol>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Creeper.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 1;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Direction = FacesRight ? Direction.RIGHT : Direction.LEFT;
        SetCurrentAnimationByName("Original", 16);
        Animating = false;
        Remaining = 100;
        initializedFrame = Engine.FrameCounter;
        Display();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FrameCounter == initializedFrame)
            return;
        if (--Remaining == 0)
        {
            Remaining = 100;
            Emit();
        }
        Display();
    }

    private void Emit()
    {
        // $88:D8E8 scans the entire regular bank, including pending
        // children from other emitters. A failed attempt still reloads.
        if (Engine.Entities.OfType<FortressPatrol>().Count(c => (c.Alive || c.Spawning) && !c.MarkedToRemove) >= 3 ||
            !SnesObjectPoolController.TryCreateX1Enemy<FortressPatrol>(Engine, Origin, out var child, out var pool))
            return;
        child.FacesRight = Direction == Direction.RIGHT;
        child.RetainedDecrement = pool?.ReadRetainedByte(child.Index, 0x1F) ?? 0;
        child.JoinCurrentSweep = child.Slot > CameraEventSlotAddress;
        child.Spawn();
    }

    internal static bool OutsideRetention(Vector origin) => Engine.Camera is { } camera &&
        (unchecked((ushort)(origin.X.Floor() - camera.Left.Floor() + 64)) >= 384 ||
         unchecked((ushort)(origin.Y.Floor() - camera.Top.Floor() + 64)) >= 352);

    private void Display()
    {
        if (KillOnOffscreen && OutsideRetention(Origin))
            RetireForProximity();
        else
            Visible = InX1Viewport();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}

/// <summary>$6A is independent of the emitter as soon as its slot is reserved.</summary>
internal sealed class FortressPatrol : Enemy, IMovieActorState
{
    internal FortressPatrolControl Motion { get; private set; } = new();
    internal bool FacesRight { get; set; }
    internal bool JoinCurrentSweep { get; set; }
    internal byte RetainedDecrement { get; set; }
    internal ushort Slot => CameraEventSlotAddress;
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate => JoinCurrentSweep;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)4;
    public override byte? OriginalObjectPriority => 2;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool UseX1StandardBusterDamage => true;
    protected override FixedSingle LegacyHealthScale => 1;

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = (byte)Motion.Phase, Motion.Horizontal, Motion.Upward,
        Motion.Image, Motion.Remaining, Motion.Cursor, Motion.Flags
    };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<Creeper>();
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
        Engine.PrecacheEntityAssets<BigHealthRecover>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<BigAmmoRecover>();
        Engine.PrecacheEntityAssets<LifeUp>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Creeper.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = ContactDamage = 2;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Motion.Initialize(Origin, FacesRight, RetainedDecrement);
        Sync();
        initializedFrame = Engine.FrameCounter;
        Display();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FrameCounter == initializedFrame)
            return;
        Motion.Advance(Terrain);
        Sync();
        // $88:D944 checks the weapon before player contact, using the
        // previous submission. A destruction suppresses both later checks.
        if (Visible)
        {
            CheckOriginalWeapons();
            if (MarkedToRemove)
                return;
            if (Engine.Player is { Alive: true, MarkedToRemove: false, MountedVehicle: null } player &&
                IntersectsHitboxes(player))
                Hurt(player, ContactDamage);
        }
        Display();
    }

    private static byte Terrain(X1TerrainSample point) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(point.X, point.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    private void Sync()
    {
        Origin = Motion.Origin;
        Velocity = Motion.Velocity;
        Direction = Motion.Right ? Direction.RIGHT : Direction.LEFT;
        SetCurrentAnimationByName("Original", Motion.Image);
        Animating = false;
    }

    private void Display()
    {
        if (KillOnOffscreen && FortressEmitter.OutsideRetention(Origin))
            Kill();
        else
            Visible = InX1Viewport();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        AmenhopperRuntime.WeaponDamage(attacker, base.GetWeaponDamage(attacker, damage));

    // $88:D94C places the explosion at the hit. Only the item moves.
    // $02 is clear for these children and no $6A phase changes it.
    protected override void DropItems() => Engine.DropOriginalX1Item(Origin + (Motion.Right ? 10 : -10, 0), 5);

    protected override Box GetHitbox() => Motion?.Phase switch
    {
        FortressPatrolControl.Step.Vertical => new(-5, -9, 10, 18),
        FortressPatrolControl.Step.Patrol => new(-9, -5, 18, 10),
        _ => new(-6, -6, 12, 12)
    };

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}
