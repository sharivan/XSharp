using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$08:D4A2. The opening shot calls the overlap helper directly.
/// Later shots call $04:CB31 with the previous owner's health byte.</summary>
internal sealed class X3MacBattleShot : Enemy, INativeProjectileContact
{
    private NativeSpriteAnimation animation = new();
    private byte queue, retainedHealth;
    private Vector velocity;
    private long issued;
    private bool initialized;
    internal byte Kind { get; private set; }
    internal bool Retiring { get; private set; }
    internal int Pose => animation.Frame;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x1C;
    public byte? ShieldResponse => 3;
    public bool DefersPlayerRecoil => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override byte? OriginalObjectPalette => 5;
    protected override byte? OriginalObjectQueue => queue;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override FixedSingle GetGravity() => 0;

    [Precache]
    internal static void Precache() { }

    internal static X3MacBattleShot? Fire(X3MacBattleControl.Shot shot)
    {
        if (!X3ProjectileSlots.TryCreate(shot.Origin, out X3MacBattleShot projectile)) return null;
        projectile.Kind = shot.Kind;
        projectile.velocity = shot.Velocity;
        projectile.issued = Engine.FrameCounter;
        projectile.Spawn();
        return projectile;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        Direction = DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Mac.ProjectileSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = CanGoOutOfMapBounds = true;
        Visible = Animating = initialized = Retiring = false;
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        InitializeHealth(1);
        Velocity = velocity;
        animation = new();
        var pool = CameraEventSlotAddress == 0 ? null : SnesObjectPoolController.X3EnemyProjectiles(Engine)?.Pool;
        queue = pool?.ReadRetainedByte(Index, 0x12) ?? 0;
        retainedHealth = pool?.ReadRetainedByte(Index, 0x27) ?? 0;
        Layer = 0;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => new(-8, -8, 16, 16);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (Retiring)
        {
            Kill();
            return;
        }
        if (issued == Engine.FrameCounter) return;
        if (!initialized)
        {
            initialized = true;
            animation.Set(X3MacEntranceControl.Scripts, Kind + 9, Mac.Read);
        }
        else
        {
            PlaceWithoutCollision(Origin + Velocity);
            if (Kind == 0 && Engine.Player is { Alive: true, Dying: false, PlayingX3Zero: true } pilot &&
                X3BusterControl.Intersects(Hitbox, pilot.Hitbox))
            {
                pilot.ApplyX3IntroDirectStrike(this);
                animation.Set(X3MacEntranceControl.Scripts, 8, Mac.Read);
                Retiring = true;
            }
            else
            {
                if (!Visible)
                {
                    Retiring = true;
                    return;
                }
                if (Kind == 1 && retainedHealth != 0) X3EnemyContact.CheckPlayer(this, Hitbox);
                animation.Advance(0x3F0000, Mac.Read);
            }
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (Visible && SpriteSheet?.GetFrameSequence("Original") != null)
            SetCurrentAnimationByName("Original", Pose);
        Animating = false;
    }
}
