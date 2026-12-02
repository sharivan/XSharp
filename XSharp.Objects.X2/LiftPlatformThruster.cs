using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X2;

/// <summary>Native stage effect10, controller03:EB98. Shares the platform's
/// extracted atlas; only the right side mirrors, independently of the body arrow.</summary>
internal sealed class LiftPlatformThruster : Sprite
{
    private static readonly OriginalObjectAnimationData Data = OriginalObjectAnimationData.Load(typeof(LiftPlatform));
    private OriginalObjectAnimation clock = new();
    private EntityReference<LiftPlatform> owner;
    private int requestedSelector = -1;
    private bool active;
    public LiftPlatform Owner
    {
        get => owner; set => owner = Engine.Entities.GetReferenceTo(value);
    }
    public int Side
    {
        get; set;
    }
    [Precache]
    internal static void Precache()
    {
    } // Atlas/palette are declared by LiftPlatform.
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = LiftPlatform.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        Respawnable = false;
        SpawnOnNear = false;
        KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = Side == 2 ? Direction.LEFT : Direction.RIGHT;
        Animating = false;
        CollisionData = XSharp.Engine.Collision.CollisionData.NONE;
        // The native initialization requests selectors0/3/4 before the route's
        // first requests. A queued route request survives deferred initialization.
        clock.Set(Side == 0 ? 0 : Side == 1 ? 3 : 4, Data);
        ApplyFrame();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Owner is { } body)
        {
            Layer = body.Layer;
            Priority = body.Priority;
        }
    }
    internal void Request(int selector, bool visible)
    {
        requestedSelector = selector;
        active = visible;
    }
    protected override void OnThink()
    {
        if (Owner is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        Origin = (body.Origin.X.Floor(), body.Origin.Y.Floor()); // Native parent copies integer coordinates.
        if (requestedSelector >= 0)
        {
            clock.Set(requestedSelector, Data);
            requestedSelector = -1;
        }
        else
            clock.Advance(Data);
        ApplyFrame();
    }
    private void ApplyFrame()
    {
        SetCurrentAnimationByName("Original", clock.Frame);
        Animating = false;
        Visible = active;
    }
    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override void DoPhysics()
    {
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override Box GetCollisionBox()
    {
        return Box.EMPTY_BOX;
    }
}
