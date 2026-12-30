using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Event 18. The body steps the linked motion after its own animation update.
/// Once released, the companion steps independently until culling or terrain contact.</summary>
internal sealed class CroakerHopperCompanion : Enemy
{
    private enum State
    {
        Mounted, Waiting, Flying, Returning, Orphaned
    }

    private State state;
    private CroakerHopperPose pose = new();
    private bool ownsSlot, hidden;
    [XSharp.Serialization.NamedSnapshotOnly] private bool initializeOnAllocation;
    [XSharp.Serialization.NamedSnapshotOnly] private bool cameraExitPending;
    public override bool InitializeInCurrentUpdate => initializeOnAllocation;
    private Vector flightVelocity;
    public override int ControllerPriority => ownsSlot ? X2ActorDispatcher.SlotPriority(this) : 0;
    internal bool Descending { get; private set; }
    internal bool Returned => state == State.Returning;
    internal bool Orphaned => state == State.Orphaned;

    [Precache]
    internal static void Precache()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = CroakerHopper.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    internal void Initialize(CroakerHopper owner, bool allocated)
    {
        ownsSlot = allocated;
        // $07:A70D searches from the first free enemy slot. The current
        // scan reaches higher slots this update and lower slots next time.
        initializeOnAllocation = allocated && owner.UsesCameraDispatch && ControllerPriority > owner.ControllerPriority;
        cameraExitPending = false;
        DefaultDirection = owner.Direction;
        pose = new();
        pose.Set(1);
        Mount(owner, hidden: true);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 3;
        ContactDamage = 3;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    private void Sync()
    {
        CheckTouchingEntities = Visible = !hidden;
        Velocity = flightVelocity;
        SetCurrentAnimationByName("Original", pose.Frame);
        Animating = false;
    }

    internal void Mount(CroakerHopper owner, bool hidden)
    {
        Origin = owner.Origin;
        Direction = owner.Direction;
        Descending = false;
        this.hidden = hidden;
        state = State.Mounted;
        flightVelocity = Vector.NULL_VECTOR;
    }

    internal void PrepareFlight(CroakerHopper owner, bool diagonal)
    {
        Mount(owner, hidden: false);
        state = State.Waiting;
        flightVelocity = diagonal
            ? new Vector(FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 0x180), FixedSingle.FromSubpixels(-0x680))
            : new Vector(0, FixedSingle.FromSubpixels(-0x4A0));
    }

    internal void Follow(CroakerHopper owner)
    {
        switch (state)
        {
            case State.Mounted:
            case State.Returning:
                Origin = owner.Origin;
                Direction = owner.Direction;
                break;
            case State.Waiting:
                if (owner.Pose.Marker)
                {
                    pose.Set(2);
                    state = State.Flying;
                }
                break;
            case State.Flying:
                if (TouchesTerrain() || X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
                    Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
                {
                    Kill();
                    return;
                }
                Fly();
                int above = owner.PixelOrigin.Y.Floor() - PixelOrigin.Y.Floor();
                if (flightVelocity.Y > 0 && above is >= 0 and < 24)
                {
                    Descending = true;
                    if (System.Math.Abs(owner.PixelOrigin.X.Floor() - PixelOrigin.X.Floor()) < 15 && above < 12)
                    {
                        state = State.Returning;
                        flightVelocity = Vector.NULL_VECTOR;
                        pose.Set(3);
                    }
                }
                break;
        }
        if (!hidden)
            pose.Advance();
        if (Alive)
            Sync();
    }

    // $07:AE0C caps the downward speed after applying the displacement.
    private void Fly()
    {
        flightVelocity += (0, FixedSingle.FromSubpixels(64));
        Origin += flightVelocity;
        if (flightVelocity.Y > 6)
            flightVelocity = (flightVelocity.X, 6);
    }

    private bool TouchesTerrain()
    {
        var point = PixelOrigin + (Direction == Direction.RIGHT ? -4 : 4, 0);
        return ((int) (Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? 0) & 63) != 0;
    }

    internal void Detach()
    {
        state = State.Orphaned;
        hidden = false;
        if (Alive)
            Sync();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Orphaned)
            return;
        // $07:AD6F checks camera loss before reading terrain. The positive
        // exit uses phase four to release the occupied slot one visit later.
        bool outside = X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        if (outside && ControllerPriority != 0 && !cameraExitPending)
        {
            CheckTouchingEntities = Visible = false;
            cameraExitPending = true;
            return;
        }
        if (cameraExitPending || outside || TouchesTerrain())
        {
            Kill();
            return;
        }
        Fly();
        pose.Advance();
        Sync();
    }

    protected override Box GetHitbox() => hidden ? Box.EMPTY_BOX : new(-6, -4, 12, 8);
    protected override void DoPhysics()
    {
    }

    protected override void OnDeath()
    {
        if (ownsSlot)
            Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.ReleaseEnemySlot(this);
        ownsSlot = false;
        base.OnDeath();
    }
}
