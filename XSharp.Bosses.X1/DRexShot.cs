using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

/// <summary>Both $2A actors are allocated independently of the head's slot.</summary>
public sealed class DRexShot : Enemy, IMovieActorState
{
    private EntityReference<DRexRoom> owner;
    private DRexBlast blast;
    private int slot;
    private bool immediate;
    private long initialized;
    public override int ControllerPriority => -9 + slot;
    public override bool InitializeInCurrentUpdate => immediate;
    public override OriginalGame SoundGame => OriginalGame.X1;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;
    protected override bool AutomaticallyRetireOffscreen => false;

    internal static bool Fire(DRexRoom source, Vector point, DRexShot? parent = null)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<DRexShot>(out var reference)) return false;
        var shot = reference.Target;
        if (!pool.TryReserveUntilDeath(shot, out var assigned))
        {
            shot.Spawn();
            shot.Kill();
            return false;
        }
        shot.slot = pool.Pool.UsesNativeSlots ? (assigned.Address - 0x1428) / 64 : -1;
        shot.immediate = parent != null && (shot.slot < 0 || shot.slot > parent.slot);
        shot.owner = Engine.Entities.GetReferenceTo(source);
        shot.Origin = assigned.ApplyFractions(point.RoundToFloor());
        shot.blast = new();
        shot.blast.Place(shot.Origin, parent != null, shot.slot >= 0 ? source.PreviousBlast(shot.slot) : null);
        shot.Velocity = shot.blast.Speed;
        shot.Visible = false;
        shot.Spawn();
        // $EB on both slots. The raw group faces right.
        shot.Direction = Direction.LEFT;
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.RIGHT;
        SpriteSheetName = DRexRoom.Sheet;
        PaletteName = DRexRoom.Blast;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (owner?.Target is not { } room || blast == null)
        {
            Kill();
            return;
        }
        initialized = Engine.FrameCounter;
        blast.Advance(room.Platform.Left, Engine.Player.Origin.Y.Floor(), false);
        InitializeHealth(8);
        HitResponse = HitResponse.IGNORE;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Visible = Animating = false;
        ContactDamage = 8;
    }

    protected override Box GetHitbox()
    {
        int width = blast?.Radius ?? 0;
        int height = width == 38 ? 20 : width;
        return width == 0 ? Box.EMPTY_BOX : new(Vector.NULL_VECTOR, (-width, -height), (width, height));
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } room)
        {
            Kill();
            return;
        }
        if (initialized == Engine.FrameCounter || room.Head?.Control.Freeze == true) return;
        var player = Engine.Player;
        blast.Advance(room.Platform.Left, player.Origin.Y.Floor(), room.Platform.CancelShots);
        if (blast.Phase == DRexPhase.Gone)
        {
            if (slot >= 0) room.RetainBlast(slot, blast);
            Kill();
            return;
        }
        PlaceWithoutCollision(blast.Position);
        Velocity = blast.Speed;
        if (blast.Emit) Fire(room, Origin, this);
        if (blast.Launch) room.PlayCue(0x44);
        if (!player.Dying && blast.Delay == 0 && blast.Radius > 0 && IntersectsHitboxes(player))
            Hurt(player, ContactDamage);
        Visible = InX1Viewport();
        SetCurrentAnimationByName("Original", blast.Animation.Image);
        Animating = false;
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        slot, blast.Phase, blast.Stage, blast.Entered, blast.Secondary, blast.Ticks, blast.Delay,
        blast.Lift, blast.Radius, blast.Animation.Image, blast.Animation.Remaining
    };
}
