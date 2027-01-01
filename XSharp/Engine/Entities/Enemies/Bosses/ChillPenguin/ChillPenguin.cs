using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Functions;

namespace XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

public enum ChillPenguinState
{
    IDLE = 0,
    INTRODUCING = 1,
    SHOOTING_ICE = 2,
    BLOWING = 3,
    SLIDING = 4,
    JUMPING = 5,
    HANGING = 6,
    TAKING_DAMAGE = 7,
    IN_FLAMES = 8,
    DYING = 9
}

public class ChillPenguin : Boss, IFSMEntity<ChillPenguinState>, IX1MusicTransferClient
{
    #region StaticFields
    public static readonly bool DONT_ATTACK = false;

    public static readonly Color[] PENGUIN_PALETTE =
    [
        Color.Transparent, // 0
        Color.FromBgra(0xFF303040), // 1
        Color.FromBgra(0xFF3870F0), // 2
        Color.FromBgra(0xFFD08050), // 3
        Color.FromBgra(0xFFF8B050), // 4
        Color.FromBgra(0xFFF0F0F0), // 5           
        Color.FromBgra(0xFFB0B0C8), // 6
        Color.FromBgra(0xFF686880), // 7
        Color.FromBgra(0xFF185068), // 8
        Color.FromBgra(0xFF205898), // 9
        Color.FromBgra(0xFFF03808), // A
        Color.FromBgra(0xFFA83008), // B
        Color.FromBgra(0xFF683010), // C
        Color.FromBgra(0xFF9870D8), // D
        Color.FromBgra(0xFF6848B8), // E
        Color.FromBgra(0xFF282828), // F

        Color.Transparent, // 10
        Color.FromBgra(0xFF404800), // 11
        Color.FromBgra(0xFFF8F8F8), // 12
        Color.FromBgra(0xFFC8D8E0), // 13
        Color.FromBgra(0xFF98C0D0), // 14
        Color.FromBgra(0xFF70A8B8), // 15
        Color.FromBgra(0xFF4090A8), // 16
        Color.FromBgra(0xFF187898), // 17
        Color.FromBgra(0xFF185058), // 18
        Color.FromBgra(0xFF803090), // 19
        Color.FromBgra(0xFFB0F8F8), // 1A
        Color.FromBgra(0xFFA8F8F8), // 1B
        Color.FromBgra(0xFFA0F8F8), // 1C
        Color.FromBgra(0xFF98F8F8), // 1D
        Color.FromBgra(0xFF90F8F8), // 1E
        Color.FromBgra(0xFF88F8F8) // 1F
    ];

    public static readonly Box PENGUIN_COLLISION_BOX = ((0, 2), (-14, -17), (14, 17));
    public static readonly Box PENGUIN_HITBOX = ((0, 2), (-10, -15), (10, 15));
    public static readonly Box PENGUIN_JUMP_HITBOX = ((2, -12), (-9, -12), (9, 12));
    public static readonly Box PENGUIN_SLIDE_HITBOX = ((-8, 8), (-17, -9), (17, 9));
    public static readonly Box PENGUIN_TAKING_DAMAGE_HITBOX = ((10, -7), (-9, -12), (9, 12));

    public const int PENGUIN_JUMP_FRAMES = 64;
    public static readonly FixedSingle PENGUIN_JUMP_SPEED_Y = 2174 / 256.0;

    public const int PENGUIN_FRAMES_BEFORE_HANGING_JUMP = 1;
    public const int PENGUIN_FRAMES_TO_HANG = 32;
    public const int PENGUIN_FRAMES_BEFORE_SNOW_AFTER_HANGING = 24;
    public const int PENGUIN_FRAMES_BEFORE_STOP_HANGING = 54;
    public const int PENGUIN_MIST_FRAMES = 120;
    public static readonly FixedSingle PENGUIN_HANGING_JUMP_SPEED_Y = 2014 / 256.0;
    public const int PENGUIN_LEVER_CONTACT = 31 + PENGUIN_FRAMES_TO_HANG;
    public static readonly FixedSingle PENGUIN_HANGING_SNOWING_SPEED_X = 512 / 256.0;

    public static readonly FixedSingle PENGUIN_KNOCKBACK_SPEED_X = 1;
    public static readonly FixedSingle PENGUIN_KNOCKBACK_SPEED_Y = 545 / 256.0;

    public static readonly FixedSingle PENGUIN_SLIDE_INITIAL_SPEED = 1536 / 256.0;
    public static readonly FixedSingle PENGUIN_SLIDE_DECELARATION = 16 / 256.0;

    public const int PENGUIN_SHOT_START_FRAME = 44;
    public static readonly Vector PENGUIN_SHOT_ORIGIN_OFFSET = (26, -2);

    public const int PENGUIN_SNOW_FRAMES = 40;
    public static readonly Box PENGUIN_SNOW_HITBOX = (Vector.NULL_VECTOR, (-5, -5), (5, 5));
    public static readonly FixedSingle PENGUIN_SNOW_SPEED = 512 / 256.0;
    public static readonly Box PENGUIN_BLOW_HITBOX = (Vector.NULL_VECTOR, (-13, -6), (13, 6));
    public static readonly FixedSingle PENGUIN_BLOW_DISTANCE_FROM_HITBOX = 29;

    private const int BreathStartup = 44;
    private const int BreathPhase = 60;
    private const int BreathRecovery = 30;
    public const int PENGUIN_BLOW_FRAMES_TO_SPAWN_SCULPTURES = BreathStartup + BreathPhase;
    public static readonly Vector PENGUIN_SCUPTURE_ORIGIN_OFFSET_1 = (48, -16);
    public static readonly Vector PENGUIN_SCUPTURE_ORIGIN_OFFSET_2 = (80, -16);
    public static readonly Box PENGUIN_SCULPTURE_HITBOX = ((0, 2), (-8, -16), (8, 16));
    public static readonly FixedSingle PENGUIN_SCULPTURE_INITIAL_DISTANCE_FROM_SNOW = 23;
    public const int PENGUIN_SCULPTURE_FRAMES_TO_GRAVITY = 56;
    public const int PENGUIN_BLOW_FRAMES = BreathStartup + 2 * BreathPhase;

    public static readonly Box PENGUIN_ICE_HITBOX = (Vector.NULL_VECTOR, (-5, -5), (5, 5));
    public static readonly FixedSingle PENGUIN_ICE_SPEED = 1024 / 256.0;
    public static readonly FixedSingle PENGUIN_ICE_SPEED2_X = 512 / 256.0;
    public static readonly FixedSingle PENGUIN_ICE_SPEED2_Y = 545 / 256.0;
    public static readonly FixedSingle PENGUIN_ICE_BUMP_SPEED2_Y = 395 / 256.0;

