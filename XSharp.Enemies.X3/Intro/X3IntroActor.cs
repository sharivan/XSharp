using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Opening actors publish their own origin, pose, visibility
/// and OBJ queue. The regular slots remain occupied while offscreen.</summary>
internal sealed class X3IntroActor : Sprite
{
    internal const string PlaneSheet = "X3.Opening.Plane";
    internal const string HitSheet = "X3.Opening.CarrierHit";
    internal const string CarrierSheet = "X3.Opening.Carrier";
    internal const string PartnerSheet = "X3.Opening.Partner";
    internal static readonly int[] PartnerPoses = [0, 1, 2, 24, 25, 26, 27, 39, 40, 41, 42, 43,
        60, 61, 62, 63, 64, 65, 66, 99, 100, 101];
    internal enum Role { Plane, Carrier, Partner }
    private EntityReference<X3IntroScene>? owner;
    private SnesObjectSlot slot;
    private int index, retire;
    private bool flash;
    internal Role Actor { get; private set; }
    internal int Pose { get; private set; }
    internal ushort Address => Actor == Role.Partner ? (ushort)0xCC8 : slot.Address;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => Actor == Role.Partner ? 0 : 100 + (slot.Address - 0xD18) / 64;
    public override byte? OriginalObjectPriority => Actor == Role.Partner ? (byte)3 : (byte)2;
    public override byte? OriginalObjectPalette => Actor == Role.Partner ? (byte)6 :
        flash ? (byte)0 : (byte)4;
    protected override byte? OriginalObjectQueue => Actor == Role.Partner ? (byte)0 :
        Actor == Role.Plane && index is 0 or 3 ? (byte)2 : (byte)4;

    internal static void TrySpawn(X3IntroScene source, Role role, int index = 0)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = role == Role.Partner ? null : SnesObjectPoolController.GetOrCreate(Engine, 0xD18, 64, 15).Pool;
        if (pool is { HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        X3IntroActor actor = Engine.Entities.Create<X3IntroActor>();
        if (pool != null && !pool.TryAllocate(actor.Index, out actor.slot))
            throw new InvalidOperationException("Aircraft allocation changed within one actor pass.");
        actor.Actor = role;
        actor.index = index;
        actor.owner = Engine.Entities.GetReferenceTo(source);
        actor.SpriteSheetName = actor.PaletteName = role switch
        {
            Role.Partner => PartnerSheet,
            Role.Plane => PlaneSheet,
            _ => CarrierSheet
        };
        actor.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnCreateResources()
    {
        if (!ResourcesCreated && SpriteSheet?.GetFrameSequence("Original") != null)
            SetAnimationNames("Original");
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Direction = Actor == Role.Partner ? Direction.LEFT : Direction.RIGHT;
        retire = 0;
        flash = false;
        Animating = Visible = false;
        Layer = 0;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Publish();
    }

    protected override void OnThink()
    {
        base.OnThink();
        Publish();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    private void Publish()
    {
        if (owner?.Target?.Flight is not { } scene)
        {
            Kill();
            return;
        }
        bool alive;
        switch (Actor)
        {
            case Role.Partner:
                var zero = scene.Partner;
                Origin = zero.Origin;
                Velocity = zero.Speed;
                Pose = zero.Group == 0x4B ? PartnerPoses.Length + zero.Pose - 7 : Array.IndexOf(PartnerPoses, zero.Pose);
                Visible = zero.Visible;
                alive = zero.Active;
                break;
            case Role.Plane:
                var plane = scene.Planes[index];
                Origin = plane.Origin;
                Velocity = plane.Speed;
                Pose = plane.Pose;
                Visible = plane.Visible;
                alive = plane.Active;
                break;
            default:
                Origin = scene.Carrier;
                Velocity = scene.CarrierSpeed;
                Pose = 8;
                Visible = scene.CarrierVisible;
                alive = scene.CarrierPresent;
                flash = scene.CarrierReceiving && Engine.Entities.OfType<X3IntroShot>()
                    // The player has already filled a new weapon record.
                    // The companion's OnPostSpawn runs after this scan.
                    .Where(shot => (shot.Alive || shot.Spawning) && !shot.MarkedToRemove)
                    .OrderBy(shot => shot.Address).Any(shot => shot.TryHit(owner.Target, Origin));
                PaletteName = flash ? HitSheet : CarrierSheet;
                break;
        }
        if (!alive)
        {
            Visible = false;
            if (Actor == Role.Partner || ++retire > 2) Kill();
            return;
        }
        if (Pose >= 0 && SpriteSheet?.GetFrameSequence("Original") != null)
            SetCurrentAnimationByName("Original", Pose);
    }

    protected override void OnDeath()
    {
        // Both aircraft roles reserve their factory index. Only the
        // native allocator gives that reservation a nonzero address.
        // The fixed partner uses neither allocation policy.
        if (Actor != Role.Partner)
            SnesObjectPoolController.GetOrCreate(Engine, 0xD18, 64, 15).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}
