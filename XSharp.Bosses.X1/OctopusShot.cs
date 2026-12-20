using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X1.LaunchOctopusControl;

namespace XSharp.Bosses.X1;

public sealed class OctopusShot : Enemy
{
    private EntityReference<Octopus> owner;
    private NativeSpriteAnimation animation = new();
    private bool right, hitWeapon;
    internal Projectile Shot { get; private set; }
    internal Vortex Whirlpool { get; private set; }
    public override int ControllerPriority => -1;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;

    [Precache]
    internal static void Precache() { }

    internal static bool Launch(Octopus parent, Child child)
    {
        var pool = child.Kind == ChildKind.HomingMissile
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15)
            : SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<OctopusShot>(out var reference)) return false;
        var actor = reference.Target;
        if (!pool.TryReserveUntilDeath(actor, out var slot))
            throw new InvalidOperationException("Lost Octopus projectile slot.");
        actor.owner = Engine.Entities.GetReferenceTo(parent);
        actor.right = child.Kind == ChildKind.Torpedo && child.Right;
        if (child.Kind == ChildKind.Vortex)
        {
            var vortex = new Vortex(child.X, (ushort)Engine.Camera.LeftTop.Y.Floor());
            actor.Whirlpool = vortex;
            actor.Origin = slot.ApplyFractions((vortex.X, vortex.Y));
        }
        else
        {
            actor.Shot = new(child, slot.FractionX, slot.FractionY);
            actor.Origin = Octopus.Offset(actor.Shot.XSubpixels, actor.Shot.YSubpixels);
        }
        actor.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = OctopusAtlas.Sheet;
        SetAnimationNames("Body", "Vortex");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = Shot == null ? HitResponse.IGNORE : HitResponse.ACCEPT;
        ContactDamage = Shot == null ? 0 : 2;
        InitializeHealth(Shot?.Kind == ChildKind.Torpedo ? 127 : 1);
        PaletteName = Shot == null ? OctopusAtlas.Vortex :
            Shot.Kind == ChildKind.HomingMissile ? OctopusAtlas.Missile : OctopusAtlas.Sheet;
        animation.Set(Shot == null ? OctopusAtlas.VortexScripts : OctopusAtlas.Scripts,
            Shot?.Selector ?? 0, OctopusAtlas.Read);
        Present();
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Shot?.Kind switch
    {
        ChildKind.Torpedo => new(Vector.NULL_VECTOR, (-6, -3), (6, 3)),
        ChildKind.HomingMissile => new(Vector.NULL_VECTOR, (0, 0), (8, 8)),
        _ => Box.EMPTY_BOX
    };
    protected override Box GetCollisionBox() => GetHitbox();

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Shot == null || hitWeapon || attacker is not Weapon) return false;
        hitWeapon = true;
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnThink()
    {
        base.OnThink();
        var parent = owner?.Target;
        var player = Engine.Player;
        if (player == null) { Kill(); return; }
        bool live = parent is { Alive: true, MarkedToRemove: false, Exploding: false } && parent.Control.Health > 0;
        ushort px = (ushort)player.Origin.X.Floor();
        if (Whirlpool != null)
        {
            var selector = Whirlpool.Selector;
            animation.Advance(0xAF0000, OctopusAtlas.Read);
            var step = Whirlpool.Advance(px, (animation.Flags & 128) != 0, live, live && parent.Control.VortexActive);
            if (step.Pulse) parent?.PlayCue(0x31);
            if (step.Pull != 0 && !player.NoClip && !player.IsCaptured && !player.Dying)
                player.Origin += Octopus.Offset(step.Pull, 0);
            if (Whirlpool.Finished) { Kill(); return; }
            if (Whirlpool.Selector != selector)
                animation.Set(OctopusAtlas.VortexScripts, Whirlpool.Selector, OctopusAtlas.Read);
        }
        else
        {
            var selector = Shot.Selector;
            var status = Shot.Advance(px, (ushort)player.Origin.Y.Floor(), (Engine.FrameCounter & 1) != 0, live, Contact);
            if (status != Projectile.Outcome.Alive)
            {
                if (status == Projectile.Outcome.Exploded)
                {
                    Engine.PlayNativeSound(SoundGame, 0x23, "Launch Octopus", GetType().FullName, "Common");
                    Engine.SpawnX1ImpactExplosion(Origin);
                }
                Kill();
                return;
            }
            if (selector != Shot.Selector)
                animation.Set(OctopusAtlas.Scripts, Shot.Selector, OctopusAtlas.Read);
            else animation.Advance(0xAF0000, OctopusAtlas.Read);
        }
        Present();
    }

    private Projectile.Contact Contact(Projectile shot)
    {
        PlaceWithoutCollision(Octopus.Offset(shot.XSubpixels, shot.YSubpixels));
        Velocity = Octopus.Offset(shot.Horizontal, -shot.Upward);
        var player = Engine.Player;
        var target = player.MountedVehicle ?? player;
        if (shot.Kind == ChildKind.HomingMissile) CheckOriginalWeapons(true);
        bool hit = !hitWeapon && !player.NoClip && !player.IsCaptured && X2BusterControl.Intersects(Hitbox, target.Hitbox);
        if (hit) Hurt(target, ContactDamage);
        else if (shot.Kind == ChildKind.Torpedo) CheckOriginalWeapons(true);
        var view = Origin - Engine.Camera.LeftTop;
        return new(hit, hitWeapon, view.X >= -32 && view.X < Engine.Camera.BoundingBox.Width + 32 &&
            view.Y >= -16 && view.Y < Engine.Camera.BoundingBox.Height + 16);
    }

    private void Present()
    {
        Visible = true;
        SetCurrentAnimationByName(Shot == null ? "Vortex" : "Body", animation.Frame);
        Animating = false;
    }
}

public sealed class OctopusFragment : Sprite, IX1GravityPoolEffect
{
    private NativeSpriteAnimation animation = new();
    private int index;
    public int NativeSlot { get; private set; }
    public byte StoredGravity => 44;
    public override int ControllerPriority => 1;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static bool Emit(Octopus owner, int index)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<OctopusFragment>(out var handle)) return false;
        var effect = handle.Target;
        effect.NativeSlot = slot;
        effect.index = index;
        ReadOnlySpan<int> x = [22, -22, -17, 17];
        effect.Origin = owner.Origin.RoundToFloor() + (x[index], index < 2 ? -14 : 11);
        Engine.RetainX1SmallEffectPosition(effect, slot);
        effect.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = OctopusAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        bool mirrored = index is 0 or 3;
        Direction = mirrored ? Direction.RIGHT : Direction.LEFT;
        int dx = Engine.RNG.NextAccumulatorValue() & 511;
        Velocity = Octopus.Offset(mirrored ? dx : -dx, -(Engine.RNG.NextAccumulatorValue() & 511));
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        animation.Set(OctopusAtlas.Scripts, 17 + index / 2, OctopusAtlas.Read);
        Present();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        if (!new Box(Engine.Camera.LeftTop, (-32, -16), (288, 240)).Contains(Origin)) { Kill(); return; }
        Velocity += Octopus.Offset(0, StoredGravity);
        PlaceWithoutCollision(Origin + Velocity);
        animation.Advance(0xAF0000, OctopusAtlas.Read);
        Present();
    }

    private void Present()
    {
        Visible = ((Engine.FrameCounter ^ index) & 1) == 0;
        SetCurrentAnimationByName("Body", animation.Frame);
        Animating = false;
    }
}
