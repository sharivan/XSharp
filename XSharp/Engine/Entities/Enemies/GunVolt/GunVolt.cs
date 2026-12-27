using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.GunVolt;

public enum GunVoltState
{
    IDLE = 0,
    PRE_SHOOTING = 1,
    SHOOTING_MISSILES = 2,
    BETWEEN_SHOOTING_MISSILES = 3,
    SHOOTING_SPARKS = 4,
    POST_SHOOTING = 5
}

public class GunVolt : Enemy, IFSMEntity<GunVoltState>
{
    // $82:D9EF restores the bank selected on setup from +$33 before damage.
    public override byte? OriginalObjectPalette => Engine is { CurrentGame: XSharp.Engine.Content.OriginalGame.X1, CurrentLevel: 0 }
        ? PaletteName == "flashingPalette" ? (byte)0 : Engine.ObjectTile switch { 1 => (byte)5, 3 => (byte)4, _ => null }
        : null;

    // $82:DA58 compares the event against PLAYER X, not the camera center.
    public override bool CanSpawnFromProximity()
    {
        var side = Engine.Player == null || ProximitySpawnOrigin.X.Floor() >= Engine.Player.Origin.X.Floor()
            ? Direction.RIGHT : Direction.LEFT;
        return (SpawnOnlyOnDirection & side) != 0;
    }

    // X1 $80:DD66 claims a slot before $82:DA58 checks the approach.
    // An entry rejected later can still block the next event in this scan.
    internal override bool CanReserveCameraEvent() => UseX1CameraEventSlot || base.CanReserveCameraEvent();

    protected override void OnFrame()
    {
        // Sample player X on the first actor update, before contacts and combat.
        // $82:DA69 reopens the placement and releases the slot via $82:8387.
        if (FrameCounter == 0 && Alive && !MarkedToRemove && CameraEventSlotAddress != 0 &&
            UseX1CameraEventSlot && !CanSpawnFromProximity())
        {
            RetireForProximity();
            return;
        }

        base.OnFrame();
    }

    protected override bool AutomaticallyRetireOffscreen => false;

    public override void Place(bool respawnable = false, Direction spawnOnlyOnDirection = Direction.BOTH)
    {
        SpawnOnCameraColumn = true;
        base.Place(respawnable, spawnOnlyOnDirection);
    }

    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;

    private bool submitted;

    // $82:D9EF checks $0E in $84:9B43 before $82:80B4 updates it.
    // A newly allocated slot, or the first frame back in range, cannot be hit.
    internal bool AdvanceWeaponWindow()
    {
        bool previous = submitted;
        submitted = InX1Viewport();
        return previous;
    }