    public static readonly Box PENGUIN_ICE_FRAGMENT_HITBOX = (Vector.NULL_VECTOR, (-4, -4), (4, 4));
    public static readonly FixedSingle PENGUIN_ICE_FRAGMENT_SPEED = 2;

    public static readonly Box PENGUIN_LEVER_HITBOX = (Vector.NULL_VECTOR, (-13, -12), (13, 12));
    public const int PENGUIN_LEVER_MOVING_FRAMES = 16;

    public const int FROZEN_BLOCK_DURATION = 300;
    public static readonly Box PENGUIN_FROZEN_BLOCK_HITBOX = ((0, -1), (-6, -14), (6, 14));
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<XSharp.Engine.Entities.Effects.X1BossSmoke>();
        Engine.PrecacheSound("Chill Penguin Breath", @"X1\52 - MMX - Chill Penguin Breath.wav");
        Engine.PrecacheSound("Misc. dash, jump, move (3)", @"X1\91 - MMX - Misc. dash, jump, move (3).wav");
        Engine.PrecacheSound("Ice", @"X1\34 - MMX - Ice.wav");
        Engine.PrecacheSound("Ice Freeze", @"X1\35 - MMX - Ice Freeze.wav");
        Engine.PrecacheSound("Ice Break", @"X1\36 - MMX - Ice Break.wav");

