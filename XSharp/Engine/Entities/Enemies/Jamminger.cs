using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies;

public enum JammingerState
{
    CHASING = 0,
    LAUGHING = 1,
    SMOOTH_CHASING = 2,
    LEAVING = 3
}

public enum JammingerSubState
{
    IDLE = 0,
    LAUGHING1 = 1,
    LAUGHING2 = 2,
}

public class Jamminger : Enemy, IFSMEntity<JammingerState, JammingerSubState>
{
    public override byte? OriginalObjectPalette => Engine is { CurrentGame: XSharp.Engine.Content.OriginalGame.X1, CurrentLevel: 0 }
        ? PaletteName == "flashingPalette" ? (byte)0 : (byte)5
        : null;

    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent, // 0
        Color.FromBgra(0xFFA82040), // 1
        Color.FromBgra(0xFFE05070), // 2
        Color.FromBgra(0xFFF080A0), // 3
        Color.FromBgra(0xFFB85820), // 4
        Color.FromBgra(0xFFE8A040), // 5           
        Color.FromBgra(0xFFF8D888), // 6
        Color.FromBgra(0xFF603880), // 7
        Color.FromBgra(0xFF9060C8), // 8
        Color.FromBgra(0xFFD0A0F8), // 9
        Color.FromBgra(0xFF705870), // A
        Color.FromBgra(0xFFA090A0), // B
        Color.FromBgra(0xFFE0D0E0), // C
        Color.FromBgra(0xFF286890), // D
        Color.FromBgra(0xFF60C0E0), // E
        Color.FromBgra(0xFF302020)  // F
    ];

    public static readonly FixedSingle CHASING_DECELERATION_DISTANCE = 64;
    public static readonly FixedSingle CHASING_SPEED = 768 / 256.0;
    public static readonly FixedSingle SMOOTH_CHASING_SPEED = 256 / 256.0;
    public static readonly FixedSingle LAUGHING_ESCAPE_SPEED = 1024 / 256.0;
    public static readonly FixedSingle LEAVING_SPEED = 768 / 256.0;
    public static readonly FixedSingle CHASING_DECELERATION = 32 / 256.0;
    public static readonly FixedSingle CHASING_DECELERATION_STOP_SPEED = 1;
    public const int PRE_SMOOTH_CHASING_FRAMES = 30;
    public const int LAUGHING_ESCAPE_FRAMES = 12;
    public const int LAUGHING_PAUSE_FRAMES = 60;
    public const int HEALTH = 2;
    public static readonly FixedSingle CONTACT_DAMAGE = 1;
    public static readonly Box HITBOX = ((1, 4), (-11, -9), (11, 9));
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        var palette = Engine.PrecachePalette("jammingerPalette", PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("Jamminger", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.Jamminger.png");
        spriteSheet.CurrentPalette = palette;

        foreach (string name in new[] { "Idle", "Laughing1", "Laughing2" })
        {
            var sequence = spriteSheet.AddFrameSquence(name);
            sequence.Hitbox = HITBOX;
            foreach (var frame in X1JammingerArtData.Frames)
                sequence.AddFrame(frame.OriginX, frame.OriginY, frame.Left, frame.Top, frame.Width, frame.Height);
        }

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    private long initializedFrame;
    private bool pendingContact;
    internal bool PendingContact => pendingContact;
    public X1JammingerControl OriginalControl { get; private set; } = new();
    public JammingerState State { get => GetState<JammingerState>(); set => SetState(value); }
    public JammingerSubState SubState { get => GetSubState<JammingerSubState>(); set => SetSubState(value); }
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool UseX1StandardBusterDamage => true;
    protected override FixedSingle LegacyContactDamage => CONTACT_DAMAGE;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        // $83:DDB3 takes the unmirrored $58 attributes from $82:827D.
        // Pursuit changes the velocity without changing bit 6 of +$11.
        DefaultDirection = Direction.LEFT;
        PaletteName = "jammingerPalette"; SpriteSheetName = "Jamminger";
        SetAnimationNames("Idle", "Laughing1", "Laughing2");
        SetupStateArray<JammingerState>();
        foreach (JammingerState id in System.Enum.GetValues<JammingerState>())
        {
            var state = (SpriteState) RegisterState<JammingerState, JammingerSubState>(id, OnOriginalThink);
            state.RegisterSubState(JammingerSubState.IDLE, "Idle");
            state.RegisterSubState(JammingerSubState.LAUGHING1, "Laughing1");
            state.RegisterSubState(JammingerSubState.LAUGHING2, "Laughing2");
        }
    }
    internal void RestoreActiveBody(X1JammingerControl control, System.ReadOnlySpan<byte> record)
    {
        OriginalControl = control;
        Direction = (record[0x11] & 0x40) != 0 ? Direction.RIGHT : Direction.LEFT;
        Health = record[0x27] & 127;
        pendingContact = record[0x35] != 0;
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor(), false);
        Sync();
        LastOrigin = Origin;
    }

    private void OnOriginalThink(EntityState state, long frameCounter)
    {
        if (Engine.FrameCounter != initializedFrame)
        {
            OriginalControl.Advance(Engine.Player?.X1PursuitTarget ?? Origin, pendingContact);
            pendingContact = false;
        }
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor(), KillOnOffscreen);
        Sync();
        if (!OriginalControl.Alive) RetireForProximity();
        else if (OwnsWeaponCollisionPass) CheckOriginalWeapons();
    }
    private void Sync()
    {
        Origin = OriginalControl.Origin; Velocity = OriginalControl.Velocity;
        var state = OriginalControl.Phase switch
        {
            6 or 8 => JammingerState.SMOOTH_CHASING,
            10 => JammingerState.LAUGHING,
            12 => JammingerState.LEAVING,
            _ => JammingerState.CHASING
        };
        bool laughing = OriginalControl.Animation.Frame >= 5;
        SetState(state, laughing ? JammingerSubState.LAUGHING1 : JammingerSubState.IDLE);
        SetCurrentAnimationByName(laughing ? "Laughing1" : "Idle", OriginalControl.Animation.Frame);
        Animating = false; Visible = OriginalControl.Visible;
    }
    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => HITBOX;
    protected override void DoPhysics() { }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Health = HEALTH; ContactDamage = CONTACT_DAMAGE;
        pendingContact = false; Animating = false;
        SetState(JammingerState.CHASING, JammingerSubState.IDLE);
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        initializedFrame = Engine.FrameCounter;
        OriginalControl.Initialize(Origin);
        X1ObjectSlotResources.Initialize(this);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor(), false);
        Sync();
    }
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: XSharp.Engine.Content.OriginalGame.X1, NativeWeaponIndex: < 30 } attack)
            return XSharp.Engine.Players.X1EnemyDamageData.Standard[attack.NativeWeaponIndex];
        return base.GetWeaponDamage(attacker, damage);
    }
    // $83:DD8C calls $84:A37F after the explosion.
    protected override void DropItems() => Engine.DropOriginalX1Item(Origin, 1);

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player && damage > 0) pendingContact = true;
    }
}
