using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 small slot $0F. Only the body moves its X and decides when to unlink it.</summary>
internal sealed class HangedReploidSupport : Sprite, IMovieActorState
{
    private EntityReference<HangedReploid> body = null!;
    private SnesObjectSlot slot;
    private Vector anchor;
    private byte remaining;
    private NativeSpriteAnimation animation = new();

    internal ushort Address => slot.Address;
    protected override byte? OriginalObjectQueue => Address == 0 ? base.OriginalObjectQueue : (byte)4;
    protected override int? ObjectSubmissionIndex => Address == 0 ? base.ObjectSubmissionIndex : Address;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (Address == 0 ? 0 : (Address - 0x1818) / 32);

    internal static HangedReploidSupport? Find(HangedReploid owner) =>
        Engine.Entities.OfType<HangedReploidSupport>().FirstOrDefault(s =>
            !s.MarkedToRemove && (s.Alive || s.Spawning) && s.body?.Target == owner);

    internal static HangedReploidSupport? TryAttach(HangedReploid owner)
    {
        // $01:BE4F uses the same first-free scan as the player effects. Only
        // integer coordinates are written. The small slot keeps both fractions.
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!slots.Pool.HasFree || !Engine.Entities.TryCreate<HangedReploidSupport>(out var reference))
            return null;
        var child = reference.Target;
        if (!slots.TryReserveUntilDeath(child, out child.slot))
            throw new InvalidOperationException("The checked Hanged Reploid support slot became unavailable.");
        child.body = Engine.Entities.GetReferenceTo(owner);
        child.Origin = child.anchor = child.slot.ApplyFractions(owner.Origin + (0, -20));
        child.Spawn();
        return child;
    }

    // $01:BEAC reads the countdown before the late pass subtracts one.
    internal void FollowSway(int ownerX)
    {
        int sway = remaining >= 5 ? ownerX - anchor.X.Floor() : 0;
        Origin = (anchor.X + sway, Origin.Y);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = HangedReploid.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        Direction = DefaultDirection = Direction.LEFT;
        // $01:ED04 returns without advancing the script or requesting a draw.
        remaining = 8;
        Velocity = (0, -4);
        var data = HangedReploid.Data.Art.OriginalAnimation;
        animation.Set(data.Table, 0x12, data.Read);
        SelectFrame();
        Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $01:ED28 resets integer Y before the eighth draw. The animation
        // advances on that visit too, independently of the coordinate reset.
        if (--remaining == 0)
        {
            remaining = 8;
            Origin = (Origin.X, anchor.Y);
        }
        else
            Origin += Velocity;
        var data = HangedReploid.Data.Art.OriginalAnimation;
        animation.Advance(data.Table & 0xFF0000, data.Read);
        SelectFrame();
        Visible = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    private void SelectFrame()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override void DoPhysics()
    {
        // $01:ED28 already applied the vertical step in the small-object pass.
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        facingRight = Direction == Direction.RIGHT,
        controller = new
        {
            remaining,
            anchorY = anchor.Y.Floor(),
            verticalStep = -(Velocity.Y.RawValue >> 8),
            animationRemaining = animation.Remaining,
            animationFlags = animation.Flags,
            animationFrame = animation.Frame,
            animationScript = animation.ScriptAddress
        }
    };
}
