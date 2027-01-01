using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Native projectile 20 with its own art, lifetime, slot and owner cleanup.</summary>
internal sealed class DiskBoyProjectile : Enemy, INativeProjectileContact
{
    public void OnWeaponDisplacement(Vector delta) => Motion?.Displace(delta);
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x20;
    internal EntityReference<DiskBoyControl> Owner { get; private set; } = null!;
    internal DiskBoyProjectileMotion Motion { get; private set; } = null!;
    private SnesObjectSlot slot;
    private long initializedFrame;
    public override OriginalGame SoundGame => OriginalGame.X2;
    protected override byte? OriginalObjectQueue => slot.Address == 0 ? base.OriginalObjectQueue : (byte)4;

    // $00:CED4 visits the eight hostile shots before $00:CEEE visits
    // enemies. Give them ranks immediately before the first enemy slot.
    protected override int? ObjectSubmissionIndex => slot.Address == 0
        ? base.ObjectSubmissionIndex : 0x0D18 - 8 + (slot.Address - 0x1318) / 64;

    public override int ControllerPriority => -100 + (slot.Address == 0 ? 0 : (slot.Address - 0x1318) / 64);
    [Precache]
    internal static void Precache()
    {
    }
    internal void Initialize(DiskBoyControl owner, SnesObjectSlot allocated)
    {
        Owner = Engine.Entities.GetReferenceTo(owner);
        slot = allocated;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = DiskBoy08.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 2;
        ContactDamage = 2;
        HitResponse = HitResponse.REFLECT;
        var body = Owner.Target.Motion;
        Motion = new(body.Origin, slot.Address != 0 ? Direction : body.Facing);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync(preserveReference: slot.Address != 0);
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter)
            return;
        if (X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        Motion.Advance(Engine.Player?.PixelOrigin ?? Origin);
        Sync();
        if (Motion.Finished)
            Kill();
    }
    private void Sync(bool preserveReference = false)
    {
        // $00:D1AA records the integer origin before dispatch. Publishing
        // the spawn pose twice must not overwrite that first reference.
        if (!preserveReference || Origin != Motion.Origin)
            Origin = Motion.Origin;
        Velocity = Motion.Velocity;
        Direction = Motion.Facing;
        Visible = Motion.RequestsDraw(X2EnemyFactories.EnsureDispatcher(Engine).CurrentLogicCounter);
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return new(-8, -4, 16, 8);
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        if (Owner?.Target?.Motion is { } owner)
            owner.DiskOutstanding = false;
        Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.ReleaseProjectileSlot(this);
        base.OnDeath();
    }
}
