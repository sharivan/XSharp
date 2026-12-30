using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Stage object $0A. The $1518 pass runs before the enemy
/// pass, including the visit when the strike reaches the floor.</summary>
internal sealed class X2RightodTrail : Sprite, IMovieActorState
{
    private EntityReference<X2RightodLightning>? strike;
    private ushort address;
    private byte ordinal;
    private short upward;
    private bool started;
    private int tick;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => -16 + (address - 0x1518) / 48;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 6;
    protected override int? ObjectSubmissionIndex => ControllerPriority;
    private int Pose => 12 + (tick / 2 & 1);

    [Precache]
    internal static void Precache()
    {
        // The head and every segment use the receiver's group $2D.
    }

    internal static void Launch(X2RightodLightning owner)
    {
        if (!Engine.UseOriginalObjectSlots)
            return;
        Reserve(Engine.Entities.GetReferenceTo(owner), owner.Origin + (0, -16), 1);
    }

    private static X2RightodTrail Reserve(EntityReference<X2RightodLightning>? owner, Vector origin, byte subtype)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<X2RightodTrail>(out var reference))
            return null;
        var child = reference.Target;
        if (!pool.TryReserveUntilDeath(child, out var slot))
            throw new InvalidOperationException("Lightning segment slot changed during allocation.");
        child.strike = owner;
        child.address = slot.Address;
        child.ordinal = subtype;
        child.upward = -0x800;
        child.Origin = slot.ApplyFractions(origin);
        child.Spawn();
        return child;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        // The original slot and contact clocks do not depend on
        // whether a presentation sheet is loaded.
        if (Engine.GetSpriteSheetByName(Rightod.Data.Key) == null) return;
        SpriteSheetName = PaletteName = Rightod.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Animating = Visible = false;
        Velocity = (0, FixedSingle.FromSubpixels(-upward));
        if (started && SpriteSheet != null) SetCurrentAnimationByName("Original", Pose);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (strike?.Target is not { Alive: true, MarkedToRemove: false, Grounded: false })
        {
            Visible = false;
            Kill();
            return;
        }
        if (!started)
        {
            // $02:CB01 issues the next request in setup. Higher records
            // also receive setup in this pass. A recycled lower address
            // must wait for the next pass before continuing the chain.
            started = true;
            if (SpriteSheet != null) SetCurrentAnimationByName("Original", Pose);
            for (var previous = this; previous.ordinal < 7;)
            {
                var next = Reserve(strike, previous.Origin + (0, -32), (byte)(previous.ordinal + 1));
                if (next == null || next.address < previous.address) break;
                next.started = true;
                previous = next;
            }
            return;
        }

        // $02:CB23. Both entries in action $0B run for two updates.
        tick = (tick + 1) & 3;
        upward = unchecked((short)(upward - 0x40));
        Velocity = (0, FixedSingle.FromSubpixels(-upward));
        Origin += Velocity;
        if (SpriteSheet == null) return;
        SetCurrentAnimationByName("Original", Pose);
        var camera = Engine.Camera.EventScroll;
        Visible = X2ActorCulling.IsInsideDrawWindow(
            Origin.X.Floor(), Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor());
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "stage", dispatch = 0x0A,
        controller = new
        {
            ordinal, started,
            pose = started ? Pose : (int?)null,
            duration = started ? 2 - tick % 2 : (int?)null
        }
    };
}
