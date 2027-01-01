using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Regular children of a Slide Cannon marker, also usable as independent placements.</summary>
public abstract class SlideCannonPart : ContentEnemy
{
    [XSharp.Serialization.NamedSnapshotOnly] internal EntityReference<SlideCannonSpawner> Emitter;
    [XSharp.Serialization.NamedSnapshotOnly] internal ushort OwnerAddress;
    protected static void PrepareCannonTexture(XSharp.Graphics.ITexture texture, EnemyDefinition definition)
    {
        const string path = "X1SlideCannon.69.bin";
        using var source = typeof(SlideCannonPart).Assembly.GetManifestResourceStream(path)
            ?? throw new InvalidDataException($"Missing {path}.");
        var crops = definition.Art.Frames.Select(f =>
            new Box(f.Left + f.OriginX, f.Top + f.OriginY, f.Left, f.Top, f.Width, f.Height)).ToArray();
        BaseEngine.CopyX1ObjectPoses(source, texture, crops);
    }

    public override byte? OriginalObjectPriority => 2;

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // On all eight tower rows the $38:03 part precedes both $3F actors
        // in OAM. BG1 hides its ten opaque tiles. Trim the mirrored source
        // at the right edge of that mask without moving the collision boxes.
        if (FacesRight && Emitter?.Target is { } owner && !Engine.Editing &&
            Engine.Entities.OfType<SlideCannonAnchor>().FirstOrDefault(a =>
                a.Alive && !a.MarkedToRemove && a.FrameCounter > 0 && a.Emitter?.Target == owner) is { } mask)
        {
            var frame = animation.CurrentFrameBoundingBox;
            var exposed = animation.DrawOrigin.X - frame.Mins.X - (mask.PixelOrigin.X + 40);
            if (exposed <= 0) return;
            if (exposed < frame.Width)
            {
                animation.RenderRegion(target, new Box(0, 0, exposed, frame.Height));
                return;
            }
        }
        base.RenderAnimation(target, animation);
    }

    public abstract bool FacesRight { get; set; }

    // The owner executes after the regular actor pass. Standalone guns
    // retain their existing same-update companion initialization.
    public override bool InitializeInCurrentUpdate => Emitter is null;
    protected override bool AutomaticallyRetireOffscreen => Emitter is null && base.AutomaticallyRetireOffscreen;

    protected void CheckMarker()
    {
        if (Emitter is not null && !SlideCannonSpawner.IsActive(Emitter, OwnerAddress))
            Kill();
    }
}

/// <summary>X1 $87:B216 gun. Its platform is a separate, independently moving $3F record.</summary>
public sealed class SlideCannon : SlideCannonPart, IEntitySnapshotListener
{
    public static EnemyDefinition Data { get; } = new(typeof(SlideCannon),
        new(EnemyMotion.Slide, EnemyAttack.Horizontal, Health: 6, Damage: 2, Speed: 1, ShotSpeed: 2,
            ChildType: typeof(SlideCannonBase)), nativeAnimation: true)
    {
        PrepareTexture = texture => PrepareCannonTexture(texture, Data),
        PlacementParameters = (source, origin) => new { Origin = origin, FacesRight = (source & 255) != 0 }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    protected override bool UsesX1CommonResistance => true;
    protected override bool UseX1StandardBusterDamage => true;
    [Property] public override bool FacesRight { get; set; }
    public X1SlideCannonControl OriginalControl { get; private set; } = new();
    private long initializedFrame;
    private int age;
    public override int ControllerAge => age;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        initializedFrame = Engine.FrameCounter;
        OriginalControl.Initialize(Origin, FacesRight, platform: false);
        Direction = FacesRight ? Direction.RIGHT : Direction.LEFT;
        Sync();

        // $82:FE93 places the platform at owner +/-32 and the gun at +/-48, 16 higher.
        // A standalone gun placement supplies both records. Breaking it leaves the existing base alive.
        if (Emitter is null && Engine.Entities.TryCreate<SlideCannonBase>(out var platform, new
        {
            Origin = Origin + (FacesRight ? 16 : -16, 16),
            FacesRight
        }))
            platform.Target.Spawn();
    }

    // Old named saves contain a generic idle record, without a native clock
    // or an Original animation. Avoid OnPostSpawn here: it allocates a platform.
    internal static X1SlideCannonControl RestoreIdleRecord(ContentEnemy actor, bool platform)
    {
        actor.SetAnimationNames("Idle", "Move", "Attack", "Original");
        if (actor.ResourcesCreated && !actor.Animations.Items.Any(a => a.Name == "Original"))
            actor.Animations.Create("Original", Vector.NULL_VECTOR, 1, 1, startVisible: false).Name = "Original";
        var control = new X1SlideCannonControl();
        control.Initialize(actor.Origin, actor.Direction == Direction.RIGHT, platform);
        return control;
    }

    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        if (OriginalControl != null)
            return;
        OriginalControl = RestoreIdleRecord(this, platform: false);
        FacesRight = OriginalControl.FacesRight;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CollisionData = CollisionData.NONE;
        if (Alive)
            Sync();
    }

    protected override void UpdateController()
    {
        age++;
        bool fire = Engine.FrameCounter != initializedFrame && OriginalControl.Advance();
        Sync();
        if (fire)
            Fire(Origin);
        CheckMarker();
    }

    private void Sync()
    {
        PlaceWithoutCollision(OriginalControl.Origin);
        Velocity = OriginalControl.Velocity;
        // $87:B21B samples the gun center after movement. The terrain flag excludes
        // incoming weapons at $84:9B4D without suppressing contact with the player.
        var terrain = Engine.World.ForegroundLayout.GetMapFrom(Origin)?.CollisionData ?? CollisionData.NONE;
        HitResponse = terrain == CollisionData.NONE ? HitResponse.ACCEPT : HitResponse.IGNORE;
        SetCurrentAnimationByName("Original", OriginalControl.Frame);
        Animating = false;
        UpdatePartition();
    }

    protected override Box GetHitbox() => new(-13, -9, 26, 18); // $86:D1C1
    protected override Box GetCollisionBox() => GetHitbox();
    protected override Box GetProjectileHitbox(EnemyFrame frame) => new(-5, -5, 10, 10); // $86:D1C6
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    protected override void Fire(Vector target)
    {
        // $87:B3D7 uses the fixed facing bit even after travel reverses.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        var slots = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;
        if (slots != null && !slots.Pool.HasFree)
            return;
        if (!Engine.Entities.TryCreate<EnemyShot>(out var created))
            return;

        int sign = OriginalControl.FacesRight ? 1 : -1;
        var shot = created.Target;
        shot.Source = Engine.Entities.GetReferenceTo<ContentEnemy>(this);
        shot.Origin = Origin.RoundToFloor() + (23 * sign, 0);
        shot.LaunchVelocity = (2 * sign, 0);
        shot.Configure(this);
        shot.Spawn();
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(shot, out var slot))
            {
                shot.Kill();
                return;
            }
            shot.Origin = slot.ApplyFractions(shot.Origin);
        }
        shot.PreThinkEvent += ExpireLaser;
        PlayNativeSound(0x33, "Slide Cannon laser launch");
    }

    private static void ExpireLaser(Entity shot)
    {
        // $83:A67D decrements $60 before the horizontal step, permitting 95 moves.
        if (shot.FrameCounter >= 95)
            shot.Kill();
    }
}
