using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X3.BlastHornetControl;
using VolleyShot = XSharp.Bosses.X3.HornetVolleyControl;

namespace XSharp.Bosses.X3;

/// <summary>One live $1318 projectile slot for X3 $21/00, $21/02 or $21/04.</summary>
public sealed class BlastHornetProjectile : Enemy, INativeProjectileContact
{
    private EntityReference<BlastHornet> owner;
    internal BlastHornet? Owner => owner?.Target;
    private bool launchRight;
    public Body.ShotKind Kind { get; private set; }
    public VolleyShot? Volley { get; private set; }
    public BlastHornetBeeControl? Bee { get; private set; }
    public BlastHornetTrackerControl? Tracker { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x21;
    public byte? ShieldResponse => Kind switch
    {
        Body.ShotKind.Tracker => 2,
        Body.ShotKind.Bee or Body.ShotKind.Volley => 3,
        _ => null
    };

    void IEnemyProjectile.OnShieldIntercepted()
    {
        // Interception removes the slot before its usual cleanup dispatch.
        // Keep $08:A506 forced removal separate from the swarm callbacks.
        if (MarkedToRemove || Owner is not { Alive: true, MarkedToRemove: false } body) return;
        if (Kind == Body.ShotKind.Bee)
            body.Projectiles.ReturnBee(body.Control.BeesRemaining);
        else if (Kind == Body.ShotKind.Tracker)
            body.Projectiles.ObserveTracker(expired: true, locked: Tracker?.Locked == true);
    }

    public override bool OwnsWeaponCollisionPass => true;
    public override bool IgnoresTriadThunderField => Kind == Body.ShotKind.Bee ||
        Kind == Body.ShotKind.Volley && Volley?.SkipColumn12 == true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { } // The body precaches the shared sheet and sound contexts.

    internal void Launch(BlastHornet body, Body.ShotBatch batch, int index)
    {
        owner = Engine.Entities.GetReferenceTo(body);
        launchRight = body.Control.FacingRight;
        Origin = batch.Origin;
        Kind = batch.Kind;
        switch (Kind)
        {
            case Body.ShotKind.Volley:
                Volley = new();
                Volley.Initialize(batch, index, launchRight);
                break;
            case Body.ShotKind.Tracker:
                Tracker = new();
                Tracker.Initialize(Origin, launchRight);
                break;
            case Body.ShotKind.Bee:
                // $08:A15C samples the parent's position on the first child dispatch.
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(batch));
        }
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = BlastHornetAtlas.Sheet;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Volley", "Tracker", "Bee");
        InitialAnimationName = "Volley";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0; // Each role gates its own player contact.
        InitializeHealth(6);
        SetCurrentAnimationByName(Kind.ToString(), 0);
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false; // The native retirement dispatch owns removal.

    protected override Box GetHitbox()
    {
        if (Volley is { } shot)
        {
            var box = shot.Hitbox;
            return new(-box.HalfWidth, -box.HalfHeight, 2 * box.HalfWidth, 2 * box.HalfHeight);
        }
        return Tracker?.Hitbox ?? new Box(-6, -6, 12, 12);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true } attack)
            return VolleyShot.DamageFor(attack.NativeWeaponIndex);
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnThink()
    {
        base.OnThink();
        var body = owner?.Target;
        var player = Engine.Player;
        if (body is not { Alive: true, MarkedToRemove: false, Exploding: false } ||
            body.Control.State is Body.Phase.Defeat or Body.Phase.Fall or Body.Phase.Explosions or
                Body.Phase.Exit or Body.Phase.Removed ||
            player is not { Alive: true, Dying: false } || player.Health <= 0)
        {
            Interrupt();
            return;
        }

        var camera = Engine.WorldCameraLeftTop;
        switch (Kind)
        {
            case Body.ShotKind.Volley:
                AdvanceVolley(player, camera);
                break;
            case Body.ShotKind.Tracker:
                AdvanceTracker(body, player, camera);
                break;
            case Body.ShotKind.Bee:
                AdvanceBee(body, player, camera);
                break;
        }
    }

