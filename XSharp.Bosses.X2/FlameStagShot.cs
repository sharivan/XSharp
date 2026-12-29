using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using Body = XSharp.Bosses.X2.FlameStagControl;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public sealed class FlameStagShot : Enemy, INativeProjectileContact
{
    private EntityReference<FlameStag> owner;
    public FlameStag? Owner => owner?.Target;
    public FlameStagProjectile Control { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X2;
    public void OnWeaponDisplacement(Vector delta)
    {
        Control?.Displace(delta.X.Floor(), delta.Y.Floor());
    }

    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x1A;
    public bool ExcludeFromShieldScan => Control?.InAttackPool != true;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => 1;

    [Precache]
    internal static void Precache() { } // Both assemblies are shared with the body.

    internal static (bool Full, bool Trail) Occupancy(FlameStag body)
    {
        int attacks = 0;
        bool trail = false;
        foreach (var actor in Engine.Entities)
        {
            if (actor.MarkedToRemove || !actor.Alive && !actor.Spawning) continue;
            if (actor is FlameStagShot shot)
            {
                if (shot.Control.InAttackPool) attacks++;
                if (shot.Owner == body && shot.Control.CountsAsTrail) trail = true;
            }
            else if (actor is INativeProjectileContact { ProjectileGame: OriginalGame.X2 }) attacks++;
        }
        return (attacks >= 8, trail);
    }

    internal static void Launch(FlameStag body, Body.Request request, bool decorative = false)
    {
        if (!Engine.Entities.TryCreate<FlameStagShot>(out var reference)) return;
        var shot = reference.Target;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.Control = new(request, decorative);
        shot.Origin = new(request.X, request.Y);
        shot.Spawn();
        if (request.Kind == Body.Child.Trail && !decorative) Launch(body, request, true);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = FlameStagAtlas.Sheet;
        SetAnimationNames("Body", "Effect");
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
        InitializeHealth(1);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Control?.Hitbox ?? default;
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } body ||
            body.Control.Mode >= Body.Behavior.Defeat)
        {
            Kill();
            return;
        }

        var camera = Engine.Camera.LeftTop;
        Control.Advance(body.Control, camera.X.Floor(), camera.Y.Floor(), (int)Engine.FrameCounter,
            static probe => FlameStagTerrain.ResolveProjectile(probe, FlameStag.MaterialAt));
        if (Control.Removed)
        {
            Kill();
            return;
        }

        PlaceWithoutCollision(FlameStag.FromQ8(Control.X256, Control.Y256));
        Velocity = FlameStag.FromQ8(Control.Horizontal, -Control.Upward);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = Control.VerticalFlip;
        Visible = Control.Visible;
        if (Visible)
        {
            PaletteName = FlameStagAtlas.Palette(Control.Powered);
            SetCurrentAnimationByName(Control.UseEffectSheet ? "Effect" : "Body", Control.Pose);
            Animating = false;
        }
        ContactDamage = Control.Contact ? Control.ContactDamage : 0;
        if (!Control.Contact || Engine.Player is not { Alive: true, Dying: false, IsCaptured: false } player) return;
        var victim = player.MountedVehicle ?? player;
        if (X2BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, ContactDamage);
    }
}
