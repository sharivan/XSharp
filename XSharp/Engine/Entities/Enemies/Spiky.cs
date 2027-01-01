using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies;

public enum SpikyState
{
    WHEELING = 0,
    TURNING = 1,
    SKIDDING = 2
}

public class Spiky : Enemy, IFSMEntity<SpikyState>
{
    public override byte? OriginalObjectPalette => Engine is { CurrentGame: XSharp.Engine.Content.OriginalGame.X1, CurrentLevel: 0 }
        ? PaletteName == "flashingPalette" ? (byte)0 : (byte)4
        : null;

    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent, // 0
        Color.FromBgra(0xFF304080), // 1
        Color.FromBgra(0xFF2870D0), // 2
        Color.FromBgra(0xFF00C0F8), // 3
        Color.FromBgra(0xFFA0E0F8), // 4
        Color.FromBgra(0xFFF8F8F8), // 5           
        Color.FromBgra(0xFFF0E870), // 6
        Color.FromBgra(0xFFF07800), // 7
        Color.FromBgra(0xFF786000), // 8
        Color.FromBgra(0xFF902000), // 9
        Color.FromBgra(0xFFE01030), // A
        Color.FromBgra(0xFFF8A0E0), // B
        Color.FromBgra(0xFFA0A0A0), // C
        Color.FromBgra(0xFF606060), // D
        Color.FromBgra(0xFFB89000), // E
        Color.FromBgra(0xFF282828)  // F
    ];

    public static readonly FixedSingle SPEED = 384 / 256.0;
    public static readonly FixedSingle TURNING_SPEED_Y = 1344 / 256.0;
    public static readonly FixedSingle TURNING_GRAVITY = 192 / 256.0;
    public static readonly FixedSingle SKIDDING_DECELERATION = 5 / 256.0;
    public const int HEALTH = 2; // X1 USA82:9C75; the shell has its own two-HP budget.
    public static readonly FixedSingle CONTACT_DAMAGE = 2;
    public static readonly Box HITBOX = ((0, 0), (-12, -13), (12, 13));
    public static readonly Box SKIDDING_HITBOX = ((0, 9), (-13, -11), (13, 11));
    public static readonly Box COLLISION_BOX = ((0, 3), (-13, -16), (13, 16));
    public static readonly FixedSingle COLLISION_BOX_LEGS_HEIGHT = 13;
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        var palette = Engine.PrecachePalette("spikyPalette", PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("Spiky", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.Spiky.png");
        spriteSheet.CurrentPalette = palette;

        foreach (string name in new[] { "Wheeling", "Turning", "Skidding" })
        {
            var sequence = spriteSheet.AddFrameSquence(name);
            sequence.Hitbox = name == "Skidding" ? SKIDDING_HITBOX : HITBOX;
            foreach (var frame in X1SpikyArtData.Frames)
                sequence.AddFrame(frame.OriginX, frame.OriginY, frame.Left, frame.Top, frame.Width, frame.Height);
        }

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    private long initializedFrame;
    private bool deferFatalBreak, finishingDestruction;
    internal byte RetainedSide { get; set; }
    internal bool HitMarker { get; private set; }
    public X1SpikyControl OriginalControl { get; } = new();
    public SpikyState State
    {
        get => GetState<SpikyState>();
        set
        {
            if (value == SpikyState.SKIDDING && OriginalControl.Alive) OriginalControl.ShedShell();
            SetState(value);
        }
    }
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    protected override void OnCreate()
    {
        base.OnCreate(); SpawnFacedToPlayer = false; DefaultDirection = Direction.LEFT;
        PaletteName = "spikyPalette"; SpriteSheetName = "Spiky";
        SetAnimationNames("Wheeling", "Turning", "Skidding");
        SetupStateArray<SpikyState>();
        RegisterState(SpikyState.WHEELING, OnOriginalThink, "Wheeling");
        RegisterState(SpikyState.TURNING, OnOriginalThink, "Turning");
        RegisterState(SpikyState.SKIDDING, OnOriginalThink, "Skidding");
    }
    private byte ReadTerrain(XSharp.Enemies.X1.X1TerrainSample point) =>
        (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(point.X, point.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
    private void OnOriginalThink(EntityState state, long frameCounter)
    {
        // $84:9B51 tests the previous $0E before $82:80B4 publishes this visit.
        // PostSpawn also computes visibility, but a fresh slot has no prior submission.
        HitMarker = false;
        bool initialized = Engine.FrameCounter != initializedFrame;
        bool previouslyVisible = initialized && OriginalControl.Visible;
        if (initialized) OriginalControl.Advance(ReadTerrain);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor(), KillOnOffscreen);
        Sync();
        // A penetrating shot can hit the exposed wheel on the next update
        // without first leaving the shell's hitbox.
        if (OwnsWeaponCollisionPass && previouslyVisible && OriginalControl.Alive && !OriginalControl.Destruction)
            CheckOriginalWeapons();
        if (!OriginalControl.Alive)
        {
            if (OriginalControl.Destruction)
            {
                finishingDestruction = true; deferFatalBreak = false; Break();
            }
            else RetireForProximity();
        }
    }
    private void Sync()
    {
        Origin = OriginalControl.Origin; Velocity = OriginalControl.Velocity;
        Direction = OriginalControl.Right ? Direction.RIGHT : Direction.LEFT;
        var state = OriginalControl.Bare ? SpikyState.SKIDDING : OriginalControl.Subphase == 4 ? SpikyState.TURNING : SpikyState.WHEELING;
        SetState(state);
        SetCurrentAnimationByName(state switch { SpikyState.SKIDDING => "Skidding", SpikyState.TURNING => "Turning", _ => "Wheeling" }, OriginalControl.Animation.Frame);
        Animating = false; Visible = OriginalControl.Visible;
    }
    public override FixedSingle GetGravity() => FixedSingle.FromSubpixels(OriginalControl.Gravity);
    protected override void DoPhysics() { }
    protected override FixedSingle GetCollisionBoxLegsHeight() => COLLISION_BOX_LEGS_HEIGHT;
    protected override Box GetCollisionBox() => COLLISION_BOX;
    protected override Box GetHitbox() => State == SpikyState.SKIDDING ? SKIDDING_HITBOX : HITBOX;
    protected override void OnSpawn()
    {
        base.OnSpawn(); Health = HEALTH; ContactDamage = CONTACT_DAMAGE;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false; deferFatalBreak = finishingDestruction = HitMarker = false;
        NothingDropOdd = 9000; SmallHealthDropOdd = 300; BigHealthDropOdd = 100;
        SmallAmmoDropOdd = 400; BigAmmoDropOdd = 175; LifeUpDropOdd = 25;
        SetState(SpikyState.WHEELING);
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn(); bool bare = State == SpikyState.SKIDDING;
        OriginalControl.Initialize(Origin, Engine.Player?.Origin ?? Origin, ReadTerrain, Direction == Direction.RIGHT,
            RetainedSide);
        RetainedSide = 0;
        if (bare) OriginalControl.ShedShell();
        initializedFrame = Engine.FrameCounter;
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor(), false);
        Sync();
    }
    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        // $84:9EA2 sets HP bit 7 for a hit. $82:9BEF overwrites the
        // whole byte only when the spent shell releases the wheel.
        HitMarker = Health != 0 || State == SpikyState.SKIDDING;
        if (Health != 0) return;
        if (State != SpikyState.SKIDDING)
        {
            Health = 1; State = SpikyState.SKIDDING;
            if (OriginalControl.Alive) Sync();
        }
        else if (OriginalControl.Alive)
        {
            OriginalControl.BeginDestruction(); deferFatalBreak = true;
        }
    }
    protected override bool OnBreak() => (!deferFatalBreak || finishingDestruction) && base.OnBreak();
    protected override void DropItems()
    {
        // $82:9F2E checks slot+3E, then dispatches row 1 at $84:A384.
        if (!OriginalControl.SuppressDrop)
            Engine.DropOriginalX1Item(Origin, 1);
    }
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: XSharp.Engine.Content.OriginalGame.X1, NativeWeaponIndex: < 30 } attack)
            return XSharp.Engine.Players.X1EnemyDamageData.Standard[attack.NativeWeaponIndex];
        return base.GetWeaponDamage(attacker, damage);
    }
}