    protected override void OnThink()
    {
        base.OnThink();

        if (FrameCounter != 0 && OriginalControl.Advance(Engine.RNG.NextValue, MissileShotCount))
        {
            if (OriginalControl.Phase == X1GunVoltControl.Missiles)
                ShootMissile();
            else
                ShootSparks();
        }
        SyncPose();

        // $82:D9EF checks the updated weapon slots before retiring the body.
        if (OwnsWeaponCollisionPass && AdvanceWeaponWindow())
            CheckOriginalWeapons();
        if (!MarkedToRemove && KillOnOffscreen &&
            (unchecked((ushort) (Origin.X.Floor() - Engine.Camera.Left.Floor() + 64)) >= 384 ||
             unchecked((ushort) (Origin.Y.Floor() - Engine.Camera.Top.Floor() + 64)) >= 352))
            RetireForProximity();
    }
    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent, // 0
        Color.FromBgra(0xFF387038), // 1
        Color.FromBgra(0xFFA83050), // 2
        Color.FromBgra(0xFFE06080), // 3
        Color.FromBgra(0xFFF098B0), // 4
        Color.FromBgra(0xFFA86060), // 5           
        Color.FromBgra(0xFFE08878), // 6
        Color.FromBgra(0xFFF0C0A0), // 7
        Color.FromBgra(0xFF005078), // 8
        Color.FromBgra(0xFF0088C8), // 9
        Color.FromBgra(0xFF10C8F8), // A
        Color.FromBgra(0xFF707070), // B
        Color.FromBgra(0xFFA8A8A8), // C
        Color.FromBgra(0xFFE0E0E0), // D
        Color.FromBgra(0xFF70D870), // E
        Color.FromBgra(0xFF202028)  // F
    ];

    public const int HEALTH = 16;
    public static readonly FixedSingle CONTACT_DAMAGE = 3;
    public static readonly Box HITBOX = ((0, 1), (-16, -29), (16, 29));
    public static readonly Box COLLISION_BOX = ((0, 0), (-16, -29), (16, 29));

    public static readonly FixedSingle MISSILE_INITIAL_SPEED = 2;
    public static readonly FixedSingle MISSILE_ACCELERATION = 12 / 256.0;
    public static readonly Box MISSILE_HITBOX = ((0, 0), (-8, -8), (8, 8));
    public const int MISSILE_DAMAGE = 2;
    public const int MISSILE_SMOKE_SPAWN_INTERVAL = 4;
    public static readonly FixedSingle MISSILE_SMOKE_SPAWN_OFFSET_X = 12;
    public static readonly FixedSingle MISSILE_SMOKE_SPAWN_OFFSET_Y = 1;

    public static readonly FixedSingle SPARK_SPEED = 1024 / 256.0;
    public static readonly Box SPARK_HITBOX = ((0, 0), (-4, -4), (4, 4));
    public static readonly Box SPARK_COLLISION_BOX = ((0, 0), (-6, -6), (6, 6));
    public static readonly FixedSingle SPARK1_SPAWN_OFFSET_X = 17;
    public static readonly FixedSingle SPARK2_SPAWN_OFFSET_X = 0;
    public static readonly FixedSingle SPARK_SPAWN_OFFSET_Y = 6;
    public const int SPARK_DAMAGE = 2;
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.PrecacheSound("Torpedo", @"X1\25 - MMX - X Homing Torpedo.wav");
        Engine.PrecacheSound("Electric Bolt", @"X1\55 - MMX - Electric Bolt.wav");

        var palette = Engine.PrecachePalette("GunVoltPalette", PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("GunVolt", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.Gun Volt.png");
        spriteSheet.CurrentPalette = palette;

        var sequence = spriteSheet.AddFrameSquence("Idle");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(6, 0, 2, 2, 42, 57, 4, true);
        sequence.AddFrame(6, 1, 52, 2, 42, 58, 4);

        sequence = spriteSheet.AddFrameSquence("PreShooting");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(6, -4, 101, 4, 44, 53, 3);
        sequence.AddFrame(6, -7, 151, 6, 44, 50, 3);
        sequence.AddFrame(6, -9, 201, 7, 44, 48, 3);
        sequence.AddFrame(6, -10, 251, 7, 44, 47, 3);
        sequence.AddFrame(6, -9, 201, 7, 44, 48, 24);
        sequence.AddFrame(14, -9, 297, 7, 52, 48, 3);
        sequence.AddFrame(6, 5, 1, 64, 44, 62, 3);
        sequence.AddFrame(6, 5, 51, 64, 44, 62, 5);
        sequence.AddFrame(6, 5, 101, 64, 44, 62, 4);
        sequence.AddFrame(6, 5, 151, 64, 44, 62, 21); // total of 72 frames

        sequence = spriteSheet.AddFrameSquence("Shooting");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(6, 5, 201, 64, 44, 62, 2);
        sequence.AddFrame(6, 5, 260, 64, 44, 62, 3); // shot spawn here
        sequence.AddFrame(6, 5, 201, 64, 44, 62, 8);
        sequence.AddFrame(6, 5, 151, 64, 44, 62, 4);

        sequence = spriteSheet.AddFrameSquence("BetweenShootingMissiles");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(6, 5, 151, 64, 44, 62, 1, true);

        sequence = spriteSheet.AddFrameSquence("PostShooting");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(14, -9, 310, 78, 52, 48, 4);
        sequence.AddFrame(6, -9, 201, 7, 44, 48, 4);
        sequence.AddFrame(6, -10, 251, 7, 44, 47, 4);
        sequence.AddFrame(6, -9, 201, 7, 44, 48, 4);
        sequence.AddFrame(6, -7, 151, 6, 44, 50, 4);
        sequence.AddFrame(6, -4, 101, 4, 44, 53, 3); // total of 23 frames

        sequence = spriteSheet.AddFrameSquence("Missile");
        sequence.OriginOffset = -MISSILE_HITBOX.Origin - MISSILE_HITBOX.Mins;
        sequence.Hitbox = MISSILE_HITBOX;
        sequence.AddFrame(1, 1, 360, 9, 16, 11, 1, true);

        sequence = spriteSheet.AddFrameSquence("MissileSmoke");
        sequence.AddFrame(381, 11, 8, 8, 3);
        sequence.AddFrame(389, 11, 8, 8, 4);
        sequence.AddFrame(397, 11, 8, 8, 4);
        sequence.AddFrame(405, 11, 8, 8, 1); // total of 12 frames

        sequence = spriteSheet.AddFrameSquence("Spark");
        sequence.OriginOffset = -MISSILE_HITBOX.Origin - MISSILE_HITBOX.Mins;
        sequence.Hitbox = MISSILE_HITBOX;
        sequence.AddFrame(1, 1, 360, 38, 15, 14, 2, true);
        sequence.AddFrame(2, 2, 390, 37, 15, 16, 2);
        sequence.AddFrame(2, 2, 420, 37, 16, 16, 2);

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    public X1GunVoltControl OriginalControl { get; private set; } = new();

    public GunVoltState State
    {
        get => GetState<GunVoltState>();
        set => SetState(value);
    }

    public int MissileShotCount
    {
        get;
        set;
    } = 2;

    public GunVolt()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;

        PaletteName = "GunVoltPalette";
        SpriteSheetName = "GunVolt";

        SetAnimationNames("Idle", "PreShooting", "Shooting", "BetweenShootingMissiles", "PostShooting");

        SetupStateArray<GunVoltState>();
        RegisterState(GunVoltState.IDLE, "Idle");
        RegisterState(GunVoltState.PRE_SHOOTING, "PreShooting");
        RegisterState(GunVoltState.SHOOTING_MISSILES, "Shooting");
        RegisterState(GunVoltState.BETWEEN_SHOOTING_MISSILES, "BetweenShootingMissiles");
        RegisterState(GunVoltState.SHOOTING_SPARKS, "Shooting");
        RegisterState(GunVoltState.POST_SHOOTING, "PostShooting");
    }

    private void SyncPose()
    {
        var control = OriginalControl;
        // Frame sequences expand each image by its duration. Pick the start
        // of the corresponding image and let the body own the clock.
        var (state, frame) = control.Image switch
        {
            0 or 1 => (GunVoltState.IDLE, control.Image * 4),
            20 => (GunVoltState.POST_SHOOTING, 0),
            10 when control.Recovering || control.Firing => (GunVoltState.BETWEEN_SHOOTING_MISSILES, 0),
            11 or 12 => (control.Phase == X1GunVoltControl.Missiles
                ? GunVoltState.SHOOTING_MISSILES : GunVoltState.SHOOTING_SPARKS, control.Image == 11 ? 0 : 2),
            _ => (GunVoltState.PRE_SHOOTING, PreparationFrames[control.Image - 2])
        };
        if (State != state)
            State = state;
        if (CurrentAnimation != null)
            CurrentAnimation.CurrentFrame = frame;
    }

    private static readonly int[] PreparationFrames = [0, 3, 6, 9, 36, 39, 42, 47, 51];

    private void ShootMissile()
    {
        var (forward, y) = OriginalControl.MissileOffset;
        ShootMissile(Origin + (forward * Direction.GetHorizontalSignal(), y));

        if (!PlayNativeSound(0x1E, "Gun Volt missile launch"))
            Engine.PlaySound(4, "Torpedo"); // $82DABD.
    }

    private void ShootSparks()
    {
        ShootSpark(Origin + (SPARK1_SPAWN_OFFSET_X * Direction.GetHorizontalSignal(), SPARK_SPAWN_OFFSET_Y));
        ShootSpark(Origin + (SPARK2_SPAWN_OFFSET_X * Direction.GetHorizontalSignal(), SPARK_SPAWN_OFFSET_Y));

        if (!PlayNativeSound(0x44, "Gun Volt electric discharge"))
            Engine.PlaySound(4, "Electric Bolt"); // $82DAEC.
    }

    private void ShootSpark(Vector origin)
    {
        GunVoltSpark spark = Engine.Entities.Create<GunVoltSpark>(new
        {
            Origin = origin,
            Direction
        });

        spark.Spawn();
    }

    private void ShootMissile(Vector origin)
    {
        GunVoltMissile spark = Engine.Entities.Create<GunVoltMissile>(new
        {
            Origin = origin,
            Direction
        });

        spark.Spawn();
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    protected override Box GetCollisionBox()
    {
        return COLLISION_BOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        submitted = false;
        Health = HEALTH;
        ContactDamage = CONTACT_DAMAGE;

        OriginalControl = new();
        State = GunVoltState.IDLE;
        Animating = false;
    }

    protected override void DropItems() => Engine.DropOriginalX1Item(Origin, 1);

    protected override bool UseX1StandardBusterDamage => true;
}
