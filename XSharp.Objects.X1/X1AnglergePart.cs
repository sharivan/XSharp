using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>The foreground actor owns two small effects and a separately
/// destructible type zero $0A. Only $0A participates in contact scans.</summary>
public sealed class X1AnglergePart : Enemy, IMovieActorState, IX1SmallPoolEffect
{
    private EntityReference<X1Anglerge> owner;
    private int selector, elapsed;
    private bool detached;
    public X1Anglerge Body
    {
        get => owner?.Target;
        set => owner = Engine.Entities.GetReferenceTo(value);
    }
    public int NativeSlot { get; set; }
    public byte PartId { get; set; }
    public bool Detached => detached;
    public override bool InitializeInCurrentUpdate => PartId != 0x0A;
    public override int ControllerPriority => PartId == 0x0A ? -1 : 1;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;

    object IMovieActorState.DescribeMovieActor() => new { PartId, selector, elapsed, detached };

    [Precache]
    internal static void Precache() => X1OceanArt.PrepareNative(Engine, X1Anglerge.Sheet, 0x33);
    protected override Box GetHitbox() => PartId == 0x0A ? new(-15, -24, 20, 24) : Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        SpriteSheetName = X1Anglerge.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Animating = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        Health = PartId == 0x0A ? 6 : 1;
        ContactDamage = PartId == 0x0A ? 4 : 0;
        detached = false;
        Select(PartId switch { 0x1C => 2, 0x1E => 3, _ => 4 });
        Present();
    }

    private void Select(int next)
    {
        selector = next;
        elapsed = 0;
    }

    private void Present()
    {
        SetCurrentAnimationByName("Original", X1AnglergePrograms.Image(selector, elapsed));
        Animating = false;
        Visible = InX1Viewport();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (detached)
        {
            if (!X1Anglerge.InsideMargins(Origin))
            {
                Kill();
                return;
            }
            Velocity += (0, FixedSingle.FromSubpixels(16));
            Origin += Velocity;
            Visible = InX1Viewport() && (Engine.FrameCounter & 1) == 0;
            return;
        }
        var body = Body;
        if (body is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        if (PartId != 0x1E && body.Phase == 4)
            Detach();
        else if (PartId == 0x0A)
        {
            int next = body.Phase == 2 && body.Action == 2 ? body.LeftSlope < -256 ? 5 : 6 : 4;
            if (selector != next)
                Select(next);
            if (body.Phase == 2)
            {
                HitResponse = HitResponse.ACCEPT;
                CheckOriginalWeapons(true);
                if (!detached && Engine.Player is { Alive: true, Dying: false, NoClip: false } player &&
                    player.Health > 0 && IntersectsHitboxes(player))
                    Hurt(player, ContactDamage);
            }
        }
        else if (PartId == 0x1E)
        {
            if (body.Phase != 2 || body.Action is not (4 or 6))
            {
                Present();
                return;
            }
            if (body.StartFlow)
                Select(body.StrongFlow ? 7 : 3);
        }
        elapsed++;
        Present();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } hit
            ? X1AnglergePrograms.Damage(3, hit.NativeWeaponIndex) : base.GetWeaponDamage(attacker, damage);

    private void Detach()
    {
        detached = true;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        Velocity = PartId == 0x1C ? new Vector(1, -2) : new Vector(-1, -1);
    }

    protected override bool OnBreak()
    {
        if (!detached && PartId == 0x0A)
        {
            Body?.LoseAntenna();
            Detach();
            Health = 0;
        }
        return false;
    }
}
