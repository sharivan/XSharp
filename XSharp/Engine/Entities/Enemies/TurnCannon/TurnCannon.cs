using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.TurnCannon;

public enum TurnCannonState
{
    TURNING_TO_SHOT_HORIZONTALLY = 0,
    SHOOTING_DIAGONALLY = 1,
    TURNING_TO_SHOT_DIAGONALLY = 2,
    SHOOTING_HORIZONTALLY = 3
}

internal enum TurnCannonType
{
    FIXED = 0,
    MOBILE = 1
}

public class TurnCannon : Enemy, IFSMEntity<TurnCannonState>
{
    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent,          // 0
        Color.FromBgra(0xFF585868), // 1
        Color.FromBgra(0xFF788098), // 2
        Color.FromBgra(0xFFB0B8D0), // 3
        Color.FromBgra(0xFFD0D0E8), // 4
        Color.FromBgra(0xFFE8B040), // 5           
        Color.FromBgra(0xFFD08838), // 6
        Color.FromBgra(0xFFB87028), // 7
        Color.FromBgra(0xFF784030), // 8
        Color.FromBgra(0xFF4098C0), // 9
        Color.FromBgra(0xFF50F0E0), // A
        Color.FromBgra(0xFFF8F8F8), // B
        Color.FromBgra(0xFF60D060), // C
        Color.FromBgra(0xFF38A050), // D
        Color.FromBgra(0xFF187848), // E
        Color.FromBgra(0xFF302030), // F
    ];

    public const int HEALTH = 5;
    public static readonly FixedSingle CONTACT_DAMAGE = 3;
    public static readonly Box HITBOX = ((0, 0), (-14, -11), (14, 11));

    public const int TURNING_FRAMES = TurnCannonCycle.TurningToDiagonalFrames;
    public const int FRAMES_TO_SHOT = TurnCannonCycle.ShotDelay;
    public const int SHOOTING_FRAMES = TurnCannonCycle.ShootingFrames;
    public static readonly FixedSingle SHOT_SPEED = 2;
    public static readonly FixedSingle SHOT_DAMAGE = 2;
    public static readonly Box SHOT_HITBOX = ((0, 0), (-5, -5), (5, 5));
    public static readonly FixedSingle DIAGONAL_SHOT_ORIGIN_OFFSET_X = 9;
    public static readonly FixedSingle DIAGONAL_SHOT_ORIGIN_OFFSET_Y = 8;
    public static readonly FixedSingle DIAGONAL_SMOKE_ORIGIN_OFFSET_X = 12;
    public static readonly FixedSingle DIAGONAL_SMOKE_ORIGIN_OFFSET_Y = 11;
    public static readonly FixedSingle HORIZONTAL_SHOT_ORIGIN_OFFSET_X = 16;
    public static readonly FixedSingle HORIZONTAL_SHOT_ORIGIN_OFFSET_Y = 0;
    public static readonly FixedSingle HORIZONTAL_SMOKE_ORIGIN_OFFSET_X = 20;
    public static readonly FixedSingle HORIZONTAL_SMOKE_ORIGIN_OFFSET_Y = 0;
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<Smoke>();
        Engine.PrecacheEntityAssets<TurnCannonSmoke>();

        var palette = Engine.PrecachePalette("TurnCannonPalette", PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("TurnCannon", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.Turn Cannon.png");
        spriteSheet.CurrentPalette = palette;

        // USA animation 8D uses 8-tick rotating images and 32/1+4/32-tick shooting images.
        // Mobile sequence names remain available to old states; upside-down rendering is handled by Sprite.
        (int X, int Y, int Duration)[] diagonalTurn = [(64, 0, 8), (96, 0, 8), (0, 0, 8), (32, 0, 8), (64, 0, 8), (96, 0, 8), (0, 0, 1)];
        (int X, int Y, int Duration)[] horizontalTurn = [(32, 0, 8), (64, 0, 8), (96, 0, 8), (0, 0, 8), (32, 0, 8)];
        (int X, int Y, int Duration)[] diagonalShot = [(0, 0, 32), (0, 44, 5), (0, 0, 32)];
        (int X, int Y, int Duration)[] horizontalShot = [(64, 0, 32), (32, 44, 5), (64, 0, 32)];
        AddCannonSequence(spriteSheet, "TurningToShotHorizontallyFixed", horizontalTurn);
        AddCannonSequence(spriteSheet, "TurningToShotDiagonallyMobile", diagonalTurn);
        AddCannonSequence(spriteSheet, "ShootingHorizontallyFixed", horizontalShot);
        AddCannonSequence(spriteSheet, "ShootingDiagonallyMobile", diagonalShot);
        AddCannonSequence(spriteSheet, "TurningToShotDiagonallyFixed", diagonalTurn);
        AddCannonSequence(spriteSheet, "TurningToShotHorizontallyMobile", horizontalTurn);
        AddCannonSequence(spriteSheet, "ShootingDiagonallyFixed", diagonalShot);
        AddCannonSequence(spriteSheet, "ShootingHorizontallyMobile", horizontalShot);

        var sequence = spriteSheet.AddFrameSquence("Shot");
        sequence.OriginOffset = -SHOT_HITBOX.Origin - SHOT_HITBOX.Mins;
        sequence.Hitbox = SHOT_HITBOX;
        sequence.AddFrame(-1, -1, 92, 62, 8, 8, 1, true);

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    public TurnCannonState State
    {
        get => GetState<TurnCannonState>();
        set => SetState(value);
    }

    public IControllable Base => Parent as IControllable;

    public TurnCannon()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;
        UpdateOriginFromParentDirection = false;
        UpdateDirectionFromParent = false;
        SpawnFacedToPlayer = false;

        PaletteName = "TurnCannonPalette";
        SpriteSheetName = "TurnCannon";

        SetAnimationNames
        (
            "TurningToShotDiagonallyFixed",
            "TurningToShotDiagonallyMobile",
            "ShootingDiagonallyFixed",
            "ShootingDiagonallyMobile",
            "TurningToShotHorizontallyFixed",
            "TurningToShotHorizontallyMobile",
            "ShootingHorizontallyFixed",
            "ShootingHorizontallyMobile"
        );

        SetupStateArray<TurnCannonState>();
        var state = (SpriteState) RegisterState<TurnCannonState, TurnCannonType>(TurnCannonState.TURNING_TO_SHOT_DIAGONALLY, OnTurningToShotDiagonally);
        state.RegisterSubState(TurnCannonType.FIXED, "TurningToShotDiagonallyFixed");
        state.RegisterSubState(TurnCannonType.MOBILE, "TurningToShotDiagonallyMobile");

        state = (SpriteState) RegisterState<TurnCannonState, TurnCannonType>(TurnCannonState.SHOOTING_DIAGONALLY, OnStartShootingDiagonally, OnShootingDiagonally, OnEndShootingDiagonally);
        state.RegisterSubState(TurnCannonType.FIXED, "ShootingDiagonallyFixed");
        state.RegisterSubState(TurnCannonType.MOBILE, "ShootingDiagonallyMobile");

        state = (SpriteState) RegisterState<TurnCannonState, TurnCannonType>(TurnCannonState.TURNING_TO_SHOT_HORIZONTALLY, OnTurningToShotHorizontally);
        state.RegisterSubState(TurnCannonType.FIXED, "TurningToShotHorizontallyFixed");
        state.RegisterSubState(TurnCannonType.MOBILE, "TurningToShotHorizontallyMobile");

        state = (SpriteState) RegisterState<TurnCannonState, TurnCannonType>(TurnCannonState.SHOOTING_HORIZONTALLY, OnStartShootingHorizontally, OnShootingHorizontally, OnEndShootingHorizontally);
        state.RegisterSubState(TurnCannonType.FIXED, "ShootingHorizontallyFixed");
        state.RegisterSubState(TurnCannonType.MOBILE, "ShootingHorizontallyMobile");
    }

    private void OnTurningToShotDiagonally(EntityState state, long frameCounter)
    {
        UpdateCycle();
    }

    private void OnStartShootingDiagonally(EntityState state, EntityState lastState)
    {
        // Parent motion follows the original animation flags in UpdateCycle, including the first-tick delay.
    }

    private void OnShootingDiagonally(EntityState state, long frameCounter)
    {
        UpdateCycle();
    }

    private void OnEndShootingDiagonally(EntityState state)
    {
        // UpdateCycle releases the parent on the exact original rotation boundary.
    }

    private void OnTurningToShotHorizontally(EntityState state, long frameCounter)
    {
        UpdateCycle();
    }

    private void OnStartShootingHorizontally(EntityState state, EntityState lastState)
    {
        // Kept as a named callback for compatibility with existing serialized state delegates.
    }

    private void OnShootingHorizontally(EntityState state, long frameCounter)
    {
        UpdateCycle();
    }

    private void OnEndShootingHorizontally(EntityState state)
    {
        // Kept as a named callback for compatibility with existing serialized state delegates.
    }

    /// <summary>Emits one projectile followed by its muzzle effect at the original's separate smoke origin.</summary>
    protected virtual EntityReference<TurnCannonShot> Shoot(Vector origin, Vector velocity, Vector smokeOrigin)
    {
        // $87:9A28/9A5B stops at the first failed allocation. If the
        // effect bank fills, the projectile already emitted stays live.
        bool native = Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return null;
        var bank = native ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;
        if (bank is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return null;

        TurnCannonShot shot = Engine.Entities.Create<TurnCannonShot>(new { Velocity = velocity });
        shot.Origin = origin;
        if (bank != null)
        {
            if (!bank.TryReserveUntilDeath(shot, out var slot))
                throw new System.InvalidOperationException("Turn Cannon projectile allocation changed.");
            shot.CameraEventSlotAddress = slot.Address;
            X1ObjectSlotResources.CopyToShot(this, shot);
            shot.Origin = slot.ApplyFractions(origin);
        }
        shot.Spawn();

        if (!native)
        {
            if (Engine.Entities.Count < Consts.MAX_ENTITIES)
                Engine.SpawnSmoke(smokeOrigin);
            return shot;
        }
        if (Engine.FindFreeX1SmallEffectSlot(31) is not int index)
            return null;
        TurnCannonSmoke smoke = Engine.Entities.Create<TurnCannonSmoke>();
        smoke.Origin = smokeOrigin;
        smoke.NativeSlot = index;
        Engine.RetainX1SmallEffectPosition(smoke, index);
        smoke.Spawn();
        return shot;
    }

    private void ShootDiagonally()
    {
        // X1 USA 87:9AFC/9B01 stores signed 8.8 components FE90/0170, independently of horizontal speed.
        var speed = DIAGONAL_SHOT_SPEED;
        var shotY = UpsideDown ? DIAGONAL_SHOT_ORIGIN_OFFSET_Y : -DIAGONAL_SHOT_ORIGIN_OFFSET_Y;
        var smokeY = UpsideDown ? DIAGONAL_SMOKE_ORIGIN_OFFSET_Y : -DIAGONAL_SMOKE_ORIGIN_OFFSET_Y;
        var velocityY = UpsideDown ? speed : -speed;

        // The original allocates the left projectile/smoke pair first, then the right pair.
        if (Shoot(Origin + (-DIAGONAL_SHOT_ORIGIN_OFFSET_X, shotY), (-speed, velocityY), Origin + (-DIAGONAL_SMOKE_ORIGIN_OFFSET_X, smokeY)) is null)
            return;
        Shoot(Origin + (DIAGONAL_SHOT_ORIGIN_OFFSET_X, shotY), (speed, velocityY), Origin + (DIAGONAL_SMOKE_ORIGIN_OFFSET_X, smokeY));
    }

    private void ShootHorizontally()
    {
        if (Shoot(Origin + (-HORIZONTAL_SHOT_ORIGIN_OFFSET_X, HORIZONTAL_SHOT_ORIGIN_OFFSET_Y), (-SHOT_SPEED, 0), Origin + (-HORIZONTAL_SMOKE_ORIGIN_OFFSET_X, HORIZONTAL_SMOKE_ORIGIN_OFFSET_Y)) is null)
            return;
        Shoot(Origin + (HORIZONTAL_SHOT_ORIGIN_OFFSET_X, HORIZONTAL_SHOT_ORIGIN_OFFSET_Y), (SHOT_SPEED, 0), Origin + (HORIZONTAL_SMOKE_ORIGIN_OFFSET_X, HORIZONTAL_SMOKE_ORIGIN_OFFSET_Y));
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        X1ObjectSlotResources.Initialize(this);

        Health = HEALTH;
        ContactDamage = CONTACT_DAMAGE;
        CheckCollisionWithSolidSprites = false;
        CheckCollisionWithWorld = false;
        AutoAdjustOnTheFloor = false;

        NothingDropOdd = 9000; // 90%
        SmallHealthDropOdd = 300; // 3%
        BigHealthDropOdd = 100; // 1%
        SmallAmmoDropOdd = 400; // 4%
        BigAmmoDropOdd = 175; // 1.75%
        LifeUpDropOdd = 25; // 0.25%

        // A moving base does not reverse the original firing order: diagonal always comes first.
        SetState(TurnCannonState.TURNING_TO_SHOT_DIAGONALLY, Base != null ? TurnCannonType.MOBILE : TurnCannonType.FIXED);
    }

    protected override void OnDeath()
    {
        if (State is TurnCannonState.SHOOTING_DIAGONALLY or TurnCannonState.SHOOTING_HORIZONTALLY)
            Base?.Resume();

        base.OnDeath();
    }

    protected override bool UseX1StandardBusterDamage => true;

    public static readonly FixedSingle DIAGONAL_SHOT_SPEED = 0x170 / 256.0;

    private void UpdateCycle()
    {
        var frame = TurnCannonCycle.Sample(FrameCounter);
        if (State != frame.State)
            State = frame.State;
        // The cycle selects the absolute presentation tick. A second
        // Animation.NextFrame in PostThink would show every change early.
        Animating = false;
        if (CurrentAnimation != null)
            CurrentAnimation.CurrentFrame = frame.PhaseFrame;
        if (Base != null)
        {
            if (frame.PauseBase && !Base.Paused)
                Base.Pause();
            else if (!frame.PauseBase && Base.Paused)
                Base.Resume();
        }
        if (frame.ShootDiagonal)
            ShootDiagonally();
        if (frame.ShootHorizontal)
            ShootHorizontally();
    }

    private static void AddCannonSequence(SpriteSheet sheet, string name, (int X, int Y, int Duration)[] frames)
    {
        var sequence = sheet.AddFrameSquence(name);
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        foreach (var frame in frames)
            sequence.AddFrame(2, 0, frame.X, frame.Y, 32, 22, frame.Duration);
    }

}
