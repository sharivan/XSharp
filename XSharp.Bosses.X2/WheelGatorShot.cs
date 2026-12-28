using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Projectile $1F and small effect $37 in Wheel Gator's arena.</summary>
public sealed class WheelGatorShot : Enemy, INativeProjectileContact
{
    private EntityReference<WheelGator> owner;
    public WheelGator? Owner => owner?.Target;
    public WheelGatorProjectile Projectile { get; private set; } = null!;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public OriginalGame ProjectileGame => OriginalGame.X2;
    // Contact sets +$30 in the shot pass. $08:99FD runs on the next visit.
    public bool DefersPlayerRecoil => true;
    public byte NativeProjectileId => 0x1F;
    public byte? ShieldResponse => 0;
    public bool ExcludeFromShieldScan => Projectile?.Damage != 2;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    private int projectileIndex;
    public override int ControllerPriority => Projectile?.Role == null ? 2 : -100 + projectileIndex;

    [Precache]
    internal static void Precache() { } // Shared owner atlas.

    internal static bool DrillBusy(WheelGator boss) =>
        Engine.Entities.OfType<WheelGatorShot>().Any(s => s.Owner == boss && (s.Alive || s.Spawning) && !s.MarkedToRemove && s.Projectile.HoldsDrill);

    internal static void Handle(WheelGator boss, WheelGatorControl.Result result)
    {
        if (result.Spawn is { } request && Allocate(boss, false, out _) is { } shot)
            shot.Launch(new(request, boss.Control.CaughtWeapon));
        if ((result.Signals & WheelGatorControl.Signal.Debris) != 0 && Allocate(boss, true, out int slot) is { } chip)
        {
            var body = boss.Control;
            chip.Launch(WheelGatorProjectile.Chip(body.X, body.Y, body.FacingRight, slot, Engine.RNG.NextAccumulatorValue));
        }
    }

    private static WheelGatorShot? Allocate(WheelGator boss, bool small, out int slot)
    {
        slot = 0;
        var pool = small ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40)
                         : SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<WheelGatorShot>(out var reference))
            return null;
        var actor = reference.Target;
        actor.owner = Engine.Entities.GetReferenceTo(boss);
        if (!pool.TryReserveUntilDeath(actor, out var reserved))
            throw new InvalidOperationException("Wheel Gator slot disappeared during allocation.");
        if (reserved.Address != 0)
            slot = (reserved.Address - pool.StartAddress) / pool.SlotSize;
        if (!small) actor.projectileIndex = slot;
        actor.Origin = reserved.ApplyFractions(Vector.NULL_VECTOR);
        return actor;
    }

    private void Launch(WheelGatorProjectile shot)
    {
        Projectile = shot;
        bool displayed = shot.Role != null && Engine.UseOriginalObjectSlots &&
            (SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8).Pool.ReadRetainedByte(Index, 0x0E) & 1) != 0;
        shot.RetainSlot(Origin, displayed);
        Origin = WheelGator.FromQ8(shot.X256, shot.Y256);
        Spawn();
    }

    internal static void Clear(WheelGator boss)
    {
        foreach (var actor in Engine.Entities.OfType<WheelGatorShot>().ToArray())
            if (actor.Owner == boss && !actor.MarkedToRemove)
                actor.Kill();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = WheelGatorAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Visible = Animating = false;
        InitializeHealth(2);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Projectile?.Hitbox ?? Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } boss || Engine.Player is not { } player)
        {
            Kill();
            return;
        }

        var camera = Engine.Camera.LeftTop;
        var shot = Projectile;
        // $08:D758 reads the preceding +$0E before the current $00:D859.
        bool wasVisible = shot.Visible;
        var surface = boss.Surface;
        shot.Advance(camera.X.Floor(), camera.Y.Floor(), player.Origin.X.Floor(), boss.Sample, WheelGator.MaterialAt,
            loading: surface?.TransferBusy == true);
        if (surface != null && shot.UploadedGraphics) surface.TransferBusy = true;
        PlaceWithoutCollision(WheelGator.FromQ8(shot.X256, shot.Y256));
        Velocity = WheelGator.FromQ8(shot.Horizontal, -shot.Upward);
        if (shot.Cue != 0) boss.PlayCue(shot.Cue);
        if (!shot.Active)
        {
            if (shot.Role is WheelGatorControl.ChildKind.SpitA or WheelGatorControl.ChildKind.SpitB)
            {
                // $00:DB67 clears the record before $00:D859 can write
                // +$0E again. The ordinary death callback is then a no-op.
                var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8).Pool;
                bool inside = shot.InDisplayWindow(camera.X.Floor(), camera.Y.Floor());
                pool.Release(Index, Origin, inside ? (byte)0x81 : (byte)0);
                Engine.SpawnExplosion(Origin.RoundToFloor(), ExplosionEffectSound.NONE, OriginalGame.X2);
            }
            Kill();
            return;
        }

        Direction = shot.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Visible = shot.Visible;
        if (Visible)
        {
            SetCurrentAnimationByName("Body", WheelGatorAnimation.Pose(shot.Group, shot.Script, shot.Age));
            Animating = false;
        }

        ContactDamage = wasVisible ? shot.ContactPower : 0;
        if (ContactDamage > 0 && player.Alive && !player.Dying)
        {
            var victim = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, victim.Hitbox))
                Hurt(victim, ContactDamage);
        }
    }
}