    private void AdvanceVolley(Player player, Vector camera)
    {
        var result = Volley.Advance(new(player.Origin, player.Direction == Direction.RIGHT, camera),
            Probe, OverlapsPlayer, TouchPlayer, WeaponDamage);
        if (result.SpawnCleanupEffect) ExplodeAt(Volley.Origin);
        // $08:A214 can only decrement an already positive body counter. The
        // ordinary $20 nonlethal cue is delivered by the weapon contact itself.
        if (!Volley.Active)
        {
            Kill();
            return;
        }
        Present(Volley.Origin, Volley.Velocity, Volley.Right, Volley.Frame, Volley.Visible);
        HitResponse = Volley.Visible && Volley.State != VolleyShot.Phase.Retiring
            ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    private void AdvanceTracker(BlastHornet body, Player player, Vector camera)
    {
        var group = body.Projectiles;
        Tracker.Advance(camera, player.Origin, player.Hitbox,
            swarmActive: BlastHornetProjectiles.SwarmActive(body.Control.State),
            beesReturned: group.BeesReturned, updateDisplay: (Engine.FrameCounter & 1) != 0);
        // The timeout can precede removal by many updates. Locking and expiry
        // launch bees alike, but only the lock enables their eventual homing.
        group.ObserveTracker(Tracker.Expired, Tracker.Locked);
        if (Tracker.Sound != 0)
            Engine.PlayNativeSound(SoundGame, (byte)Tracker.Sound, "Blast Hornet tracker",
                GetType().FullName, BlastHornet.Overlay);
        if (!Tracker.Alive)
        {
            Kill();
            return;
        }
        Present(Tracker.Origin, Tracker.Velocity, Tracker.Right, Tracker.Frame, Tracker.Visible);
    }

    private void AdvanceBee(BlastHornet body, Player player, Vector camera)
    {
        var group = body.Projectiles;
        bool probe = Visible;
        if (Bee == null)
        {
            Bee = new(body.Control.Origin, launchRight);
            Present(Bee.Origin, Bee.Velocity, Bee.FacingRight, Bee.Frame, false);
            return;
        }

        Bee.Advance(body.Control.Origin, player.Origin, player.Hitbox,
            group.TrackerExpired, group.TrackerLocked, wasVisible: probe);
        if (Bee.Retired)
        {
            if (Bee.Returned) group.ReturnBee(body.Control.BeesRemaining);
            Kill();
            return;
        }

        PlaceWithoutCollision(Bee.Origin);
        Direction = Bee.FacingRight ? Direction.RIGHT : Direction.LEFT;
        if (probe)
        {
            // $08:A3AB reverses the volley's contact order. Any accepted HP
            // loss retires the bee, but a surviving hit still permits contact.
            int loss = OfferWeapon(Bee.Health);
            if (loss > 0)
            {
                Bee.Hit(loss);
                ExplodeAt(Bee.Origin);
            }
            if (Health > 0 && Bee.ContactDamage > 0)
                TouchPlayer(new(Bee.Origin, 6, 6, Bee.ContactDamage));
        }
        bool visible = X3ProjectileWindow.Contains(Bee.Origin, camera);
        Present(Bee.Origin, Bee.Velocity, Bee.FacingRight, Bee.Frame, visible);
        HitResponse = visible && !Bee.Retiring ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    private void Present(Vector origin, Vector velocity, bool right, int frame, bool visible)
    {
        PlaceWithoutCollision(origin);
        Velocity = velocity;
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        CurrentAnimation.CurrentFrame = frame;
        Visible = visible;
    }

    private int OfferWeapon(int expectedHealth)
    {
        // An earlier physical strike may have already committed its debit.
        if (Health == expectedHealth)
            CheckFirstX3Weapon();
        return System.Math.Max(0, expectedHealth - Health.Floor());
    }

    private int WeaponDamage(VolleyShot.Contact contact)
    {
        PlaceWithoutCollision(Volley.Origin);
        Direction = Volley.Right ? Direction.RIGHT : Direction.LEFT;
        return OfferWeapon(Volley.Health);
    }

    private static Box ContactBox(VolleyShot.Contact contact) => contact.Origin +
        new Box(-contact.HalfWidth, -contact.HalfHeight, contact.HalfWidth * 2, contact.HalfHeight * 2);

    private static bool OverlapsPlayer(VolleyShot.Contact contact) =>
        X3BusterControl.Intersects(ContactBox(contact), Engine.Player.Hitbox);

    private void TouchPlayer(VolleyShot.Contact contact)
    {
        var player = Engine.Player;
        if (player is not { Alive: true, Dying: false, GodMode: false, NoClip: false }) return;
        var victim = player.MountedVehicle ?? player;
        if (!X3BusterControl.Intersects(ContactBox(contact), victim.Hitbox)) return;
        // Knockback samples the attacker's current position during Hurt.
        PlaceWithoutCollision(Volley?.Origin ?? contact.Origin);
        Hurt(victim, contact.Damage);
    }

    private void ExplodeAt(Vector point)
    {
        Engine.PlayNativeSound(SoundGame, 0x23, "Blast Hornet projectile", GetType().FullName);
        if (Engine.Entities.Count < Consts.MAX_ENTITIES)
            Engine.SpawnExplosion(point, ExplosionEffectSound.NONE, OriginalGame.X3);
    }

    internal void Interrupt()
    {
        // $08:A506 drops armed objects without returning a bee to the body.
        if (Kind == Body.ShotKind.Bee && Bee is { Retiring: false, Retired: false } ||
            Kind == Body.ShotKind.Volley && Volley is { Active: true, State: not VolleyShot.Phase.Retiring })
            ExplodeAt(Origin);
        Kill();
    }

    private VolleyShot.Terrain Probe(Vector proposed) =>
        ResolveVolleyTerrain(proposed, Volley.Velocity, MaterialAt);

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    // $06:EE89 has six-pixel radii and an inset of four. $04:C0F7 resolves
    // the moving side first, then tests the head or foot at corrected X.
    public static VolleyShot.Terrain ResolveVolleyTerrain(Vector proposed, Vector velocity,
        Func<int, int, CollisionData> materialAt)
    {
        int x = proposed.X.Floor(), y = proposed.Y.Floor();
        int dx = x - (proposed.X - velocity.X).Floor();
        int shiftX = 0, shiftY = 0;
        if (dx != 0)
        {
            int side = x + (dx < 0 ? -6 : 6);
            if (Solid(side, y) || Solid(side, y - 2) || Solid(side, y + 2))
            {
                shiftX = (dx < 0 ? 16 : -1) - (side & 15);
                x += shiftX;
            }
        }

        bool up = velocity.Y < 0;
        if (velocity.Y != 0)
        {
            int edge = y + (up ? -6 : 6);
            if (Vertical(x, edge) || Vertical(x - 6, edge) || Vertical(x + 6, edge))
                shiftY = (up ? 16 : -1) - (edge & 15);
        }

        return new(proposed + (shiftX, shiftY), shiftX != 0 || shiftY != 0);

        bool Solid(int px, int py) => ((int)materialAt(px, py) & 63) is >= 0x33 and <= 0x3D;
        bool Vertical(int px, int py)
        {
            int material = (int)materialAt(px, py) & 63;
            return up ? material is >= 0x33 and <= 0x3D
                : material is 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D;
        }
    }
}
