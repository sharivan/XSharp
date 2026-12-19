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
using Body = XSharp.Bosses.X3.BlizzardBuffaloControl;
using IceShot = XSharp.Bosses.X3.BlizzardIceControl;

namespace XSharp.Bosses.X3;

/// <summary>X3 projectile $20. Each allocation owns one ice or beam simulation.</summary>
public sealed class BlizzardProjectile : Enemy, INativeProjectileContact
{
    private const int SlotCount = 8;
    private EntityReference<BlizzardBuffalo> owner;
    public IceShot? Ice { get; private set; }
    public BlizzardBeamControl? Beam { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x20;
    public override bool OwnsWeaponCollisionPass => true;
    // X3 $00:D9BB visits this pool before the body at $00:D9D5.
    public override int ControllerPriority => -1;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<BlizzardFragment>();
        Engine.PrecacheEntityAssets<BlizzardFreeze>();
    }

    public static bool HasFreeSlot()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return false;
        int remaining = SlotCount;
        foreach (var actor in Engine.Entities)
            if (actor is INativeProjectileContact { ProjectileGame: OriginalGame.X3 } &&
                (actor.Alive || actor.Spawning) && !actor.MarkedToRemove && --remaining == 0)
                return false;
        return true;
    }

    public static bool TryLaunch(BlizzardBuffalo body, Body.Projectile shot)
    {
        if (!shot.Allocated) return false;
        BlizzardProjectile projectile = HasFreeSlot() ? Engine.Entities.Create<BlizzardProjectile>() : null;
        if (projectile == null)
        {
            // The body counted this successful request before the host reserved a real actor.
            if (!shot.Beam) body.Control.RetireShard();
            return false;
        }

        projectile.owner = Engine.Entities.GetReferenceTo(body);
        projectile.Origin = shot.Origin;
        if (shot.Beam)
        {
            projectile.Beam = new();
            projectile.Beam.Initialize(shot.Origin, shot.Facing == Direction.RIGHT, Engine.CurrentStage == 12);
        }
        else
        {
            projectile.Ice = new();
            projectile.Ice.Initialize(shot);
        }
        projectile.Spawn();
        return true;
    }

    public static void Interrupt(BlizzardBuffalo body)
    {
        BlizzardFreeze.Interrupt(body);
        foreach (var shot in Engine.Entities.OfType<BlizzardProjectile>().ToArray())
            if (shot.owner?.Target == body && shot.Beam != null)
                shot.Kill();
    }

    internal static bool Fighting(BlizzardBuffalo? body) =>
        body is { Alive: true, MarkedToRemove: false, Exploding: false } &&
        body.Control.State is not (Body.Phase.Defeated or Body.Phase.Finished);

    internal static void PlayCue(int command)
    {
        if (command != 0)
            Engine.PlayNativeSound(OriginalGame.X3, (byte)command, "Blizzard Buffalo projectile",
                typeof(BlizzardProjectile).FullName, command == 0x72 ? "Overlay-5F" : "Common");
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        SpriteSheetName = PaletteName = BlizzardBuffaloAtlas.Sheet;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Shard", "Beam", "BeamStrip");
        InitialAnimationName = "Shard";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0; // Only the simulation's touch callback may deal damage.
        Health = Ice?.Health ?? 9;
        SetCurrentAnimationByName(Beam == null ? "Shard" : "Beam", 0);
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false; // Breaking and retirement are separate native updates.

    private static Box BoxAt(IceShot.Contact contact) => contact.Origin +
        new Box(-contact.HalfWidth, -contact.HalfHeight, 2 * contact.HalfWidth, 2 * contact.HalfHeight);

    protected override Box GetHitbox()
    {
        if (Ice == null) return Beam?.Hitbox ?? Box.EMPTY_BOX;
        // Contact already accounts for the wall side. Cancel Entity.Hitbox's second mirror.
        var box = BoxAt(Ice.Hitbox) - Ice.Origin;
        return Direction == DefaultDirection ? box : box.Mirror(Vector.NULL_VECTOR);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true } attack)
            return IceShot.DamageFor(attack.NativeWeaponIndex);
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnThink()
    {
        base.OnThink();
        var body = owner?.Target;
        var player = Engine.Player;
        var camera = Engine.Camera.LeftTop;
        bool interrupted = !Fighting(body) || player is not { Alive: true, Dying: false } || player.Health <= 0;
        if (Beam != null)
        {
            if (interrupted)
            {
                if (body != null) BlizzardFreeze.Interrupt(body);
                Kill();
                return;
            }
            bool probe = Beam.Visible;
            bool start = Beam.Mode == BlizzardBeamControl.State.Starting;
            Beam.Advance(camera.X.Floor(), camera.Y.Floor(), body.Control.HoldsBeam, false,
                player.Origin.X.Floor(), player.Origin.Y.Floor(), !body.FreezeRequested && BlizzardFreeze.Eligible(player, this));
            PlayCue(Beam.Sound);
            if (!Beam.Alive)
            {
                Kill();
                return;
            }
            if (Beam.RequestFreeze) BlizzardFreeze.TryStart(body, player);
            PlaceWithoutCollision(Beam.Origin);
            Direction = Beam.Right ? Direction.RIGHT : Direction.LEFT;
            // $08:9E86 reloads the emitter before scanning. The band and tip
            // can freeze X but do not extend the weapon receiver.
            if (!start)
            {
                InitializeHealth(32);
                if (probe)
                {
                    HitResponse = HitResponse.ACCEPT;
                    BlizzardBuffalo.OfferFirstShot(this);
                    HitResponse = HitResponse.IGNORE;
                }
            }
            CurrentAnimation.CurrentFrame = Beam.Frame;
            CurrentAnimation.Mirrored = Beam.Right;
            Visible = Beam.Visible || Beam.TipVisible || Beam.WindowActive;
            return;
        }

        var result = Ice.Advance(new(player?.Origin.X.Floor() ?? 0, camera, interrupted, body?.ShatteringIce == true),
            ResolveTerrain, OverlapsOwner, DamageFromWeapons, TouchPlayer);
        if (result.RetireShard) body?.Control.RetireShard();
        if (result.SpawnFragments) BlizzardFragment.Burst(Ice.Origin, Ice.Right);
        // Weapon.OnHit has already delivered the nonlethal DamageCue through Enemy.
        PlayCue(result.Cue);
        if (result.SpawnCleanupEffect && Engine.Entities.Count < Consts.MAX_ENTITIES)
            Engine.SpawnExplosion(Ice.Origin, ExplosionEffectSound.NONE, OriginalGame.X3);

        if (!Ice.Active)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Ice.Origin);
        Velocity = Ice.Velocity;
        Direction = Ice.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = Ice.Visible;
        HitResponse = Visible && Ice.State != IceShot.Phase.Breaking ? HitResponse.ACCEPT : HitResponse.IGNORE;
        var animation = CurrentAnimation;
        animation.CurrentFrame = Ice.Frame;
        animation.Flipped = Ice.Frame is 5 or 6;
        animation.Mirrored = Ice.Frame switch
        {
            15 or 16 => false,
            17 or 18 => !Ice.Right,
            _ => Ice.Right ^ (Ice.Frame is 6 or 7)
        };
        animation.Rotation = Ice.Frame is 15 or 16 ? NinetyRotation.ANGLE_270.ToRadians() : FixedSingle.ZERO;
    }

    private bool OverlapsOwner(IceShot.Contact contact) =>
        owner?.Target is { } body && X3BusterControl.Intersects(BoxAt(contact), body.Hitbox);

    private int DamageFromWeapons(IceShot.Contact _)
    {
        PlaceWithoutCollision(Ice.Origin);
        Direction = Ice.Right ? Direction.RIGHT : Direction.LEFT;
        // Physical attacks can have been accepted before this explicit shot scan.
        if (Health == Ice.Health)
            BlizzardBuffalo.OfferFirstShot(this);
        return Ice.Health - Health.Floor();
    }

    private void TouchPlayer(IceShot.Contact contact)
    {
        var player = Engine.Player;
        if (player is not { Alive: true, GodMode: false, NoClip: false }) return;
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(BoxAt(contact), victim.Hitbox))
            Hurt(victim, contact.Damage);
    }

    private IceShot.Terrain ResolveTerrain(Vector proposed) =>
        ResolveIceTerrain(proposed, Ice.Velocity, MaterialAt);

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    // $06:EE55 and $04:C0F7. Resolve the moving side first, then probe vertical
    // contacts at the corrected X. Only the integer words receive the correction.
    public static IceShot.Terrain ResolveIceTerrain(Vector proposed, Vector velocity,
        Func<int, int, CollisionData> materialAt)
    {
        int x = proposed.X.Floor(), y = proposed.Y.Floor();
        int dx = x - (proposed.X - velocity.X).Floor();
        int shiftX = 0, shiftY = 0;
        if (dx != 0)
        {
            int side = x + (dx < 0 ? -8 : 8);
            if (Solid(side, y) || Solid(side, y - 8) || Solid(side, y + 8))
            {
                shiftX = (dx < 0 ? 16 : -1) - (side & 15);
                x += shiftX;
            }
        }

        bool up = velocity.Y < 0;
        if (velocity.Y != 0)
        {
            int edge = y + (up ? -8 : 8);
            if (Vertical(x, edge) || Vertical(x - 8, edge) || Vertical(x + 8, edge))
                shiftY = (up ? 16 : -1) - (edge & 15);
        }

        return new(proposed + (shiftX, shiftY), Floor: shiftY < 0,
            RightWall: shiftX < 0, LeftWall: shiftX > 0);

        bool Solid(int px, int py) => ((int)materialAt(px, py) & 63) is >= 0x33 and <= 0x3D;
        bool Vertical(int px, int py)
        {
            int material = (int)materialAt(px, py) & 63;
            return up ? material is >= 0x33 and <= 0x3D
                : material is 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D;
        }
    }

    protected override void OnDeath()
    {
        // An external removal may preempt $08:9F5E. Ordinary and owner-death
        // retirements have already cleared Active in the controller.
        if (Ice?.Active == true && Fighting(owner?.Target))
            owner.Target.Control.RetireShard();
        if (Beam?.Alive == true && owner?.Target is { } body)
            BlizzardFreeze.Interrupt(body);
        base.OnDeath();
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Beam == null)
        {
            base.RenderAnimation(target, animation);
            return;
        }

        if (Beam.WindowActive) DrawSpan(target);
        if (Beam.Visible) animation.Render(target);
        if (!Beam.TipVisible) return;

        var offset = animation.Offset;
        bool mirrored = animation.Mirrored;
        try
        {
            animation.Offset = Beam.TipOrigin - Origin.RoundToFloor();
            animation.Mirrored = !Beam.Right;
            animation.Render(target);
        }
        finally
        {
            animation.Mirrored = mirrored;
            animation.Offset = offset;
        }
    }

    // The public Animation.Render path works from an optional content assembly.
    // Draw the strip separately so the collision origin stays at the emitter.
    private void DrawSpan(IRenderTarget target)
    {
        var strip = Animations["BeamStrip"];
        int left = System.Math.Min(Beam.LeadingX, Beam.TrailingX);
        int right = System.Math.Max(Beam.LeadingX, Beam.TrailingX);
        int width = right - left + 1;
        int frame = strip.CurrentFrame, repeat = strip.RepeatX;
        bool visible = strip.Visible;
        var offset = strip.Offset;
        try
        {
            strip.Visible = true;
            if (width < 54)
                Draw(1, left, width);
            else
            {
                Draw(0, left, 1);
                if (width > 54) Draw(1, left + 27, width - 54);
                Draw(2, right - 26, 1);
            }
        }
        finally
        {
            strip.CurrentFrame = frame;
            strip.RepeatX = repeat;
            strip.Offset = offset;
            strip.Visible = visible;
        }

        void Draw(int index, int worldX, int count)
        {
            strip.CurrentFrame = index;
            strip.RepeatX = count;
            strip.Offset = (worldX - Beam.TrailingX, 0);
            strip.Render(target);
        }
    }
}
