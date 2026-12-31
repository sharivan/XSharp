using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Acid = XSharp.Bosses.X3.ToxicSeahorseProjectileControl;
using Body = XSharp.Bosses.X3.ToxicSeahorseControl;

namespace XSharp.Bosses.X3;

/// <summary>One X3 $1318 projectile slot for a single acid orb, a droplet or either paired orb.</summary>
public sealed class ToxicSeahorseProjectile : Enemy, INativeProjectileContact
{
    private EntityReference<ToxicSeahorse> owner;
    private int? weaponColumn;
    private bool touched;
    private bool initializedOnSplit;

    // $00:DC59 scans upwards. Only droplets placed ahead of the cursor
    // receive their $39:A5B8 initialization during the parent's update.
    public override bool InitializeInCurrentUpdate => initializedOnSplit;

    public ToxicSeahorse? Owner => owner?.Target;
    public Acid Control { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => Body.ProjectileId;
    public byte? ShieldResponse => (byte)(Control?.Receiver ?? 2);
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<ToxicSeahorseEffect>();

    public static bool Launch(ToxicSeahorse body, Body.Shot? request) =>
        request is { } shot && Admit(body, new Acid(shot));

    private static bool Admit(ToxicSeahorse body, Acid control, ushort parentSlot = 0)
    {
        if (!X3BossProjectiles.TryCreate(control.Origin, out ToxicSeahorseProjectile actor)) return false;
        actor.owner = Engine.Entities.GetReferenceTo(body);
        actor.Control = control;
        actor.initializedOnSplit = parentSlot != 0 && actor.CameraEventSlotAddress > parentSlot;
        control.Origin = actor.Origin;
        actor.Spawn();
        return true;
    }

    // Forced removal only. Normal owner defeat runs $39:A61C followed by $39:A95F.
    public static void Interrupt(ToxicSeahorse body)
    {
        foreach (var actor in Engine.Entities.OfType<ToxicSeahorseProjectile>().ToArray())
            if (actor.Owner == body && !actor.MarkedToRemove)
                actor.Kill();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = ToxicSeahorseAtlas.Sheet;
        PaletteName = ToxicSeahorseAtlas.ShotPalette;
        SetAnimationNames("Shot");
        InitialAnimationName = "Shot";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        InitializeHealth(Control.Health);
        Visible = Animating = false;
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        SetCurrentAnimationByName("Shot", Control.Image);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false; // $39:A95F retires the slot separately.

    protected override Box GetHitbox()
    {
        int r = Control?.Radius ?? 9;
        return new Box(-r, -r, 2 * r, 2 * r);
    }

    protected override void OnThink()
    {
        base.OnThink();
        var body = Owner;
        if (body is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }

        // Initialization ($39:A590/A5B8/A5F0) returns before motion and collision.
        if (FrameCounter == 0 && !initializedOnSplit) return;
        var input = new Acid.Input(Engine.WorldCameraLeftTop, Engine.Player?.Origin.X.Floor() ?? 0,
            body.Exploding ? (byte)4 : body.Control.Mode, body.Control.CurrentMove,
            body.Control.Substep, X3BossProjectiles.FreeSlots(),
            Control.Paired ? (Engine.Player?.MountedVehicle ?? Engine.Player)?.Hitbox : null);
        var result = Control.Advance(input, Terrain, ScanWeapons, TouchPlayer, SpawnEffect, DamageReceived);
        if (Control.State == Acid.Phase.Retired)
        {
            Kill();
            return;
        }
        for (int i = 0; i < result.Count; i++)
            if (!Admit(body, new Acid(result.DropletAt(i)), CameraEventSlotAddress)) break;

        // The nonlethal $20 has already been requested by Weapon.NotifyHit.
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        CurrentAnimation.CurrentFrame = Control.Image;
        Visible = Control.Visible;
    }

    private Acid.Contact Terrain(Vector proposed, Vector velocity, int radius)
    {
        var hit = X3FlatTerrain.Probe(proposed, velocity, radius, radius, Control.SideInset, false, MaterialAt);
        return new(hit.Position, hit.Flags);
    }

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    private int DamageReceived() => Control.Health - Health.Floor();

    private int? ScanWeapons(Acid shot)
    {
        PlaceWithoutCollision(shot.Origin);
        Direction = shot.FacingRight ? Direction.RIGHT : Direction.LEFT;
        weaponColumn = null;
        HitResponse = HitResponse.ACCEPT;
        try { CheckFirstX3Weapon(); }
        finally { HitResponse = HitResponse.IGNORE; }
        return Health < shot.Health ? weaponColumn : null;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return 0;
        if (attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true } native)
            return Acid.DamageFor(native.NativeWeaponIndex);
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        // NotifyHit may change the attack column during the impact.
        weaponColumn = attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3,
            UsesOriginalWeaponDamage: true } native ? native.NativeWeaponIndex : -1;
        return base.OnTakeDamage(attacker, ref damage);
    }

    private bool TouchPlayer(Acid shot)
    {
        var player = Engine.Player;
        if (player is not { Alive: true, Dying: false, MarkedToRemove: false, NoClip: false, GodMode: false })
            return false;
        PlaceWithoutCollision(shot.Origin);
        var victim = player.MountedVehicle ?? player;
        if (!X3BusterControl.Intersects(Hitbox, victim.Hitbox)) return false;
        touched = false;
        Hurt(victim, shot.ContactDamage);
        return touched;
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        touched = damage > 0;
        base.OnHurt(victim, damage);
    }

    private static void SpawnEffect(Acid.Effect effect)
    {
        if (effect.Kind != Acid.EffectKind.Cleanup)
        {
            ToxicSeahorseEffect.TryStart(effect);
            return;
        }

        ToxicSeahorse.PlayCue(0x23);
        if (Engine.Entities.Count < Consts.MAX_ENTITIES)
            Engine.SpawnExplosion(effect.Origin, ExplosionEffectSound.NONE, OriginalGame.X3);
    }
}
