using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>$5A/02 has an independent palette and receiver. Its seven
/// optional links consume small slots, starting at the weapon end.</summary>
public sealed class ViolenWeapon : Enemy
{
    private EntityReference<Violen>? owner;
    private EntityReference<ViolenEffect>[] links = new EntityReference<ViolenEffect>[7];

    public Violen? Owner => owner?.Target;
    public ushort NativeSlot { get; private set; }
    protected override byte? OriginalObjectQueue => 4;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;

    [Precache]
    internal static void Precache() { }

    internal bool Attach(Violen boss)
    {
        if (!X2FortressSlots.ReserveActor(Engine, this, out var slot)) return false;
        NativeSlot = slot.Address;
        owner = Engine.Entities.GetReferenceTo(boss);
        for (int i = links.Length - 1; i >= 0; i--)
        {
            var part = ViolenEffect.Allocate(boss, i, boss.PixelOrigin);
            if (part == null) break;
            links[i] = Engine.Entities.GetReferenceTo(part);
        }
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = ViolenRoom.Flail;
        SetAnimationNames(ViolenRoom.Sequence);
        InitialAnimationName = ViolenRoom.Sequence;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        Visible = Animating = false;
        InitializeHealth(4);
        ContactDamage = 0;
    }

    protected override Box GetHitbox() => new(-15, -15, 30, 30);
    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;

    internal void Publish(Violen boss, Player player)
    {
        var ball = boss.Control.Flail;
        PlaceWithoutCollision(new Vector(FixedSingle.FromSubpixels(ball.X256), FixedSingle.FromSubpixels(ball.Y256)));
        Direction = ball.FacingRight ? Direction.RIGHT : Direction.LEFT;
        SetCurrentAnimationByName(ViolenRoom.Sequence, ball.Pose);
        Animating = false;
        Visible = true;
        for (int i = 0; i < links.Length; i++)
            links[i]?.Target?.PositionAt(ViolenRoom.Link(boss.PixelOrigin, PixelOrigin, i));

        HitResponse = ball.Striking ? HitResponse.REFLECT : HitResponse.IGNORE;
        ContactDamage = ball.Striking ? 6 : 0;
        if (!ball.Striking) return;
        CheckOriginalWeapons();
        if (IntersectsHitboxes(player)) Hurt(player, ContactDamage);
    }

    internal void Retire()
    {
        foreach (var reference in links)
            if (reference?.Target is { MarkedToRemove: false } link)
                link.Kill();
        Array.Clear(links);
        if (!MarkedToRemove) Kill();
    }
}

public sealed class ViolenEffect : Sprite
{
    private EntityReference<Violen>? owner;
    private int index;
    private int age;
    public ushort NativeSlot { get; private set; }
    public bool IsLink => index >= 0;
    protected override byte? OriginalObjectQueue => IsLink ? (byte)6 : base.OriginalObjectQueue;
    public Violen? Owner => owner?.Target;

    [Precache]
    internal static void Precache() { }

    internal static ViolenEffect? Allocate(Violen boss, int index, Vector origin)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<ViolenEffect>(out var reference)) return null;
        var part = reference.Target;
        if (!pool.TryReserveUntilDeath(part, out var slot))
            throw new InvalidOperationException("The checked Violen effect slot became unavailable.");
        part.NativeSlot = slot.Address;
        part.owner = Engine.Entities.GetReferenceTo(boss);
        part.index = index;
        part.Origin = slot.ApplyFractions(origin);
        part.Spawn();
        return part;
    }

    // Family $37/$9D consumes two draws per admitted piece. Failures must
    // not change the next attack. Keep the small pass separate from the throw.
    internal static void Impact(Violen boss)
    {
        var ball = boss.Control.Flail;
        var origin = new Vector(ball.DebrisX, ball.DebrisY);
        for (int i = 0; i < 5; i++)
        {
            var part = Allocate(boss, -1, origin);
            if (part == null) break;
            part.Velocity = X2FortressSlots.FragmentKick(Engine.RNG.NextValue(), Engine.RNG.NextValue());
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = ViolenRoom.Flail;
        SetAnimationNames(ViolenRoom.Sequence);
        InitialAnimationName = ViolenRoom.Sequence;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        age = 0;
        SetCurrentAnimationByName(ViolenRoom.Sequence, IsLink ? 25 : 26);
        Visible = IsLink;
        Animating = false;
    }

    protected override void DoPhysics() { }

    internal void PositionAt(Vector point)
    {
        if (!MarkedToRemove) PlaceWithoutCollision(point);
    }

    protected override void OnThink()
    {
        if (Owner is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        if (IsLink) return;
        var step = X2FortressSlots.AdvanceFragment(Origin, Velocity, Engine.Camera.LeftTop.RoundToFloor(), ++age, NativeSlot);
        if (!step.Alive)
        {
            Kill();
            return;
        }
        Velocity = step.Velocity;
        PlaceWithoutCollision(step.Origin);
        Visible = step.Visible;
    }
}
