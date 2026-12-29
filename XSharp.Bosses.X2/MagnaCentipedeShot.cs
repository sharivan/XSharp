using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Owner-linked X2 projectile $14. Only the player pass runs at $04:CF2B.</summary>
public sealed class MagnaCentipedeShot : Enemy, INativeProjectileContact
{
    private EntityReference<MagnaCentipede> owner;
    public MagnaCentipede? Owner => owner?.Target;
    public MagnaCentipedeProjectile Projectile { get; private set; } = null!;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public void OnWeaponDisplacement(Vector delta)
    {
        Projectile?.Displace(delta.X.Floor(), delta.Y.Floor());
    }

    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x14;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => 2;

    [Precache]
    internal static void Precache() { } // Owner loads the shared atlas.

    internal static void Launch(MagnaCentipede boss)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8);
        var body = boss.Control;
        for (int role = 2; role >= 0; role--)
        {
            if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<MagnaCentipedeShot>(out var reference))
                break;
            var actor = reference.Target;
            if (!pool.TryReserveUntilDeath(actor, out _))
                throw new InvalidOperationException("Magna Centipede projectile slot disappeared during allocation.");
            actor.owner = Engine.Entities.GetReferenceTo(boss);
            actor.Projectile = MagnaCentipedeProjectile.Create(body.X, body.Y, role, body.FacingRight, body.Inverted);
            actor.Origin = MagnaCentipede.FromQ8(actor.Projectile.X256, actor.Projectile.Y256);
            actor.Spawn();
        }
    }

    internal static void Clear(MagnaCentipede boss)
    {
        foreach (var shot in Engine.Entities.OfType<MagnaCentipedeShot>().ToArray())
            if (shot.Owner == boss && !shot.MarkedToRemove)
                shot.Kill();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = MagnaCentipedeAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 3;
        Visible = Animating = false;
        InitializeHealth(2);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, new Vector(-4, -4), new Vector(4, 4));

    protected override void OnThink()
    {
        base.OnThink();
        var player = Engine.Player;
        if (Owner is not { Alive: true, MarkedToRemove: false } || player == null)
        {
            Kill();
            return;
        }

        var shot = Projectile;
        var camera = Engine.Camera.LeftTop;
        shot.Advance(player.Origin.X.Floor(), player.Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor());
        if (shot.Retired)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(MagnaCentipede.FromQ8(shot.X256, shot.Y256));
        Velocity = MagnaCentipede.FromQ8(shot.Horizontal, -shot.Upward);
        Direction = shot.Right ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = shot.Inverted;
        Visible = shot.Visible;
        SetCurrentAnimationByName("Body", MagnaCentipedeAnimation.Pose(0x3F, 0x17, shot.AnimationAge));
        Animating = false;
        if (shot.Contact && player.Alive && !player.Dying)
        {
            var victim = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, victim.Hitbox))
                Hurt(victim, ContactDamage);
        }
    }
}
