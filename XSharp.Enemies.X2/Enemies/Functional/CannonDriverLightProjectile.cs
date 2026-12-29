using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Native projectile02: quarter-heading pursuit, no weapon receiver, deferred impact/removal.</summary>
internal sealed class CannonDriverLightProjectile : Enemy, INativeProjectileContact
{
    public void OnWeaponDisplacement(Vector delta) => Motion?.Displace(delta);
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 2;
    internal CannonDriverLightMotion Motion { get; private set; } = null!;
    private ICannonDriverProjectileOwner? owner;
    private SnesObjectSlot slot;
    private Direction facing;
    private sbyte terrainOffsetX, terrainOffsetY;
    private long initializedFrame;
    private bool previouslyDrawn;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override int ControllerPriority => -100 + (slot.Address == 0 ? 0 : (slot.Address - 0x1318) / 64);
    [Precache]
    internal static void Precache()
    {
    }
    internal void Initialize(CannonDriverLaunch launch, Direction direction, SnesObjectSlot allocated,
        ICannonDriverProjectileOwner? source, short horizontal, short upward, sbyte offsetX, sbyte offsetY)
    {
        slot = allocated;
        owner = source;
        facing = direction;
        terrainOffsetX = offsetX;
        terrainOffsetY = offsetY;
        Motion = new(slot.ApplyFractions(launch.Origin.RoundToFloor()), horizontal, upward);
        Origin = Motion.Origin;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = CannonDriver.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 255;
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        previouslyDrawn = false;
        Sync();
        Visible = false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
        Visible = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter)
            return;
        Motion.Advance(() => Engine.Player?.PixelOrigin ?? Motion.Origin,
            () => X2ActorCulling.IsOutsideCamera(Motion.Origin.X.Floor(), Motion.Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()),
            p => (byte) (Engine.World.ForegroundLayout.GetMapFrom(p.RoundToFloor() + (terrainOffsetX, terrainOffsetY) + Consts.WORLD_OFFSET)?.CollisionData ?? 0),
            CheckPlayer, p => X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(p));
        if (Motion.Finished)
        {
            Kill();
            return;
        }
        Sync();
        Visible = Motion.RequestsDraw && X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        if (Motion.RequestsDraw)
            previouslyDrawn = Visible;
    }
    private bool CheckPlayer()
    {
        Sync();
        if (!previouslyDrawn || Engine.Player is not { Alive: true, MarkedToRemove: false, Invincible: false, NoClip: false } player ||
            !Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            return false;
        var health = player.Health;
        Hurt(player, ContactDamage);
        return player.Health < health;
    }
    private void Sync()
    {
        Origin = Motion.Origin;
        Velocity = Motion.Velocity;
        Direction = facing;
        ContactDamage = Motion.Routine == 2 ? 2 : 0;
        SetCurrentAnimationByName("Original", 17);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        // $06:DE00 is independent of the projectile's visual assembly.
        var art = CannonDriver.Data.Art.OriginalAnimation;
        int x = unchecked((sbyte) art.Read(0x06DE00, true)), y = unchecked((sbyte) art.Read(0x06DE01, true));
        int w = art.Read(0x06DE02, true), h = art.Read(0x06DE03, true);
        return new(-x * Direction.GetHorizontalSignal() - w, y - h, w * 2, h * 2);
    }
    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        var dispatcher = Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault();
        if (dispatcher != null)
        {
            if (slot.Address != 0 && Motion != null)
                dispatcher.StoreCannonDriverLightRetained(this, Motion);
            dispatcher.ReleaseProjectileSlot(this);
        }
        owner?.ReleaseProjectile(2);
        owner = null;
        base.OnDeath();
    }
}
