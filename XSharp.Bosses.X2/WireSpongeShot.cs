using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.WireSpongeControl;
using Kind = XSharp.Bosses.X2.WireSpongeControl.Child;

namespace XSharp.Bosses.X2;

public sealed class WireSpongeShot : Enemy, INativeProjectileContact
{
    private EntityReference<WireSponge> owner;
    public WireSponge? Owner => owner?.Target;
    private EntityReference<WireSpongeShot>? parent;
    private int part;
    private int slotIndex;
    public WireSpongeProjectile? Projectile { get; private set; }
    public WireSpongeHook? Hook { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X2;
    public void OnWeaponDisplacement(Vector delta)
    {
        Projectile?.Displace(delta.X.Floor(), delta.Y.Floor());
        Hook?.Displace(delta.X.Floor(), delta.Y.Floor());
    }

    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x10;
    public bool ExcludeFromShieldScan => Hook?.Contact != true && Projectile?.CheckPlayerContact != true;
    public override bool OwnsWeaponCollisionPass => true;
    // $00:CEAB visits the guard hook ($1318), then the owner, then links ($1818).
    public override int ControllerPriority => parent is not null || Hook?.IsLink == true ? 2
        : Hook is { Role: Kind.GuardHook, IsSpark: false, IsDebris: false } ? -1 : 1;

    // The cable links and stem segments use the last OBJ list. The hook
    // changes queues independently of the owner's controller update order.
    protected override byte? OriginalObjectQueue => Hook switch
    {
        { IsDebris: true } or { IsSpark: true } => base.OriginalObjectQueue,
        { IsLink: true } => 8,
        { Role: Kind.CeilingHook or Kind.PullHook } => 6,
        { Role: Kind.EntryHook } entry => entry.State is WireSpongeHook.Stage.Hold or WireSpongeHook.Stage.Spinning
            ? (byte)2 : (byte)6,
        { Role: Kind.GuardHook } guard => guard.State is WireSpongeHook.Stage.Outbound or WireSpongeHook.Stage.Returning
            ? (byte)0 : (byte)2,
        _ => Projectile?.Role == Kind.Seed ? (byte)6 : parent is not null ? (byte)8 : base.OriginalObjectQueue
    };

    internal static SnesObjectPoolController Main => SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8);
    internal static SnesObjectPoolController Small => SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);

    [Precache]
    internal static void Precache() { } // Shared with the body.

    internal static byte Seeds(WireSponge owner)
    {
        byte count = 0;
        foreach (var entity in Engine.Entities)
            if (entity is WireSpongeShot { Projectile.CountsAsSeed: true, MarkedToRemove: false } seed &&
                seed.Owner == owner && (seed.Alive || seed.Spawning)) count++;
        return count;
    }

    private static WireSpongeShot? Allocate(WireSponge body, bool small)
    {
        var pool = small ? Small : Main;
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<WireSpongeShot>(out var reference)) return null;
        var actor = reference.Target;
        actor.owner = Engine.Entities.GetReferenceTo(body);
        actor.Origin = body.Origin;
        if (!pool.TryReserveUntilDeath(actor, out var slot))
            throw new InvalidOperationException("Wire Sponge slot disappeared during allocation.");
        if (slot.Address != 0) actor.slotIndex = (slot.Address - pool.StartAddress) / pool.SlotSize;
        return actor;
    }

    internal static void Launch(WireSponge body, Body.Spawn request)
    {
        bool link = request.Role is Kind.EntryLinks or Kind.GuardLinks or Kind.PullLinks or Kind.CeilingLinks;
        for (int i = 0; i < request.Count; i++)
        {
            var actor = Allocate(body, link || request.Role is Kind.Flash or Kind.Aura);
            if (actor == null) break;
            if (request.Role < Kind.Seed)
            {
                actor.Hook = new(request, body.Control.FacingRight, i);
                if (link)
                {
                    var main = Engine.Entities.OfType<WireSpongeShot>().FirstOrDefault(s => s.Owner == body &&
                        s.Hook is { IsDebris: false, IsSpark: false, Removed: false } hook &&
                        (int)hook.Role + 1 == (int)request.Role && !s.MarkedToRemove && (s.Spawning || s.Alive));
                    if (main != null) actor.parent = Engine.Entities.GetReferenceTo(main);
                }
            }
            else actor.Projectile = new(request, body.Control);
            actor.Origin = new Vector(request.X, (short)(request.Y ?? body.Control.Y));
            actor.Spawn();
        }
    }

    internal static void SplitPart(WireSponge body, int index)
    {
        if (Allocate(body, true) is not { } actor) return;
        actor.part = index;
        actor.Spawn();
    }

    private bool AllocateSegment()
    {
        if (Allocate(Owner!, true) is not { } actor) return false;
        actor.part = Projectile!.SegmentCount;
        actor.parent = Engine.Entities.GetReferenceTo(this);
        actor.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = WireSpongeAtlas.Sheet;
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
        InitializeHealth(Projectile?.CountsAsSeed == true ? 5 : 1);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Hook?.Hitbox ?? Projectile?.Hitbox ?? Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        var camera = Engine.Camera.LeftTop;
        int cx = camera.X.Floor(), cy = camera.Y.Floor();
        if (Hook != null)
            AdvanceHook(body, cx, cy);
        else if (Projectile != null)
            AdvanceProjectile(body, cx, cy);
        else if (parent is not null)
        {
            if (parent.Target is not { Alive: true, MarkedToRemove: false, Projectile: { } seed } || part >= seed.SegmentCount)
            {
                Kill();
                return;
            }
            var piece = seed.Segment(part);
            Present(new Vector(piece.X, piece.Y), piece.FacingRight, piece.Flipped,
                WireSpongeAnimation.Pose(piece.Animation, 0), WireSpongeAtlas.Sheet);
        }
        else if (body.Split is { } split)
        {
            int pose = part == 2 ? split.FragmentPose : split.DebrisPose(part);
            if (pose < 0) Visible = false;
            else Present(part == 2 ? new Vector(split.FragmentX, split.FragmentY) : new Vector(split.DebrisX, split.DebrisY),
                split.FacingRight, false, pose, WireSpongeAtlas.Sheet);
        }
        else Kill();
    }

    private void AdvanceHook(WireSponge body, int cx, int cy)
    {
        var hook = Hook!;
        var queue = OriginalObjectQueue;
        // $03:D5DF/D6AF/D86E check contact at the incoming position before the hook moves.
        var contactOrigin = WireSponge.FromQ8(hook.XRaw, hook.YRaw);
        hook.Advance(body.Control, cx, cy, static (x, y) => ((int)WireSponge.MaterialAt(x, y) & 63) >= 0x33, parent?.Target?.Hook);
        if (!hook.Removed && queue != OriginalObjectQueue) RefreshObjectOrder();
        if (hook.PlayLaunch) body.PlayCue(0x72);
        if (hook.TrySpark && (WireSponge.Draw() & 7) == 0 && Allocate(body, false) is { } spark)
        {
            spark.Hook = WireSpongeHook.Spark(hook, (WireSponge.Draw() & 1) == 0);
            spark.Spawn();
        }
        for (int i = 0; i < hook.ImpactCount && Allocate(body, true) is { } chip; i++)
        {
            chip.Hook = WireSpongeHook.Debris(hook, Engine.RNG.NextValue(), chip.slotIndex);
            chip.Spawn();
        }
        if (!hook.Removed)
        {
            Velocity = WireSponge.FromQ8(hook.VelocityX, -hook.VelocityY);
            Present(WireSponge.FromQ8(hook.XRaw, hook.YRaw), hook.FacingRight, hook.VerticalFlip,
                hook.Visible ? hook.Pose : -1, WireSpongeAtlas.Palette(body.Control.ContactDamage == 7));
            Scan(hook.Contact ? hook.ContactDamage : 0, hook.CanGuard, contactOrigin);
        }
        body.Receive(hook);
        if (hook.Removed) Kill();
    }

    private void AdvanceProjectile(WireSponge body, int cx, int cy)
    {
        var p = Projectile!;
        var player = Engine.Player.Origin;
        byte cue = p.Advance(new(player.X.Floor(), player.Y.Floor(), cx, cy, (byte)Engine.FrameCounter,
            body.Control, WireSponge.Draw, WireSponge.MaterialAt, AllocateSegment));
        if (cue != 0) body.PlayCue(cue);
        if (p.Active)
        {
            Velocity = WireSponge.FromQ8(p.VelocityX, -p.VelocityY);
            Present(WireSponge.FromQ8(p.XRaw, p.YRaw), p.FacingRight, p.Flipped,
                p.Visible ? WireSpongeAnimation.Pose(p.Animation, p.AnimationAge) : -1,
                p.Dark ? WireSpongeAtlas.Dark : WireSpongeAtlas.Palette(p.PaletteOffset == 4));
            Scan(p.ContactDamage, p.CheckWeapons, Origin);
        }
        if (!p.Active)
        {
            // $08:E0F0 queues the cue even when all small slots are occupied.
            if (p.BurstRequested)
            {
                body.PlayCue(0x23);
                Engine.SpawnSilentX2Explosion(new Vector(p.X, p.Y));
            }
            Kill();
        }
    }

    private void Present(Vector origin, bool right, bool flip, int pose, string palette)
    {
        PlaceWithoutCollision(origin);
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = flip;
        Visible = pose >= 0;
        if (!Visible) return;
        PaletteName = palette;
        SetCurrentAnimationByName("Body", pose);
        Animating = false;
    }

    private void Scan(int damage, bool accept, Vector contactOrigin)
    {
        HitResponse = accept ? HitResponse.ACCEPT : HitResponse.IGNORE;
        ContactDamage = damage;
        if (Engine.Player is not { Alive: true, Dying: false } player) return;
        var victim = player.MountedVehicle ?? player;
        if (damage != 0 && X2BusterControl.Intersects(Hitbox + (contactOrigin - Origin), victim.Hitbox)) Hurt(victim, ContactDamage);
        if (accept) CheckOriginalWeapons();
    }

    private byte Response(Sprite attacker) => Hook != null
        ? WireSpongeHook.GuardResponse(WireSponge.Column(attacker))
        : WireSpongeProjectile.Response(WireSponge.Column(attacker));

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots) return false;
        if (Response(attacker) is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = SoundGame;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) => Response(attacker);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        if (Hook != null) Hook.Interrupt();
        else Projectile?.AcceptHit(Health.Floor());
    }
}
