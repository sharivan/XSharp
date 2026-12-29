using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

/// <summary>Small effect $0D. The body can release the chain even if the
/// linked claw has already left its own pool on the same sweep.</summary>
internal sealed class Rt55JLink : Sprite, IX1GravityPoolEffect, IMovieActorState
{
    private EntityReference<Rt55JClaw> claw;
    private EntityReference<Rt55J> body;
    private Rt55JAnimation pose = new();
    private short horizontal, upward;
    private long initialized;
    internal bool Detached { get; private set; }
    internal int Ordinal { get; private set; }
    public int NativeSlot { get; private set; }
    private byte inheritedGravity;
    byte IX1GravityPoolEffect.StoredGravity => Detached ? (byte)64 : inheritedGravity;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override byte? OriginalObjectQueue => 2;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;
    protected override bool AutomaticallyRetireOffscreen => false;

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = Detached ? 4 : 2, Ordinal, NativeSlot, horizontal, upward,
        pose.Image, pose.Remaining, pose.Cursor, pose.Marker
    };

    internal static bool Request(Rt55JClaw owner, int ordinal)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<Rt55JLink>(out var created))
            return false;
        var link = created.Target;
        link.NativeSlot = slot;
        link.Ordinal = ordinal;
        link.claw = Engine.Entities.GetReferenceTo(owner);
        link.body = Engine.Entities.GetReferenceTo(owner.Body);
        link.Origin = owner.PixelOrigin;
        Engine.RetainX1SmallEffectPosition(link, slot);
        link.inheritedGravity = Engine.RetainedX1EffectGravity(link);
        link.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Rt55J.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        initialized = Engine.FrameCounter;
        Detached = false;
        pose.Set(Rt55JAnimation.Pose.Link, (Ordinal & 6) >> 1);
        Follow();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FrameCounter == initialized)
            return;
        if (!Detached)
        {
            Follow();
            return;
        }
        pose.Tick();
        upward = unchecked((short)(upward - 64));
        Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
        Origin += Velocity;
        var clock = Engine.Player?.X1LogicPhase ?? (int)Engine.FrameCounter;
        bool submit = ((clock ^ Ordinal) & 1) == 0;
        Present(submit);
        if (submit && !Visible)
            Kill();
    }

    private void Follow()
    {
        var owner = claw?.Target;
        if (owner != null)
            Direction = owner.Direction;
        if (body?.Target is { Defeated: true })
        {
            int draw = Engine.RNG.NextValue() & 2047;
            horizontal = (short)((draw >> 1) * ((draw & 1) != 0 ? -1 : 1));
            upward = (short)(Engine.RNG.NextValue() & 2047);
            Detached = true;
        }
        else if (owner is { Alive: true, MarkedToRemove: false })
        {
            if (!owner.Control.PausedLinks)
                pose.Tick();
            Origin += (owner.Control.LinkX(Ordinal) - PixelOrigin.X.Floor(), 0);
        }
        else
        {
            Kill();
            return;
        }
        Present(true);
    }

    private void Present(bool submit)
    {
        SetCurrentAnimationByName("Original", pose.Image);
        Animating = false;
        Visible = submit && InX1Viewport();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public override FixedSingle GetGravity() => 0;
}