        var palette = Engine.PrecachePalette("ChillPenguinPalette", PENGUIN_PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("ChillPenguin", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.Bosses.X1.Penguin.png");
        spriteSheet.CurrentPalette = palette;

        ConfigureBodyAnimations(spriteSheet);

        spriteSheet.CurrentPalette = null;

        var sequence = spriteSheet.AddFrameSquence("Ice");
        sequence.OriginOffset = -PENGUIN_ICE_HITBOX.Origin - PENGUIN_ICE_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_ICE_HITBOX;
        sequence.AddFrame(0, 2, 57, 232, 14, 14, 1, true);

        sequence = spriteSheet.AddFrameSquence("IceFragment");
        sequence.OriginOffset = -PENGUIN_ICE_FRAGMENT_HITBOX.Origin - PENGUIN_ICE_FRAGMENT_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_ICE_FRAGMENT_HITBOX;
        sequence.AddFrame(0, 0, 58, 216, 8, 8, 1, true);

        sequence = spriteSheet.AddFrameSquence("Sculpture");
        sequence.OriginOffset = -PENGUIN_SCULPTURE_HITBOX.Origin - PENGUIN_SCULPTURE_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_SCULPTURE_HITBOX;
        sequence.AddFrame(-2, -7, 82, 233, 13, 16, 19);
        sequence.AddFrame(2, -3, 104, 224, 19, 24, 19);
        sequence.AddFrame(4, -1, 183, 226, 23, 28, 19);
        sequence.AddFrame(5, 0, 133, 217, 28, 32, 1, true);

        sequence = spriteSheet.AddFrameSquence("Lever");
        sequence.OriginOffset = -PENGUIN_LEVER_HITBOX.Origin - PENGUIN_LEVER_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_LEVER_HITBOX;
        sequence.AddFrame(-8, -4, 169, 225, 10, 16, 1, true);

        sequence = spriteSheet.AddFrameSquence("Snow");
        sequence.OriginOffset = -PENGUIN_SNOW_HITBOX.Origin - PENGUIN_SNOW_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_SNOW_HITBOX;
        sequence.AddFrame(1, 1, 186, 172, 18, 18, 1, true);
        sequence.AddFrame(1, 1, 204, 172, 18, 18, 1);
        sequence.AddFrame(2, 2, 222, 172, 18, 18, 1);
        sequence.AddFrame(2, 2, 240, 172, 18, 18, 1);
        sequence.AddFrame(2, 2, 258, 172, 18, 18, 1);
        sequence.AddFrame(3, 3, 276, 172, 18, 18, 1);
        sequence.AddFrame(3, 2, 186, 190, 18, 18, 1);
        sequence.AddFrame(3, 2, 204, 190, 18, 18, 1);
        sequence.AddFrame(4, 3, 222, 190, 18, 18, 1);
        sequence.AddFrame(3, 3, 240, 190, 18, 18, 1);
        sequence.AddFrame(3, 3, 258, 190, 18, 18, 1);
        sequence.AddFrame(4, 4, 276, 190, 18, 18, 1);
        sequence.AddFrame(2, 3, 186, 208, 18, 18, 1);
        sequence.AddFrame(2, 3, 204, 208, 18, 18, 1);
        sequence.AddFrame(3, 4, 222, 208, 18, 18, 1);

        sequence = spriteSheet.AddFrameSquence("FrozenBlock");
        sequence.OriginOffset = -PENGUIN_FROZEN_BLOCK_HITBOX.Origin - PENGUIN_FROZEN_BLOCK_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_FROZEN_BLOCK_HITBOX;
        sequence.AddFrame(14, 3, 6, 216, 37, 38, 1, true);

        spriteSheet.ReleaseCurrentTexture();
    }
    internal static void ConfigureBodyAnimations(SpriteSheet spriteSheet)
    {
        // X1 assembly $67, scripts at $AF:CFE0. The legacy sheet has
        // only one damage crop for both $0B and $0C.
        var sequence = spriteSheet.AddFrameSquence("FallingIntroducing");
        sequence.OriginOffset = -PENGUIN_COLLISION_BOX.Origin - PENGUIN_COLLISION_BOX.Mins;
        sequence.Hitbox = PENGUIN_COLLISION_BOX;
        sequence.AddFrame(2, 15, 170, 20, 35, 44, 1, true);

        sequence = spriteSheet.AddFrameSquence("LandingIntroducing");
        sequence.OriginOffset = -PENGUIN_COLLISION_BOX.Origin - PENGUIN_COLLISION_BOX.Mins;
        sequence.Hitbox = PENGUIN_COLLISION_BOX;
        sequence.AddFrame(7, 1, 136, 172, 39, 35, 6);
        sequence.AddFrame(6, -2, 96, 175, 38, 32, 6);

        sequence = spriteSheet.AddFrameSquence("Introducing");
        sequence.OriginOffset = -PENGUIN_COLLISION_BOX.Origin - PENGUIN_COLLISION_BOX.Mins;
        sequence.Hitbox = PENGUIN_COLLISION_BOX;
        sequence.AddFrame(6, 2, 6, 77, 38, 36, 6);
        sequence.AddFrame(7, 0, 136, 172, 39, 35, 6);
        sequence.AddFrame(6, -2, 96, 175, 38, 32, 5);
        sequence.AddFrame(3, 3, 48, 76, 42, 37, 5);
        sequence.AddFrame(3, 3, 94, 76, 43, 37, 5);
        sequence.AddFrame(7, 2, 141, 77, 39, 36, 48, true);

        sequence = spriteSheet.AddFrameSquence("IntroducingEnd");
        sequence.OriginOffset = -PENGUIN_COLLISION_BOX.Origin - PENGUIN_COLLISION_BOX.Mins;
        sequence.Hitbox = PENGUIN_COLLISION_BOX;
        sequence.AddFrame(6, 2, 184, 77, 38, 36, 1, true);

        sequence = spriteSheet.AddFrameSquence("Idle");
        sequence.OriginOffset = -PENGUIN_HITBOX.Origin - PENGUIN_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_HITBOX;
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 15, true);
        sequence.AddFrame(10, 4, 184, 77, 38, 36, 15);
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 15);
        sequence.AddFrame(10, 4, 184, 77, 38, 36, 15);
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 7);
        sequence.AddFrame(11, 3, 136, 172, 39, 35, 7);
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 7);
        sequence.AddFrame(11, 3, 136, 172, 39, 35, 7);
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 7);
        sequence.AddFrame(11, 3, 136, 172, 39, 35, 7);
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 7);
        sequence.AddFrame(11, 3, 136, 172, 39, 35, 7);

        sequence = spriteSheet.AddFrameSquence("ShootingIce");
        sequence.OriginOffset = -PENGUIN_HITBOX.Origin - PENGUIN_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_HITBOX;
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 11, true);
        sequence.AddFrame(11, 3, 136, 172, 39, 35, 11);
        sequence.AddFrame(7, 5, 48, 76, 42, 37, 11);
        sequence.AddFrame(7, 5, 94, 76, 43, 37, 11);
        sequence.AddFrame(16, 3, 132, 129, 42, 35, 5);
        sequence.AddFrame(14, 3, 174, 129, 43, 35, 6);

        sequence = spriteSheet.AddFrameSquence("PreSliding");
        sequence.OriginOffset = -PENGUIN_HITBOX.Origin - PENGUIN_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_HITBOX;
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 11);
        sequence.AddFrame(11, 3, 136, 172, 39, 35, 11);
        sequence.AddFrame(7, 5, 48, 76, 42, 37, 11);
        sequence.AddFrame(7, 5, 94, 76, 43, 37, 11);
        sequence.AddFrame(8, 3, 90, 130, 37, 34, 6);

        sequence = spriteSheet.AddFrameSquence("Sliding");
        sequence.OriginOffset = -PENGUIN_SLIDE_HITBOX.Origin - PENGUIN_SLIDE_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_SLIDE_HITBOX;
        sequence.AddFrame(0, 9, 221, 133, 40, 31, 6);
        sequence.AddFrame(0, 9, 221, 133, 40, 31, 16, true);

        sequence = spriteSheet.AddFrameSquence("Blowing");
        sequence.OriginOffset = -PENGUIN_HITBOX.Origin - PENGUIN_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_HITBOX;
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 11);
        sequence.AddFrame(11, 3, 136, 172, 39, 35, 11);
        sequence.AddFrame(7, 5, 48, 76, 42, 37, 11);
        sequence.AddFrame(7, 5, 94, 76, 43, 37, 11);
        sequence.AddFrame(14, 3, 174, 129, 43, 35, 4, true);
        sequence.AddFrame(16, 3, 132, 129, 42, 35, 4);

        sequence = spriteSheet.AddFrameSquence("PreJumping");
        sequence.OriginOffset = -PENGUIN_HITBOX.Origin - PENGUIN_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_HITBOX;
        sequence.AddFrame(10, 4, 6, 77, 38, 36, 16);
        sequence.AddFrame(11, 3, 136, 172, 39, 35, 5);
        sequence.AddFrame(10, 0, 96, 175, 38, 32, 5);
        sequence.AddFrame(8, 6, 8, 127, 36, 38, 5);

        sequence = spriteSheet.AddFrameSquence("Jumping");
        sequence.OriginOffset = -PENGUIN_JUMP_HITBOX.Origin - PENGUIN_JUMP_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_JUMP_HITBOX;
        sequence.AddFrame(10, 4, 47, 127, 37, 38, 5);
        sequence.AddFrame(10, 4, 47, 127, 37, 38, 7, true);

        sequence = spriteSheet.AddFrameSquence("Falling");
        sequence.OriginOffset = -PENGUIN_HITBOX.Origin - PENGUIN_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_HITBOX;
        sequence.AddFrame(5, 14, 170, 20, 35, 44, 1, true);

        sequence = spriteSheet.AddFrameSquence("Landing");
        sequence.OriginOffset = -PENGUIN_HITBOX.Origin - PENGUIN_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_HITBOX;
        sequence.AddFrame(11, 3, 136, 172, 39, 35, 6);
        sequence.AddFrame(10, 0, 96, 175, 38, 32, 6);

        sequence = spriteSheet.AddFrameSquence("Hanging");
        sequence.OriginOffset = -PENGUIN_HITBOX.Origin - PENGUIN_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_HITBOX;
        sequence.AddFrame(5, 19, 12, 4, 36, 60, 8);
        sequence.AddFrame(5, 19, 54, 4, 34, 58, 8);
        sequence.AddFrame(5, 19, 95, 4, 32, 60, 8);
        sequence.AddFrame(6, 20, 131, 4, 32, 60, 32, true);

        sequence = spriteSheet.AddFrameSquence("TakingDamage");
        sequence.OriginOffset = -PENGUIN_TAKING_DAMAGE_HITBOX.Origin - PENGUIN_TAKING_DAMAGE_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_TAKING_DAMAGE_HITBOX;
        sequence.AddFrame(14, 4, 9, 169, 35, 41, 16);
        sequence.AddFrame(14, 4, 9, 169, 35, 41, 16, true);

        sequence = spriteSheet.AddFrameSquence("Dying");
        sequence.OriginOffset = -PENGUIN_TAKING_DAMAGE_HITBOX.Origin - PENGUIN_TAKING_DAMAGE_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_TAKING_DAMAGE_HITBOX;
        sequence.AddFrame(15, 3, 9, 169, 35, 41, 1, true);

        sequence = spriteSheet.AddFrameSquence("InFlames");
        sequence.OriginOffset = -PENGUIN_TAKING_DAMAGE_HITBOX.Origin - PENGUIN_TAKING_DAMAGE_HITBOX.Mins;
        sequence.Hitbox = PENGUIN_TAKING_DAMAGE_HITBOX;
        sequence.AddFrame(16, 7, 52, 165, 38, 47, 21);
    }

    #endregion

    private ChillPenguinState lastState;
    private bool hanging;
    private bool snowing;
    private int snowingFrameCounter;

    private EntityReference<PenguinLever> lever;
    private EntityReference<Mist> mist;
    private EntityReference<PenguinSculpture> sculpture1;
    private EntityReference<PenguinSculpture> sculpture2;
    private EntityReference<PenguinFrozenBlock> frozenBlock;

    private PenguinLever Lever => lever;

    private Mist Mist => mist;

    internal bool IceTouchesSculpture(PenguinIce ice) =>
        (Sculpture1 is { Alive: true, MarkedToRemove: false, Broke: false } && ice.IntersectsHitboxes(Sculpture1)) ||
        (Sculpture2 is { Alive: true, MarkedToRemove: false, Broke: false } && ice.IntersectsHitboxes(Sculpture2));

    private PenguinSculpture Sculpture1 => sculpture1;

    private PenguinSculpture Sculpture2 => sculpture2;

    private PenguinFrozenBlock FrozenBlock => frozenBlock;

    public ChillPenguinState State
    {
        get => GetState<ChillPenguinState>();
        set
        {
            if (DONT_ATTACK)
            {
                if (value is ChillPenguinState.IDLE or ChillPenguinState.INTRODUCING or ChillPenguinState.TAKING_DAMAGE or ChillPenguinState.DYING)
                    SetState(value);
            }
            else
            {
                SetState(value);
            }
        }
    }

    public ChillPenguin()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;
        SpriteSheetName = "ChillPenguin";
        PaletteName = "ChillPenguinPalette";

        ContactDamage = 6;

        SetAnimationNames(
            "FallingIntroducing", "LandingIntroducing", "Introducing", "IntroducingEnd", "Idle", "ShootingIce",
            "PreSliding", "Sliding", "Blowing", "PreJumping", "Jumping", "Falling", "Landing", "Hanging",
            "TakingDamage", "InFlames", "Dying"
            );

        SetupStateArray<ChillPenguinState>();
        RegisterState(ChillPenguinState.IDLE, OnStartIdle, OnIdle, null, "Idle");
        RegisterState(ChillPenguinState.INTRODUCING, "FallingIntroducing");
        RegisterState(ChillPenguinState.SHOOTING_ICE, OnShootingIce, "ShootingIce");
        RegisterState(ChillPenguinState.BLOWING, OnStartBlowing, OnBlowing, null, "Blowing");
        RegisterState(ChillPenguinState.SLIDING, OnStartSliding, null, OnEndSliding, "PreSliding");
        RegisterState(ChillPenguinState.JUMPING, OnStartJumping, OnJumping, null, "PreJumping");
        RegisterState(ChillPenguinState.HANGING, OnStartHanging, null, null, "Idle");
        RegisterState(ChillPenguinState.TAKING_DAMAGE, -1);
        RegisterState(ChillPenguinState.IN_FLAMES, OnInFlames, "InFlames");
        RegisterState(ChillPenguinState.DYING, OnStartDying, "Dying");

        lever = Engine.Entities.Create<PenguinLever>();
        mist = Engine.Entities.Create<Mist>();

        sculpture1 = Engine.Entities.Create<PenguinSculpture>(new
        {
            Shooter = this,
            Respawnable = true
        });

        sculpture2 = Engine.Entities.Create<PenguinSculpture>(new
        {
            Shooter = this,
            Respawnable = true
        });

        frozenBlock = Engine.Entities.Create<PenguinFrozenBlock>(new
        {
            Attacker = this,
            Respawnable = true
        });
    }

    // The stage event owns an enemy record before the door releases X.
    // Keep the queued entity dormant until $81:B546 reaches zero. A
    // reserved body can then initialize one dispatch ahead of first motion.
    private enum DoorEntry : byte { None, Waiting, Initialize, FirstMotion }

    [XSharp.Serialization.NamedSnapshotOnly]
    private DoorEntry doorEntry;

    internal bool CanReserveDoorSlot =>
        Engine.Boss == this && !Engine.BossBattle && Engine.UseOriginalObjectSlots &&
        Engine.UseX1TransferTiming && Engine.UpdatePlayerPhysicsBeforeActors &&
        Engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && Engine.CurrentLevel == 8 &&
        Engine.PlayerPhysics is StrictMegaManXPhysicsProfile && Engine.FreezingSprites &&
        Engine.Player is { CrossingBossDoor: true } && !Alive && !Spawning && !Dead &&
        !MarkedToRemove && CameraEventSlotAddress == 0;

    internal bool WaitingForDoor => doorEntry == DoorEntry.Waiting;

    internal void ReserveDoorSlot()
    {
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
        if (!slots.Pool.UsesNativeSlots || !slots.TryReserveUntilDeath(this, out var slot))
            return;
        CameraEventSlotAddress = slot.Address;
        Origin = slot.ApplyFractions(Origin);
        base.Spawn();
        InitializeHealth(slots.Pool.ReadRetainedByte(Index, 0x27) & 127);
        Visible = false;
        doorEntry = DoorEntry.Waiting;
    }

    // The music return has consumed the first of 60 decrements. The
    // scheduler checks before incrementing, so the 59th visit sees 58.
    internal override int IntroSpawnDelay => WaitingForDoor ? 58 : 59;

    public override void Spawn()
    {
        if (WaitingForDoor)
        {
            // Already queued by the camera. Release this same reservation.
            doorEntry = DoorEntry.Initialize;
            return;
        }
        base.Spawn();
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && doorEntry == DoorEntry.Initialize) && base.RestorePropertyOnSpawn(name);

    protected override void OnPostThink()
    {
        if (doorEntry == DoorEntry.Initialize)
        {
            doorEntry = DoorEntry.FirstMotion;
            return;
        }
        if (doorEntry == DoorEntry.FirstMotion)
        {
            doorEntry = DoorEntry.None;
            Visible = true;
        }
        base.OnPostThink();
    }

    protected override FixedSingle GetTerminalDownwardSpeed()
        => State switch
        {
            ChillPenguinState.INTRODUCING or ChillPenguinState.HANGING => 10,
            ChillPenguinState.JUMPING => 7, // $81:B9AA clamps native VY to $F900.
            _ => base.GetTerminalDownwardSpeed()
        };

    public override FixedSingle GetGravity()
    {
        return hanging || State == ChillPenguinState.DYING ? 0 : base.GetGravity();
    }

    protected override Box GetCollisionBox()
    {
        return PENGUIN_COLLISION_BOX;
    }

    protected override Box GetHitbox()
    {
        return State switch
        {
            ChillPenguinState.INTRODUCING => PENGUIN_COLLISION_BOX,
            ChillPenguinState.SLIDING when actionTicks >= 51 && Velocity.X != 0 => PENGUIN_SLIDE_HITBOX,
            ChillPenguinState.HANGING when actionTicks >= 32 && actionTicks < PENGUIN_LEVER_CONTACT => PENGUIN_JUMP_HITBOX,
            ChillPenguinState.JUMPING => CurrentAnimationName == "Jumping" ? PENGUIN_JUMP_HITBOX : PENGUIN_HITBOX,
            ChillPenguinState.TAKING_DAMAGE => PENGUIN_TAKING_DAMAGE_HITBOX,
            _ => PENGUIN_HITBOX,
        };
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        PaletteName = "ChillPenguinPalette";
        introLandingTicks = -1;
        battlePending = battleMusicStarted = false;
        hanging = false;
        snowing = false;
        snowingFrameCounter = 0;
        Direction = Direction.LEFT;
        MaxHealth = BOSS_HP;

        Mist.Spawn();

        lastState = ChillPenguinState.INTRODUCING;
        SetState(ChillPenguinState.INTRODUCING);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (doorEntry == DoorEntry.Initialize)
            Visible = false;
        // The boss also uses the enemy pool. Writing its integer spawn
        // coordinates preserves the fractions of the previous occupant.
        if (Engine.UseOriginalObjectSlots && Engine.UpdatePlayerPhysicsBeforeActors && CameraEventSlotAddress == 0 &&
            SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15).TryReserveUntilDeath(this, out var slot))
        {
            CameraEventSlotAddress = slot.Address;
            Origin = slot.ApplyFractions(Origin);
        }
    }

    protected override void OnDeath()
    {
        doorEntry = DoorEntry.None;
        Sculpture1.Kill();
        Sculpture2.Kill();
        Mist.Kill();
        // $87:F075 can retire the item before the defeat body clears.
        Lever?.Kill();

        base.OnDeath();
    }

    protected override void OnLanded()
    {
        base.OnLanded();

        switch (State)
        {
            case ChillPenguinState.INTRODUCING:
                if (introLandingTicks < 0)
                {
                    arenaFloor = Origin.Y;
                    introLandingTicks = 0;
                    SetCurrentAnimationByName("LandingIntroducing", 0);
                }
                return;

            case ChillPenguinState.HANGING:
                // The floor resolver replaces the integer word only.
                PlaceWithoutCollision((Origin.X, RequestedPhysicsOrigin.Y +
                    (Origin.Y.Floor() - RequestedPhysicsOrigin.Y.Floor())));
                leverLandingTicks = 0;
                SetCurrentAnimationByName("Landing", 0);
                return;

            case ChillPenguinState.TAKING_DAMAGE:
                State = ChillPenguinState.IDLE;
                break;

            default:
                SetCurrentAnimationByName("Landing", 0);
                break;
        }

        Velocity = Vector.NULL_VECTOR;
    }

    private void FlipSpeedAndDirection()
    {
        Velocity = -Velocity;
        Direction = Direction.Oposite();
    }

    protected override void OnBlockedLeft()
    {
        base.OnBlockedLeft();

        if (State == ChillPenguinState.SLIDING && Direction == Direction.LEFT)
            FlipSpeedAndDirection();
    }

    protected override void OnBlockedRight()
    {
        base.OnBlockedRight();

        if (State == ChillPenguinState.SLIDING && Direction == Direction.RIGHT)
            FlipSpeedAndDirection();
    }

    protected override void OnBlockedUp()
    {
        base.OnBlockedUp();

        // The entrance starts partly inside the ceiling, already moving down.
        if (State != ChillPenguinState.INTRODUCING || Velocity.Y < 0)
            Velocity = Vector.NULL_VECTOR;
    }

    private FixedSingle arenaFloor;
    private int actionTicks;
    private bool recoilLanded;

    private void ApplyKnockback()
    {
        FaceToPlayer();
        hanging = recoilLanded = false;
        if (Landed || State == ChillPenguinState.HANGING && actionTicks < 32)
            arenaFloor = Origin.Y;
        actionTicks = -1;
        State = ChillPenguinState.TAKING_DAMAGE;
    }

    // Actions update before damage in X1. The hit tick selects the reaction,
    // the next initializes it, then gravity precedes every airborne step.
    protected override void DoPhysics()
    {
        switch (State)
        {
            // The native controller keeps the last velocity in the slot.
            // Only movement phases integrate it into the position.
            case ChillPenguinState.INTRODUCING when introLandingTicks >= 0:
            case ChillPenguinState.IDLE:
            case ChillPenguinState.SHOOTING_ICE:
            case ChillPenguinState.BLOWING:
            case ChillPenguinState.DYING when UseX1DefeatSequence:
                return;
            case ChillPenguinState.TAKING_DAMAGE:
                StepRecoil(++actionTicks);
                return;
            case ChillPenguinState.HANGING:
                if (leverLandingTicks >= 0)
                {
                    // Two six-tick landing frames, then a 30-tick pause.
                    if (++leverLandingTicks == 12)
                        SetCurrentAnimationByName("Idle", 0);
                    if (leverLandingTicks == 42)
                        ChooseAttack(ChillPenguinState.HANGING);
                    if (OwnsWeaponCollisionPass)
                    {
                        CheckOriginalWeapons();
                        if (State == ChillPenguinState.TAKING_DAMAGE)
                            actionTicks = 0;
                    }
                    return;
                }
                if (StepLeverJump(++actionTicks)) return;
                break;
            case ChillPenguinState.SLIDING:
                StepSlide(++actionTicks);
                return;
        }
        base.DoPhysics();
        if (State == ChillPenguinState.HANGING && OwnsWeaponCollisionPass)
        {
            CheckOriginalWeapons();
            if (State == ChillPenguinState.TAKING_DAMAGE)
                actionTicks = 0;
        }
    }

    private void MoveInArena(bool bounce, bool horizontalOnly = false)
    {
        Vector next = Origin + (horizontalOnly ? Velocity.XVector : Velocity);
        int x = next.X.Floor();
        int left = Engine.Camera.Left.Floor() + 30;
        int right = Engine.Camera.Right.Floor() - 31;
        int clamped = System.Math.Clamp(x, left, right);
        PlaceWithoutCollision((next.X + (clamped - x), next.Y));
        if (bounce && clamped != x)
            FlipSpeedAndDirection();
    }

    private void StepRecoil(int tick)
    {
        if (tick == 0) return;
        if (tick == 1)
        {
            SetCurrentAnimationByName("TakingDamage", 0);
            Velocity = (Direction == Direction.LEFT ? PENGUIN_KNOCKBACK_SPEED_X : -PENGUIN_KNOCKBACK_SPEED_X,
                -PENGUIN_KNOCKBACK_SPEED_Y);
            return;
        }

        if (recoilLanded)
        {
            MoveInArena(false, horizontalOnly: true);
            if (tick >= 22)
                ChooseAttack(ChillPenguinState.TAKING_DAMAGE);
            return;
        }

        Velocity += (0, (FixedSingle) 0.25);
        MoveInArena(false);
        if (Velocity.Y > 0 && Origin.Y >= arenaFloor)
        {
            PlaceWithoutCollision((Origin.X, Origin.Y + (arenaFloor.Floor() - Origin.Y.Floor())));
            Velocity = (Velocity.X / 2, Velocity.Y);
            recoilLanded = true;
        }
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);

        if (State is ChillPenguinState.IDLE or ChillPenguinState.JUMPING or ChillPenguinState.HANGING or ChillPenguinState.SHOOTING_ICE ||
            State == ChillPenguinState.BLOWING && CurrentAnimationName == "Idle")
            ApplyKnockback();
    }

    private void OnStartIdle(EntityState state, EntityState lastState)
    {
        this.lastState = lastState != null ? (ChillPenguinState) lastState.ID : ChillPenguinState.IDLE;
    }

    private void OnIdle(EntityState state, long frameCounter)
    {
        // Select the opening volley at dispatch, before its first update.
        if (frameCounter == 0 && lastState == ChillPenguinState.INTRODUCING)
            State = ChillPenguinState.SHOOTING_ICE;
        else if (frameCounter == 14)
            ChooseAttack(lastState);
    }

    private void ChooseAttack(ChillPenguinState previous)
    {
        if (DONT_ATTACK)
        {
            State = ChillPenguinState.IDLE;
            return;
        }

        var next = SelectAttack(previous, Engine.RNG.NextValue());
        // Restart the animation and state clock for a consecutive draw.
        if (State == next)
            State = ChillPenguinState.IDLE;
        State = next;
    }

    // X1 $81:C019. The five rows at $86:C45B contain cumulative
    // ranges for ice, lever, slide, jump and breath. Hurt resets to row 0.
    internal static ChillPenguinState SelectAttack(ChillPenguinState previous, ushort seed)
    {
        var (ice, lever, slide, jump) = previous switch
        {
            ChillPenguinState.HANGING => (2, 3, 5, 12),
            ChillPenguinState.SLIDING => (4, 6, 7, 9),
            ChillPenguinState.JUMPING => (7, 11, 13, 14),
            ChillPenguinState.BLOWING => (4, 11, 13, 15),
            _ => (1, 3, 10, 12)
        };
        int roll = seed & 15;
        if (roll < ice) return ChillPenguinState.SHOOTING_ICE;
        if (roll < lever) return ChillPenguinState.HANGING;
        if (roll < slide) return ChillPenguinState.SLIDING;
        if (roll < jump) return ChillPenguinState.JUMPING;
        return ChillPenguinState.BLOWING;
    }

    internal static (bool Face, bool Fire, bool Idle, bool Select) IceVolley(long tick)
    {
        const int lastMarker = 3 * 55 + PENGUIN_SHOT_START_FRAME + 5;
        // $81:B761 faces X on the high marker. $81:B77C keeps doing
        // so every tick of recovery, including the next action draw.
        return (tick == 0 || tick >= lastMarker || tick % 55 >= PENGUIN_SHOT_START_FRAME + 5,
            tick < 4 * 55 && tick % 55 == PENGUIN_SHOT_START_FRAME,
            tick == lastMarker, tick == lastMarker + 120);
    }

    private void OnShootingIce(EntityState state, long frameCounter)
    {
        var step = IceVolley(frameCounter);
        if (step.Face)
            FaceToPlayer();
        if (step.Fire)
            ShootIce();
        if (step.Idle)
            SetCurrentAnimationByName("Idle", 0);
        if (step.Select)
            ChooseAttack(ChillPenguinState.SHOOTING_ICE);
    }

    private void OnStartBlowing(EntityState state, EntityState lastState)
    {
    }

    private void StartBlowingSound()
    {
        // The native 72 program is finite; its release is already in the extracted clip.
        // Keep the actor's sustained channel separate from short shared enemy effects.
        nativeBlowingSound = Engine.PlayNativeSound(SoundGame, 0x72, "Chill Penguin freezing breath", GetType().FullName, channelIndex: 5);
        if (!nativeBlowingSound)
            Engine.PlaySound(5, "Chill Penguin Breath", 2.3305, 0.03018);
    }

    private bool nativeBlowingSound;
    private void FinishBlowingSound()
    {
        if (!nativeBlowingSound)
            Engine.ClearSoundLoopPoint(5, "Chill Penguin Breath", true);
    }

    private void StopBlowingSound()
    {
        if (nativeBlowingSound)
            Engine.StopNativeSound(5, SoundGame, 0x72);
        else
            Engine.StopSound(5, "Chill Penguin Breath");
        nativeBlowingSound = false;
    }

    // $81:BA01..BA29 resets both action bytes when a sculpture survives.
    internal static bool RejectBreath(long tick, bool firstAlive, bool secondAlive)
        => tick == 0 && (firstAlive || secondAlive);

    private void OnBlowing(EntityState state, long frameCounter)
    {
        if (frameCounter == 0)
            FaceToPlayer();

        if (RejectBreath(frameCounter, Sculpture1.Alive, Sculpture2.Alive))
        {
            State = ChillPenguinState.SHOOTING_ICE;
            return;
        }

        // $81:BA65 tries the last puff before either sculpture. When
        // only three slots remain this also decides which queue each uses.
        if (frameCounter >= BreathStartup && frameCounter < PENGUIN_BLOW_FRAMES && (frameCounter - BreathStartup) % 8 == 4)
            ShootSnow();

        switch (frameCounter)
        {
            // X1 $81:BA4E..BABE. Two one-second phases share a
            // single snow emission clock. Recovery precedes the next draw.
            case BreathStartup:
                StartBlowingSound();
                break;

            case PENGUIN_BLOW_FRAMES_TO_SPAWN_SCULPTURES:
                if (!Sculpture1.Alive && !Sculpture1.Spawning)
                    EmitProjectile(Sculpture1, PENGUIN_SCUPTURE_ORIGIN_OFFSET_1);
                if (!Sculpture2.Alive && !Sculpture2.Spawning)
                    EmitProjectile(Sculpture2, PENGUIN_SCUPTURE_ORIGIN_OFFSET_2);
                break;

            case PENGUIN_BLOW_FRAMES:
                FinishBlowingSound();
                SetCurrentAnimationByName("Idle", 0);
                break;

            case PENGUIN_BLOW_FRAMES + BreathRecovery:
                ChooseAttack(ChillPenguinState.BLOWING);
                // Breath dispatches from the state callback, before DoPhysics.
                // Lever tick one belongs to the following actor update.
                if (State == ChillPenguinState.HANGING)
                    actionTicks = -1;
                break;
        }
    }

    // $81:BF18/52 share the hostile projectile bank with the $06 shot.
    // Allocation precedes the next projectile pass. Neither path resets
    // the fractions in +$04/+07 or the old submission list in +$12.
    private void EmitProjectile(Enemy shot, Vector offset)
    {
        if (shot == null) return;
        Vector center = Origin + (Direction == Direction.RIGHT ? offset.X : -offset.X, offset.Y);
        if (PenguinIce.UsesIceSlots)
        {
            var bank = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
            if (!bank.TryAdmitX1Actor(shot, center)) return;
            shot.Layer = 0;
        }
        else if (shot is PenguinSculpture)
            shot.Origin = center;
        shot.Spawn();
        if (shot.CameraEventSlotAddress != 0)
            shot.Direction = Direction;
    }

    private bool CanShoot => !PenguinIce.UsesIceSlots ||
        SnesObjectPoolController.TryGetEffectPool(Engine, 0x1428, 64, 8, out _);

    private void ShootIce()
    {
        if (CanShoot)
            EmitProjectile(Engine.Entities.Create<PenguinIce>(new { Shooter = this }), PENGUIN_SHOT_ORIGIN_OFFSET);
    }

    private void ShootSnow()
    {
        if (CanShoot)
            EmitProjectile(Engine.Entities.Create<PenguinSnow>(new { Shooter = this }), PENGUIN_SHOT_ORIGIN_OFFSET);
    }

    private void OnStartSliding(EntityState state, EntityState lastState)
    {
        actionTicks = 0;
        Invincible = true;
        HitResponse = HitResponse.REFLECT;
    }

    private void StepSlide(int tick)
    {
        if (tick == 1)
        {
            FaceToPlayer();
            SetCurrentAnimationByName("PreSliding", 0);
            Velocity = (Direction == Direction.LEFT ? -PENGUIN_SLIDE_INITIAL_SPEED : PENGUIN_SLIDE_INITIAL_SPEED, 0);
        }
        if (tick == 51)
        {
            if (!PlayNativeSound(0x49, "Chill Penguin slide"))
                Engine.PlaySound(4, "Misc. dash, jump, move (3)");
            SetCurrentAnimationByName("Sliding", 0);
        }
        if (tick < 52) return;
        if (Velocity.X == 0)
        {
            ChooseAttack(ChillPenguinState.SLIDING);
            return;
        }
        Velocity += (Velocity.X < 0 ? PENGUIN_SLIDE_DECELARATION : -PENGUIN_SLIDE_DECELARATION, 0);
        MoveInArena(true);
        if (Velocity.X == 0)
            SetCurrentAnimationByName("Idle", 0);
    }

    private void OnEndSliding(EntityState state)
    {
        Invincible = false;
        HitResponse = HitResponse.ACCEPT;
    }

    internal static FixedSingle JumpVelocityX(FixedSingle playerX, FixedSingle bossX)
        => (FixedSingle)(playerX.Floor() - bossX.Floor()) / PENGUIN_JUMP_FRAMES;

    private FixedSingle jumpSpeedX;
    private int jumpRecovery;

    private void OnStartJumping(EntityState state, EntityState lastState)
    {
        Velocity = Vector.NULL_VECTOR;
        jumpRecovery = -1;
    }

    private void OnJumping(EntityState state, long frameCounter)
    {
        // $81:B958 captures integer displacement before the windup.
        if (frameCounter == 0)
        {
            FaceToPlayer();
            jumpSpeedX = JumpVelocityX(Engine.Player.Origin.X, Origin.X);
        }
        if (jumpRecovery >= 0)
        {
            if (++jumpRecovery == 30)
                ChooseAttack(ChillPenguinState.JUMPING);
            return;
        }
        if (!Landed && Velocity.Y > 0 && CurrentAnimationName != "Falling")
            SetCurrentAnimationByName("Falling", 0);
    }

    private int leverLandingTicks = -1;

    private void OnStartHanging(EntityState state, EntityState laststate)
    {
        leverLandingTicks = -1;
        actionTicks = 0;
    }

    private bool StepLeverJump(int tick)
    {
        if (tick == 1)
        {
            FaceToScreenCenter();
            int target = Engine.Camera.Center.X.Floor() + (Direction == Direction.LEFT ? 10 : -10);
            Velocity = (((FixedSingle) target - Origin.X.Floor()) / PENGUIN_FRAMES_TO_HANG, -PENGUIN_HANGING_JUMP_SPEED_Y);
        }
        if (tick == PENGUIN_FRAMES_BEFORE_HANGING_JUMP)
            SetCurrentAnimationByName("PreJumping", 0);
        if (tick == 32)
            SetCurrentAnimationByName("Jumping", 0);
        if (tick >= 32 && tick < 32 + PENGUIN_FRAMES_TO_HANG)
        {
            Velocity += (0, (FixedSingle) 0.25);
            PlaceWithoutCollision(Origin + Velocity);
            if (tick == PENGUIN_LEVER_CONTACT)
            {
                Velocity = Vector.NULL_VECTOR;
                hanging = true;
                SetCurrentAnimationByName("Hanging", 0);
            }
        }
        if (tick == PENGUIN_LEVER_CONTACT + PENGUIN_FRAMES_BEFORE_SNOW_AFTER_HANGING)
        {
            snowing = true;
            snowingFrameCounter = 0;
            Lever.RequestPull(Direction);
            Mist.MistDirection = Direction;
            Mist.Play();
        }
        if (tick == PENGUIN_LEVER_CONTACT + PENGUIN_FRAMES_BEFORE_STOP_HANGING)
        {
            hanging = false;
            SetCurrentAnimationByName("Falling", 0);
        }
        // Release changes the substate without applying gravity until the next update.
        return tick <= PENGUIN_LEVER_CONTACT + PENGUIN_FRAMES_BEFORE_STOP_HANGING;
    }

    private void OnInFlames(EntityState state, long frameCounter)
    {
    }

    private void BreakSculptures()
    {
        if (Sculpture1.Alive)
            Sculpture1.Break();

        if (Sculpture2.Alive)
            Sculpture2.Break();
    }

    private void BreakFrozenBlock()
    {
        if (FrozenBlock.Alive)
            FrozenBlock.Break();
    }

    private void OnStartDying(EntityState state, EntityState lastState)
    {
        BreakSculptures();
        if (UseX1DefeatSequence)
        {
            // $81:BE11 tests the owner's HP before both $08 handlers.
            // The defeat freeze skips the regular small-object pass here.
            FrozenBlock.Kill();
            foreach (var actor in Engine.Entities)
                if (actor is PenguinIceExplosionEffect { NativeSlot: >= 0 } shard && shard.Owner == this)
                    shard.Kill();
        }
        else
            BreakFrozenBlock();
        if (!UseX1DefeatSequence || !Lever.Slotted)
            Lever.Hide();
        Mist.Stop();
        Engine.Player.ResetExternalVelocity();
    }

    private int introLandingTicks;
    private bool battlePending;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool battleMusicStarted;
    internal const byte BattleCue = 0x1E;

    // $81:B61C (Rev 1): $1E interrupts the final HP visit. The return
    // completes this visit. Only the next dispatch releases the player.
    protected override void OnHealthFilled()
    {
        SetCurrentAnimationByName("Idle", 0);
        battlePending = true;
        Engine.RequestX1PenguinBattleMusic(this);
    }

    internal bool CanTransferBattleCue =>
        Engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && Engine.CurrentLevel == 8 &&
        Engine.Boss == this && Engine.BossIntroducing && Alive && !MarkedToRemove &&
        State == ChillPenguinState.INTRODUCING && battlePending && !battleMusicStarted &&
        !HealthFilling && Health == BOSS_HP;

    bool IX1MusicTransferClient.CanResumeMusicTransfer(byte command) =>
        command == BattleCue && CanTransferBattleCue;

    void IX1MusicTransferClient.OnMusicTransferred(byte command)
    {
        OnPlayBossBattleOST();
        battleMusicStarted = true;
    }

    protected override void OnPlayBossBattleOST()
    {
        if (!battleMusicStarted)
            base.OnPlayBossBattleOST();
    }

    // The X1 actor pass runs after player projectiles complete movement.
    public override bool OwnsWeaponCollisionPass => Engine?.UpdatePlayerPhysicsBeforeActors == true;

    protected override void OnThink()
    {
        if (snowing)
        {
            var adictionalVelocity = (Mist.MistDirection == Direction.LEFT ? -PENGUIN_HANGING_SNOWING_SPEED_X : PENGUIN_HANGING_SNOWING_SPEED_X, 0);
            Engine.Player.AddExternalVelocity(adictionalVelocity);

            // Slotted projectiles consume the gust in the next projectile
            // pass, before this controller. Others move in PostThink.
            if ((Sculpture1.Slotted || snowingFrameCounter > 0) && Sculpture1.Alive && !Sculpture1.MarkedToRemove && !Sculpture1.Broke)
                Sculpture1.AddExternalVelocity(adictionalVelocity);

            if ((Sculpture2.Slotted || snowingFrameCounter > 0) && Sculpture2.Alive && !Sculpture2.MarkedToRemove && !Sculpture2.Broke)
                Sculpture2.AddExternalVelocity(adictionalVelocity);

            snowingFrameCounter++;
            if (snowingFrameCounter == PENGUIN_MIST_FRAMES)
            {
                Mist.Stop();
                snowing = false;
            }
        }

        if (battlePending)
        {
            battlePending = false;
            OnStartBattle();
        }
        base.OnThink();
        if (OwnsWeaponCollisionPass && !(State == ChillPenguinState.HANGING &&
            actionTicks >= PENGUIN_LEVER_CONTACT + PENGUIN_FRAMES_BEFORE_STOP_HANGING) &&
            State is not (ChillPenguinState.INTRODUCING or ChillPenguinState.DYING))
            CheckOriginalWeapons();

        // X1 actor $0E68: landing lasts 6+6 updates, then the introduction
        // lasts 6+6+5+5+5. Health starts on the following actor update.
        if (State == ChillPenguinState.INTRODUCING && introLandingTicks >= 0 && ++introLandingTicks == 39)
        {
            StartHealthFilling();
            Lever.SpawnForBoss(CameraEventSlotAddress, GetSceneBoundingBoxFromPos(Origin).MiddleTop + (0, 12));
        }
    }

    // $81:B61C has already selected idle in +$17. The last completed
    // shadow OAM still contains the gesture until this actor pass returns.
    // The outgoing animation is stopped, so its cursor remains available.
    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (!Engine.Editing && battlePending && Engine.AwaitingMusicReturn(this) &&
            animation == CurrentAnimation && Animations["Introducing"] is { } intro &&
            (uint)intro.CurrentFrame < (uint)intro.SequenceLength)
        {
            var row = intro.SpriteSheet.GetFrameSequence(intro.FrameSequenceName);
            animation.Render(target, row[intro.CurrentFrame], intro.DrawOrigin);
            return;
        }
        base.RenderAnimation(target, animation);
    }

    protected override void OnPostRender()
    {
        // State dispatch selects a script. Its first tick loads the initial
        // image without decrementing the image timer on that same tick.
        base.OnPostRender();
        if (State is ChillPenguinState.SHOOTING_ICE or ChillPenguinState.BLOWING &&
            CurrentState.FrameCounter <= 1)
            CurrentAnimation.CurrentFrame = 0;
        if (State == ChillPenguinState.INTRODUCING && introLandingTicks == 12)
            SetCurrentAnimationByName("Introducing", 0);
        if (State == ChillPenguinState.BLOWING && CurrentState.FrameCounter == PENGUIN_BLOW_FRAMES + 1)
            CurrentAnimation.CurrentFrame = 0;
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);

        switch (animation.Name)
        {
            case "PreJumping":
                switch (State)
                {
                    case ChillPenguinState.JUMPING:
                    {
                        Velocity = (jumpSpeedX, -PENGUIN_JUMP_SPEED_Y);
                        break;
                    }

                    case ChillPenguinState.HANGING:
                        return;
                }

                SetCurrentAnimationByName("Jumping", 0);
                break;

            case "Landing":
                if (State == ChillPenguinState.JUMPING)
                {
                    jumpRecovery = 0;
                    SetCurrentAnimationByName("Idle", 0);
                }
                else if (State != ChillPenguinState.HANGING)
                    State = ChillPenguinState.IDLE;
                break;
        }
    }

    protected override void OnStartBattle()
    {
        base.OnStartBattle();
        battleMusicStarted = false;

        State = ChillPenguinState.IDLE;
    }

    protected override bool IsX1Maverick => true;

    // $81:B6A2 (USA 1.0) enters phase $06 without clearing +$1A/$1C.
    // The defeat handler never integrates them, even on its hidden visits.
    protected override bool KeepVelocityOnDefeat => UseX1DefeatSequence;

    // $81:BB4D releases the record on the award visit, before X departs.
    protected override void RetireX1DefeatBody() => Kill();

    protected override void OnX1DefeatBody(bool holding, bool submit)
    {
        base.OnX1DefeatBody(holding, submit);
        // The item pass has already run on the killing visit. The
        // restricted pass next sees the owner's cleared health.
        if (!holding) return;
        Lever?.ObserveDefeat();

        // The ice shot and $81:BC7B see the dead owner on the next pass.
        // The hold skips each ordinary projectile's own frame callback,
        // including scheduled kills. Retire its slot from this pass.
        if (Engine.FreezingSpritesFrameCounter == 1)
            foreach (var actor in Engine.Entities)
                if (actor is PenguinIce ice && ice.Shooter == this ||
                    actor is PenguinSnow puff && puff.Shooter == this)
                    actor.Kill();
    }

    protected override void OnDying()
    {
        StopBlowingSound();
        hanging = false;
        snowing = false;
        State = ChillPenguinState.DYING;
    }

    public void FreezePlayer()
    {
        if (Alive && !Exploding && !Broke && !FrozenBlock.Alive && !FrozenBlock.Spawning
            && !Engine.Player.IsDamageImmune && !Engine.Player.TakingDamage && !Engine.Player.Blinking)
        {
            FrozenBlock.SpawnAttached();
        }
    }
}
