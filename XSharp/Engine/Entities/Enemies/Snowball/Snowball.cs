using System;
using XSharp.Gameplay.X1;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Snowball;

public enum SnowballState
{
    SMALL = 0,
    MEDIUM = 1,
    BIG = 2
}

public class Snowball : Enemy, IFSMEntity<SnowballState>
{
    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent,          // 0
        Color.FromBgra(0xFF7070A0), // 1
        Color.FromBgra(0xFF7888B8), // 2
        Color.FromBgra(0xFF88B0D8), // 3
        Color.FromBgra(0xFFC0C8F8), // 4
        Color.FromBgra(0xFFF8F8F8), // 5           
        Color.FromBgra(0xFF505050), // 6
        Color.FromBgra(0xFF707070), // 7
        Color.FromBgra(0xFF888888), // 8
        Color.FromBgra(0xFFA8A8A8), // 9
        Color.FromBgra(0xFFC8C8C8), // A
        Color.FromBgra(0xFFE8E8E8), // B
        Color.FromBgra(0xFFE06088), // C
        Color.FromBgra(0xFFB01018), // D
        Color.FromBgra(0xFF601020), // E
        Color.FromBgra(0xFF182018)  // F
    ];

    public const int HEALTH = 4; // X1 USA87:E064; unchanged when the ball grows.
    public static readonly FixedSingle CONTACT_DAMAGE = 1;

    public static readonly FixedSingle SPEED = 128 / 256.0;
    public static readonly FixedSingle TERMINAL_SPEED = 4;
    public static readonly FixedSingle ACCELERATION = 12 / 256.0;

    public const int FRAMES_TO_GROW = 28;

    public static readonly Box SMALL_HITBOX = ((0, 0), (-8, -8), (8, 8));
    public static readonly Box SMALL_COLLISION_BOX = ((0, 8), (-8, -8), (8, 8));
    public static readonly Box MEDIUM_HITBOX = ((0, 0), (-11, -11), (11, 11));
    public static readonly Box MEDIUM_COLLISION_BOX = ((0, 4), (-11, -11), (11, 11));
    public static readonly Box BIG_HITBOX = ((0, 0), (-14, -14), (14, 14));
    public static readonly Box BIG_COLLISION_BOX = ((0, 0), (-14, -14), (14, 14));
    public static readonly FixedSingle COLLISION_BOX_LEGS_HEIGHT = 8;

    public static readonly FixedSingle DEBRIS_FAST_SPEED = 3;
    public static readonly FixedSingle DEBRIS_SLOW_SPEED = 1.5;
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        var palette = Engine.PrecachePalette("snowballPalette", PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("Snowball", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.Snowball.png");
        spriteSheet.CurrentPalette = palette;

        string[] names = ["Small", "Medium", "Big", "BigDebris", "MediumDebris", "SmallDebris", "SmallestDebris", "Dust"];
        int[][] images = [[0, 1, 2], [3, 4, 5], [6, 7, 8], [9], [10], [11], [12], [13]];
        for (int i = 0; i < names.Length; i++)
        {
            var sequence = spriteSheet.AddFrameSquence(names[i]);
            sequence.Hitbox = i == 0 ? SMALL_HITBOX : i == 1 ? MEDIUM_HITBOX : BIG_HITBOX;
            foreach (int image in images[i])
            {
                var frame = X1SnowballArtData.Frames[image];
                sequence.AddFrame(frame.OriginX, frame.OriginY, frame.Left, frame.Top, frame.Width, frame.Height);
            }
        }

        spriteSheet.ReleaseCurrentTexture();
        Engine.PrecacheEntityAssets<SnowballDebrisEffect>();
        Engine.PrecacheEntityAssets<SnowballDustEffect>();
    }
    #endregion

    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal byte RetainedQueue { get; set; }

    public SnowballState State
    {
        get => GetState<SnowballState>();
        set
        {
            OriginalControl.SelectSize((byte)value);
            SetState(value);
            // USA87:E060/E0BB/E0D7 changes contact damage, not HP, with size.
            ContactDamage = value switch
            {
                SnowballState.MEDIUM => 2,
                SnowballState.BIG => 3,
                _ => CONTACT_DAMAGE
            };
        }
    }

    public Snowball()
    {
    }

    protected override FixedSingle LegacyHealthScale => 0.5;
    protected override FixedSingle LegacyContactDamage => State switch
    {
        SnowballState.MEDIUM => 2,
        SnowballState.BIG => 3,
        _ => CONTACT_DAMAGE
    };

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // The common initializer82827D selects row3; Snowball never overrides it.
        // Preserve disabled attacks and the damage contract of custom/other games.
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack)
            return X1EnemyDamageData.Standard[attack.NativeWeaponIndex];
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpawnOnlyOnDirection = Direction.RIGHT | Direction.BOTH_VERTICAL;

        PaletteName = "snowballPalette";
        SpriteSheetName = "Snowball";

        SetAnimationNames("Small", "Medium", "Big");

        SetupStateArray<SnowballState>();
        RegisterState(SnowballState.SMALL, OnRolling, "Small");
        RegisterState(SnowballState.MEDIUM, OnRolling, "Medium");
        RegisterState(SnowballState.BIG, OnRolling, "Big");
    }

    private long initializedFrame;
    public X1SnowballControl OriginalControl { get; } = new();
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool CanSpawnFromProximity()
    {
        var side = Engine.Player == null || X1SnowballControl.CanInitialize(ProximitySpawnOrigin.X.Floor(), Engine.Player.Origin.X.Floor())
            ? Direction.RIGHT : Direction.LEFT;
        return (SpawnOnlyOnDirection & side) != 0;
    }
    public override bool Landed => !NoClip && (OriginalControl.Snapshot.Contact & 4) != 0 && OriginalControl.Snapshot.Upward <= 0;
    public override bool BlockedLeft => (OriginalControl.Snapshot.Contact & 2) != 0;
    public override bool BlockedRight => (OriginalControl.Snapshot.Contact & 1) != 0;
    public override bool BlockedUp => (OriginalControl.Snapshot.Contact & 8) != 0;

    private void OnRolling(EntityState state, long frameCounter)
    {
        // Native initialization returns without motion, animation advance or draw.
        if (Engine.FrameCounter == initializedFrame) return;
        var result = OriginalControl.Advance(p => (byte)(Engine.World.ForegroundLayout.GetMapFrom(
            new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), CreateDust,
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor(), KillOnOffscreen);
        Origin = OriginalControl.Origin;
        Velocity = OriginalControl.Velocity;
        SetState((SnowballState)OriginalControl.Snapshot.Size);
        ContactDamage = OriginalControl.Snapshot.Size + 1;
        SetCurrentAnimationByName(State switch { SnowballState.SMALL => "Small", SnowballState.MEDIUM => "Medium", _ => "Big" }, OriginalControl.Snapshot.Image % 3);
        Animating = false;
        Visible = OriginalControl.Snapshot.Visible;
        if (result.HardLanding) PlayNativeSound(0x57, "Snowball hard landing");
        if (result.Explode) Break();
        else if (result.Retired && KillOnOffscreen) RetireForProximity();
    }
    protected override void DoPhysics() { } // The shared native terrain service already moved/resolved this update.
    public override FixedSingle GetGravity() => FixedSingle.FromSubpixels(OriginalControl.Snapshot.Gravity);

    private int? ReserveSmallSlot()
    {
        int? index = Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES);
        // Account for the pool controller before the fragment's three RNG draws.
        if (index.HasValue && Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1 &&
            !SnesObjectPoolController.TryGetEffectPool(Engine, 0x1928, 32, 31, out _))
            return null;
        return index;
    }

    private void CreateDust(Vector origin)
    {
        if (ReserveSmallSlot() is not { } slot) return;
        // $87:E1B4 and $87:E1BD copy only +$05 and +$08. Do not let
        // PostSpawn reapply the integer origin over the recycled fractions.
        SnowballDustEffect dust = Engine.Entities.Create<SnowballDustEffect>(new { NativeSlot = slot, Layer });
        dust.Origin = origin;
        Engine.RetainX1SmallEffectPosition(dust, slot);
        dust.Spawn();
    }

    protected override Box GetHitbox()
    {
        return State switch
        {
            SnowballState.SMALL => SMALL_HITBOX,
            SnowballState.MEDIUM => MEDIUM_HITBOX,
            SnowballState.BIG => BIG_HITBOX,
            _ => Box.EMPTY_BOX
        };
    }

    protected override Box GetCollisionBox()
    {
        return State switch
        {
            SnowballState.SMALL => SMALL_COLLISION_BOX,
            SnowballState.MEDIUM => MEDIUM_COLLISION_BOX,
            SnowballState.BIG => BIG_COLLISION_BOX,
            _ => Box.EMPTY_BOX
        };
    }

    protected override FixedSingle GetCollisionBoxLegsHeight()
    {
        return COLLISION_BOX_LEGS_HEIGHT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Health = HEALTH;
        ContactDamage = CONTACT_DAMAGE;

        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false;
        Visible = false;

        NothingDropOdd = 100; // 100%
        SmallHealthDropOdd = 0; // 0%
        BigHealthDropOdd = 0; // 0%
        SmallAmmoDropOdd = 0; // 0%
        BigAmmoDropOdd = 0; // 0%
        LifeUpDropOdd = 0; // 0%

        State = SnowballState.SMALL;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Respawn placement and any authored size are restored by Entity here.
        var size = State;
        OriginalControl.Initialize(Origin);
        State = size;
        initializedFrame = Engine.FrameCounter;
        Velocity = OriginalControl.Velocity;
        Animating = false;
        Visible = false;
    }

    protected override void OnExplode()
    {
        OriginalControl.EmitDebris(ReserveSmallSlot, Engine.RNG.NextAccumulatorValue, piece =>
        {
            var velocity = new Vector(FixedSingle.FromSubpixels(piece.Horizontal), FixedSingle.FromSubpixels(-piece.Upward));
            SnowballDebrisEffect debris = Engine.Entities.Create<SnowballDebrisEffect>(new
            {
                DebrisType = (SnowballDebrisType)(12 - piece.Image),
                NativeSlot = piece.Slot,
                Velocity = velocity,
                Layer
            });
            // $87:E202..E227 writes both speeds and only the two integer
            // coordinates. Keep the inherited fractions through PostSpawn.
            debris.Origin = Origin.RoundToFloor();
            Engine.RetainX1SmallEffectPosition(debris, piece.Slot);
            debris.Velocity = velocity;
            debris.Spawn();
        });
        // Source87:E232 queues this once after all successful/failed allocations.
        PlayNativeSound(0x57, "Snowball breakup");
    }
}
